// =====================================================================
// DHC PathLab v0.1 - test bench for DHC Home path learning (NOT for release)
// =====================================================================
// Put on a TEST DRONE's second PB. Switch the drone's DHC Home PB OFF while testing,
// so nothing fights you for the controls. PathLab never touches thrusters or gyros.
//
// Blocks on the drone:
//   LCD with [PL] in its name    screen = live status, its Custom Data = full log + result
//   Camera facing forward        [PL] in the name if there is more than one (optional, but
//                                without it nothing is measured: only the flown line is kept)
//   Cockpit or Remote Control    for speed and gravity readings
//
// Use:
//   1. Dock the drone on a pad of a DHC Home base.
//   2. Run argument EXIT. Recording starts.
//   3. Undock and fly out slowly (under 8 m/s). Keep the camera pointing where you fly.
//   4. It stops by itself once you are outside the base and every ray runs clear,
//      or run EXIT again to stop by hand. CANCEL throws the run away. CLEAR wipes the LCD.
//   5. The result (segments, widths, heights, GPS points) is in the LCD's Custom Data.
//      Copy it out and send it.
//
// Settings (this PB's Custom Data, all optional):
//   PL Home=<base name>   which DHC Home base (default: the nearest one heard)
//   PL Key=<key>          if the base uses DHC Key=
//   PL Step=2             metres between recorded points
//   PL Range=60           ray length in metres (also "open air" = nothing within this)
//   PL Tol=1              cleanup: how far (m) points may stray from a straight line
//   PL ExitMargin=30      metres past the base's outer edge before the exit check counts
//   PL Clear=3            recorded points in a row with all rays open = exit found
//   PL MaxSpeed=8         warning above this speed
// =====================================================================

const string TAG_HOME = "DHC_HOME";
static readonly string[] DIRN = { "Forward", "Backward", "Left", "Right", "Up", "Down" };
static readonly string[] KN = { "F", "L", "R", "U", "D" };

IMyBroadcastListener homeL;
IMyCameraBlock cam;
IMyShipController ctrl;
IMyShipConnector myConn;
List<IMyTextPanel> lcds = new List<IMyTextPanel>();

// bases heard: name -> (key, frame, velocity, sphere centre (local), radius, docks)
class Base
{
    public string name, key;
    public MatrixD m; public Vector3D vel; public double t;
    public Vector3D sphereL; public double radius;
    public List<string> dn = new List<string>();
    public List<Vector3D> dp = new List<Vector3D>(), df = new List<Vector3D>();
}
Dictionary<string, Base> bases = new Dictionary<string, Base>();
Base B;                       // base used for this run
bool fallbackFrame;           // no DHC Home heard: frame = docked grid

double clock;
enum S { Idle, Rec, Clean, Done }
S st = S.Idle;
string why = "";

// config
string cHome = "", cKey = "";
double cStep = 2, cRange = 60, cTol = 1, cMargin = 30, cMaxSpd = 8;
int cClear = 3;

// run data (all positions in the base's frame)
Vector3D upL = new Vector3D(0, 1, 0);
string floorSrc = "", startDock = "", gravTxt = "";
List<Vector3D> crumb = new List<Vector3D>();
List<int> crumbOpen = new List<int>();          // rays cast * 10 + rays with no hit
List<Vector3D> hitP = new List<Vector3D>();
List<int> hitK = new List<int>(), hitC = new List<int>();
List<char> hitT = new List<char>();
double along, dSize;
int openRun, raysCast, raysSkipped, voxHits, gridHits;
double runStart, maxSpd;
StringBuilder log = new StringBuilder(), res = new StringBuilder();
List<string> tail = new List<string>();
IEnumerator<bool> cleaner;

public Program()
{
    Runtime.UpdateFrequency = UpdateFrequency.Update10;
    homeL = IGC.RegisterBroadcastListener(TAG_HOME);
    Scan();
}

void Scan()
{
    var cfg = Me.CustomData;
    cHome = Cfg(cfg, "Home"); cKey = Cfg(cfg, "Key");
    cStep = Num(cfg, "Step", 2, 0.5); cRange = Num(cfg, "Range", 60, 10); cTol = Num(cfg, "Tol", 1, 0.1);
    cMargin = Num(cfg, "ExitMargin", 30, 0); cMaxSpd = Num(cfg, "MaxSpeed", 8, 1);
    cClear = (int)Num(cfg, "Clear", 3, 1);

    var cams = new List<IMyCameraBlock>();
    GridTerminalSystem.GetBlocksOfType(cams, b => b.IsSameConstructAs(Me));
    cam = null;
    foreach (var c in cams) if (c.CustomName.Contains("[PL]")) cam = c;
    if (cam == null && cams.Count > 0) cam = cams[0];
    if (cam != null) cam.EnableRaycast = true;

    var cs = new List<IMyShipController>();
    GridTerminalSystem.GetBlocksOfType(cs, b => b.IsSameConstructAs(Me));
    ctrl = null;
    foreach (var c in cs) if (c is IMyRemoteControl) ctrl = c;
    if (ctrl == null && cs.Count > 0) ctrl = cs[0];

    var cons = new List<IMyShipConnector>();
    GridTerminalSystem.GetBlocksOfType(cons, b => b.IsSameConstructAs(Me));
    myConn = null;
    foreach (var c in cons) if (myConn == null || c.Status == MyShipConnectorStatus.Connected) myConn = c;

    GridTerminalSystem.GetBlocksOfType(lcds, b => b.IsSameConstructAs(Me) && b.CustomName.Contains("[PL]"));
    foreach (var l in lcds) l.ContentType = VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;
}

public void Main(string arg, UpdateType ut)
{
    clock += Runtime.TimeSinceLastRun.TotalSeconds;
    ReadIGC();
    string a = arg.Trim().ToUpper();
    if (a == "EXIT") { if (st == S.Rec) Stop("stopped by hand"); else Start(); }
    else if (a == "CANCEL") { st = S.Idle; why = "run cancelled"; cleaner = null; }
    else if (a == "CLEAR") { log.Clear(); res.Clear(); tail.Clear(); foreach (var l in lcds) l.CustomData = ""; why = "log cleared"; }
    else if (a == "RESCAN") Scan();

    if (st == S.Rec) Record();
    else if (st == S.Clean && cleaner != null)
    {
        if (!cleaner.MoveNext() || cleaner.Current) { cleaner.Dispose(); cleaner = null; st = S.Done; WriteLcdData(); }
    }
    Show();
}

// ---------------------------------------------------------------- DHC Home link
void ReadIGC()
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
        var h = d.Item1;
        Base b;
        if (!bases.TryGetValue(h.Item1, out b)) { b = new Base(); b.name = h.Item1; bases[h.Item1] = b; }
        b.key = h.Item2; b.m = h.Item3; b.vel = h.Item4; b.t = clock;
        b.sphereL = Vector3D.TransformNormal(d.Item2 - h.Item3.Translation, MatrixD.Transpose(h.Item3));
        b.radius = d.Item3;
        b.dn.Clear(); b.dp.Clear(); b.df.Clear();
        foreach (var k in d.Item4) { b.dn.Add(k.Item1); b.dp.Add(k.Item2); b.df.Add(k.Item3); }
    }
}

// base frame now (static: as broadcast; moving: shifted by its velocity since the last broadcast)
MatrixD Frame()
{
    MatrixD m = B.m;
    if (!fallbackFrame) m.Translation += B.vel * (clock - B.t);
    return m;
}
Vector3D ToL(Vector3D w) { var m = Frame(); return Vector3D.TransformNormal(w - m.Translation, MatrixD.Transpose(m)); }
Vector3D ToW(Vector3D l) { var m = Frame(); return m.Translation + Vector3D.TransformNormal(l, m); }
Vector3D DirW(Vector3D l) { return Vector3D.TransformNormal(l, Frame()); }

Vector3D MyPos() { return ctrl != null ? ctrl.CenterOfMass : Me.CubeGrid.WorldVolume.Center; }

// ---------------------------------------------------------------- start / stop
void Start()
{
    Scan();
    why = "";
    // pick the base
    B = null; fallbackFrame = false;
    double best = double.MaxValue;
    foreach (var b in bases.Values)
    {
        if (cHome != "" && Norm(b.name) != Norm(cHome)) continue;
        if (b.key != cKey) continue;
        double dd = Vector3D.Distance(MyPos(), b.m.Translation + Vector3D.TransformNormal(b.sphereL, b.m)) - b.radius;
        if (dd < best) { best = dd; B = b; }
    }
    bool docked = myConn != null && myConn.Status == MyShipConnectorStatus.Connected && myConn.OtherConnector != null;
    if (B == null)
    {
        if (!docked) { why = "No DHC Home heard and not docked - nothing to measure from"; return; }
        var g = myConn.OtherConnector.CubeGrid;
        B = new Base(); B.name = g.CustomName + " (no DHC Home)"; B.m = g.WorldMatrix; B.t = clock;
        B.sphereL = Vector3D.TransformNormal(g.WorldVolume.Center - g.WorldMatrix.Translation, MatrixD.Transpose(g.WorldMatrix));
        B.radius = g.WorldVolume.Radius; fallbackFrame = true;
    }

    // start dock
    startDock = "not docked";
    if (docked)
    {
        startDock = "unknown pad";
        Vector3D op = ToL(myConn.OtherConnector.GetPosition());
        for (int i = 0; i < B.dn.Count; i++) if (Vector3D.Distance(op, B.dp[i]) < 2) startDock = B.dn[i];
    }

    // which way is up / where the floor is: 1) a base pad marked DHC PadClass=Up  2) gravity  3) base PB up
    floorSrc = "";
    if (docked)
    {
        var cons = new List<IMyShipConnector>();
        GridTerminalSystem.GetBlocksOfType(cons, c => !c.IsSameConstructAs(Me));
        foreach (var c in cons)
        {
            if (Norm(Cfg(c.CustomData, "PadClass", "DHC")) != "up") continue;
            int f = DirIdx(Cfg(c.CustomData, "Face", "DHC"));
            if (f < 0) f = DirIdx(Cfg(c.CustomData, "FaceLearned", "DHC"));
            if (f < 0) continue;
            Vector3D u = c.WorldMatrix.GetDirectionVector((Base6Directions.Direction)f);
            upL = Vector3D.Normalize(Vector3D.TransformNormal(u, MatrixD.Transpose(Frame())));
            floorSrc = "floor pad " + Cfg(c.CustomData, "Connect", "DHC"); break;
        }
    }
    Vector3D gv = ctrl != null ? ctrl.GetNaturalGravity() : Vector3D.Zero;
    Vector3D ga = ctrl != null ? ctrl.GetArtificialGravity() : Vector3D.Zero;
    gravTxt = "natural " + (gv.Length() / 9.81).ToString("0.00") + " g, artificial " + (ga.Length() / 9.81).ToString("0.00") + " g";
    if (floorSrc == "" && (gv + ga).LengthSquared() > 0.25)
    { upL = Vector3D.Normalize(Vector3D.TransformNormal(-(gv + ga), MatrixD.Transpose(Frame()))); floorSrc = "gravity"; }
    if (floorSrc == "") { upL = new Vector3D(0, 1, 0); floorSrc = "base PB up (assumed)"; }

    crumb.Clear(); crumbOpen.Clear(); hitP.Clear(); hitK.Clear(); hitC.Clear(); hitT.Clear();
    openRun = raysCast = raysSkipped = voxHits = gridHits = 0; maxSpd = 0; along = 0;
    runStart = clock; res.Clear(); tail.Clear(); dSize = Me.CubeGrid.WorldVolume.Radius * 2;
    log.Clear();
    log.AppendLine("=== DHC PathLab v0.1 run ===");
    log.AppendLine("Base: " + B.name + (fallbackFrame ? "  (frame = docked grid)" : "") + "   start: " + startDock);
    log.AppendLine("Up: " + floorSrc + "   gravity: " + gravTxt);
    log.AppendLine("Camera: " + (cam == null ? "NONE - only the flown line is recorded" : cam.CustomName + "  cone " + cam.RaycastConeLimit.ToString("0") + " deg")
        + "   step " + cStep + " m  range " + cRange + " m");
    log.AppendLine("Drone size (bounding sphere): " + dSize.ToString("0.0") + " m");
    log.AppendLine("#  dist  hgt | L  R  U  D  F (m, >=open, -=not cast, letter: A rock P planet G grid)");
    st = S.Rec;
    Add("Recording - fly out slowly");
}

void Stop(string reason)
{
    log.AppendLine("--- stop: " + reason + " after " + (clock - runStart).ToString("0") + " s, " + crumb.Count + " points");
    why = reason;
    st = S.Clean;
    cleaner = Clean();
    WriteLcdData();
}

// ---------------------------------------------------------------- recording
void Record()
{
    double spd = ctrl != null ? ctrl.GetShipSpeed() : 0;
    if (spd > maxSpd) maxSpd = spd;
    Vector3D p = ToL(MyPos());
    if (crumb.Count > 0 && Vector3D.Distance(p, crumb[crumb.Count - 1]) < cStep) return;
    if (crumb.Count >= 700) { Stop("too many points (700) - raise PL Step"); return; }

    int idx = crumb.Count;
    crumb.Add(p);
    double[] dist = { -2, -2, -2, -2, -2 };   // -2 not cast, -1 open
    char[] typ = { ' ', ' ', ' ', ' ', ' ' };
    int cast = 0, open = 0;
    if (cam != null && cam.IsFunctional && cam.Enabled)
    {
        Vector3D cp = cam.GetPosition();
        Vector3D f = cam.WorldMatrix.Forward;
        Vector3D up = DirW(upL);
        Vector3D fh = f - up * Vector3D.Dot(f, up);
        if (fh.LengthSquared() < 0.01) fh = cam.WorldMatrix.Up;   // camera pointing straight up/down
        fh = Vector3D.Normalize(fh);
        Vector3D rt = Vector3D.Normalize(Vector3D.Cross(fh, up));
        Vector3D[] dir = { f, Vector3D.Normalize(fh - rt), Vector3D.Normalize(fh + rt), Vector3D.Normalize(fh + up), Vector3D.Normalize(fh - up) };
        double cone = Math.Cos(MathHelper.ToRadians(cam.RaycastConeLimit) - 0.01);
        for (int k = 0; k < 5; k++)
        {
            if (Vector3D.Dot(dir[k], f) < cone) continue;                 // outside the camera's cone
            Vector3D tgt = cp + dir[k] * cRange;
            if (!cam.CanScan(tgt)) { raysSkipped++; continue; }
            var r = cam.Raycast(tgt);
            cast++; raysCast++;
            if (r.IsEmpty() || !r.HitPosition.HasValue) { dist[k] = -1; open++; continue; }
            Vector3D h = r.HitPosition.Value, v = h - cp;
            char t = r.Type == MyDetectedEntityType.Asteroid ? 'A' : r.Type == MyDetectedEntityType.Planet ? 'P'
                   : (r.Type == MyDetectedEntityType.LargeGrid || r.Type == MyDetectedEntityType.SmallGrid) ? 'G' : '?';
            if (t == 'A' || t == 'P') voxHits++; else if (t == 'G') gridHits++;
            typ[k] = t;
            // live readout: sideways / up / down distance, straight-line for forward
            dist[k] = k == 0 ? v.Length() : k <= 2 ? Math.Abs(Vector3D.Dot(v, rt)) : Math.Abs(Vector3D.Dot(v, up));
            hitP.Add(ToL(h)); hitK.Add(k); hitC.Add(idx); hitT.Add(t);
        }
    }
    crumbOpen.Add(cast * 10 + open);

    if (idx > 0) along += Vector3D.Distance(p, crumb[idx - 1]);
    var sb = new StringBuilder();
    sb.Append(idx.ToString().PadRight(4)).Append(along.ToString("0").PadLeft(4)).Append(Vector3D.Dot(p - crumb[0], upL).ToString("0.0").PadLeft(6)).Append(" |");
    for (int k = 1; k <= 4; k++) sb.Append(' ').Append(D(dist[k], typ[k]));
    sb.Append(' ').Append(D(dist[0], typ[0]));
    if (spd > cMaxSpd) sb.Append("  FAST " + spd.ToString("0"));
    log.AppendLine(sb.ToString());
    Add(sb.ToString());
    if (idx % 10 == 0) WriteLcdData();

    // exit: outside the base's outer edge, and (with a camera) every ray open for cClear points in a row
    double outside = Vector3D.Distance(p, B.sphereL) - B.radius;
    if (cast >= 3 && open == cast) openRun++; else openRun = 0;
    if (outside > cMargin && (cam == null || openRun >= cClear))
        Stop(cam == null ? "past the base edge (no camera)" : "exit found - open air " + cClear + " points in a row");
}

static string D(double d, char t)
{
    if (d == -2) return "  -";
    if (d == -1) return " >";
    return d.ToString("0").PadLeft(2) + t;
}

// ---------------------------------------------------------------- cleanup
// centre each point between the walls, straighten, cut into segments
IEnumerator<bool> Clean()
{
    int n = crumb.Count;
    res.Clear();
    if (n < 2) { res.AppendLine("Too few points to build a path."); yield return true; yield break; }

    // travel direction (level) and right-hand side at each point
    var tan = new Vector3D[n]; var rgt = new Vector3D[n];
    for (int i = 0; i < n; i++)
    {
        Vector3D t = crumb[Math.Min(i + 1, n - 1)] - crumb[Math.Max(i - 1, 0)];
        Vector3D th = t - upL * Vector3D.Dot(t, upL);
        if (th.LengthSquared() < 1e-4) th = i > 0 ? tan[i - 1] : Vector3D.CalculatePerpendicularVector(upL);
        tan[i] = Vector3D.Normalize(th);
        rgt[i] = Vector3D.Normalize(Vector3D.Cross(tan[i], upL));
    }
    yield return false;

    // nearest wall each side, ceiling and floor at each point (a ray hits ahead of where it was cast)
    var L = new double[n]; var R = new double[n]; var U = new double[n]; var Dn = new double[n];
    for (int i = 0; i < n; i++) { L[i] = R[i] = U[i] = Dn[i] = -1; }
    for (int j = 0; j < hitP.Count; j++)
    {
        int k = hitK[j]; if (k == 0) continue;
        int c = hitC[j];
        double a = Vector3D.Dot(hitP[j] - crumb[c], tan[c]);
        int i = Math.Max(0, Math.Min(n - 1, c + (int)Math.Round(a / cStep)));
        Vector3D v = hitP[j] - crumb[i];
        if (Math.Abs(Vector3D.Dot(v, tan[i])) > cStep * 1.5) continue;    // past the end of the recording
        if (k == 1) Min(ref L[i], -Vector3D.Dot(v, rgt[i]));
        else if (k == 2) Min(ref R[i], Vector3D.Dot(v, rgt[i]));
        else if (k == 3) Min(ref U[i], Vector3D.Dot(v, upL));
        else Min(ref Dn[i], -Vector3D.Dot(v, upL));
        if (j % 200 == 199) yield return false;
    }

    // centre line: shift sideways to the middle between the walls (height kept as flown)
    // points without both walls measured take the offset of the nearest measured point,
    // then offsets are smoothed over 5 points so single odd rays don't bend the line
    var off = new double[n]; var has = new bool[n];
    int centred = 0;
    for (int i = 0; i < n; i++) if (L[i] > 0 && R[i] > 0) { off[i] = (R[i] - L[i]) / 2; has[i] = true; centred++; }
    if (centred > 0)
    {
        int last = -1;
        for (int i = 0; i < n; i++)
        {
            if (has[i]) { last = i; continue; }
            int nx = i + 1; while (nx < n && !has[nx]) nx++;
            off[i] = last < 0 ? off[nx] : nx >= n ? off[last] : (i - last <= nx - i ? off[last] : off[nx]);
        }
        var sm = new double[n];
        for (int i = 0; i < n; i++)
        {
            double sum = 0; int c = 0;
            for (int j = Math.Max(0, i - 2); j <= Math.Min(n - 1, i + 2); j++) { sum += off[j]; c++; }
            sm[i] = sum / c;
        }
        off = sm;
    }
    var cen = new Vector3D[n];
    for (int i = 0; i < n; i++) cen[i] = crumb[i] + rgt[i] * off[i];
    yield return false;

    // straighten (Douglas-Peucker, no recursion)
    var keep = new bool[n]; keep[0] = keep[n - 1] = true;
    var stack = new Stack<int>(); stack.Push(0); stack.Push(n - 1);
    int ops = 0;
    while (stack.Count > 0)
    {
        int e = stack.Pop(), s = stack.Pop();
        double worst = 0; int wi = -1;
        for (int i = s + 1; i < e; i++)
        {
            double dd = DistLine(cen[i], cen[s], cen[e]);
            if (dd > worst) { worst = dd; wi = i; }
        }
        if (wi >= 0 && worst > cTol) { keep[wi] = true; stack.Push(s); stack.Push(wi); stack.Push(wi); stack.Push(e); }
        ops += e - s;
        if (ops > 1500) { ops = 0; yield return false; }
    }
    var kp = new List<int>();
    for (int i = 0; i < n; i++) if (keep[i]) kp.Add(i);
    // drop kinks: a kept point closer than 2 steps (min 4 m) to the one before it
    double minSeg = Math.Max(cStep * 2, 4);
    for (int s = 1; s < kp.Count - 1; )
        if (Vector3D.Distance(cen[kp[s]], cen[kp[s - 1]]) < minSeg || Vector3D.Distance(cen[kp[s]], cen[kp[s + 1]]) < minSeg && s + 1 == kp.Count - 1)
            kp.RemoveAt(s);
        else s++;

    // report
    double total = 0;
    for (int i = 1; i < n; i++) total += Vector3D.Distance(crumb[i], crumb[i - 1]);
    double size = dSize;
    res.AppendLine("=== RESULT ===");
    res.AppendLine("Base: " + B.name + "  start: " + startDock + "  up: " + floorSrc);
    res.AppendLine("Gravity: " + gravTxt);
    res.AppendLine("Flown: " + total.ToString("0") + " m, " + n + " points, " + (clock - runStart).ToString("0") + " s, top speed " + maxSpd.ToString("0.0") + " m/s");
    res.AppendLine("Rays: " + raysCast + " cast, " + raysSkipped + " skipped (camera charge), hits rock/planet " + voxHits + ", blocks " + gridHits);
    res.AppendLine("Centred points: " + centred + " of " + n + (cam == null ? " (no camera)" : ""));
    res.AppendLine("Ended: " + why);
    res.AppendLine("");
    res.AppendLine("Segments (" + (kp.Count - 1) + "), drone size " + size.ToString("0.0") + " m:");
    res.AppendLine("#  turn       len   climb  width  height  lane");
    Vector3D prev = Vector3D.Zero;
    for (int s = 0; s + 1 < kp.Count; s++)
    {
        int a = kp[s], b = kp[s + 1];
        Vector3D d = cen[b] - cen[a];
        double climb = Vector3D.Dot(d, upL);
        Vector3D dh = d - upL * climb;
        string turn = "start";
        if (s > 0 && dh.LengthSquared() > 0.01 && prev.LengthSquared() > 0.01)
        {
            double ang = MathHelper.ToDegrees(Math.Acos(MathHelper.Clamp(Vector3D.Dot(Vector3D.Normalize(prev), Vector3D.Normalize(dh)), -1, 1)));
            double side = Vector3D.Dot(Vector3D.Cross(prev, dh), upL);
            turn = ang < 10 ? "straight" : (side > 0 ? "left " : "right ") + ang.ToString("0");
        }
        if (dh.LengthSquared() > 0.01) prev = dh;
        double w = double.MaxValue, h = double.MaxValue;
        for (int i = a; i <= b; i++)
        {
            if (L[i] > 0 && R[i] > 0) w = Math.Min(w, L[i] + R[i]);
            if (U[i] > 0 && Dn[i] > 0) h = Math.Min(h, U[i] + Dn[i]);
        }
        string lane = w == double.MaxValue ? "unknown" : w < size * 2 + 4 ? "ONE-WAY" : "two-way";
        res.AppendLine(s.ToString().PadRight(3) + turn.PadRight(10) + d.Length().ToString("0").PadLeft(5) + climb.ToString("0.0").PadLeft(7)
            + (w == double.MaxValue ? "      ?" : w.ToString("0.0").PadLeft(7)) + (h == double.MaxValue ? "       ?" : h.ToString("0.0").PadLeft(8)) + "  " + lane);
    }
    res.AppendLine("");
    res.AppendLine("GPS (paste into your GPS list to see the learned path):");
    for (int s = 0; s < kp.Count; s++)
    {
        Vector3D w = ToW(cen[kp[s]]);
        string nm = s == 0 ? "PL Start" : s == kp.Count - 1 ? "PL Exit" : "PL " + s;
        res.AppendLine("GPS:" + nm + ":" + w.X.ToString("0.00") + ":" + w.Y.ToString("0.00") + ":" + w.Z.ToString("0.00") + ":#FF75C9F1:");
    }
    res.AppendLine("");
    res.AppendLine("Path in base frame (for DHC Home):");
    for (int s = 0; s < kp.Count; s++)
    {
        Vector3D l = cen[kp[s]];
        res.AppendLine(s + ": " + l.X.ToString("0.0") + " " + l.Y.ToString("0.0") + " " + l.Z.ToString("0.0"));
    }
    Add("Done: " + (kp.Count - 1) + " segments, " + total.ToString("0") + " m");
    yield return true;
}

static void Min(ref double a, double v) { if (v > 0 && (a < 0 || v < a)) a = v; }

static double DistLine(Vector3D p, Vector3D a, Vector3D b)
{
    Vector3D ab = b - a;
    double l2 = ab.LengthSquared();
    if (l2 < 1e-6) return Vector3D.Distance(p, a);
    double t = MathHelper.Clamp(Vector3D.Dot(p - a, ab) / l2, 0, 1);
    return Vector3D.Distance(p, a + ab * t);
}

// ---------------------------------------------------------------- output
void Add(string s)
{
    tail.Add(s);
    if (tail.Count > 14) tail.RemoveAt(0);
}

void WriteLcdData()
{
    string all = log.ToString() + (res.Length > 0 ? "\n" + res.ToString() : "");
    foreach (var l in lcds) l.CustomData = all;
}

void Show()
{
    var sb = new StringBuilder();
    sb.AppendLine("DHC PathLab v0.1   " + (st == S.Idle ? "IDLE" : st == S.Rec ? "RECORDING" : st == S.Clean ? "WORKING..." : "DONE"));
    if (st == S.Rec)
    {
        double spd = ctrl != null ? ctrl.GetShipSpeed() : 0;
        sb.AppendLine("Points " + crumb.Count + "   speed " + spd.ToString("0.0") + (spd > cMaxSpd ? "  SLOW DOWN" : "")
            + "   open run " + openRun + "/" + cClear);
        if (cam != null) sb.AppendLine("Camera charge " + cam.AvailableScanRange.ToString("0") + " m");
    }
    if (why != "") sb.AppendLine(why);
    if (st == S.Idle)
    {
        sb.AppendLine("Bases heard: " + bases.Count + (bases.Count == 0 ? "  (DHC Home base in antenna range?)" : ""));
        foreach (var b in bases.Values) sb.AppendLine("  " + b.name + "  " + b.dn.Count + " docks" + (b.key != cKey ? "  key differs" : ""));
        sb.AppendLine("Camera: " + (cam == null ? "none" : cam.CustomName));
        sb.AppendLine("Controller: " + (ctrl == null ? "NONE - add a cockpit or Remote Control" : ctrl.CustomName));
        sb.AppendLine("LCD [PL]: " + lcds.Count + (lcds.Count == 0 ? "  - add one, the log lives in its Custom Data" : ""));
        sb.AppendLine("Run EXIT while docked to start.");
    }
    foreach (var t in tail) sb.AppendLine(t);
    string s = sb.ToString();
    Echo(s);
    foreach (var l in lcds) l.WriteText(s);
}

// ---------------------------------------------------------------- config helpers
static string Cfg(string data, string key, string pre = "PL")
{
    string want = (pre + key).ToLower();
    foreach (var raw in data.Split('\n'))
    {
        string line = raw.Trim();
        int eq = line.IndexOf('=');
        if (eq < 0) continue;
        if (line.Substring(0, eq).Replace(" ", "").ToLower() == want) return line.Substring(eq + 1).Trim();
    }
    return "";
}
double Num(string data, string key, double def, double min)
{
    double v;
    if (!double.TryParse(Cfg(data, key), out v) || v < min) return def;
    return v;
}
static string Norm(string s) { return s.Replace(" ", "").Replace("_", "").Replace("-", "").ToLower(); }
static int DirIdx(string s)
{
    s = Norm(s);
    for (int i = 0; i < 6; i++) if (DIRN[i].ToLower() == s) return i;
    return -1;
}
