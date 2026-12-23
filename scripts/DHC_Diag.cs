// =====================================================================
// DHC Diag v1.2 - flight recorder for DHC Home. Put it on a SECOND PB on the drone.
//
// Setup: just paste and compile. It finds the PB running DHC Home on the same drone
//        (the one with DHC Homedest= in its Custom Data). Override: DHC DiagTarget=<PB name>
// It records while the drone is doing something (not Idle / Docked), and writes the log
// into THIS PB's Custom Data. Open Custom Data, select all, copy, paste it to Claude.
//
// Arguments:  CLEAR   wipe the log
//             MARK    add a marker line ("--- MARK ---") so you can point at a moment
//             ALWAYS  record even while Idle/Docked (again to switch back)
//
// Each line:  t=seconds  state | route | h= height in front of dock face  side= off the dock axis
//             dist= to dock  v= speed relative to dock  vh/vs= speed along/sideways
//             tilt= angle between drone connector and dock axis (0 = lined up)
//             conn= drone connector status  thr= strongest thrust override  gyro= override on/off
// =====================================================================

const string TAG_HOME = "DHC_HOME";
IMyBroadcastListener homeL;
IMyProgrammableBlock main;
IMyShipConnector conn;
IMyShipController rc;
List<IMyThrust> thr = new List<IMyThrust>();
List<IMyGyro> gyr = new List<IMyGyro>();
List<string> log = new List<string>();
double clock = 0, lastLine = -99, lastScan = -99, beaconTime = -99, startT = 0;
string lastKey = "", lastState = "", lastTraceBlock = "";
bool always = false, recording = false;

// homebase data
bool haveBase = false, dockFound = false;
MatrixD baseM;
Vector3D baseVel, baseAng, baseCom;
Vector3D dLP, dLF;
int dStatus, dConf;
string dest = "", dockName = "";

public Program()
{
    homeL = IGC.RegisterBroadcastListener(TAG_HOME);
    Runtime.UpdateFrequency = UpdateFrequency.Update10;
    Scan();
    var keep = Me.CustomData;
    int i = keep.IndexOf("=== DHC DIAG LOG ===");
    if (i >= 0) foreach (var l in keep.Substring(i).Split('\n')) if (l.Trim() != "" && !l.StartsWith("===")) log.Add(l);
}

void Main(string arg, UpdateType u)
{
    clock += Runtime.TimeSinceLastRun.TotalSeconds;
    string a = (arg ?? "").Trim().ToUpper();
    if (a == "CLEAR") { log.Clear(); lastKey = ""; Add("--- log cleared ---"); }
    else if (a == "MARK") Add("--- MARK ---");
    else if (a == "ALWAYS") { always = !always; Add("--- record always: " + always + " ---"); }

    if (clock - lastScan > 5) Scan();
    ReadBase();
    if (main == null) { Show("No DHC Home PB found on this drone.\nAdd 'DHC DiagTarget=<PB name>' to this PB's Custom Data."); return; }

    string info = main.DetailedInfo ?? "";
    string state = Field(info, "State:");
    string route = Field(info, "Route:");
    string last = Field(info, "Last:");
    bool busy = always || (state != "" && !state.StartsWith("Docked") && !state.StartsWith("Idle") && !state.StartsWith("Reserve"));
    if (state == "") busy = recording;          // screen briefly unreadable: keep going, don't split the log

    if (busy && !recording)
    {
        recording = true; startT = clock;
        Add("=== START " + DateTime.Now.ToString("HH:mm:ss") + "  " + Me.CubeGrid.CustomName + " -> " + dest + " / " + dockName);
        Snapshot(info, "main PB screen at start");
    }
    if (!busy && recording)
    {
        recording = false;
        Add("=== END   state=" + state + "  last=" + last);
        Snapshot(info, "main PB screen at end");
    }

    if (recording)
    {
        string geo = Geometry();
        string key = state + "|" + route + "|" + last;
        bool changed = key != lastKey;
        if (changed || clock - lastLine >= 2)
        {
            lastLine = clock;
            if (changed)
            {
                lastKey = key;
                if (state != lastState) { lastState = state; }
                if (last != "") Add("   last: " + last);
            }
            Add("t=" + (clock - startT).ToString("0.0") + " " + state + (route != "" ? " | " + route : "") + " | " + geo);
        }
        string tb = TraceBlock(info);
        if (tb != "" && tb != lastTraceBlock) lastTraceBlock = tb;
    }

    WriteLog();
    Show((recording ? "RECORDING" : "waiting (records when the drone leaves Idle/Docked)") + "\n"
         + "Main PB: " + main.CustomName + "\nDock: " + dest + " / " + dockName + (dockFound ? "" : "  (not in broadcast)")
         + "\nBase signal: " + (haveBase ? (clock - beaconTime).ToString("0.0") + " s ago" : "none")
         + "\nLog lines: " + log.Count + "\nNow: " + Geometry()
         + "\n\nCopy this PB's Custom Data to share the log.");
}

void Scan()
{
    lastScan = clock;
    string want = Cfg(Me.CustomData, "DiagTarget");
    var pbs = new List<IMyProgrammableBlock>();
    GridTerminalSystem.GetBlocksOfType(pbs, b => b != Me && b.IsSameConstructAs(Me));
    main = null;
    foreach (var p in pbs)
    {
        if (want != "" ? p.CustomName.Contains(want) : Cfg(p.CustomData, "Homedest") != "") { main = p; break; }
    }
    if (main != null)
    {
        dest = Cfg(main.CustomData, "Homedest");
        dockName = Cfg(main.CustomData, "Connect");
    }
    // same block choice as DHC Home: [DHC]-tagged first
    var ctrls = new List<IMyShipController>();
    GridTerminalSystem.GetBlocksOfType(ctrls, b => b.IsSameConstructAs(Me));
    rc = null;
    foreach (var c in ctrls) if (c is IMyRemoteControl && c.CustomName.Contains("[DHC]")) { rc = c; break; }
    if (rc == null) foreach (var c in ctrls) if (c is IMyRemoteControl) { rc = c; break; }
    if (rc == null && ctrls.Count > 0) rc = ctrls[0];
    var cons = new List<IMyShipConnector>();
    GridTerminalSystem.GetBlocksOfType(cons, b => b.IsSameConstructAs(Me) && Cfg(b.CustomData, "Connect") == "");
    conn = null;
    foreach (var c in cons) if (c.CustomName.Contains("[DHC]")) { conn = c; break; }
    if (conn == null && cons.Count == 1) conn = cons[0];
    GridTerminalSystem.GetBlocksOfType(thr, b => b.IsSameConstructAs(Me));
    GridTerminalSystem.GetBlocksOfType(gyr, b => b.IsSameConstructAs(Me));
}

void ReadBase()
{
    while (homeL.HasPendingMessage)
    {
        var msg = homeL.AcceptMessage();
        if (!(msg.Data is MyTuple<MyTuple<string, string, MatrixD, Vector3D, Vector3D, Vector3D>, Vector3D, double,
                ImmutableArray<MyTuple<string, Vector3D, Vector3D, Vector3D, int, MyTuple<double, string>>>,
                MyTuple<double, double>>)) continue;
        var d = (MyTuple<MyTuple<string, string, MatrixD, Vector3D, Vector3D, Vector3D>, Vector3D, double,
                ImmutableArray<MyTuple<string, Vector3D, Vector3D, Vector3D, int, MyTuple<double, string>>>,
                MyTuple<double, double>>)msg.Data;
        if (Norm(d.Item1.Item1) != Norm(dest)) continue;
        baseM = d.Item1.Item3; baseVel = d.Item1.Item4; baseAng = d.Item1.Item5; baseCom = d.Item1.Item6;
        haveBase = true; beaconTime = clock;
        dockFound = false;
        foreach (var k in d.Item4)
            if (k.Item1 == Norm(dockName)) { dLP = k.Item2; dLF = k.Item3; dStatus = k.Item5 & 15; dConf = k.Item5 >> 4; dockFound = true; }
    }
}

// Where are we relative to the dock, measured independently of DHC Home
string Geometry()
{
    if (rc == null || conn == null) return "(no RC / connector found)";
    if (!haveBase || !dockFound) return "(no dock data from base)";
    Vector3D dPos = baseM.Translation + Vector3D.TransformNormal(dLP, baseM);
    Vector3D f = Vector3D.Normalize(Vector3D.TransformNormal(dLF, baseM));
    Vector3D cp = conn.GetPosition();
    Vector3D off = cp - dPos;
    double h = Vector3D.Dot(off, f);
    double side = (off - f * h).Length();
    Vector3D pv = baseVel + Vector3D.Cross(baseAng, dPos - baseCom);
    Vector3D rv = rc.GetShipVelocities().LinearVelocity - pv;
    double vh = Vector3D.Dot(rv, f), vs = (rv - f * vh).Length();
    double tilt = MathHelper.ToDegrees(Math.Acos(MathHelper.Clamp(Vector3D.Dot(conn.WorldMatrix.Forward, -f), -1, 1)));
    float maxO = 0; string maxDir = "";
    foreach (var t in thr)
        if (!t.Closed && t.ThrustOverridePercentage > maxO)
        { maxO = t.ThrustOverridePercentage; maxDir = rc.WorldMatrix.GetClosestDirection(t.WorldMatrix.Backward).ToString(); }
    bool gOn = false;
    foreach (var g in gyr) if (!g.Closed && g.GyroOverride) gOn = true;
    // which way is the drone's nose relative to the dock axis
    double noseUp = Vector3D.Dot(rc.WorldMatrix.Forward, f);
    return "h=" + h.ToString("0.0") + " side=" + side.ToString("0.0") + " dist=" + off.Length().ToString("0")
         + " v=" + rv.Length().ToString("0.0") + " vh=" + vh.ToString("0.0") + " vs=" + vs.ToString("0.0")
         + " tilt=" + tilt.ToString("0") + " nose.axis=" + noseUp.ToString("0.00")
         + " conn=" + conn.Status + " dock=" + (MyShipConnectorStatus)dStatus + (dConf == 1 ? "(face guessed)" : dConf == 2 ? "(face UNKNOWN)" : "")
         + " thr=" + (maxO * 100).ToString("0") + "%" + (maxDir != "" ? "(" + maxDir + ")" : "")
         + " gyro=" + (gOn ? "on" : "off");
}

void Snapshot(string info, string title)
{
    Add("   [" + title + "]");
    foreach (var l in info.Split('\n')) if (l.Trim() != "") Add("   | " + l.TrimEnd());
}

string TraceBlock(string info)
{
    int i = info.IndexOf("Trace");
    return i < 0 ? "" : info.Substring(i);
}

void Add(string s)
{
    log.Add(s);
    while (log.Count > 400) log.RemoveAt(0);
}

void WriteLog()
{
    // keep the user's own lines (DiagTarget etc.) above the log
    string cd = Me.CustomData;
    int i = cd.IndexOf("=== DHC DIAG LOG ===");
    string head = i >= 0 ? cd.Substring(0, i) : (cd.Trim() == "" ? "" : cd.TrimEnd() + "\n");
    var sb = new StringBuilder(head);
    sb.Append("=== DHC DIAG LOG ===\n");
    foreach (var l in log) sb.Append(l).Append('\n');
    string s = sb.ToString();
    if (s.Length > 60000) s = s.Substring(s.Length - 60000);
    if (s != cd) Me.CustomData = s;
}

void Show(string s)
{
    Echo(s);
    var surf = Me.GetSurface(0);
    surf.ContentType = VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;
    surf.WriteText(s);
}

static string Field(string info, string label)
{
    foreach (var l in info.Split('\n'))
    {
        string t = l.Trim();
        if (t.StartsWith(label)) return t.Substring(label.Length).Trim();
    }
    return "";
}

static string Cfg(string data, string name)
{
    if (string.IsNullOrEmpty(data)) return "";
    int cut = data.ToLower().IndexOf("[drone defaults");
    if (cut >= 0) data = data.Substring(0, cut);
    cut = data.IndexOf("=== DHC DIAG LOG ===");
    if (cut >= 0) data = data.Substring(0, cut);
    string want = ("dhc" + name).Replace(" ", "").ToLower();
    foreach (var raw in data.Split('\n'))
    {
        int eq = raw.IndexOf('=');
        if (eq < 0) continue;
        if (raw.Substring(0, eq).Replace(" ", "").ToLower() == want) return raw.Substring(eq + 1).Trim();
    }
    return "";
}

static string Norm(string s) { return (s ?? "").Replace(" ", "").ToLower().Trim(); }
