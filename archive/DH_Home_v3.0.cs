// =====================================================================
// DH Home v3.0 - one script, role set by Custom Data
//
// HOMEBASE role (ship, carrier or station that drones return to)
//   PB Custom Data:         DH Homebase=Hornet
//   Optional:               DH LaunchGap=3        seconds between launch slots
//                           DH LaunchSpacing=30   docks closer than drone size + this are staggered
//                           DH NamePattern=Drone-##   names handed to auto drones (## = number)
//                           DH Lease=600          seconds of silence before a drone counts as LOST
//                           [Drone Defaults]      every "DH ..." line below this header is handed
//                           DH LaunchAI=true      to auto drones when they join (only fills in
//                           DH Speed=80           settings the drone doesn't have yet)
//   Each dock connector's Custom Data:
//                           DH Connect=DockA
//                           DH Approach=50        optional staging distance (m)
//                           DH Group=Alpha        optional - docks in the same group launch together
//                           DH Connect=Charging   reserved name: never assigned as a drone's home
//   Status screens (LCD / cockpit Custom Data):
//                           DH Display=Roster     (or Docks, or Log; "Roster 2" = page 2)
//                           DH Screen=2           which screen on a multi-screen block (default 1)
//                           DH Lines=15           lines per page
//   Arguments: ATTACK [name|dock]   RECALL [name|dock]   (no target = all)
//              RELEASE <name|dock>  mark a drone lost and free its dock + name
//              FORGET <name>        remove a drone from the roster
//              RELOAD
//   Wire channel 35 -> this PB "ATTACK", channel 36 -> "RECALL". Orders are repeated to each
//   drone until it confirms (2 min max), so a drone that missed the signal still gets it.
//
// DRONE / SHIP role
//   Hand-set:   DH Homedest=Hornet         DH Connect=DockA
//   Auto:       DH Homedest=auto           joins the nearest homebase with a matching key
//               DH Connect=auto            homebase hands out a name and a free dock (or reserve)
//   Optional:   DH Speed=60  DH Creep=0.5  DH AlignDist=100  DH Lateral=0.5
//               DH LaunchClear=30  DH LaunchSpeed=10  DH LaunchGap / DH LaunchSpacing
//               DH Leash=0  DH AutoHome Damage=0  DH AutoHome Battery=0
//               DH DisableAI=true          AI blocks off while flying home
//               DH LaunchAI=false          true = script turns AI Flight/Offensive on at handoff
//                                          (then the [DH] Launched timer is optional)
//               DH Combat=true             false = no AI blocks/weapons required (cargo shuttle)
//               DH Rename=true             auto drones prefix their blocks with their name
//               DH BlockPattern=<drone> - <block>
//   Written by the script on auto drones: DH Name=, DH Homedest=, DH Connect= (reserve = no dock)
//   Arguments: LAUNCH   HOME   STOP   RESCAN
//   Blocks: add [DH] to the connector / Remote Control name if there is more than one.
//   Screens: PB screen always. LCD with [DH] in its name. Cockpit etc: [DH:1] = screen 1.
//   Timers (optional, name contains): [DH] Launched  [DH] Homing  [DH] Docked  [DH] Failed
//   Preflight: blocks are checked continuously. NOT READY drones won't launch; a drone that
//   loses thrust/gyros/control in flight reports NONFUNCTIONAL to the homebase.
//
// BOTH roles may be set on one PB. Shared: DH Key= (optional secret).
// Custom Data is re-read every 5 s - no recompile needed.
// =====================================================================

const string TAG_HOME = "DH_HOME";
const string TAG_CMD = "DH_CMD";
const string TAG_STAT = "DH_STAT";
const string TAG_ASSIGN = "DH_ASSIGN";
const double GYRO_GAIN = 2.0;     // rad/s of turn rate per rad of error
const double MAX_RATE = 1.0;      // rad/s turn-rate cap
const double ACCEL_USE = 0.7;     // use 70% of weakest-direction thrust for braking (PAM)
const double VEL_GAIN = 1.5;      // velocity error -> acceleration
const int LOCK_COUNT = 5;         // consecutive "Connectable" updates before Connect()
const int MAX_RETRIES = 3;
const double RPM = 9.5492966;     // rad/s -> RPM

// Gyro override sign convention (Pitch, Yaw, Roll). Confirmed working in v1.x tests.
static readonly Vector3D GYRO_SIGN = new Vector3D(1, -1, -1);

enum St { Idle, Transit, Stage, PreDock, Align, Creep, Abort, Docked, LaunchWait, LaunchOut, LaunchHold }

// ---------------- shared config
string cfgKey = "", cfgSig = "", lastMsg = "", warn = "";
double clock = 0, cfgTimer = 0;
int showCount = 0;

// ---------------- homebase role
bool hostOn = false;
string hostName = "", hostWarn = "", velSource = "";
IMyShipController hostCtrl;
List<IMyShipConnector> docks = new List<IMyShipConnector>();
List<string> dockNames = new List<string>();
List<string> dockLabels = new List<string>();
List<double> dockApproach = new List<double>();
List<string> dockGroups = new List<string>();
List<MyTuple<string, Vector3D, Vector3D, Vector3D, int, MyTuple<double, string>>> dockData =
    new List<MyTuple<string, Vector3D, Vector3D, Vector3D, int, MyTuple<double, string>>>();
double lastBroadcast = -1, lastVelClock = 0;
Vector3D lastPos;
bool hasLast = false;

// ---------------- drone role: config
bool droneOn = false;
string cfgDest = "", cfgConnect = "";
double cfgSpeed = 60, cfgCreep = 0.5, cfgDamage = 0, cfgBattery = 0, cfgAlignDist = 100;
double cfgLateral = 0.5, cfgLaunchClear = 30, cfgLaunchSpeed = 10, cfgLeash = 0, cfgLaunchGap = 3, cfgLaunchSpacing = 30;
bool gapSet = false, spacingSet = false;          // drone's own value overrides the homebase's
bool cfgDisableAI = true;

// ---------------- drone role: blocks
IMyBroadcastListener homeL, cmdL;
IMyShipController rc;
IMyShipConnector conn;
List<IMyThrust> thrusters = new List<IMyThrust>();
List<IMyThrust>[] thrDir = new List<IMyThrust>[6];
List<IMyGyro> gyros = new List<IMyGyro>();
List<IMyBatteryBlock> batteries = new List<IMyBatteryBlock>();
List<IMyFunctionalBlock> aiBlocks = new List<IMyFunctionalBlock>();
List<IMyTerminalBlock> baseline = new List<IMyTerminalBlock>();
IMyTimerBlock tHoming, tDocked, tFailed, tLaunched;

// ---------------- drone role: homebase data (from broadcast)
bool haveBeacon = false, dockFound = false, keyMismatch = false;
long homeAddr = 0;
double beaconTime = -999;
MatrixD cRef;
Vector3D cVel, cAng, cCom, cAcc, cSphere;
double cRadius;
Vector3D dLP, dLF, dLU;
int dStatus;
double dApproach = 50;
// docks on our homebase with a drone connected (name, position in homebase frame, group)
List<string> occNames = new List<string>();
List<Vector3D> occPos = new List<Vector3D>();
List<string> occGroups = new List<string>();
double hbGap = -1, hbSpacing = -1;                 // homebase launch settings, -1 = not set

// ---------------- drone role: learned docked orientation (persisted)
bool learned = false;
string learnedFor = "";
Vector3D relF, relU;              // ship Forward/Up in the dock connector's frame
bool learnedHasPose = false;      // where the dock was (homebase frame) when we learned it
Vector3D learnLP, learnLF, learnLU;

// ---------------- drone role: launch snapshot
MatrixD snapDock;
Vector3D snapVel, snapAng, snapCom, launchRelF, launchRelU;
double snapTime = 0, launchAt = 0;
string launchDock = "";
int launchSlot = 0, launchSlots = 0;

// ---------------- drone role: state
St state = St.Idle;
double stateTime = 0, homeTime = 0;
int retries = 0, lockCount = 0;
double bestDist = double.MaxValue, stuckTime = 0, angleErr = Math.PI, lastDist = -1, lastLateral = 0;
bool autoLatch = false, leashLatch = false;
string setupErr = "";
double mass = 1, brakeAcc = 0.05;
double[] avail = new double[6];

// ---------------- v3: drone fleet membership, preflight, screens
IMyBroadcastListener statL;
string cfgName = "", cfgBlockPattern = "<drone> - <block>", prevName = "";
bool cfgLaunchAI = false, cfgRename = true, cfgCombat = true;
bool attached = false, everReady = false, lastCmdHome = true;   // true = not out fighting
long lastSeq = 0;
double lastStat = -99;
string autoBest = ""; double autoBestDist = double.MaxValue;
int pfLevel = 1;                                  // 0 READY  1 NOT READY  2 DAMAGED  3 NONFUNCTIONAL
bool pfFlight = false;                            // something needed to fly/dock is missing
List<string> pfMissing = new List<string>(), pfWarn = new List<string>(), pfOk = new List<string>();
List<IMyTextSurface> droneSurfs = new List<IMyTextSurface>();
List<IMyRadioAntenna> antennas = new List<IMyRadioAntenna>();
List<IMyPowerProducer> power = new List<IMyPowerProducer>();
List<IMyUserControllableGun> guns = new List<IMyUserControllableGun>();
List<IMyTransponder> relays = new List<IMyTransponder>();
static readonly string[] LEVEL = { "READY", "NOT READY", "DAMAGED", "<nonfunctional>", "LOST" };

// ---------------- v3: homebase roster
class RE
{
    public long id, addr, ack, seq;
    public string name = "", dock = "", st = "", why = "", cmd = "", target = "";
    public int level = 1;
    public double heard, joined, batt = -1, lastAssign = -99, seqTime = -999, lastSend = -99;
    public Vector3D pos;
    public bool managed, lost, conflict;
}
List<RE> roster = new List<RE>();
List<string> logLines = new List<string>();
long orderSeq = 0;
double lastAlloc = -99, cfgLease = 600, lastDisp = -99;
string cfgNamePattern = "Drone-##", defaultsText = "";
List<IMyTerminalBlock> baseDisplays = new List<IMyTerminalBlock>();

// =====================================================================

public Program()
{
    for (int i = 0; i < 6; i++) thrDir[i] = new List<IMyThrust>();
    homeL = IGC.RegisterBroadcastListener(TAG_HOME);
    cmdL = IGC.RegisterBroadcastListener(TAG_CMD);
    statL = IGC.RegisterBroadcastListener(TAG_STAT);
    LoadStorage();
    LoadCfg(true);
    HostScan();
    ScanBlocks(true);
    if (droneOn) attached = AttachedToHomebase();
    if (hostOn) ScanBaseDisplays();
    Preflight();
    SetState(IsDocked() ? St.Docked : St.Idle);
}

void Save()
{
    var sb = new StringBuilder();
    sb.Append(learned ? "DH3|" + learnedFor + "|" + V(relF) + "|" + V(relU) + "|" + (learnedHasPose ? "1" : "0")
                        + "|" + V(learnLP) + "|" + V(learnLF) + "|" + V(learnLU) : "-");
    sb.Append("\nS|" + lastSeq + "|" + (everReady ? "1" : "0") + "|" + prevName.Replace("|", ""));
    sb.Append("\nO|" + orderSeq);
    foreach (var e in roster)
        sb.Append("\nR|" + e.id + "|" + e.name.Replace("|", "") + "|" + e.dock.Replace("|", "") + "|"
                  + (e.managed ? "1" : "0") + "|" + (e.lost ? "1" : "0"));
    Storage = sb.ToString();
}

void Main(string argument, UpdateType updateSource)
{
    double dt = Runtime.TimeSinceLastRun.TotalSeconds;
    clock += dt; stateTime += dt; cfgTimer += dt;
    warn = "";

    ReadIGC();
    if (!string.IsNullOrWhiteSpace(argument)) HandleArg(argument.Trim());

    if (cfgTimer >= 5)
    {
        cfgTimer = 0;
        LoadCfg(false);
        HostScan();
        if (hostOn) ScanBaseDisplays();
        if (droneOn)
        {
            attached = AttachedToHomebase();
            if (state == St.Idle || state == St.Docked) ScanBlocks(false);
            if (IsAutoDest() && !attached && autoBest != "")
            {
                SetCfgLine("Homedest", autoBest);
                lastSeq = 0;
                LoadCfg(false);
                lastMsg = "Joined homebase " + cfgDest;
            }
            autoBest = ""; autoBestDist = double.MaxValue;
            if (cfgName != "" && !attached) RenameAll(prevName, cfgName);
            Preflight();
        }
    }

    // moving homebase: ~6x/s so drones can track it; static base: once a second is plenty
    double interval = Me.CubeGrid.IsStatic ? 1.0 : 0.15;
    if (hostOn && clock - lastBroadcast >= interval) { lastBroadcast = clock; Broadcast(); }
    if (hostOn && clock - lastAlloc >= 2) { lastAlloc = clock; Allocate(); ResendOrders(); }
    if (droneOn && clock - lastStat >= 3) SendStat();
    if (droneOn && pfFlight && (Homing() || Launching()))
        Fail("NONFUNCTIONAL: " + (pfMissing.Count > 0 ? pfMissing[0] : "?"));

    if (droneOn)
    {
        if (state == St.Idle || state == St.Docked) IdleChecks();
        else if (state == St.LaunchWait)
        {
            if (!IsDocked()) { lastMsg = "Launch wait cancelled - undocked"; SetState(St.Idle); }
            else if (clock >= launchAt) BeginLaunch();
        }
        else if (state == St.LaunchOut || state == St.LaunchHold) ControlLaunch(dt);
        else Control(dt);
    }
    else if (state != St.Idle && state != St.Docked) Stop("Drone role removed from Custom Data");

    ShowStatus();
}

void HandleArg(string a)
{
    var parts = a.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
    string cmd = parts[0].ToUpper();
    switch (cmd)
    {
        case "LAUNCH":
            if (!droneOn) { lastMsg = "Set DH Homedest= and DH Connect= first"; return; }
            Launch();
            break;
        case "HOME":
            if (!droneOn) { lastMsg = "Set DH Homedest= and DH Connect= first"; return; }
            StartHome("Manual HOME");
            break;
        case "ATTACK":
            if (hostOn) IssueOrder("LAUNCH", parts.Length > 1 ? parts[1] : "");
            else if (droneOn) Launch();
            break;
        case "RELEASE":
        case "FORGET":
        {
            if (!hostOn) { lastMsg = "This PB is not a homebase (set DH Homebase=)"; return; }
            var e = parts.Length > 1 ? FindEntry(parts[1]) : null;
            if (e == null) { lastMsg = cmd + ": no drone or dock named '" + (parts.Length > 1 ? parts[1] : "") + "'"; return; }
            if (cmd == "FORGET") { roster.Remove(e); Log(e.name + " removed from roster"); }
            else
            {
                Log(e.name + " released by hand" + (e.dock != "" ? " - " + e.dock + " free" : ""));
                e.lost = true;
                if (e.managed) e.dock = "";
            }
            lastMsg = cmd + " " + e.name;
            break;
        }
        case "STOP":
            Stop("Stopped - full control returned");
            break;
        case "RESCAN":
            ScanBlocks(true); HostScan(); lastMsg = "Blocks rescanned";
            break;
        case "RELOAD":
            LoadCfg(false); HostScan(); lastMsg = "Config reloaded";
            break;
        case "RECALL":
            if (!hostOn) { lastMsg = "This PB is not a homebase (set DH Homebase=)"; return; }
            IssueOrder("HOME", parts.Length > 1 ? parts[1] : "");
            break;
        default:
            lastMsg = "Unknown argument: " + a;
            break;
    }
}

// =====================================================================
// HOMEBASE ROLE
// =====================================================================

void HostScan()
{
    hostWarn = "";
    docks.Clear(); dockNames.Clear(); dockLabels.Clear(); dockApproach.Clear(); dockGroups.Clear();
    if (!hostOn) return;

    var ctrls = new List<IMyShipController>();
    GridTerminalSystem.GetBlocksOfType(ctrls, b => b.IsSameConstructAs(Me) && b.IsFunctional);
    hostCtrl = null;
    foreach (var c in ctrls) if (c is IMyRemoteControl) { hostCtrl = c; break; }
    if (hostCtrl == null && ctrls.Count > 0) hostCtrl = ctrls[0];

    var cons = new List<IMyShipConnector>();
    GridTerminalSystem.GetBlocksOfType(cons, b => b.IsSameConstructAs(Me));
    foreach (var c in cons)
    {
        string label = Cfg(c.CustomData, "Connect");
        if (label == "") continue;
        string n = Norm(label);
        if (dockNames.Contains(n)) { hostWarn += "WARNING: duplicate dock '" + label + "' on " + c.CustomName + "\n"; continue; }
        double ap;
        if (!double.TryParse(Cfg(c.CustomData, "Approach"), out ap) || ap < 5) ap = 50;
        docks.Add(c); dockNames.Add(n); dockLabels.Add(label); dockApproach.Add(ap);
        dockGroups.Add(Norm(Cfg(c.CustomData, "Group")));
    }
    if (docks.Count == 0) hostWarn += "No connectors with 'DH Connect=<name>' in their Custom Data\n";
}

void Broadcast()
{
    MatrixD m = Me.WorldMatrix;
    Vector3D vel = Vector3D.Zero, ang = Vector3D.Zero, com = Me.CubeGrid.WorldVolume.Center;

    if (Me.CubeGrid.IsStatic) velSource = "Static grid";
    else if (hostCtrl != null && !hostCtrl.Closed && hostCtrl.IsFunctional)
    {
        var sv = hostCtrl.GetShipVelocities();
        vel = sv.LinearVelocity; ang = sv.AngularVelocity; com = hostCtrl.CenterOfMass;
        velSource = "Ship controller";
    }
    else
    {
        double span = clock - lastVelClock;
        if (hasLast && span > 0.01) vel = (m.Translation - lastPos) / span;
        velSource = "Estimated - add a Remote Control";
    }
    lastPos = m.Translation; lastVelClock = clock; hasLast = true;

    MatrixD inv = MatrixD.Transpose(m);
    dockData.Clear();
    for (int i = 0; i < docks.Count; i++)
    {
        var c = docks[i];
        if (c.Closed || !c.IsFunctional) continue;
        dockData.Add(new MyTuple<string, Vector3D, Vector3D, Vector3D, int, MyTuple<double, string>>(
            dockNames[i],
            Vector3D.TransformNormal(c.GetPosition() - m.Translation, inv),
            Vector3D.TransformNormal(c.WorldMatrix.Forward, inv),
            Vector3D.TransformNormal(c.WorldMatrix.Up, inv),
            (int)c.Status,
            new MyTuple<double, string>(dockApproach[i], dockGroups[i])));
    }

    // homebase-wide launch settings (-1 = not set, drones use their own / defaults)
    double gap, spacing;
    if (!double.TryParse(Cfg(MainSection(Me.CustomData), "LaunchGap"), out gap) || gap < 0) gap = -1;
    if (!double.TryParse(Cfg(MainSection(Me.CustomData), "LaunchSpacing"), out spacing) || spacing < 0) spacing = -1;

    var sphere = Me.CubeGrid.WorldVolume;
    var header = new MyTuple<string, string, MatrixD, Vector3D, Vector3D, Vector3D>(hostName, cfgKey, m, vel, ang, com);
    IGC.SendBroadcastMessage(TAG_HOME,
        new MyTuple<MyTuple<string, string, MatrixD, Vector3D, Vector3D, Vector3D>, Vector3D, double,
            ImmutableArray<MyTuple<string, Vector3D, Vector3D, Vector3D, int, MyTuple<double, string>>>,
            MyTuple<double, double>>(
            header, sphere.Center, sphere.Radius, dockData.ToImmutableArray(), new MyTuple<double, double>(gap, spacing)));
}

// =====================================================================
// DRONE ROLE - commands
// =====================================================================

bool Homing()
{
    return state == St.Transit || state == St.Stage || state == St.PreDock || state == St.Align
        || state == St.Creep || state == St.Abort;
}

bool Launching() { return state == St.LaunchOut || state == St.LaunchHold; }

bool IsDocked() { return conn != null && !conn.Closed && conn.Status == MyShipConnectorStatus.Connected; }

void Launch()
{
    if (Launching() || state == St.LaunchWait) { lastMsg = "Already launching"; return; }
    lastCmdHome = false;
    if (attached) { lastMsg = "Can't launch: still attached to the homebase"; return; }
    if (pfFlight || pfLevel == 1)
    {
        lastMsg = "Can't launch - preflight " + LEVEL[pfLevel] + ": " + (pfMissing.Count > 0 ? pfMissing[0] : "");
        Trigger(tFailed);
        return;
    }
    if (Homing())
    {
        Release(false);                       // keep moving; AI takes over from here
        lastMsg = "LAUNCH: HOME cancelled";
        SetState(St.Idle);
        Handoff();
        return;
    }
    ScanBlocks(false);
    if (setupErr != "") { lastMsg = "Can't launch: " + setupErr.Split('\n')[0]; Trigger(tFailed); return; }
    if (!IsDocked()) { lastMsg = "LAUNCH while undocked - AI handover"; Handoff(); return; }

    ComputeSlot();
    double delay = launchSlot * EffGap();
    if (delay > 0.05)
    {
        launchAt = clock + delay;
        lastMsg = "LAUNCH queued: slot " + (launchSlot + 1) + " of " + launchSlots;
        SetState(St.LaunchWait);
        return;
    }
    BeginLaunch();
}

double EffGap() { return gapSet ? cfgLaunchGap : (hbGap >= 0 ? hbGap : 3); }
double EffSpacing() { return spacingSet ? cfgLaunchSpacing : (hbSpacing >= 0 ? hbSpacing : 30); }

// Launch scheduling. Every drone runs this on the same homebase broadcast, so all agree.
//  - docks with the same DH Group form one unit and launch together
//  - units are ordered by their first dock name (natural sort)
//  - each unit gets the earliest slot not used by an earlier unit that is too close
//    (any member docks closer than drone size + LaunchSpacing)
void ComputeSlot()
{
    launchSlot = 0; launchSlots = 1;
    if (!haveBeacon || clock - beaconTime > 5 || occNames.Count == 0) return;

    var unitKey = new List<string>();
    var unitFirst = new List<string>();
    var members = new List<List<int>>();
    for (int i = 0; i < occNames.Count; i++)
    {
        string key = occGroups[i] != "" ? "g:" + occGroups[i] : "d:" + occNames[i];
        int u = unitKey.IndexOf(key);
        if (u < 0) { unitKey.Add(key); unitFirst.Add(occNames[i]); members.Add(new List<int>()); u = unitKey.Count - 1; }
        else if (NatCmp(occNames[i], unitFirst[u]) < 0) unitFirst[u] = occNames[i];
        members[u].Add(i);
    }

    var order = new List<int>();
    for (int u = 0; u < unitKey.Count; u++) order.Add(u);
    order.Sort((x, y) => NatCmp(unitFirst[x], unitFirst[y]));

    double myR = rc != null ? rc.CubeGrid.WorldVolume.Radius : 5;
    double conflict = 2 * myR + EffSpacing();
    double c2 = conflict * conflict;
    var slotOf = new int[unitKey.Count];
    string me = Norm(cfgConnect);
    int mySlot = 0, maxSlot = 0;

    for (int a = 0; a < order.Count; a++)
    {
        int ua = order[a], s = 0;
        while (true)
        {
            bool clash = false;
            for (int b = 0; b < a && !clash; b++)
            {
                int ub = order[b];
                if (slotOf[ub] != s) continue;
                foreach (int i in members[ua])
                {
                    foreach (int j in members[ub])
                        if ((occPos[i] - occPos[j]).LengthSquared() < c2) { clash = true; break; }
                    if (clash) break;
                }
            }
            if (!clash) break;
            s++;
        }
        slotOf[ua] = s;
        if (s > maxSlot) maxSlot = s;
        foreach (int i in members[ua]) if (occNames[i] == me) mySlot = s;
    }
    launchSlot = mySlot;
    launchSlots = maxSlot + 1;
}

void BeginLaunch()
{
    if (!IsDocked()) { lastMsg = "Launch cancelled - not docked"; SetState(St.Idle); return; }
    var other = conn.OtherConnector;
    if (other == null) { lastMsg = "Can't launch: dock connector not readable"; return; }

    // snapshot of the dock at the moment of release (fallback when no homebase signal)
    MatrixD ow = other.WorldMatrix;
    snapDock = MatrixD.CreateWorld(other.GetPosition(), ow.Forward, ow.Up);
    var sv = rc.GetShipVelocities();
    snapVel = sv.LinearVelocity; snapAng = sv.AngularVelocity; snapCom = rc.CenterOfMass; snapTime = clock;
    MatrixD inv = MatrixD.Transpose(ow);
    launchRelF = Vector3D.TransformNormal(rc.WorldMatrix.Forward, inv);
    launchRelU = Vector3D.TransformNormal(rc.WorldMatrix.Up, inv);
    launchDock = Norm(Cfg(other.CustomData, "Connect"));
    Learn();

    foreach (var t in thrusters) if (!t.Closed) t.Enabled = true;
    UpdateThrust();
    for (int i = 0; i < 6; i++)
        if (avail[i] <= 0) { Fail("No thrust toward " + (Base6Directions.Direction)i + " - can't launch safely"); return; }

    var r = rc as IMyRemoteControl;
    if (r != null) r.SetAutoPilotEnabled(false);
    rc.DampenersOverride = false;
    conn.Disconnect();
    lastMsg = "Launching";
    SetState(St.LaunchOut);
}

void StartHome(string why)
{
    if (Homing() && state != St.Abort) { lastMsg = "Already homing"; return; }
    lastCmdHome = true;
    if (IsDocked()) { SetState(St.Docked); lastMsg = "Already docked"; return; }
    if (attached) { lastMsg = "Can't home: still attached to the homebase"; return; }
    if (IsAutoDest()) { ReserveHold("No homebase yet (Homedest=auto)"); return; }
    if (IsReserve()) { ReserveHold("Reserve: no dock assigned"); return; }
    if (pfFlight) { lastMsg = "Can't home - NONFUNCTIONAL: " + (pfMissing.Count > 0 ? pfMissing[0] : ""); Trigger(tFailed); return; }
    ScanBlocks(false);
    if (setupErr != "") { lastMsg = "Can't home: " + setupErr.Split('\n')[0]; Trigger(tFailed); return; }
    if (IsDocked()) { SetState(St.Docked); lastMsg = "Already docked"; return; }

    foreach (var t in thrusters) if (!t.Closed) t.Enabled = true;
    UpdateThrust();
    for (int i = 0; i < 6; i++)
        if (avail[i] <= 0) { Fail("No thrust toward " + (Base6Directions.Direction)i + " - can't dock safely"); return; }

    var r = rc as IMyRemoteControl;
    if (r != null) r.SetAutoPilotEnabled(false);
    rc.DampenersOverride = false;
    KeepAIOff();

    retries = 0; homeTime = clock; lastMsg = why; onPlane = false;
    SetState(St.Transit);
    Trigger(tHoming);
}

void Stop(string why)
{
    bool docked = IsDocked();
    Release(docked ? (bool?)null : true);     // don't touch dampeners when docked
    lastMsg = why;
    SetState(docked ? St.Docked : St.Idle);
}

void Fail(string why)
{
    Release(true);
    lastMsg = "FAILED: " + why;
    SetState(St.Idle);
    Trigger(tFailed);
}

void Abort(string why)
{
    lastMsg = "ABORT: " + why + " - holding at staging point";
    SetState(St.Abort);
    Trigger(tFailed);
}

void Retry(string why)
{
    retries++;
    if (retries > MAX_RETRIES) { Abort("Docking failed (" + why + ")"); return; }
    lastMsg = why + " - retry " + retries + "/" + MAX_RETRIES;
    SetState(St.PreDock);                     // back down the lane to the pre-dock point
}

void Dock()
{
    Release(false);                           // dampeners off while docked so it doesn't fight the homebase
    autoLatch = false; leashLatch = false;
    Baseline();
    Learn();
    lastMsg = "Docked";
    SetState(St.Docked);
    Trigger(tDocked);
}

void Release(bool? dampeners)
{
    foreach (var t in thrusters) if (!t.Closed) t.ThrustOverridePercentage = 0f;
    foreach (var g in gyros)
    {
        if (g.Closed) continue;
        g.SetValueFloat("Pitch", 0f); g.SetValueFloat("Yaw", 0f); g.SetValueFloat("Roll", 0f);
        g.GyroOverride = false;
    }
    if (dampeners.HasValue && rc != null && !rc.Closed) rc.DampenersOverride = dampeners.Value;
}

void KeepAIOff()
{
    if (!cfgDisableAI) return;
    foreach (var b in aiBlocks) if (!b.Closed && b.Enabled) b.Enabled = false;
}

void SetState(St s)
{
    state = s; stateTime = 0;
    ApplyFreq();
}

void ApplyFreq()
{
    bool fast = state == St.PreDock || state == St.Align || state == St.Creep || Launching();
    bool mid = state == St.Transit || state == St.Stage || state == St.Abort || state == St.LaunchWait;
    if (droneOn && fast) Runtime.UpdateFrequency = UpdateFrequency.Update1;
    else if (hostOn || (droneOn && mid)) Runtime.UpdateFrequency = UpdateFrequency.Update10;
    else Runtime.UpdateFrequency = UpdateFrequency.Update100;
}

static void Trigger(IMyTimerBlock t) { if (t != null && !t.Closed) t.Trigger(); }

// =====================================================================
// DRONE ROLE - idle: docked detection, learning, auto-home, leash
// =====================================================================

void IdleChecks()
{
    bool docked = IsDocked();
    if (docked && state != St.Docked) { SetState(St.Docked); autoLatch = false; leashLatch = false; Baseline(); }
    else if (!docked && state == St.Docked) { lastMsg = "Undocked"; SetState(St.Idle); }

    if (docked) { Learn(); return; }
    if (state != St.Idle) return;

    // leash
    if (cfgLeash > 0 && haveBeacon && clock - beaconTime < 5)
    {
        double dist = Vector3D.Distance(Me.GetPosition(), cRef.Translation);
        if (dist < cfgLeash * 0.8) leashLatch = false;
        else if (dist > cfgLeash && !leashLatch)
        {
            leashLatch = true;
            StartHome("Leash: " + (dist / 1000).ToString("0.0") + " km from home");
            return;
        }
    }

    if (autoLatch) return;
    if (cfgBattery > 0 && batteries.Count > 0)
    {
        double cur = 0, max = 0;
        foreach (var b in batteries) if (!b.Closed) { cur += b.CurrentStoredPower; max += b.MaxStoredPower; }
        if (max > 0 && cur / max * 100 < cfgBattery) { autoLatch = true; StartHome("Auto HOME: battery low"); return; }
    }
    if (cfgDamage > 0 && baseline.Count > 0)
    {
        int ok = 0;
        foreach (var b in baseline) if (!b.Closed && b.IsFunctional) ok++;
        double lost = 100.0 * (baseline.Count - ok) / baseline.Count;
        if (lost >= cfgDamage) { autoLatch = true; StartHome("Auto HOME: damage " + lost.ToString("0") + "%"); }
    }
}

// While docked at our own dock: remember exactly how we sit (incl. roll).
void Learn()
{
    if (!IsDocked() || rc == null) return;
    var other = conn.OtherConnector;
    if (other == null) return;
    string dn = Norm(Cfg(other.CustomData, "Connect"));
    if (dn == "" || dn != Norm(cfgConnect)) return;
    MatrixD inv = MatrixD.Transpose(other.WorldMatrix);
    relF = Vector3D.TransformNormal(rc.WorldMatrix.Forward, inv);
    relU = Vector3D.TransformNormal(rc.WorldMatrix.Up, inv);
    learnedFor = dn;
    learned = true;
    // remember where this dock sits on the homebase, so we notice if it is moved
    if (dockFound && haveBeacon && clock - beaconTime < 5)
    {
        learnLP = dLP; learnLF = dLF; learnLU = dLU; learnedHasPose = true;
    }
}

// Dock name now points at a different connector (moved, or mounted another way):
// the learned roll no longer applies - forget it and re-learn on the next dock.
void CheckDockMoved()
{
    if (!learned || !learnedHasPose || learnedFor != Norm(cfgConnect) || !dockFound) return;
    bool moved = Vector3D.Distance(dLP, learnLP) > 1.0
              || Vector3D.Dot(Vector3D.Normalize(dLF), Vector3D.Normalize(learnLF)) < 0.996
              || Vector3D.Dot(Vector3D.Normalize(dLU), Vector3D.Normalize(learnLU)) < 0.996;
    if (!moved) return;
    learned = false; learnedHasPose = false;
    lastMsg = "Dock " + cfgConnect + " moved - orientation will be re-learned on next dock";
}

bool UseLearned() { return learned && learnedFor == Norm(cfgConnect); }

// =====================================================================
// DRONE ROLE - frames (where is the dock right now?)
// =====================================================================

// From the homebase broadcast, extrapolated (max 2 s).
bool BeaconFrame(out MatrixD D, out Vector3D pv, out Vector3D ang, out Vector3D acc)
{
    D = MatrixD.Identity; pv = Vector3D.Zero; ang = Vector3D.Zero; acc = Vector3D.Zero;
    if (!haveBeacon || !dockFound) return false;
    double age = Math.Max(0, Math.Min(clock - beaconTime, 2.0));
    acc = clock - beaconTime < 2 ? cAcc : Vector3D.Zero;
    ang = cAng;
    Vector3D vel = cVel + acc * age;
    Vector3D com = cCom + cVel * age + acc * (0.5 * age * age);
    Vector3D pos = cRef.Translation + cVel * age + acc * (0.5 * age * age), f = cRef.Forward, u = cRef.Up;
    double w = cAng.Length(), th = w * age;
    if (th > 1e-6)
    {
        Vector3D k = cAng / w;
        pos = com + Rot(cRef.Translation - cCom, k, th);
        f = Rot(f, k, th); u = Rot(u, k, th);
    }
    MatrixD m = MatrixD.CreateWorld(pos, f, u);
    Vector3D p = m.Translation + Vector3D.TransformNormal(dLP, m);
    Vector3D df = Vector3D.Normalize(Vector3D.TransformNormal(dLF, m));
    Vector3D du = Vector3D.Normalize(Vector3D.TransformNormal(dLU, m));
    D = MatrixD.CreateWorld(p, df, du);
    pv = vel + Vector3D.Cross(ang, p - com);
    return true;
}

// From the snapshot taken at launch (dead reckoning, no homebase signal needed).
void SnapFrame(out MatrixD D, out Vector3D pv, out Vector3D ang)
{
    double age = clock - snapTime;
    ang = snapAng;
    Vector3D com = snapCom + snapVel * age;
    Vector3D p = snapDock.Translation + snapVel * age, f = snapDock.Forward, u = snapDock.Up;
    double w = snapAng.Length(), th = w * age;
    if (th > 1e-6)
    {
        Vector3D k = snapAng / w;
        p = com + Rot(snapDock.Translation - snapCom, k, th);
        f = Rot(f, k, th); u = Rot(u, k, th);
    }
    D = MatrixD.CreateWorld(p, f, u);
    pv = snapVel + Vector3D.Cross(snapAng, p - com);
}

// =====================================================================
// DRONE ROLE - launch (docking in reverse)
// =====================================================================

void ControlLaunch(double dt)
{
    if (rc == null || rc.Closed || conn == null || conn.Closed) { Fail("Lost Remote Control or connector"); return; }
    if (conn.Status == MyShipConnectorStatus.Connected) { conn.Disconnect(); return; }

    UpdateThrust();
    Vector3D myVel = rc.GetShipVelocities().LinearVelocity;

    MatrixD D = MatrixD.Identity;
    Vector3D pv = Vector3D.Zero, ang = Vector3D.Zero, acc = Vector3D.Zero;
    bool beacon = launchDock != "" && launchDock == Norm(cfgConnect) && clock - beaconTime < 2
                  && BeaconFrame(out D, out pv, out ang, out acc);
    if (!beacon) { SnapFrame(out D, out pv, out ang); acc = Vector3D.Zero; }

    Vector3D dPos = D.Translation, dFwd = D.Forward;
    double myR = rc.CubeGrid.WorldVolume.Radius;
    double clear = Math.Max(cfgLaunchClear, 4 * myR);
    Vector3D cp = conn.GetPosition();
    double outDist = Vector3D.Dot(cp - dPos, dFwd);
    Vector3D target = dPos + dFwd * clear;
    lastDist = outDist;

    // hold the orientation we had while docked
    angleErr = OrientTo(rc.WorldMatrix.Forward, Vector3D.TransformNormal(launchRelF, D),
                        rc.WorldMatrix.Up, Vector3D.TransformNormal(launchRelU, D), true, ang);

    if (state == St.LaunchOut)
    {
        double slowDist = Math.Max(2, myR);
        Drive(target, pv, outDist < slowDist ? 1.0 : cfgLaunchSpeed, cp, myVel, acc);
        if (outDist >= clear - 1) SetState(St.LaunchHold);
        else if (stateTime > 60) Fail("Launch timed out");
    }
    else
    {
        Drive(target, pv, 2, cp, myVel, acc);
        double rel = (myVel - pv).Length();
        if ((rel < 1 && stateTime > 0.5) || stateTime > 3)
        {
            Release(false);                   // keep carrier velocity; AI takes over
            lastMsg = "Launched" + (beacon ? "" : " (dead reckoning)");
            SetState(St.Idle);
            Handoff();
        }
    }
}

// =====================================================================
// DRONE ROLE - homing
// =====================================================================

void Control(double dt)
{
    if (rc == null || rc.Closed || conn == null || conn.Closed) { Fail("Lost Remote Control or connector"); return; }
    if (conn.Status == MyShipConnectorStatus.Connected) { Dock(); return; }

    KeepAIOff();
    UpdateThrust();
    Vector3D myVel = rc.GetShipVelocities().LinearVelocity;

    MatrixD D; Vector3D pointVel, ang, acc;
    if (!BeaconFrame(out D, out pointVel, out ang, out acc))
    {
        if (clock - homeTime > 10)
        {
            Fail(!haveBeacon ? "No signal from homebase '" + cfgDest + "'" : "Dock '" + cfgConnect + "' not found on homebase");
            return;
        }
        ApplyAccel(-myVel * VEL_GAIN);
        SetGyros(Vector3D.Zero);
        warn = "Waiting for homebase signal...";
        return;
    }

    double age = clock - beaconTime;
    if (age > 30) { Fail("Homebase signal lost"); return; }

    Vector3D dPos = D.Translation, dFwd = D.Forward;
    Vector3D sph = cSphere + cVel * Math.Min(age, 2);
    double myR = rc.CubeGrid.WorldVolume.Radius;
    double R = cRadius + myR + 5;
    double predock = Math.Max(3, 1.2 * myR);                 // 0.6 x diameter (PAM)
    double approach = Math.Max(dApproach, predock + 10);
    Vector3D staging = dPos + dFwd * approach;
    Vector3D predockPt = dPos + dFwd * predock;
    Vector3D cp = conn.GetPosition();
    double relSpeed = (myVel - pointVel).Length();
    Vector3D off = cp - dPos;
    lastLateral = (off - dFwd * Vector3D.Dot(off, dFwd)).Length();
    lastDist = off.Length();

    // orientation: nose-first while far out, docked orientation from AlignDist inward
    Vector3D transitTgt = state == St.Transit ? TransitTarget(cp, dPos, dFwd, staging, approach, sph, R) : staging;
    if (state != St.Transit) route = "";
    Vector3D travel = transitTgt - cp;
    bool noseFirst = state == St.Transit && Vector3D.Distance(cp, staging) > cfgAlignDist && travel.LengthSquared() > 100;
    if (noseFirst) OrientTo(rc.WorldMatrix.Forward, Vector3D.Normalize(travel), Vector3D.Zero, Vector3D.Zero, false, ang);
    else angleErr = OrientDocked(D, ang);

    if (age > 2)
    {
        ApplyAccel((pointVel - myVel) * VEL_GAIN);           // pace the homebase, don't close in
        warn = "Homebase signal weak - holding";
        return;
    }

    if (dStatus == (int)MyShipConnectorStatus.Connected && state != St.Transit)
    {
        Drive(staging, pointVel, 10, cp, myVel, acc);
        warn = "Dock occupied - waiting at staging point";
        return;
    }

    switch (state)
    {
        case St.Transit:
            Drive(transitTgt, pointVel, cfgSpeed, cp, myVel, acc);
            if (Vector3D.Distance(cp, staging) < 5 && relSpeed < 5) SetState(St.Stage);
            break;

        case St.Stage:                                        // all turning happens out here
            Drive(staging, pointVel, 5, cp, myVel, acc);
            if (angleErr < MathHelper.ToRadians(3) && AngRate(ang) < 0.05 && relSpeed < 1) SetState(St.PreDock);
            else if (stateTime > 45) Abort("Could not turn to docking orientation");
            break;

        case St.PreDock:                                      // straight up the lane, orientation locked
            Drive(predockPt, pointVel, 10, cp, myVel, acc);
            if (Vector3D.Distance(cp, predockPt) < 0.5 && relSpeed < 0.5) SetState(St.Align);
            else if (stateTime > 60) Retry("Could not reach pre-dock point");
            break;

        case St.Align:
            Drive(predockPt, pointVel, 2, cp, myVel, acc);
            if (angleErr < MathHelper.ToRadians(2) && AngRate(ang) < 0.05)
            {
                bestDist = double.MaxValue; stuckTime = 0; lockCount = 0;
                SetState(St.Creep);
            }
            else if (stateTime > 30) Retry("Could not align");
            break;

        case St.Creep:
            if (angleErr > MathHelper.ToRadians(5)) { SetState(St.Align); break; }
            if (lastLateral > cfgLateral && conn.Status != MyShipConnectorStatus.Connectable)
            {
                Retry("Drifted " + lastLateral.ToString("0.00") + " m off the lane");
                break;
            }
            if (conn.Status == MyShipConnectorStatus.Connectable)
            {
                Drive(cp, pointVel, 0, cp, myVel, acc);        // stop closing, match homebase
                if (++lockCount >= LOCK_COUNT) conn.Connect();
            }
            else
            {
                lockCount = 0;
                Drive(dPos, pointVel, cfgCreep, cp, myVel, acc);
            }
            double d = Vector3D.Distance(cp, dPos);
            if (d < bestDist - 0.05) { bestDist = d; stuckTime = 0; } else stuckTime += dt;
            if (stuckTime > 5) Retry("No progress on final approach");
            break;

        case St.Abort:
            Drive(staging, pointVel, 10, cp, myVel, acc);
            break;
    }
}

double AngRate(Vector3D homeAng) { return (rc.GetShipVelocities().AngularVelocity - homeAng).Length(); }

// Docked orientation: learned (incl. roll) if available, else just point the connector at the dock.
double OrientDocked(MatrixD D, Vector3D ang)
{
    if (UseLearned())
        return OrientTo(rc.WorldMatrix.Forward, Vector3D.TransformNormal(relF, D),
                        rc.WorldMatrix.Up, Vector3D.TransformNormal(relU, D), true, ang);
    return OrientTo(conn.WorldMatrix.Forward, -D.Forward, Vector3D.Zero, Vector3D.Zero, false, ang);
}

// Route to the staging point: get out in FRONT of the dock first, then line up, then go in.
// "Approach plane" = the plane facing the dock at the approach distance. The drone first gets
// onto it (out along the dock axis, never closer than 45 deg to the dock face), then slides
// across it to the staging point. Works the same for all 6 connector directions:
//   pad facing up   -> rise to approach height, fly over the pad, lower down
//   pad facing down -> drop below, slide under, rise up into it
//   side connector  -> move out from the hull, slide in front, go straight in
bool onPlane = false;
string route = "";
Vector3D TransitTarget(Vector3D cp, Vector3D dPos, Vector3D f, Vector3D staging, double approach, Vector3D c, double R)
{
    Vector3D rel = cp - dPos;
    double h = Vector3D.Dot(rel, f);                         // how far in front of the dock face
    Vector3D lat = rel - f * h;
    double latLen = lat.Length();
    Vector3D latDir = latLen > 0.01 ? lat / latLen : Vector3D.Zero;

    // plane height: the approach distance, or further out if the base itself is in the way
    double ph = approach;
    if ((staging - c).LengthSquared() < R * R)
    {
        Vector3D o = dPos - c;
        double b = Vector3D.Dot(o, f), cc = o.LengthSquared() - R * R;
        ph = Math.Max(ph, -b + Math.Sqrt(Math.Max(0, b * b - cc)) + 5);
    }

    if (h > 0 && latLen < h * 0.45 && h <= ph + 5) { route = "On axis - closing to staging"; onPlane = true; return staging; }

    if (onPlane && h < ph - 15) onPlane = false;               // hysteresis
    if (!onPlane && h >= ph - 5) onPlane = true;

    Vector3D goal;
    if (onPlane)
    {
        // on (or above) the plane: slide across to the axis at plane height, then in to staging
        goal = latLen > 5 ? dPos + f * Math.Max(ph, Math.Min(h, ph + 50)) : staging;
        route = latLen > 5 ? "Lining up in front of dock" : "On axis - closing to staging";
    }
    else
    {
        // below the plane: head for the plane, keeping at least 'approach' sideways until up there
        double climb = ph - h;
        double lt = latLen <= approach ? latLen : Math.Max(approach, latLen - climb);
        goal = dPos + f * ph + latDir * lt;
        route = "Moving out in front of dock";
    }

    // inside the base's bubble but already in front of the dock: just move straight out
    if (h > 0 && (cp - c).LengthSquared() < R * R && !onPlane) return cp + f * Math.Max(10, ph - h);
    return Avoid(cp, goal, c, R);
}

Vector3D Avoid(Vector3D p, Vector3D s, Vector3D c, double R)
{
    Vector3D pc = p - c;
    double pl = pc.Length();
    if (pl < 1) return s;
    if (pl < R) return c + pc / pl * (R + 10);                       // inside the bubble: get out first

    Vector3D seg = s - p;
    double sl2 = seg.LengthSquared();
    double t = sl2 > 0 ? MathHelper.Clamp(Vector3D.Dot(c - p, seg) / sl2, 0.0, 1.0) : 0;
    if ((p + seg * t - c).LengthSquared() >= R * R) return s;         // straight line is clear

    Vector3D dp = pc / pl, ds = Vector3D.Normalize(s - c);
    Vector3D perp = ds - dp * Vector3D.Dot(ds, dp);
    if (perp.LengthSquared() < 1e-6) perp = Vector3D.CalculatePerpendicularVector(dp);
    perp.Normalize();
    return c + (dp * Math.Cos(0.5) + perp * Math.Sin(0.5)) * (R * 1.15); // step ~29 deg around the bubble
}

// =====================================================================
// DRONE ROLE - thrust and gyros
// =====================================================================

void Drive(Vector3D target, Vector3D refVel, double vmax, Vector3D cp, Vector3D myVel, Vector3D refAcc)
{
    Vector3D to = target - cp;
    double d = to.Length();
    double s = 0;
    if (d > 0.02) s = Math.Min(vmax, Math.Min(Math.Sqrt(2 * brakeAcc * d) * 0.8, 2 * d));
    Vector3D vDes = refVel + (d > 0.02 ? to / d * s : Vector3D.Zero);
    ApplyAccel((vDes - myVel) * VEL_GAIN + refAcc);
}

void ApplyAccel(Vector3D a)
{
    Vector3D F = (a - rc.GetNaturalGravity()) * mass;
    MatrixD w = rc.WorldMatrix;
    for (int i = 0; i < 6; i++)
    {
        double need = Vector3D.Dot(F, w.GetDirectionVector((Base6Directions.Direction)i));
        float pct = (need > 0 && avail[i] > 0) ? (float)Math.Min(1.0, need / avail[i]) : 0f;
        foreach (var t in thrDir[i]) if (!t.Closed) t.ThrustOverridePercentage = pct;
    }
}

void UpdateThrust()
{
    mass = rc.CalculateShipMass().PhysicalMass;
    if (mass <= 0) mass = 1;
    double minA = double.MaxValue;
    for (int i = 0; i < 6; i++)
    {
        double s = 0;
        foreach (var t in thrDir[i]) if (!t.Closed && t.IsFunctional) s += t.MaxEffectiveThrust;
        avail[i] = s;
        minA = Math.Min(minA, s / mass);
    }
    brakeAcc = Math.Max(0.05, minA * ACCEL_USE);
}

// Turn so 'cf' points along 'tgtF'; if useRoll, also turn 'cu' toward 'tgtU' around tgtF
// (roll only once the main axis is within ~30 deg). Adds homebase spin. Returns worst error (rad).
double OrientTo(Vector3D cf, Vector3D tgtF, Vector3D cu, Vector3D tgtU, bool useRoll, Vector3D homeAng)
{
    double dot = MathHelper.Clamp(Vector3D.Dot(cf, tgtF), -1.0, 1.0);
    double errF = Math.Acos(dot), errR = 0;
    Vector3D axis = Vector3D.Cross(cf, tgtF);
    double al = axis.Length();
    Vector3D w = Vector3D.Zero;
    if (al > 1e-6) w = axis / al * Math.Min(errF * GYRO_GAIN, MAX_RATE);
    else if (dot < 0) w = Vector3D.CalculatePerpendicularVector(cf) * MAX_RATE;

    if (useRoll)
    {
        Vector3D a = cu - tgtF * Vector3D.Dot(cu, tgtF);
        Vector3D b = tgtU - tgtF * Vector3D.Dot(tgtU, tgtF);
        if (a.LengthSquared() > 1e-6 && b.LengthSquared() > 1e-6)
        {
            a.Normalize(); b.Normalize();
            double roll = Math.Atan2(Vector3D.Dot(Vector3D.Cross(a, b), tgtF), Vector3D.Dot(a, b));
            errR = Math.Abs(roll);
            if (errF < 0.5) w += tgtF * MathHelper.Clamp(roll * GYRO_GAIN, -MAX_RATE, MAX_RATE);
        }
    }
    SetGyros(w + homeAng);
    return Math.Max(errF, errR);
}

void SetGyros(Vector3D w)
{
    foreach (var g in gyros)
    {
        if (g.Closed) continue;
        Vector3D l = Vector3D.TransformNormal(w, MatrixD.Transpose(g.WorldMatrix));
        g.SetValueFloat("Pitch", (float)(l.X * GYRO_SIGN.X * RPM));
        g.SetValueFloat("Yaw", (float)(l.Y * GYRO_SIGN.Y * RPM));
        g.SetValueFloat("Roll", (float)(l.Z * GYRO_SIGN.Z * RPM));
        g.GyroOverride = true;
    }
}

static Vector3D Rot(Vector3D v, Vector3D k, double th)
{
    double c = Math.Cos(th), s = Math.Sin(th);
    return v * c + Vector3D.Cross(k, v) * s + k * Vector3D.Dot(k, v) * (1 - c);
}

// =====================================================================
// COMMS
// =====================================================================

void ReadIGC()
{
    while (homeL.HasPendingMessage)
    {
        var msg = homeL.AcceptMessage();
        if (!droneOn || msg.Source == IGC.Me) continue;
        if (!(msg.Data is MyTuple<MyTuple<string, string, MatrixD, Vector3D, Vector3D, Vector3D>, Vector3D, double,
                ImmutableArray<MyTuple<string, Vector3D, Vector3D, Vector3D, int, MyTuple<double, string>>>,
                MyTuple<double, double>>)) continue;
        var d = (MyTuple<MyTuple<string, string, MatrixD, Vector3D, Vector3D, Vector3D>, Vector3D, double,
                ImmutableArray<MyTuple<string, Vector3D, Vector3D, Vector3D, int, MyTuple<double, string>>>,
                MyTuple<double, double>>)msg.Data;
        var h = d.Item1;
        if (IsAutoDest())
        {
            if (h.Item2 == cfgKey)
            {
                double dd = Vector3D.Distance(Me.GetPosition(), h.Item3.Translation);
                if (dd < autoBestDist) { autoBestDist = dd; autoBest = h.Item1; }
            }
            continue;
        }
        if (Norm(h.Item1) != Norm(cfgDest)) continue;
        if (h.Item2 != cfgKey) { keyMismatch = true; continue; }
        keyMismatch = false;

        // homebase acceleration estimate (smoothed, capped)
        double dtB = clock - beaconTime;
        if (haveBeacon && dtB > 0.05 && dtB < 2)
        {
            Vector3D a = (h.Item4 - cVel) / dtB;
            if (a.LengthSquared() > 2500) a = Vector3D.Normalize(a) * 50;
            cAcc = cAcc * 0.5 + a * 0.5;
        }
        else if (dtB >= 2) cAcc = Vector3D.Zero;

        homeAddr = msg.Source;
        cRef = h.Item3; cVel = h.Item4; cAng = h.Item5; cCom = h.Item6;
        cSphere = d.Item2; cRadius = d.Item3;
        beaconTime = clock; haveBeacon = true;

        hbGap = d.Item5.Item1; hbSpacing = d.Item5.Item2;

        dockFound = false;
        occNames.Clear(); occPos.Clear(); occGroups.Clear();
        string want = Norm(cfgConnect);
        foreach (var k in d.Item4)
        {
            if (k.Item5 == (int)MyShipConnectorStatus.Connected)
            {
                occNames.Add(k.Item1); occPos.Add(k.Item2); occGroups.Add(k.Item6.Item2);
            }
            if (k.Item1 == want) { dLP = k.Item2; dLF = k.Item3; dLU = k.Item4; dStatus = k.Item5; dApproach = k.Item6.Item1; dockFound = true; }
        }
        CheckDockMoved();
    }

    while (cmdL.HasPendingMessage)
    {
        var msg = cmdL.AcceptMessage();
        if (droneOn && msg.Source != IGC.Me) HandleCmd(msg);
    }

    while (IGC.UnicastListener.HasPendingMessage)
    {
        var msg = IGC.UnicastListener.AcceptMessage();
        if (!droneOn) continue;
        if (msg.Tag == TAG_CMD) HandleCmd(msg);
        else if (msg.Tag == TAG_ASSIGN && msg.Data is MyTuple<string, string, string, string, string>)
        {
            var a = (MyTuple<string, string, string, string, string>)msg.Data;
            if (Norm(a.Item1) != Norm(cfgDest) || a.Item2 != cfgKey) continue;
            if (homeAddr != 0 && msg.Source != homeAddr) continue;
            HandleAssign(a.Item3, a.Item4, a.Item5);
        }
    }

    while (statL.HasPendingMessage)
    {
        var msg = statL.AcceptMessage();
        if (hostOn && msg.Source != IGC.Me) HandleStat(msg);
    }
}

// =====================================================================
// SETUP
// =====================================================================

void LoadStorage()
{
    learned = false;
    if (string.IsNullOrEmpty(Storage)) return;
    var lines = Storage.Split('\n');
    foreach (var line in lines)
    {
        var p = line.Split('|');
        if ((p[0] == "DH2" || p[0] == "DH3") && p.Length >= 4)
        {
            Vector3D f, u;
            if (!ParseV(p[2], out f) || !ParseV(p[3], out u)) continue;
            learnedFor = p[1]; relF = f; relU = u; learned = true;
            learnedHasPose = false;
            Vector3D lp, lf, lu;
            if (p[0] == "DH3" && p.Length == 8 && p[4] == "1"
                && ParseV(p[5], out lp) && ParseV(p[6], out lf) && ParseV(p[7], out lu))
            {
                learnLP = lp; learnLF = lf; learnLU = lu; learnedHasPose = true;
            }
        }
        else if (p[0] == "S" && p.Length >= 4)
        {
            long.TryParse(p[1], out lastSeq);
            everReady = p[2] == "1";
            prevName = p[3];
        }
        else if (p[0] == "O" && p.Length >= 2) long.TryParse(p[1], out orderSeq);
        else if (p[0] == "R" && p.Length >= 6)
        {
            var e = new RE();
            if (!long.TryParse(p[1], out e.id)) continue;
            e.name = p[2]; e.dock = p[3]; e.managed = p[4] == "1"; e.lost = p[5] == "1";
            e.heard = 0; e.joined = roster.Count; e.level = 0; e.st = "(not heard since reload)";
            roster.Add(e);
        }
    }
}

void LoadCfg(bool first)
{
    string cd = MainSection(Me.CustomData);
    string oldDest = cfgDest, oldConnect = cfgConnect;
    bool oldHost = hostOn, oldDrone = droneOn;

    hostName = Cfg(cd, "Homebase");
    cfgDest = Cfg(cd, "Homedest");
    cfgConnect = Cfg(cd, "Connect");
    cfgKey = Cfg(cd, "Key");
    cfgSpeed = Num(cd, "Speed", 60, 5, 100);
    cfgCreep = Num(cd, "Creep", 0.5, 0.1, 3);
    cfgAlignDist = Num(cd, "AlignDist", 100, 0, 5000);
    cfgLateral = Num(cd, "Lateral", 0.5, 0.1, 5);
    cfgLaunchClear = Num(cd, "LaunchClear", 30, 5, 500);
    cfgLaunchSpeed = Num(cd, "LaunchSpeed", 10, 1, 50);
    cfgLaunchGap = Num(cd, "LaunchGap", 3, 0, 60);
    cfgLaunchSpacing = Num(cd, "LaunchSpacing", 30, 0, 1000);
    gapSet = Cfg(cd, "LaunchGap") != "";
    spacingSet = Cfg(cd, "LaunchSpacing") != "";
    cfgLeash = Num(cd, "Leash", 0, 0, 100000);
    cfgDamage = Num(cd, "AutoHome Damage", 0, 0, 95);
    cfgBattery = Num(cd, "AutoHome Battery", 0, 0, 95);
    cfgDisableAI = Flag(cd, "DisableAI", true);
    cfgLaunchAI = Flag(cd, "LaunchAI", false);
    cfgCombat = Flag(cd, "Combat", true);
    cfgRename = Flag(cd, "Rename", true);
    cfgName = Cfg(cd, "Name");
    string bp = Cfg(cd, "BlockPattern");
    cfgBlockPattern = bp.Contains("<drone>") && bp.Contains("<block>") ? bp : "<drone> - <block>";
    string np = Cfg(cd, "NamePattern");
    cfgNamePattern = np != "" ? np : "Drone-##";
    cfgLease = Num(cd, "Lease", 600, 30, 86400);
    defaultsText = DefaultsSection(Me.CustomData);

    hostOn = hostName != "";
    droneOn = cfgDest != "";

    string sig = cd.Replace("\r", "");
    if (!first && sig != cfgSig) lastMsg = "Config updated";
    if (Norm(oldDest) != Norm(cfgDest) || Norm(oldConnect) != Norm(cfgConnect))
    {
        haveBeacon = false; dockFound = false; homeAddr = 0; cAcc = Vector3D.Zero;
        if (Norm(oldDest) != Norm(cfgDest) && !first) lastSeq = 0;
    }
    cfgSig = sig;
    if (first || oldHost != hostOn || oldDrone != droneOn) ApplyFreq();
}

void ScanBlocks(bool rebase)
{
    setupErr = "";
    if (!droneOn) return;

    var ctrls = new List<IMyShipController>();
    GridTerminalSystem.GetBlocksOfType(ctrls, b => b.IsSameConstructAs(Me) && b.IsFunctional);
    rc = null;
    foreach (var c in ctrls) if (c is IMyRemoteControl && c.CustomName.Contains("[DH]")) { rc = c; break; }
    if (rc == null) foreach (var c in ctrls) if (c is IMyRemoteControl) { rc = c; break; }
    if (rc == null && ctrls.Count > 0) rc = ctrls[0];
    if (rc == null) setupErr += "No Remote Control or cockpit\n";

    // the drone's own docking connector: never one of this ship's homebase docks
    var cons = new List<IMyShipConnector>();
    GridTerminalSystem.GetBlocksOfType(cons, b => b.IsSameConstructAs(Me) && Cfg(b.CustomData, "Connect") == "");
    conn = null;
    foreach (var c in cons) if (c.CustomName.Contains("[DH]")) { conn = c; break; }
    if (conn == null && cons.Count == 1) conn = cons[0];
    if (conn == null) setupErr += cons.Count == 0 ? "No connector\n" : "Several connectors - add [DH] to the docking one\n";

    GridTerminalSystem.GetBlocksOfType(thrusters, b => b.IsSameConstructAs(Me));
    GridTerminalSystem.GetBlocksOfType(gyros, b => b.IsSameConstructAs(Me));
    GridTerminalSystem.GetBlocksOfType(batteries, b => b.IsSameConstructAs(Me));
    for (int i = 0; i < 6; i++) thrDir[i].Clear();
    if (rc != null)
        foreach (var t in thrusters)
            thrDir[(int)rc.WorldMatrix.GetClosestDirection(t.WorldMatrix.Backward)].Add(t);
    if (thrusters.Count == 0) setupErr += "No thrusters\n";
    if (gyros.Count == 0) setupErr += "No gyros\n";
    if (cfgConnect == "") setupErr += "Set 'DH Connect=<dock>' (or auto) in this PB's Custom Data\n";

    var ai = new List<IMyFunctionalBlock>();
    GridTerminalSystem.GetBlocksOfType(ai, b => b.IsSameConstructAs(Me) && IsAI(b));
    aiBlocks = ai;

    var timers = new List<IMyTimerBlock>();
    GridTerminalSystem.GetBlocksOfType(timers, b => b.IsSameConstructAs(Me) && b.CustomName.Contains("[DH]"));
    tHoming = tDocked = tFailed = tLaunched = null;
    foreach (var t in timers)
    {
        string n = t.CustomName.ToLower();
        if (n.Contains("homing")) tHoming = t;
        else if (n.Contains("docked")) tDocked = t;
        else if (n.Contains("failed")) tFailed = t;
        else if (n.Contains("launched")) tLaunched = t;
    }
    GridTerminalSystem.GetBlocksOfType(antennas, b => b.IsSameConstructAs(Me));
    GridTerminalSystem.GetBlocksOfType(power, b => b.IsSameConstructAs(Me));
    GridTerminalSystem.GetBlocksOfType(guns, b => b.IsSameConstructAs(Me));
    GridTerminalSystem.GetBlocksOfType(relays, b => b.IsSameConstructAs(Me));
    ScanDroneScreens();
    if (rebase) Baseline();
}

// PB screen always; LCD panels with [DH] in the name; any block with [DH:n] -> its screen n.
// Cockpits used as the [DH] controller need [DH:n] (a bare [DH] there means "use this controller").
void ScanDroneScreens()
{
    droneSurfs.Clear();
    droneSurfs.Add(Me.GetSurface(0));
    var provs = new List<IMyTerminalBlock>();
    GridTerminalSystem.GetBlocksOfType(provs, b => b.IsSameConstructAs(Me) && b is IMyTextSurfaceProvider && b != Me
                                                    && b.CustomName.Contains("[DH"));
    foreach (var b in provs)
    {
        var sp = (IMyTextSurfaceProvider)b;
        string n = b.CustomName;
        if (b is IMyTextPanel && n.Contains("[DH]")) { droneSurfs.Add((IMyTextSurface)b); continue; }
        int i = 0;
        while ((i = n.IndexOf("[DH:", i)) >= 0)
        {
            int close = n.IndexOf(']', i);
            int idx;
            if (close > i && int.TryParse(n.Substring(i + 4, close - i - 4), out idx) && idx >= 1 && idx <= sp.SurfaceCount)
                droneSurfs.Add(sp.GetSurface(idx - 1));
            i += 4;
        }
    }
}

void Baseline() { GridTerminalSystem.GetBlocksOfType(baseline, b => b.IsSameConstructAs(Me)); }

static bool IsAI(IMyTerminalBlock b)
{
    string t = b.BlockDefinition.TypeIdString;
    return t.Contains("FlightMovement") || t.Contains("OffensiveCombat") || t.Contains("DefensiveCombat")
        || t.Contains("BasicMission") || t.Contains("PathRecorder");
}

// =====================================================================
// DRONE ROLE - preflight (what's missing / broken)
// =====================================================================

static readonly string[] DIRN = { "Forward", "Backward", "Left", "Right", "Up", "Down" };

void Preflight()
{
    pfMissing.Clear(); pfWarn.Clear(); pfOk.Clear();
    if (!droneOn) { pfLevel = 0; pfFlight = false; return; }
    bool flight = false, other = false;

    // --- needed to fly and dock
    if (rc == null || rc.Closed) { pfMissing.Add("MISSING: Remote Control"); flight = true; }
    else if (!rc.IsFunctional) { pfMissing.Add("DAMAGED: " + rc.CustomName); flight = true; }
    else pfOk.Add("Control");

    if (conn == null || conn.Closed)
    {
        pfMissing.Add(setupErr.Contains("Several connectors") ? "MISSING: tag the docking connector [DH]" : "MISSING: Connector");
        flight = true;
    }
    else if (!conn.IsFunctional) { pfMissing.Add("DAMAGED: " + conn.CustomName); flight = true; }
    else pfOk.Add("Connector");

    int g = 0;
    foreach (var gy in gyros) if (!gy.Closed && gy.IsFunctional) g++;
    if (g == 0) { pfMissing.Add(gyros.Count == 0 ? "MISSING: Gyroscope" : "DAMAGED: all gyroscopes"); flight = true; }
    else pfOk.Add("Gyros " + g);

    double mass = rc != null && !rc.Closed ? Math.Max(1, rc.CalculateShipMass().PhysicalMass) : 1;
    if (rc != null && !rc.Closed)
    {
        var miss = new List<string>();
        double weakest = double.MaxValue;
        for (int i = 0; i < 6; i++)
        {
            double t = 0;
            foreach (var th in thrDir[i]) if (!th.Closed && th.IsFunctional) t += th.MaxThrust;
            if (t <= 0) miss.Add(DIRN[i]);
            weakest = Math.Min(weakest, t / mass);
        }
        if (miss.Count > 0) { pfMissing.Add("MISSING thrust toward: " + string.Join(", ", miss)); flight = true; }
        else
        {
            pfOk.Add("Thrust 6/6");
            if (weakest < 2) pfWarn.Add("Weak thrust in one direction (" + weakest.ToString("0.0") + " m/s2) - slow docking");
        }

        Vector3D grav = rc.GetNaturalGravity();
        double gl = grav.Length();
        if (gl > 0.5)
        {
            Vector3D up = -grav / gl;
            double lift = 0;
            foreach (var th in thrusters)
                if (!th.Closed && th.IsFunctional) lift += th.MaxEffectiveThrust * Math.Max(0, Vector3D.Dot(th.WorldMatrix.Backward, up));
            double ratio = lift / (mass * gl);
            if (ratio < 1.0) { pfMissing.Add("Can't hover: lift " + ratio.ToString("0.00") + "x weight"); flight = true; }
            else if (ratio < 1.5) pfWarn.Add("Lift only " + ratio.ToString("0.0") + "x weight - may not hover loaded");
        }
    }

    bool pw = false;
    foreach (var pp in power)
    {
        if (pp.Closed || !pp.IsFunctional) continue;
        var bat = pp as IMyBatteryBlock;
        if (bat != null ? bat.CurrentStoredPower > 0 : pp.MaxOutput > 0) pw = true;
    }
    if (!pw) { pfMissing.Add("MISSING: Power (battery / reactor / engine)"); flight = true; }
    else pfOk.Add("Power");

    // --- needed to talk / fight
    bool ant = false;
    foreach (var a in antennas) if (!a.Closed && a.IsFunctional && a.Enabled && a.EnableBroadcasting) ant = true;
    if (!ant) { pfMissing.Add(antennas.Count == 0 ? "MISSING: Antenna" : "Antenna off, damaged or not broadcasting"); other = true; }
    else pfOk.Add("Antenna");

    if (cfgCombat)
    {
        bool fm = false, oc = false, canBehave = false;
        foreach (var b in aiBlocks)
        {
            if (b.Closed || !b.IsFunctional) continue;
            string t = b.BlockDefinition.TypeIdString;
            if (t.Contains("FlightMovement")) fm = true;
            if (t.Contains("OffensiveCombat")) oc = true;
            if (b.GetProperty("ActivateBehavior") != null || b.GetActionWithName("ActivateBehavior_On") != null) canBehave = true;
        }
        if (!fm) { pfMissing.Add("MISSING: AI Flight (Move) block"); other = true; } else pfOk.Add("AI Flight");
        if (!oc) { pfMissing.Add("MISSING: AI Offensive (Combat) block"); other = true; } else pfOk.Add("AI Offensive");
        if (!cfgLaunchAI && tLaunched == null) pfWarn.Add("No [DH] Launched timer - AI won't turn on after launch");
        if (cfgLaunchAI && (fm || oc) && !canBehave) pfWarn.Add("Script can't switch AI behavior on here - keep a [DH] Launched timer");
        int w = 0;
        foreach (var gn in guns) if (!gn.Closed && gn.IsFunctional) w++;
        if (w == 0) pfWarn.Add("No weapons - AI Offensive has nothing to fire");
        else pfOk.Add("Weapons " + w);
    }

    if (cfgConnect == "") { pfMissing.Add("Not set: DH Connect (dock name or auto)"); other = true; }

    // --- situation
    if (attached) pfWarn.Add("Attached to a homebase (merged / printing) - waiting for release");
    if (IsAutoDest()) pfWarn.Add("Looking for a homebase (Homedest=auto)");
    else if (keyMismatch) pfWarn.Add("KEY MISMATCH with homebase '" + cfgDest + "'");
    else if (!haveBeacon || clock - beaconTime > 10) pfWarn.Add("No signal from homebase '" + cfgDest + "'");
    else if (!IsReserve() && !dockFound) pfWarn.Add("Dock '" + cfgConnect + "' not found on homebase");
    if (IsReserve()) pfWarn.Add(Norm(cfgConnect) == "auto" ? "Waiting for the homebase to assign a dock" : "Reserve - no dock assigned");
    if (!IsDocked())
        foreach (var b in batteries)
            if (!b.Closed && b.ChargeMode == ChargeMode.Recharge) { pfWarn.Add("Battery on Recharge: " + b.CustomName); break; }
    var ch = new List<string>();
    foreach (var r in relays) if (!r.Closed && r.IsFunctional) ch.Add(r.Channel.ToString());
    if (ch.Count > 0) pfOk.Add("Relays ch " + string.Join("/", ch));

    // --- level
    if (!flight && !other) { pfLevel = 0; everReady = true; }
    else if (!everReady) pfLevel = 1;
    else pfLevel = flight ? 3 : 2;
    if (attached && pfLevel == 0) pfLevel = 1;
    pfFlight = flight;
}

// =====================================================================
// DRONE ROLE - fleet membership (auto join, name/dock assignment, orders)
// =====================================================================

bool IsAutoDest() { return Norm(cfgDest) == "auto"; }
bool IsReserve() { string c = Norm(cfgConnect); return c == "auto" || c == "reserve"; }
bool Managed() { return cfgName != "" || IsReserve(); }

bool AttachedToHomebase()
{
    var pbs = new List<IMyProgrammableBlock>();
    GridTerminalSystem.GetBlocksOfType(pbs, b => b != Me && b.IsSameConstructAs(Me));
    foreach (var pb in pbs) if (Cfg(MainSection(pb.CustomData), "Homebase") != "") return true;
    return false;
}

void SendStat()
{
    lastStat = clock;
    if (!droneOn || IsAutoDest() || attached) return;
    double cur = 0, max = 0;
    foreach (var b in batteries) if (!b.Closed) { cur += b.CurrentStoredPower; max += b.MaxStoredPower; }
    string name = Managed() ? cfgName : Me.CubeGrid.CustomName;
    string st = IsReserve() && state == St.Idle ? "Reserve" : state.ToString();
    string why = pfMissing.Count == 0 ? "" : pfMissing.Count == 1 ? pfMissing[0] : pfMissing[0] + " (+" + (pfMissing.Count - 1) + ")";
    IGC.SendBroadcastMessage(TAG_STAT,
        new MyTuple<MyTuple<string, string, long, string, string, bool>, MyTuple<int, string, string>, MyTuple<Vector3D, double, long>>(
            new MyTuple<string, string, long, string, string, bool>(cfgDest, cfgKey, Me.EntityId, name, cfgConnect, Managed()),
            new MyTuple<int, string, string>(pfLevel, st, why),
            new MyTuple<Vector3D, double, long>(Me.GetPosition(), max > 0 ? cur / max : -1, lastSeq)));
}

void HandleCmd(MyIGCMessage msg)
{
    if (!(msg.Data is MyTuple<string, string, string, string, long>)) return;
    var c = (MyTuple<string, string, string, string, long>)msg.Data;
    if (Norm(c.Item1) != Norm(cfgDest) || c.Item2 != cfgKey) return;
    if (homeAddr == 0 || msg.Source != homeAddr) return;             // only our paired homebase
    if (c.Item5 <= lastSeq) return;                                  // already done
    string t = c.Item3;
    bool me = t == "all" || (cfgName != "" && t == Norm(cfgName)) || t == Norm(cfgConnect) || t == Norm(Me.CubeGrid.CustomName);
    if (!me) return;
    lastSeq = c.Item5;
    if (c.Item4 == "LAUNCH") Launch();
    else if (c.Item4 == "HOME")
    {
        if (state == St.Docked) lastCmdHome = true;
        else StartHome("Recall from homebase");
    }
    SendStat();                                                       // confirm right away
}

void HandleAssign(string name, string dock, string defs)
{
    if (attached) return;
    string oldName = cfgName, oldConn = cfgConnect;
    int added = ApplyDefaults(defs);
    string newConn = dock == "" ? "reserve" : dock;
    bool nameCh = Norm(name) != Norm(oldName), dockCh = Norm(newConn) != Norm(oldConn);
    if (nameCh) SetCfgLine("Name", name);
    if (dockCh) SetCfgLine("Connect", newConn);
    if (!nameCh && !dockCh && added == 0) return;
    LoadCfg(false);
    lastMsg = "";
    if (added > 0) lastMsg = added + " default setting(s) from homebase. ";
    if (nameCh)
    {
        RenameAll(prevName != "" ? prevName : oldName, cfgName);
        lastMsg += "Named " + cfgName + ". ";
    }
    if (dockCh)
    {
        lastMsg += IsReserve() ? "Reserve (no free dock)" : "Dock " + cfgConnect;
        if (Homing())
        {
            if (IsReserve()) ReserveHold("Dock taken away - reserve");
            else { homeTime = clock; onPlane = false; retries = 0; SetState(St.Transit); }
        }
        else if (state == St.Idle && !IsDocked() && lastCmdHome && !IsReserve())
            StartHome("Promoted to dock " + cfgConnect);
    }
    ScanBlocks(false);
    Preflight();
    SendStat();
}

void ReserveHold(string why)
{
    KeepAIOff();
    Release(true);
    lastCmdHome = true;
    lastMsg = why + " - holding position";
    SetState(St.Idle);
}

// Fill in "DH ..." lines from the homebase's [Drone Defaults] that this drone doesn't have yet.
int ApplyDefaults(string defs)
{
    if (string.IsNullOrEmpty(defs)) return 0;
    int n = 0;
    foreach (var raw in defs.Split('\n'))
    {
        int eq = raw.IndexOf('=');
        if (eq < 0) continue;
        string k = raw.Substring(0, eq).Trim();
        if (k.Length < 3 || !k.ToLower().StartsWith("dh")) continue;
        k = k.Substring(2).Trim();
        string nk = Norm(k);
        if (nk == "homebase" || nk == "homedest" || nk == "connect" || nk == "name" || nk == "key") continue;
        if (Cfg(MainSection(Me.CustomData), k) != "") continue;
        SetCfgLine(k, raw.Substring(eq + 1).Trim());
        n++;
    }
    return n;
}

// Set "DH <key>=<value>" in this PB's Custom Data (replace the line, or add it).
void SetCfgLine(string key, string value)
{
    string want = ("dh" + key).Replace(" ", "").ToLower();
    var lines = new List<string>(Me.CustomData.Replace("\r", "").Split('\n'));
    int lim = lines.Count;
    for (int i = 0; i < lines.Count; i++)
        if (lines[i].Trim().ToLower().StartsWith("[drone defaults")) { lim = i; break; }
    string line = "DH " + key + "=" + value;
    for (int i = 0; i < lim; i++)
    {
        int eq = lines[i].IndexOf('=');
        if (eq < 0) continue;
        if (lines[i].Substring(0, eq).Replace(" ", "").ToLower() == want)
        {
            lines[i] = line;
            Me.CustomData = string.Join("\n", lines);
            return;
        }
    }
    if (lines.Count == 1 && lines[0].Trim() == "") lines[0] = line;
    else lines.Insert(lim, line);
    Me.CustomData = string.Join("\n", lines);
}

// Grid name = drone name; every block on this drone gets the name as prefix (pattern),
// replacing an old prefix instead of stacking. Never while merged to a homebase.
void RenameAll(string oldName, string newName)
{
    if (!cfgRename || newName == "" || attached) return;
    if (Me.CubeGrid.CustomName != newName) Me.CubeGrid.CustomName = newName;
    int k = cfgBlockPattern.IndexOf("<block>");
    string preT = cfgBlockPattern.Substring(0, k), postT = cfgBlockPattern.Substring(k + 7);
    string pre = preT.Replace("<drone>", newName), post = postT.Replace("<drone>", newName);
    bool hasOld = oldName != "" && oldName != newName;
    string opre = hasOld ? preT.Replace("<drone>", oldName) : "", opost = hasOld ? postT.Replace("<drone>", oldName) : "";
    var all = new List<IMyTerminalBlock>();
    GridTerminalSystem.GetBlocksOfType(all, b => b.IsSameConstructAs(Me));
    foreach (var b in all)
    {
        string n = b.CustomName;
        string core = Strip(n, pre, post);
        if (core == null && hasOld) core = Strip(n, opre, opost);
        if (core == null) core = n;
        string want = pre + core + post;
        if (n != want) b.CustomName = want;
    }
    prevName = newName;
}

static string Strip(string n, string pre, string post)
{
    if (pre.Length + post.Length == 0 || n.Length < pre.Length + post.Length) return null;
    if (n.StartsWith(pre) && n.EndsWith(post)) return n.Substring(pre.Length, n.Length - pre.Length - post.Length);
    return null;
}

// Handoff to the AI after launch: optional power-on by script, then the user's timer.
void Handoff()
{
    if (cfgLaunchAI)
        foreach (var b in aiBlocks)
        {
            if (b.Closed) continue;
            string t = b.BlockDefinition.TypeIdString;
            if (!(t.Contains("FlightMovement") || t.Contains("OffensiveCombat") || t.Contains("DefensiveCombat"))) continue;
            b.Enabled = true;
            if (b.GetProperty("ActivateBehavior") != null) b.SetValueBool("ActivateBehavior", true);
            else { var a = b.GetActionWithName("ActivateBehavior_On"); if (a != null) a.Apply(b); }
        }
    Trigger(tLaunched);
}

// =====================================================================
// HOMEBASE ROLE - roster, assignments, orders
// =====================================================================

void HandleStat(MyIGCMessage msg)
{
    if (!(msg.Data is MyTuple<MyTuple<string, string, long, string, string, bool>, MyTuple<int, string, string>, MyTuple<Vector3D, double, long>>)) return;
    var d = (MyTuple<MyTuple<string, string, long, string, string, bool>, MyTuple<int, string, string>, MyTuple<Vector3D, double, long>>)msg.Data;
    var h = d.Item1;
    if (Norm(h.Item1) != Norm(hostName) || h.Item2 != cfgKey) return;

    RE e = null;
    foreach (var r in roster) if (r.id == h.Item3) { e = r; break; }
    bool isNew = e == null;
    if (isNew) { e = new RE(); e.id = h.Item3; e.joined = clock; roster.Add(e); }
    bool wasLost = e.lost, wasUnheard = e.addr == 0;
    int oldLevel = e.level;

    e.addr = msg.Source; e.heard = clock; e.lost = false; e.managed = h.Item6;
    e.level = Math.Max(0, Math.Min(3, d.Item2.Item1)); e.st = d.Item2.Item2; e.why = d.Item2.Item3;
    e.pos = d.Item3.Item1; e.batt = d.Item3.Item2; e.ack = d.Item3.Item3;
    if (e.ack > orderSeq) orderSeq = e.ack;
    string rName = h.Item4, rDock = h.Item5;

    if (!e.managed) { e.name = rName; e.dock = IsReservedWord(rDock) ? "" : rDock; }
    else if (isNew || wasLost || wasUnheard)
    {
        // adopt what the drone says it is, as long as nobody else has it
        if (isNew || wasLost || e.name == "")
            e.name = rName != "" && !NameTaken(rName, e) ? rName : NextName(e);
        else if (NameTaken(e.name, e)) e.name = NextName(e);
        string want = isNew || wasLost ? rDock : (e.dock != "" ? e.dock : rDock);
        e.dock = !IsReservedWord(want) && DockIndex(want) >= 0 && !DockTaken(want, e) ? dockLabels[DockIndex(want)] : "";
        roster.RemoveAll(r => r != e && r.lost && Norm(r.name) == Norm(e.name));
        if (e.dock == "" && e.level == 0) e.dock = FreeDock() ?? "";
    }

    if (isNew) Log(e.name + " joined" + (e.managed ? (e.dock != "" ? " -> " + e.dock : " (reserve)") : " (hand-set " + rDock + ")"));
    else if (wasLost) Log(e.name + " is back");
    else if (oldLevel != e.level && !wasUnheard) Log(e.name + ": " + LEVEL[e.level] + (e.why != "" ? " - " + e.why : ""));

    if (e.managed && (rName != e.name || Norm(rDock) != Norm(e.dock == "" ? "reserve" : e.dock))) SendAssign(e);
}

static bool IsReservedWord(string d) { string n = Norm(d); return n == "" || n == "auto" || n == "reserve"; }

int DockIndex(string label) { return dockNames.IndexOf(Norm(label)); }

bool NameTaken(string name, RE except)
{
    foreach (var r in roster) if (r != except && !r.lost && Norm(r.name) == Norm(name)) return true;
    return false;
}

bool DockTaken(string dock, RE except)
{
    foreach (var r in roster)
        if (r != except && !r.lost && r.level != 3 && r.dock != "" && Norm(r.dock) == Norm(dock)) return true;
    return false;
}

string NextName(RE except)
{
    for (int n = 1; n < 1000; n++)
    {
        string nm = FormatName(n);
        if (!NameTaken(nm, except))
        {
            roster.RemoveAll(r => r != except && r.lost && Norm(r.name) == Norm(nm));
            return nm;
        }
    }
    return "Drone-" + except.id;
}

string FormatName(int n)
{
    string p = cfgNamePattern;
    int a = p.IndexOf('#');
    if (a < 0) return p + n;
    int b = a;
    while (b < p.Length && p[b] == '#') b++;
    return p.Substring(0, a) + n.ToString().PadLeft(b - a, '0') + p.Substring(b);
}

void SendAssign(RE e)
{
    if (e.addr == 0 || clock - e.lastAssign < 2) return;
    e.lastAssign = clock;
    IGC.SendUnicastMessage(e.addr, TAG_ASSIGN,
        new MyTuple<string, string, string, string, string>(hostName, cfgKey, e.name, e.dock, defaultsText));
}

// Every 2 s: mark silent drones LOST, release docks of LOST / nonfunctional drones,
// then hand free docks to READY reserves, longest-waiting first.
void Allocate()
{
    foreach (var e in roster)
    {
        if (e.lost) continue;
        if (clock - e.heard > cfgLease)
        {
            e.lost = true;
            Log(e.name + " LOST (silent " + (cfgLease / 60).ToString("0.#") + " min)" + (e.dock != "" ? " - " + e.dock + " released" : ""));
            if (e.managed) e.dock = "";
            continue;
        }
        if (e.managed && e.level == 3 && e.dock != "")
        {
            Log(e.name + " nonfunctional - " + e.dock + " released");
            e.dock = ""; e.lastAssign = -99;
            SendAssign(e);
        }
    }
    foreach (var e in roster) e.conflict = !e.lost && e.dock != "" && DockTaken(e.dock, e);

    var wait = roster.FindAll(r => !r.lost && r.managed && r.dock == "" && r.level == 0 && r.addr != 0);
    wait.Sort((x, y) => x.joined.CompareTo(y.joined));
    foreach (var e in wait)
    {
        string d = FreeDock();
        if (d == null) break;
        e.dock = d; e.lastAssign = -99;
        Log(e.name + " assigned " + d);
        SendAssign(e);
    }
}

string FreeDock()
{
    var idx = new List<int>();
    for (int i = 0; i < docks.Count; i++) idx.Add(i);
    idx.Sort((a, b) => NatCmp(dockNames[a], dockNames[b]));
    foreach (int i in idx)
    {
        if (docks[i].Closed || !docks[i].IsFunctional) continue;
        if (dockNames[i].StartsWith("charging")) continue;
        if (DockTaken(dockLabels[i], null)) continue;
        if (docks[i].Status == MyShipConnectorStatus.Connected) continue;     // something unknown is sitting there
        return dockLabels[i];
    }
    return null;
}

void IssueOrder(string cmd, string target)
{
    string t = target == "" ? "all" : Norm(target);
    orderSeq++;
    int n = 0;
    foreach (var e in roster)
    {
        if (e.lost || !(t == "all" || Norm(e.name) == t || (e.dock != "" && Norm(e.dock) == t))) continue;
        e.cmd = cmd; e.seq = orderSeq; e.seqTime = clock; e.target = t; e.lastSend = -99;
        n++;
    }
    IGC.SendBroadcastMessage(TAG_CMD, new MyTuple<string, string, string, string, long>(hostName, cfgKey, t, cmd, orderSeq));
    ResendOrders();
    lastMsg = (cmd == "LAUNCH" ? "ATTACK " : "RECALL ") + t + " sent to " + n + " drone(s)";
    Log(lastMsg);
}

// Repeat each drone's latest order until it confirms (or 2 min pass).
void ResendOrders()
{
    foreach (var e in roster)
    {
        if (e.lost || e.addr == 0 || e.seq == 0 || e.ack >= e.seq) continue;
        if (clock - e.seqTime > 120 || clock - e.lastSend < 4) continue;
        e.lastSend = clock;
        IGC.SendUnicastMessage(e.addr, TAG_CMD, new MyTuple<string, string, string, string, long>(hostName, cfgKey, e.target, e.cmd, e.seq));
    }
}

RE FindEntry(string key)
{
    string k = Norm(key);
    foreach (var r in roster) if (Norm(r.name) == k) return r;
    foreach (var r in roster) if (r.dock != "" && Norm(r.dock) == k) return r;
    return null;
}

void Log(string m)
{
    logLines.Add(DateTime.Now.ToString("HH:mm") + " " + m);
    if (logLines.Count > 60) logLines.RemoveAt(0);
}

// =====================================================================
// HOMEBASE ROLE - status screens
// =====================================================================

void ScanBaseDisplays()
{
    GridTerminalSystem.GetBlocksOfType(baseDisplays, b => b.IsSameConstructAs(Me) && b is IMyTextSurfaceProvider
                                                          && Cfg(b.CustomData, "Display") != "");
}

void WriteBaseDisplays()
{
    foreach (var b in baseDisplays)
    {
        if (b.Closed) continue;
        string disp = Cfg(b.CustomData, "Display");
        var parts = disp.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        string kind = parts.Length > 0 ? parts[0].ToLower() : "";
        int page = 1;
        if (parts.Length > 1) int.TryParse(parts[1], out page);
        int per = (int)Num(b.CustomData, "Lines", 15, 3, 100);
        int scr = (int)Num(b.CustomData, "Screen", 1, 1, 10);
        IMyTextSurface surf;
        if (b is IMyTextPanel) surf = (IMyTextSurface)b;
        else
        {
            var sp = (IMyTextSurfaceProvider)b;
            if (scr > sp.SurfaceCount) continue;
            surf = sp.GetSurface(scr - 1);
        }
        List<string> lines;
        if (kind == "roster") lines = RosterLines();
        else if (kind == "docks") lines = DockLines();
        else if (kind == "log") { lines = new List<string>(logLines); lines.Reverse(); }
        else lines = new List<string> { "Unknown DH Display=" + disp, "Use Roster, Docks or Log" };
        int pages = Math.Max(1, (lines.Count + per - 1) / per);
        page = Math.Max(1, Math.Min(page, pages));
        var sb = new StringBuilder();
        sb.AppendLine(hostName + " - " + kind.ToUpper() + (pages > 1 ? "  (page " + page + "/" + pages + ")" : ""));
        for (int i = (page - 1) * per; i < Math.Min(lines.Count, page * per); i++) sb.AppendLine(lines[i]);
        surf.ContentType = VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;
        surf.Font = "Monospace";
        surf.WriteText(sb.ToString());
    }
}

List<string> RosterLines()
{
    var list = new List<RE>(roster);
    list.Sort((a, b) =>
    {
        int ga = a.lost ? 2 : a.dock == "" ? 1 : 0, gb = b.lost ? 2 : b.dock == "" ? 1 : 0;
        if (ga != gb) return ga - gb;
        return ga == 0 ? NatCmp(Norm(a.dock), Norm(b.dock)) : NatCmp(Norm(a.name), Norm(b.name));
    });
    var o = new List<string>();
    int crew = 0, res = 0, lost = 0;
    foreach (var e in list) { if (e.lost) lost++; else if (e.dock == "") res++; else crew++; }
    o.Add("Docked crew " + crew + "  Reserve " + res + "  Lost " + lost);
    o.Add("NAME       DOCK     STATUS          STATE      BATT");
    Vector3D here = Me.GetPosition();
    foreach (var e in list)
    {
        string lvl = e.lost ? LEVEL[4] : LEVEL[e.level];
        if (e.conflict) lvl = "DOCK CONFLICT";
        string bat = e.batt < 0 ? "  -" : (e.batt * 100).ToString("0").PadLeft(3) + "%";
        o.Add(Pad(e.name, 10) + " " + Pad(e.dock == "" ? (e.lost ? "-" : "reserve") : e.dock, 8) + " " + Pad(lvl, 15) + " "
              + Pad(e.lost ? "" : e.st, 10) + " " + bat);
        double ago = clock - e.heard;
        if (!e.lost && e.why != "" && e.level != 0) o.Add("   " + e.why);
        if (!e.lost && ago > 15) o.Add("   last heard " + Ago(ago) + " ago");
        if ((e.lost || e.level == 3) && e.pos != Vector3D.Zero)
        {
            o.Add("   " + (Vector3D.Distance(here, e.pos) / 1000).ToString("0.0") + " km  GPS:" + e.name + ":"
                  + e.pos.X.ToString("0") + ":" + e.pos.Y.ToString("0") + ":" + e.pos.Z.ToString("0") + ":");
        }
    }
    if (roster.Count == 0) o.Add("(no drones heard yet)");
    return o;
}

List<string> DockLines()
{
    var o = new List<string>();
    var idx = new List<int>();
    for (int i = 0; i < docks.Count; i++) idx.Add(i);
    idx.Sort((a, b) => NatCmp(dockNames[a], dockNames[b]));
    o.Add("DOCK       OWNER      CONNECTOR");
    foreach (int i in idx)
    {
        if (docks[i].Closed) continue;
        string owner = dockNames[i].StartsWith("charging") ? "(charging)" : "free";
        foreach (var r in roster)
            if (!r.lost && r.dock != "" && Norm(r.dock) == dockNames[i]) { owner = r.name + (r.level == 3 ? "!" : ""); break; }
        o.Add(Pad(dockLabels[i], 10) + " " + Pad(owner, 10) + " " + docks[i].Status);
    }
    return o;
}

static string Pad(string s, int n) { s = s ?? ""; return s.Length >= n ? s.Substring(0, n) : s.PadRight(n); }

static string Ago(double s) { return s < 120 ? s.ToString("0") + " s" : s < 7200 ? (s / 60).ToString("0") + " min" : (s / 3600).ToString("0.0") + " h"; }

// Custom Data before / after the "[Drone Defaults]" header
static string MainSection(string cd)
{
    if (cd == null) return "";
    int i = cd.ToLower().IndexOf("[drone defaults");
    return i < 0 ? cd : cd.Substring(0, i);
}

static string DefaultsSection(string cd)
{
    if (cd == null) return "";
    int i = cd.ToLower().IndexOf("[drone defaults");
    if (i < 0) return "";
    int nl = cd.IndexOf('\n', i);
    if (nl < 0) return "";
    string rest = cd.Substring(nl + 1);
    var sb = new StringBuilder();
    foreach (var l in rest.Replace("\r", "").Split('\n'))
    {
        if (l.TrimStart().StartsWith("[")) break;
        if (l.Trim() != "") sb.Append(l.Trim()).Append('\n');
    }
    return sb.ToString();
}

// =====================================================================
// DISPLAY
// =====================================================================

void ShowStatus()
{
    if (Runtime.UpdateFrequency == UpdateFrequency.Update1 && ++showCount < 10) return;
    showCount = 0;
    var sb = new StringBuilder();
    sb.AppendLine("DH Home v3.0");

    if (!hostOn && !droneOn)
    {
        sb.AppendLine("No role set. Add to this PB's Custom Data:");
        sb.AppendLine(" Homebase:  DH Homebase=<name>");
        sb.AppendLine("            + DH Connect=<dock> on each dock connector");
        sb.AppendLine(" Drone:     DH Homedest=<homebase name>");
        sb.AppendLine("            DH Connect=<dock>");
    }

    if (hostOn)
    {
        sb.AppendLine("== HOMEBASE: " + hostName + " ==");
        sb.AppendLine("Key: " + (cfgKey == "" ? "none" : "set") + "   Velocity: " + velSource);
        sb.AppendLine("Docks: " + docks.Count);
        for (int i = 0; i < docks.Count; i++)
            if (!docks[i].Closed)
            {
                string owner = "";
                foreach (var r in roster) if (!r.lost && r.dock != "" && Norm(r.dock) == dockNames[i]) { owner = " | " + r.name; break; }
                sb.AppendLine("  " + dockLabels[i] + " | " + docks[i].Status + " | " + dockApproach[i].ToString("0") + " m"
                    + (dockGroups[i] != "" ? " | group " + dockGroups[i] : "") + owner);
            }
        int crew = 0, res = 0, lost = 0, bad = 0;
        foreach (var r in roster) { if (r.lost) lost++; else { if (r.dock == "") res++; else crew++; if (r.level != 0) bad++; } }
        sb.AppendLine("Roster: " + crew + " docked crew, " + res + " reserve, " + lost + " lost" + (bad > 0 ? ", " + bad + " not ready/damaged" : ""));
        sb.AppendLine("Status screens: " + baseDisplays.Count + (baseDisplays.Count == 0 ? " (add DH Display=Roster to an LCD)" : ""));
        if (hostWarn != "") sb.Append(hostWarn);
    }

    if (droneOn)
    {
        sb.AppendLine("== DRONE " + (cfgName != "" ? cfgName + " " : "") + "-> " + cfgDest + " / "
                      + (cfgConnect == "" ? "(no dock set)" : cfgConnect) + " ==");
        sb.AppendLine("PREFLIGHT: " + LEVEL[pfLevel]);
        foreach (var m in pfMissing) sb.AppendLine("  " + m);
        foreach (var m in pfWarn) sb.AppendLine("  WARN: " + m);
        if (pfLevel != 0 && pfOk.Count > 0) sb.AppendLine("  OK: " + string.Join("  ", pfOk));
        sb.AppendLine("State: " + (IsReserve() && state == St.Idle ? "Reserve (idle)" : state.ToString()));
        double age = clock - beaconTime;
        sb.AppendLine("Homebase: " + (keyMismatch ? "KEY MISMATCH" : haveBeacon ? "signal " + age.ToString("0.0") + "s ago" : "no signal") +
            (haveBeacon && !dockFound && !IsReserve() ? "   DOCK NOT FOUND" : ""));
        if (!IsReserve()) sb.AppendLine("Docked orientation: " + (UseLearned() ? "learned" : "NOT learned - dock here once"));
        if (state == St.LaunchWait)
            sb.AppendLine("Launch slot " + (launchSlot + 1) + " of " + launchSlots + " - releasing in " + Math.Max(0, launchAt - clock).ToString("0.0") + " s");
        if (Homing() || Launching())
        {
            if (lastDist >= 0) sb.AppendLine((Launching() ? "Out from dock: " : "Distance to dock: ") + lastDist.ToString("0.0") + " m");
            if (Homing()) sb.AppendLine("Off-lane: " + lastLateral.ToString("0.00") + " m");
            if (route != "") sb.AppendLine("Route: " + route);
            sb.AppendLine("Angle error: " + MathHelper.ToDegrees(angleErr).ToString("0.0") + " deg");
            if (Homing()) sb.AppendLine("Retries: " + retries + "/" + MAX_RETRIES);
        }
        if (pfLevel == 0)
        {
            sb.AppendLine("Thrusters: " + thrusters.Count + "  Gyros: " + gyros.Count + "  AI blocks: " + aiBlocks.Count);
            sb.AppendLine("Connector: " + (conn == null ? "-" : conn.CustomName + " (" + conn.Status + ")"));
        }
        if (cfgLeash > 0) sb.AppendLine("Leash: " + (cfgLeash / 1000).ToString("0.0") + " km");
    }

    if (warn != "") sb.AppendLine(warn);
    if (lastMsg != "") sb.AppendLine("Last: " + lastMsg);
    string s = sb.ToString();
    Echo(s);
    if (droneOn && droneSurfs.Count > 0)
        foreach (var surf in droneSurfs) { surf.ContentType = VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE; surf.WriteText(s); }
    else
    {
        var surf = Me.GetSurface(0);
        surf.ContentType = VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;
        surf.WriteText(s);
    }
    if (hostOn && clock - lastDisp >= 1) { lastDisp = clock; WriteBaseDisplays(); }
}

// =====================================================================
// HELPERS
// =====================================================================

// "DH Some Key=value" lookup; case and spaces in the key are ignored
static string Cfg(string data, string name)
{
    if (string.IsNullOrEmpty(data)) return "";
    string want = ("dh" + name).Replace(" ", "").ToLower();
    foreach (var raw in data.Split('\n'))
    {
        int eq = raw.IndexOf('=');
        if (eq < 0) continue;
        if (raw.Substring(0, eq).Replace(" ", "").ToLower() == want) return raw.Substring(eq + 1).Trim();
    }
    return "";
}

static double Num(string data, string name, double def, double min, double max)
{
    double v;
    if (!double.TryParse(Cfg(data, name), out v)) return def;
    return Math.Max(min, Math.Min(max, v));
}

static bool Flag(string data, string name, bool def)
{
    string v = Cfg(data, name).ToLower();
    if (v == "") return def;
    return v == "true" || v == "yes" || v == "1" || v == "on";
}

static string Norm(string s) { return (s ?? "").Replace(" ", "").ToLower().Trim(); }

// Natural sort: dock2 < dock10, docka < dockb
static int NatCmp(string a, string b)
{
    int i = 0, j = 0;
    while (i < a.Length && j < b.Length)
    {
        if (char.IsDigit(a[i]) && char.IsDigit(b[j]))
        {
            int si = i, sj = j;
            while (i < a.Length && char.IsDigit(a[i])) i++;
            while (j < b.Length && char.IsDigit(b[j])) j++;
            string na = a.Substring(si, i - si).TrimStart('0'), nb = b.Substring(sj, j - sj).TrimStart('0');
            if (na.Length != nb.Length) return na.Length - nb.Length;
            int c = string.CompareOrdinal(na, nb);
            if (c != 0) return c;
        }
        else
        {
            if (a[i] != b[j]) return a[i] - b[j];
            i++; j++;
        }
    }
    return (a.Length - i) - (b.Length - j);
}

static string V(Vector3D v) { return v.X.ToString("R") + "," + v.Y.ToString("R") + "," + v.Z.ToString("R"); }

static bool ParseV(string s, out Vector3D v)
{
    v = Vector3D.Zero;
    var p = s.Split(',');
    double x, y, z;
    if (p.Length != 3 || !double.TryParse(p[0], out x) || !double.TryParse(p[1], out y) || !double.TryParse(p[2], out z)) return false;
    v = new Vector3D(x, y, z);
    return true;
}
