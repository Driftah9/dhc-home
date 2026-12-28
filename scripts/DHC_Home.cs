// =====================================================================
// DHC Home v3.37 - one script, role set by Custom Data
//
// QUICK SETUP - new base
//   1. Base PB Custom Data:     DHC Homebase=<name>
//   2. Each dock connector:     DHC Connect=<name>   or   DHC Connect=All  (the base names it)
//   3. Set the base's UP - pick ONE:
//        a) DHC PadClass=Up on ONE standard (vanilla) connector that faces up. It need not be a dock.
//        b) DHC BaseUp=<Up/Down/Forward/Backward/Left/Right> on the base PB = which PB axis points up
//        c) ship / carrier: nothing - the Remote Control's (or cockpit's) top is used
//   4. LANDING PADS (multi-block platform connectors): the game does not tell scripts which side
//      of a pad connects. Dock a ship on ONE pad by hand - that pad type is then known everywhere.
//      Until then those pads are not used. (Or set DHC Face= on one pad.)
//   5. Drone PB:  DHC Homedest=auto   DHC Connect=auto   (it joins, gets a name and a matching pad)
//   Check the base PB screen: every dock should read "faces X (set/learned)" and Up: not "assumed".
//
// HOMEBASE role (ship, carrier or station that drones return to)
//   PB Custom Data:         DHC Homebase=Hornet
//   Optional:               DHC LaunchGap=3        seconds between launch slots
//                           DHC LaunchSpacing=30   docks closer than drone size + this are staggered
//                           DHC NamePattern=Drone-##   names handed to auto drones (## = number)
//                           DHC Lease=600          seconds of silence before a drone counts as LOST
//                           DHC BaseUp=Up          which axis of this PB is "up" for pad classes (Up/Down/Side).
//                                                 Normally not needed: DHC PadClass=Up on a standard
//                                                 connector sets it (ships: Remote Control top).
//                           [Drone Defaults]      every "DHC ..." line below this header is handed
//                           DHC LaunchAI=true      to auto drones when they join (only fills in
//                           DHC Speed=80           settings the drone doesn't have yet)
//   Each dock connector's Custom Data:
//                           DHC Connect=DockA
//                           DHC Approach=50        optional staging distance (m)
//                           DHC Group=Alpha        optional - docks in the same group launch together
//                           DHC Connect=Charging   never a drone's home: reserves take turns here.
//                                                 A 2nd charger gets them numbered Charging_1, _2 ...
//   Drone traffic (drone PB, on by default; DHC Peers=false turns it off):
//                           Drones broadcast their box. One behind another waits. Two in each other's
//                           way split: senior goes up, junior down (or backs up its own track).
//                           Seniority = who docked first at this base, then who joined first.
//   Base check (base PB): a drone holding within DHC Ring=500 m of the base while its dock is empty
//                           is sent HOME again. A broken / missing dock sends its drone to parking
//                           (it keeps the claim) until the dock works again.
//   Charging rotation (base PB; active with a Charging connector or DHC Park):
//                           DHC Park=Up 200        where waiting reserves fly: Up/Down/Forward/Back/
//                                                 Left/Right + meters (commas combine), or GPS:...
//                           DHC ParkSpacing=40     meters between parked drones
//                           DHC ChargeLeave=50     percent: may give up its charger to a waiting drone
//                           DHC ChargeMin=25       a waiter below this takes a charger even before 50%
//                           DHC ChargeGap=20       leaver must have this much more battery than the waiter
//                           DHC ChargeStay=60      seconds a drone stays docked before it can be bumped
//                           DHC Connect=All        any number of connectors: the base names them itself
//                                                 (DHC DockPattern=Dock-## on the base PB) and writes it back
//                           DHC FaceDocked=Up      written by the script once something has docked there
//                           DHC PadClass=Up        Up / Down / Side pad - written once "up" is known; edit to reclassify.
//                                                 On a standard connector you place it, it sets the base's up.
//                           DHC Face=Up            which side of the block is the connecting face
//                                                 (Forward for vanilla connectors). Normally not
//                                                 needed: learned from anything docked to it. Landing
//                                                 pads stay unused until one of their type has docked.
//   Antenna follows the leash (v3.35, base PB, automatic): [Drone Defaults] DHC Leash=6000 and the
//                           base antenna is shorter (2200 m) -> when a drone goes out past ~1 km the
//                           antenna is raised to the leash + 10% (6600 m) so drones out to the leash still
//                           hear RECALL and the beacon. Back to 2200 m once every drone is docked or
//                           within 1 km (or 80% of the normal range, if that is less). An antenna already
//                           at or beyond the leash is left alone. Change the slider by hand while it is
//                           raised and your value is kept as the normal range.
//   Status screens (LCD / cockpit Custom Data):
//                           DHC Display=Roster     fleet list | Diag = what's wrong + full state | Log = history
//                                                 Fits the screen by itself and scrolls when longer.
//                           DHC Screen=2           which screen on a multi-screen block (default 1)
//                           DHC Lines=15           optional: force lines per screen
//   Arguments: ATTACK [name|dock]   RECALL [name|dock]   (no target = all)
//              MOVE <drone> <dock>  give an auto drone another (free) dock - it flies there by itself
//              RELEASE <name|dock>  mark a drone lost and free its dock + name
//              FORGET <name>        remove a drone from the roster
//              RELOAD
//   Wire channel 35 -> this PB "ATTACK", channel 36 -> "RECALL". Orders are repeated to each
//   drone until it confirms (2 min max), so a drone that missed the signal still gets it.
//
// DRONE / SHIP role
//   Hand-set:   DHC Homedest=Hornet         DHC Connect=DockA
//   Auto:       DHC Homedest=auto           joins the nearest homebase with a matching key
//               DHC Connect=auto            homebase hands out a name and a free dock (or reserve)
//   Optional:   DHC Speed=60  DHC Creep=0.5  DHC AlignDist=100  DHC Lateral=0.5
//               DHC LaunchClear=30  DHC LaunchSpeed=10  DHC LaunchGap / DHC LaunchSpacing
//               DHC Leash=0  DHC AutoHome Damage=0  DHC AutoHome Battery=0
//               DHC FirstDock=true          drone must dock once at a DHC dock before it will launch
//               DHC Charge=true             docked: batteries Recharge while the dock really feeds power, Auto before undock
//               DHC AmmoGate=true           DHC Ammo reports EMPTY -> not ready to launch
//               DHC AutoHome Ammo=true      out of ammo while flying -> goes home to reload
//               DHC AI Override=false       AI Offensive Intercept override of collision avoidance (only if the block has it)
//               DHC AutoHome Join=false     true = joins while floating free -> flies to its dock by itself
//               DHC DisableAI=true          AI blocks off while flying home
//               DHC LaunchAI=false          true = script turns AI Flight/Offensive on at handoff
//                                          (then the [DHC] Launched timer is optional)
//               DHC Connector Type=Up       which pads it fits: Up (belly connector -> floor pads),
//                                          Down (roof connector -> ceiling pads), Side, Any.
//                                          Written automatically from where the connector sits.
//               DHC Relocate=true           docked on another pad than its DHC Connect= -> fly to its own
//               DHC Combat=true             false = no AI blocks/weapons required (cargo shuttle)
//               DHC AI Setup=true           at launch, set the AI blocks up for combat:
//               DHC AI Speed=95               AI Flight speed limit (m/s)
//               DHC AI Precision=false        AI Flight precision mode
//               DHC AI Avoid=true             AI Flight collision avoidance
//               DHC AI Scan=5                 AI Offensive target scan interval (s)
//               DHC AI Pattern=               e.g. Circle / Intercept / Hit (blank = leave as built)
//               DHC AI Priority=              Closest / Largest / Smallest (blank = leave)
//                                          While docked, and on HOME, AI blocks are switched off.
//               DHC Rename=true             auto drones prefix their blocks with their name
//               DHC BlockPattern=<drone> - <block>
//   Written by the script on auto drones: DHC Name=, DHC Homedest=, DHC Connect= (reserve = no dock)
//   Arguments: LAUNCH   HOME   STOP   RESCAN   RELEARN (forget learned docked orientation)
//              STRIPNAME <name> (remove a name prefix from every block joined to this PB)
//   Blocks: add [DHC] to the connector / Remote Control name if there is more than one.
//   Screens: PB screen always. LCD with [DHC] in its name. Cockpit etc: [DHC:1] = screen 1.
//   Timers (optional, name contains): [DHC] Launched  [DHC] Homing  [DHC] Docked  [DHC] Failed
//   Preflight: blocks are checked continuously. NOT READY drones won't launch; a drone that
//   loses thrust/gyros/control in flight reports NONFUNCTIONAL to the homebase.
//
// BOTH roles may be set on one PB. Shared: DHC Key= (optional secret).
// Custom Data is re-read every 5 s - no recompile needed.
// =====================================================================

const string TAG_HOME = "DHC_HOME";
const string TAG_CMD = "DHC_CMD";
const string TAG_STAT = "DHC_STAT";
const string TAG_ASSIGN = "DHC_ASSIGN";
const string TAG_VISIT = "DHC_VISIT";
const string TAG_PEER = "DHC_PEER";    // drone -> drone: my box and where I am heading
const string FORCE_MARK = "#force";   // first line of a PUSH FORCE defaults block: overwrite the drone's own values
const string TAG_RANK = "DHC_RANK";    // base -> drone: seniority (lower = senior)
const double PEER_GAP = 1.5;          // m kept between two boxes
const double GYRO_GAIN = 2.0;     // rad/s of turn rate per rad of error
const double MAX_RATE = 1.0;      // rad/s turn-rate cap
const double ACCEL_USE = 0.7;     // use 70% of weakest-direction thrust for braking (PAM)
const double VEL_GAIN = 1.5;      // velocity error -> acceleration
const int LOCK_COUNT = 5;         // consecutive "Connectable" updates before Connect()
const int MAX_RETRIES = 3;
const double RPM = 9.5492966;     // rad/s -> RPM

// Gyro override sign convention (Pitch, Yaw, Roll). Confirmed working in v1.x tests.
static readonly Vector3D GYRO_SIGN = new Vector3D(1, -1, -1);

#region mdk preserve
// state names are shown on screen: MDK2 must not rename them
enum St { Idle, Transit, Stage, PreDock, Align, Creep, Abort, Docked, LaunchWait, LaunchOut, LaunchHold, Parking }
#endregion

// ---------------- shared config
string cfgKey = "", cfgSig = "", lastMsg = "", warn = "";
double clock = 0, cfgTimer = 0;
int showCount = 0;
string lastShown = "";

// ---------------- homebase role
bool hostOn = false;
string hostName = "", hostWarn = "", velSource = "";
IMyShipController hostCtrl;
List<IMyShipConnector> docks = new List<IMyShipConnector>();
List<string> dockNames = new List<string>();
List<string> dockLabels = new List<string>();
List<double> dockApproach = new List<double>();
List<string> dockGroups = new List<string>();
// which way each dock's connector really faces (Base6 index in the connector's own frame).
// Vanilla connectors face Forward; modded pad blocks may not - learned from anything docked, or DHC Face=.
List<int> dockFace = new List<int>();
List<string> dockFaceSrc = new List<string>();
List<int> dockConf = new List<int>();
Vector3D baseUp;
Dictionary<string, int> typeFace = new Dictionary<string, int>();
Dictionary<string, string> typeFrom = new Dictionary<string, string>();
Dictionary<long, int> scrollAt = new Dictionary<long, int>();
double lastScroll = -99;
bool baseUpKnown = false, stampPending = false;
string baseUpSrc = "";               // 0 confirmed  1 guessed  2 unknown (not used for docking)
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
int dStatus, dConf;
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
long learnedConn = 0;             // which of OUR connectors it was learned with (rebuilt connector = re-learn)
Vector3D learnLP, learnLF, learnLU;

// ---------------- drone role: launch snapshot
MatrixD snapDock;
Vector3D snapVel, snapAng, snapCom, launchRelF, launchRelU;
double snapTime = 0, launchAt = 0;
string launchDock = "";
// reserve rotation (drone): charger on loan from the homebase, and the parking point
string visit = "";
bool leaving = false, parkOrder = false;
Vector3D parkPt, parkGoal;
double visitTry = -99, parkTry = -99;
int launchSlot = 0, launchSlots = 0;

// ---------------- drone role: state
St state = St.Idle;
double stateTime = 0, homeTime = 0;
int retries = 0, lockCount = 0;
double stallTime = 0, connSince = 0;              // pushing at full thrust without moving = touching something
double bestDist = double.MaxValue, stuckTime = 0, angleErr = Math.PI, lastDist = -1, lastLateral = 0;
bool autoLatch = false, leashLatch = false;
bool everDocked = false, cfgFirstDock = true, cfgCharge = true, cfgAmmoGate = true, cfgAmmoHome = true, cfgAiOverride = false, weRecharge = false, attackOn = false;
string ammoStat = "";
double chgT = -99;
string setupErr = "";
double mass = 1, brakeAcc = 0.05;
double[] avail = new double[6];

// ---------------- v3: drone fleet membership, preflight, screens
IMyBroadcastListener statL;
string cfgName = "", cfgBlockPattern = "<drone> - <block>", prevName = "";
bool cfgLaunchAI = false, cfgRename = true, cfgCombat = true;
// combat setup the script puts on the AI blocks at launch (DHC AI ... keys)
bool cfgAiSetup = true, cfgAiPrecision = false, cfgAiAvoid = true;
double cfgAiSpeed = 30;
int cfgAiScan = 5;
string cfgAiPattern = "", cfgAiPriority = "", aiReport = "";
double releaseUntil = -1, beaconFirst = 0;
bool joinHomed = false, cfgJoinHome = false;
// v3.28: this drone joined a homebase by Homedest=auto (remembered in Storage). It stays managed when a
// hand-set Connect= is added later: the base still sends its name and [Drone Defaults], and its dock is a request.
bool joinedAuto = false;
List<IMyShipController> dCtrls = new List<IMyShipController>();
bool attached = false, everReady = false, lastCmdHome = true, relocating = false, cfgRelocate = true;   // true = not out fighting
long lastSeq = 0;
double lastStat = -99;
string autoBest = ""; double autoBestDist = double.MaxValue; long autoSrc = 0; bool autoDup = false; double dupTime = -99;
int pfLevel = 1;                                  // 0 READY  1 NOT READY  2 DAMAGED  3 NONFUNCTIONAL
bool pfFlight = false;                            // something needed to fly/dock is missing
List<string> pfMissing = new List<string>(), pfWarn = new List<string>(), pfOk = new List<string>();
List<IMyTextSurface> droneSurfs = new List<IMyTextSurface>();
List<IMyRadioAntenna> antennas = new List<IMyRadioAntenna>();
List<IMyPowerProducer> power = new List<IMyPowerProducer>();
List<IMyUserControllableGun> guns = new List<IMyUserControllableGun>();
List<IMyTransponder> relays = new List<IMyTransponder>();
// asteroid avoidance: forward cameras raycast ahead; each asteroid hit becomes a sphere to route around
List<IMyCameraBlock> cams = new List<IMyCameraBlock>();
List<long> obId = new List<long>();
List<Vector3D> obC = new List<Vector3D>();
List<double> obR = new List<double>();
List<Vector3D> scL = new List<Vector3D>();
List<double> srL = new List<double>();
int scanIdx = 0;
// flight trace: one line per change of state / route / message while homing
List<string> trace = new List<string>();
string traceKey = "";
double lastPh = 0;
double brakeUntil = -1;
static readonly string[] LEVEL = { "READY", "NOT READY", "DAMAGED", "<nonfunctional>", "LOST" };

// ---------------- v3: homebase roster
class Peer
{
    public long id;
    public Vector3D c, v, ax, ay, az, path;   // centre, velocity, half-axes, intended movement
    public int rank; public bool final; public double heard, age;
}
List<Peer> peers = new List<Peer>();
IMyBroadcastListener peerL;
bool cfgPeers = true, yielding = false, gaveUp = false;
int myRank = int.MaxValue, dockSeq = 0;
long dodgeId = 0;
double arrivedAt = -1, backUntil = -1, cfgRing = 500;
bool backedOff = false, holdOk = true;          // holdOk: the base may call us in again
Vector3D backPt;
double dodgeAlt = 0, dodgeT = 0, yieldT = 0, lastPeerSend = -99, lastCrumb = -99, peerDt = 0;
Vector3D myPath, floorPt;
bool hasFloor = false;
List<Vector3D> crumbs = new List<Vector3D>();   // own recent track, relative to the base

class RE
{
    public string claim = "";         // own dock, broken or missing: kept for this drone
    public double broken = -1, nudged = -999;
    public int rank;                  // order of first dock here, 0 = never docked
    public long id, addr, ack, seq;
    public string name = "", dock = "", st = "", why = "", cmd = "", target = "", ctype = "";
    public int level = 1;
    public double heard, joined, batt = -1, lastAssign = -99, seqTime = -999, lastSend = -99, latchT = -99;
    public string note = "";          // why the last move was refused, sent to the drone once
    public string visit = "";         // reserve: charger on loan ("" = waiting)
    public double since = -1, visitT, leaveT = -99, lastVisit = -99;   // docked there since / last useful
    public int slot = -1;             // parking place
    public Vector3D pos;
    public Vector3D lift = new Vector3D(9, 9, 9);  // thrust / weight on an Up, Side, Down pad (9 = no gravity)
    public bool managed, lost, conflict;
    public int pushLeft;              // PUSH: sends still to go (re-sent so a drone that was out of range gets it)
    public bool pushForce;            // PUSH FORCE: drone overwrites its own values
}
List<RE> roster = new List<RE>();
List<string> logLines = new List<string>();
long orderSeq = 0;
double lastAlloc = -99, cfgLease = 600, lastDisp = -99;
string cfgNamePattern = "Drone-##", cfgDockPattern = "Dock-##", defaultsText = "";
double cfgChargeLeave = 50, cfgChargeMin = 25, cfgChargeGap = 20, cfgChargeStay = 60, cfgParkSpacing = 40;
string cfgPark = "";
List<IMyTerminalBlock> baseDisplays = new List<IMyTerminalBlock>();
// v3.35 antenna follows the leash: the one antenna we raised, its normal range and what we set
List<IMyRadioAntenna> baseAnts = new List<IMyRadioAntenna>();
long antId = 0; float antNormal = 0, antSet = 0; bool antHandHold = false; string antInfo = "";
const double ANT_MARGIN = 0.10, ANT_HOME = 1000;

// =====================================================================

public Program()
{
    for (int i = 0; i < 6; i++) thrDir[i] = new List<IMyThrust>();
    homeL = IGC.RegisterBroadcastListener(TAG_HOME);
    cmdL = IGC.RegisterBroadcastListener(TAG_CMD);
    statL = IGC.RegisterBroadcastListener(TAG_STAT);
    peerL = IGC.RegisterBroadcastListener(TAG_PEER);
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
                        + "|" + V(learnLP) + "|" + V(learnLF) + "|" + V(learnLU) + "|" + learnedConn : "-");
    sb.Append("\nS|" + lastSeq + "|" + (everReady ? "1" : "0") + "|" + prevName.Replace("|", "") + "|" + (everDocked ? "1" : "0") + "|" + (joinedAuto ? "1" : "0"));
    sb.Append("\nO|" + orderSeq);
    foreach (var e in roster)
        sb.Append("\nR|" + e.id + "|" + e.name.Replace("|", "") + "|" + e.dock.Replace("|", "") + "|"
                  + (e.managed ? "1" : "0") + "|" + (e.lost ? "1" : "0") + "|" + e.visit.Replace("|", "") + "|" + e.rank + "|" + e.claim.Replace("|", ""));
    if (antId != 0) sb.Append("\nA|" + antId + "|" + antNormal.ToString("0") + "|" + antSet.ToString("0"));
    foreach (var h in hLights)
        sb.Append("\nL|" + h.cell.X + "|" + h.cell.Y + "|" + h.cell.Z + "|" + h.kind);
    Storage = sb.ToString();
}

void Main(string argument, UpdateType updateSource)
{
    double dt = Runtime.TimeSinceLastRun.TotalSeconds;
    clock += dt; stateTime += dt; cfgTimer += dt;
    warn = "";

    myPath = Vector3D.Zero; yielding = false; peerDt = dt; hasFloor = false;
    ReadIGC();
    if (!string.IsNullOrWhiteSpace(argument)) HandleArg(argument.Trim());
    if (hostOn) PushTick();
    if (hostOn) RunRouteJob();

    if (cfgTimer >= 5)
    {
        cfgTimer = 0;
        LoadCfg(false);
        if (hostOn) EnsureDefaultsSection();
        HostScan();
        if (hostOn) ScanLights();
        if (hostOn) ScanBaseDisplays();
        if (droneOn)
        {
            attached = AttachedToHomebase();
            if (state == St.Idle || state == St.Docked) ScanBlocks(false);
            if (IsAutoDest() && !attached && autoBest != "" && !autoDup)
            {
                SetCfgLine("Homedest", autoBest);
                joinedAuto = true; Save();
                lastSeq = 0;
                LoadCfg(false);
                lastMsg = "Joined homebase " + cfgDest;
            }
            if (autoDup) lastMsg = "Two homebases named " + autoBest + " - not joining";
            autoBest = ""; autoBestDist = double.MaxValue; autoDup = false;
            if (cfgName != "" && !attached) RenameAll(prevName, cfgName);
            if (!attached && Cfg(MainSection(Me.CustomData), "Connector Type") == "" && ConnType() != "")
                SetCfgLine("Connector Type", ConnType());
            Preflight();
        }
    }

    // moving homebase: ~6x/s so drones can track it; static base: once a second is plenty
    double interval = Me.CubeGrid.IsStatic ? 1.0 : 0.15;
    if (hostOn && clock - lastBroadcast >= interval) { lastBroadcast = clock; Broadcast(); }
    if (hostOn && stampPending) StampPadClasses();
    if (hostOn && clock - lastAlloc >= 2) { lastAlloc = clock; Allocate(); CheckDocks(); Rotate(); ResendOrders(); if (attackOn) LatchLaunch(); AntennaTick(); }
    if (droneOn) ChargeTick();
    if (droneOn && clock - lastStat >= 3) SendStat();
    if (droneOn && pfFlight && (Homing() || Launching()))
        Fail("NONFUNCTIONAL: " + (pfMissing.Count > 0 ? pfMissing[0] : "?"));

    if (droneOn)
    {
        if (state == St.Idle || state == St.Docked) IdleChecks();
        else if (state == St.LaunchWait)
        {
            if (!IsDocked())
            {
                if (rc != null && !rc.Closed) rc.DampenersOverride = true;
                lastMsg = "Launch wait cancelled - undocked by hand, dampeners ON"; SetState(St.Idle);
            }
            else if (clock >= launchAt) BeginLaunch();
        }
        else if (state == St.LaunchOut || state == St.LaunchHold) ControlLaunch(dt);
        else if (state == St.Parking) ControlPark();
        else Control(dt);
        if (gaveUp)
        {
            gaveUp = false;
            if (Launching()) Fail("Another drone stayed in the way");
            else if (Homing() && state != St.Abort) { Abort("Another drone stayed in the way"); holdOk = true; }
        }
        if (!yielding) yieldT = Math.Max(0, yieldT - dt);
        SendPeer();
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
            if (!droneOn) { lastMsg = "Set DHC Homedest= and DHC Connect= first"; return; }
            Launch();
            break;
        case "HOME":
            if (!droneOn) { lastMsg = "Set DHC Homedest= and DHC Connect= first"; return; }
            StartHome("Manual HOME");
            break;
        case "ATTACK":
            if (hostOn) { if (parts.Length <= 1 || Norm(parts[1]) == "all") { if (!attackOn) Log("Attack latch ON"); attackOn = true; } IssueOrder("LAUNCH", parts.Length > 1 ? parts[1] : ""); }
            else if (droneOn) Launch();
            break;
        case "MOVE":
        {
            if (!hostOn) { lastMsg = "This PB is not a homebase (set DHC Homebase=)"; return; }
            var mp = (parts.Length > 1 ? parts[1] : "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (mp.Length < 2) { lastMsg = "Usage: MOVE <drone> <dock>"; return; }
            var me2 = FindEntry(mp[0]);
            if (me2 == null || !me2.managed) { lastMsg = "MOVE: no auto drone named '" + mp[0] + "'"; return; }
            string why = TryMove(me2, mp[1]);
            lastMsg = why == "" ? "MOVE " + me2.name + " -> " + me2.dock : "MOVE refused: " + why;
            break;
        }
        case "RELEASE":
        case "FORGET":
        {
            if (!hostOn) { lastMsg = "This PB is not a homebase (set DHC Homebase=)"; return; }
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
            leaving = false; if (IsReserve()) lastCmdHome = false;
            Stop("Stopped - full control returned");
            releaseUntil = clock + 3;                           // keep releasing: nothing may grab them back
            foreach (var b in aiBlocks) if (!b.Closed) b.Enabled = false;
            { var r = rc as IMyRemoteControl; if (r != null) r.SetAutoPilotEnabled(false); }
            lastMsg += " (" + gyros.Count + " gyros, " + thrusters.Count + " thrusters released, AI off)";
            break;
        case "RELEARN":
            learned = false; learnedHasPose = false; learnedConn = 0; everDocked = false;
            lastMsg = "Docked orientation forgotten - will point the connector at the dock and re-learn when docked";
            break;
        case "STRIPNAME":
        {
            // undo a block-name prefix on everything joined to this PB (e.g. a printer that got renamed)
            if (parts.Length < 2) { lastMsg = "Usage: STRIPNAME <name>   e.g. STRIPNAME Drone-03"; return; }
            int k = cfgBlockPattern.IndexOf("<block>");
            string pre = cfgBlockPattern.Substring(0, k).Replace("<drone>", parts[1].Trim());
            string post = cfgBlockPattern.Substring(k + 7).Replace("<drone>", parts[1].Trim());
            var all = new List<IMyTerminalBlock>();
            GridTerminalSystem.GetBlocksOfType(all, b => b.IsSameConstructAs(Me));
            int n = 0;
            foreach (var b in all)
            {
                string core = Strip(b.CustomName, pre, post);
                if (core != null && core != "") { b.CustomName = core; n++; }
            }
            lastMsg = "STRIPNAME: " + n + " block names cleaned (rename the grid in the Info tab by hand)";
            break;
        }
        case "PUSH":
        {
            // PUSH [name|dock|all]  or  PUSH FORCE [name|dock|all]: re-send [Drone Defaults] to roster drones
            if (!hostOn) { lastMsg = "This PB is not a homebase (set DHC Homebase=)"; return; }
            if (defaultsText.Trim() == "") { lastMsg = "No [Drone Defaults] lines to push - add some under [Drone Defaults] in Custom Data"; return; }
            var words = (parts.Length > 1 ? parts[1] : "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            bool force = words.Length > 0 && Norm(words[0]) == "force";
            string who = force ? (words.Length > 1 ? words[1] : "all") : (words.Length > 0 ? words[0] : "all");
            string t = Norm(who);
            int n = 0;
            foreach (var e in roster)
            {
                if (e.lost || e.addr == 0) continue;
                if (!(t == "all" || Norm(e.name) == t || (e.dock != "" && Norm(e.dock) == t))) continue;
                e.pushLeft = 3; e.pushForce = force; e.lastAssign = -99;
                n++;
            }
            Log("PUSH" + (force ? " FORCE" : "") + " " + who + ": defaults sent to " + n + " drone(s)");
            lastMsg = "PUSH" + (force ? " FORCE" : "") + " " + who + ": " + n + " drone(s)";
            break;
        }
        case "FORGETLIGHTS":
            // forget every remembered hangar/path light (they come back if their block still has DHC Light=)
            if (!hostOn) { lastMsg = "This PB is not a homebase (set DHC Homebase=)"; return; }
            hLights.Clear(); hSig = ""; ScanLights(); Save();
            lastMsg = "Light memory cleared (" + hLights.Count + " light(s) found again)";
            break;
        case "RESCAN":
            ScanBlocks(true); HostScan(); lastMsg = "Blocks rescanned";
            break;
        case "RELOAD":
            LoadCfg(false); HostScan(); lastMsg = "Config reloaded";
            break;
        case "RECALL":
            if (!hostOn) { lastMsg = "This PB is not a homebase (set DHC Homebase=)"; return; }
            if (parts.Length <= 1 || Norm(parts[1]) == "all") { if (attackOn) Log("Attack latch OFF"); attackOn = false; }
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
    dockFace.Clear(); dockFaceSrc.Clear(); dockConf.Clear();
    if (!hostOn) return;

    var ctrls = new List<IMyShipController>();
    GridTerminalSystem.GetBlocksOfType(ctrls, b => b.IsSameConstructAs(Me) && b.IsFunctional);
    hostCtrl = null;
    foreach (var c in ctrls) if (c is IMyRemoteControl) { hostCtrl = c; break; }
    if (hostCtrl == null && ctrls.Count > 0) hostCtrl = ctrls[0];

    var cons = new List<IMyShipConnector>();
    GridTerminalSystem.GetBlocksOfType(cons, b => b.IsSameConstructAs(Me));
    NamePoolDocks(cons);
    // natural order (Dock_1, Dock_2 ... Dock_10): screens, "set by" and "learned via" use the lowest number
    cons.Sort((a, b) => NatCmp(Norm(Cfg(a.CustomData, "Connect")), Norm(Cfg(b.CustomData, "Connect"))));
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
        int fi = DirIndex(Cfg(c.CustomData, "Face"));
        if (Cfg(c.CustomData, "FaceLearned") != "") DelBlockCfg(c, "FaceLearned");   // v3.19/20 guesses - not trusted
        int fl = DirIndex(Cfg(c.CustomData, "FaceDocked"));
        dockConf.Add(0);
        if (fi >= 0) { dockFace.Add(fi); dockFaceSrc.Add("set"); }
        else if (fl >= 0) { dockFace.Add(fl); dockFaceSrc.Add("learned"); }
        else { dockFace.Add(0); dockFaceSrc.Add("default"); }
    }
    if (docks.Count == 0) hostWarn += "No connectors with 'DHC Connect=<name>' in their Custom Data\n";
    stampPending = true;

    // Landing pads (multi-block connectors): the game doesn't say which side connects. Known only from
    // DHC Face=, a real docking (FaceDocked), or another pad of the same block type that is known.
    // Same block model = same connecting side in the block's own frame, however it's mounted
    // (floor, ceiling, wall). One learned / set pad teaches every pad of that block type.
    typeFace.Clear(); typeFrom.Clear();
    for (int i = 0; i < docks.Count; i++)
    {
        string st = docks[i].BlockDefinition.SubtypeId;
        if ((dockFaceSrc[i] == "set" || dockFaceSrc[i] == "learned") && !typeFace.ContainsKey(st))
        { typeFace[st] = dockFace[i]; typeFrom[st] = dockLabels[i]; }
    }
    for (int i = 0; i < docks.Count; i++)
    {
        if (dockFaceSrc[i] != "default") continue;
        string st = docks[i].BlockDefinition.SubtypeId;
        int tf;
        if (!typeFace.TryGetValue(st, out tf)) continue;
        dockFace[i] = tf; dockFaceSrc[i] = "learned via " + typeFrom[st]; dockConf[i] = 0;
    }

    // the base's "up" for pad classes: away from artificial gravity, else DHC BaseUp= axis of this PB, else PB Up
    // "up" for pad classes, set once and kept: 1) DHC BaseUp=  2) a pad already stamped Up/Down
    // (set by the first belly / roof drone that docked)  3) only ASSUMED: gravity here, else PB up.
    baseUp = Me.WorldMatrix.Up;
    baseUpSrc = "PB up (assumed)";
    bool upKnown = false;
    int bu = DirIndex(Cfg(MainSection(Me.CustomData), "BaseUp"));
    if (bu >= 0) { baseUp = Me.WorldMatrix.GetDirectionVector((Base6Directions.Direction)bu); baseUpSrc = "DHC BaseUp"; upKnown = true; }
    // DHC PadClass=Up/Down on any connector whose facing is certain: a standard connector (dock or not),
    // or a dock that is set / docked
    foreach (var c in cons)
    {
        if (upKnown) break;
        string pc = Norm(Cfg(c.CustomData, "PadClass"));
        if (pc != "up" && pc != "down") continue;
        int i = docks.IndexOf(c), f;
        if (i >= 0) { if (dockConf[i] != 0 || (dockFaceSrc[i] == "default" && c.Min != c.Max)) continue; f = dockFace[i]; }
        else if (c.Min == c.Max) { f = DirIndex(Cfg(c.CustomData, "Face")); if (f < 0) f = 0; }
        else continue;
        Vector3D v = c.WorldMatrix.GetDirectionVector((Base6Directions.Direction)f);
        baseUp = pc == "up" ? v : -v; baseUpSrc = "set by " + (i >= 0 ? dockLabels[i] : c.CustomName); upKnown = true;
    }
    if (!upKnown && !Me.CubeGrid.IsStatic && hostCtrl != null && !hostCtrl.Closed)
    { baseUp = hostCtrl.WorldMatrix.Up; baseUpSrc = hostCtrl.CustomName + " top (assumed)"; }
    else if (!upKnown && hostCtrl != null && !hostCtrl.Closed)
    {
        Vector3D g0 = hostCtrl.GetArtificialGravity();
        if (g0.LengthSquared() > 0.25) { baseUp = -Vector3D.Normalize(g0); baseUpSrc = "gravity (assumed)"; }
    }
    baseUpKnown = upKnown;

    for (int i = 0; i < docks.Count; i++)
        if (dockFaceSrc[i] == "default" && docks[i].Min != docks[i].Max) { dockFaceSrc[i] = "UNKNOWN"; dockConf[i] = 2; }
    var unk = new List<string>();
    for (int i = 0; i < docks.Count; i++)
    {
        if (dockConf[i] != 2) continue;
        unk.Add(dockLabels[i]);
    }
    if (unk.Count > 0)
        hostWarn += "WARNING: " + unk.Count + " landing pad(s) not confirmed - not used: " + string.Join(", ", unk)
                  + ". Dock a ship on one by hand (same pad type = all), or set DHC Face= on one\n";

    // copied facing that points into our own hull while the other side is open: mounted flipped?
    for (int i = 0; i < docks.Count; i++)
    {
        var c = docks[i];
        if (!dockFaceSrc[i].StartsWith("learned via")) continue;
        Vector3D f = c.WorldMatrix.GetDirectionVector((Base6Directions.Direction)dockFace[i]);
        if (Blocked(c, f) && !Blocked(c, -f))
            hostWarn += "WARNING: " + dockLabels[i] + " docking side " + DIRN[dockFace[i]] + " is against the hull - mounted flipped? Set DHC Face=" + DIRN[dockFace[i] ^ 1] + " on it\n";
    }
}

// once "up" is really known: write DHC PadClass= on confirmed pads that don't have one yet
void StampPadClasses()
{
    stampPending = false;
    if (!baseUpKnown)
    {
        // up not set yet: a docked belly (Up) or roof (Down) drone tells us what its pad is
        for (int i = 0; i < docks.Count; i++)
        {
            if (dockConf[i] != 0 || docks[i].Closed || docks[i].Status != MyShipConnectorStatus.Connected) continue;
            var oc = docks[i].OtherConnector;
            string onGrid = oc != null ? oc.CubeGrid.CustomName : "";
            foreach (var r in roster)
            {
                string t = Norm(r.ctype);
                if (r.lost || (t != "up" && t != "down")) continue;
                if (Norm(r.dock) != dockNames[i] && r.name != onGrid) continue;   // its pad, or parked here by hand
                SetBlockCfg(docks[i], "PadClass", t == "up" ? "Up" : "Down");
                Log("Base up set by " + r.name + " docked on " + dockLabels[i]);
                return;                                    // next scan derives up from this pad
            }
        }
        return;
    }
    for (int i = 0; i < docks.Count; i++)
    {
        if (dockConf[i] != 0 || docks[i].Closed || Cfg(docks[i].CustomData, "PadClass") != "") continue;
        string cls = DockClass(i);
        if (cls != "") SetBlockCfg(docks[i], "PadClass", cls);
    }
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
        if (c.Closed || !c.IsWorking) continue;
        if (c.Status == MyShipConnectorStatus.Connected && c.OtherConnector != null && dockFaceSrc[i] != "set")
        {
            int d = (int)c.WorldMatrix.GetClosestDirection(-c.OtherConnector.WorldMatrix.Forward);
            if (d != dockFace[i] || dockFaceSrc[i] != "learned")
            {
                if (d != dockFace[i]) Log(dockLabels[i] + ": connector face learned = " + DIRN[d]);
                dockFace[i] = d; dockFaceSrc[i] = "learned"; dockConf[i] = 0;
                if (DirIndex(Cfg(c.CustomData, "FaceDocked")) != d) SetBlockCfg(c, "FaceDocked", DIRN[d]);
            }
        }
        Vector3D face = c.WorldMatrix.GetDirectionVector((Base6Directions.Direction)dockFace[i]);
        dockData.Add(new MyTuple<string, Vector3D, Vector3D, Vector3D, int, MyTuple<double, string>>(
            dockNames[i],
            Vector3D.TransformNormal(c.GetPosition() - m.Translation, inv),
            Vector3D.TransformNormal(face, inv),
            Vector3D.TransformNormal(FaceUp(face, c.WorldMatrix), inv),
            (int)c.Status | (dockConf[i] << 4),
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
    leaving = false;
    if (attached) { lastMsg = "Can't launch: still attached to the homebase"; return; }
    if (pfFlight || pfLevel == 1)
    {
        lastMsg = "Can't launch - preflight " + LEVEL[pfLevel] + ": " + (pfMissing.Count > 0 ? pfMissing[0] : "");
        Trigger(tFailed);
        return;
    }
    lastCmdHome = false;
    if (state == St.Parking)
    {
        Release(!(cfgLaunchAI || tLaunched != null));
        SetState(St.Idle);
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
//  - docks with the same DHC Group form one unit and launch together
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
    string me = Target();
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
    MatrixD ow = FaceFrame(other);
    snapDock = ow;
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
    BattAuto();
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
    if (IsReserve() && visit == "") { ReserveHold("Reserve: no dock assigned"); return; }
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
    holdOk = true; backedOff = false; backUntil = -1; yieldT = 0;
    trace.Clear(); traceKey = "";
    SetState(St.Transit);
    Trigger(tHoming);
}

void Stop(string why)
{
    holdOk = false;
    bool docked = IsDocked();
    Release(docked ? (bool?)null : true);     // don't touch dampeners when docked
    lastMsg = why;
    SetState(docked ? St.Docked : St.Idle);
}

void Fail(string why)
{
    holdOk = false;
    Release(true);
    lastMsg = "FAILED: " + why;
    SetState(St.Idle);
    Trigger(tFailed);
}

void Abort(string why)
{
    holdOk = false;
    lastMsg = "ABORT: " + why + " - holding at staging point";
    SetState(St.Abort);
    Trigger(tFailed);
}

void Retry(string why)
{
    retries++;
    if (retries > MAX_RETRIES) { Abort("Docking failed (" + why + ")"); return; }
    lastMsg = why + " - retry " + retries + "/" + MAX_RETRIES;
    stallTime = 0;
    SetState(St.Stage);                       // back out to the staging point, re-centre, come in again
}

// Homebase not moving (station, or a parked ship): docked dampeners can't fight it.
// The dock this drone flies to: its own, or for a reserve the charger on loan.
string Target() { return IsReserve() && visit != "" ? Norm(visit) : Norm(cfgConnect); }

void SetVisit(string v)
{
    if (Norm(v) == Norm(visit)) return;
    visit = v; dockFound = false;          // next broadcast brings the new dock's data
}

bool HomeStatic() { return haveBeacon && cVel.LengthSquared() < 0.01 && cAng.LengthSquared() < 1e-6; }

void Dock()
{
    // static base: dampeners ON (safe if someone undocks by hand). Moving carrier: OFF so the
    // drone doesn't fight the carrier's moves - a manual undock switches them on (IdleChecks).
    Release(HomeStatic());
    autoLatch = false; leashLatch = false;
    Baseline();
    Learn();
    lastMsg = "Docked";
    arrivedAt = -1; backedOff = false; backUntil = -1;
    SetState(St.Docked);
    Trigger(tDocked);
}

void Release(bool? dampeners)
{
    var ap = rc as IMyRemoteControl;
    if (ap != null && !ap.Closed && state == St.Parking) ap.SetAutoPilotEnabled(false);
    foreach (var t in thrusters) if (!t.Closed) t.ThrustOverridePercentage = 0f;
    foreach (var g in gyros)
    {
        if (g.Closed) continue;
        g.SetValueFloat("Pitch", 0f); g.SetValueFloat("Yaw", 0f); g.SetValueFloat("Roll", 0f);
        g.GyroOverride = false;
    }
    if (dampeners.HasValue && rc != null && !rc.Closed) rc.DampenersOverride = dampeners.Value;
}

// thrust that pushes along "up", as a multiple of the ship's weight at gravity g (m/s2)
double Lift(Vector3D up, double g)
{
    double lift = 0;
    foreach (var th in thrusters)
        if (!th.Closed && th.IsFunctional) lift += th.MaxEffectiveThrust * Math.Max(0, Vector3D.Dot(th.WorldMatrix.Backward, up));
    return lift / (Math.Max(1, rc.CalculateShipMass().PhysicalMass) * g);
}

// Drone: thrust / weight it would have on an Up, Side and Down pad, at the gravity here and its
// current mass. 9 = no gravity. Turning through a pose counts: a flip also needs the side thrust.
Vector3D PoseLift()
{
    var free = new Vector3D(9, 9, 9);
    if (rc == null || rc.Closed || conn == null || conn.Closed) return free;
    Vector3D gv = rc.GetNaturalGravity() + rc.GetArtificialGravity();
    if (gv.LengthSquared() <= 0.25) return free;
    double g = gv.Length();
    MatrixD m = rc.WorldMatrix;
    Vector3D f = conn.WorldMatrix.Forward;
    // weakest horizontal set: the roll on an unvisited pad isn't chosen, so assume the worst
    double turn = Math.Min(Math.Min(Lift(m.Forward, g), Lift(m.Backward, g)), Math.Min(Lift(m.Left, g), Lift(m.Right, g)));
    double up = Lift(-f, g), down = Lift(f, g);
    double side = Math.Abs(Vector3D.Dot(f, m.Up)) < 0.5 ? Lift(m.Up, g) : turn;   // side connector stays upright
    if (Vector3D.Dot(f, m.Up) > 0.5) up = Math.Min(up, turn);                      // flips to get there
    if (Vector3D.Dot(f, m.Up) < -0.5) down = Math.Min(down, turn);
    return new Vector3D(up, side, down);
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
    bool mid = state == St.Parking || state == St.Transit || state == St.Stage || state == St.Abort || state == St.LaunchWait;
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
    if (clock < releaseUntil && (state == St.Idle || state == St.Docked)) Release(null);
    if (docked && !everDocked && conn.OtherConnector != null && Cfg(conn.OtherConnector.CustomData, "Connect") != "") { everDocked = true; Save(); }
    if (docked) joinHomed = true;                          // only a drone that joins while floating flies in by itself
    if (docked && state != St.Docked) { SetState(St.Docked); autoLatch = false; leashLatch = false; Baseline(); }
    else if (!docked && state == St.Docked)
    {
        // connector let go without a script launch = someone undocked by hand: don't leave them drifting
        BattAuto();
        if (rc != null && !rc.Closed && !rc.DampenersOverride) { rc.DampenersOverride = true; lastMsg = "Undocked by hand - dampeners ON"; }
        else lastMsg = "Undocked";
        holdOk = false;
        SetState(St.Idle);
    }

    if (docked)
    {
        KeepAIOff();                                       // stand down while docked: AI off, not scanning
        var oc = conn != null ? conn.OtherConnector : null;
        string here = oc != null ? Cfg(oc.CustomData, "Connect") : "";
        bool onMine = here == "" || Norm(here) == Target();
        if (onMine) { Learn(); return; }                   // only learn the pose on our own dock
        // parked on another pad than the one assigned (moved by hand / by the homebase): go there
        if (cfgRelocate && !IsReserve() && haveBeacon && dockFound && dConf != 2 && !attached && !pfFlight
            && dStatus != (int)MyShipConnectorStatus.Connected && state == St.Docked
            && clock - connSince > 8)                     // give the homebase time to accept / refuse a hand edit
        {
            relocating = true;
            lastMsg = "Relocating " + here + " -> " + cfgConnect;
            BeginLaunch();
        }
        return;
    }
    if (state != St.Idle) return;

    // leash
    if (cfgLeash > 0 && haveBeacon && clock - beaconTime < 5 && !(parkOrder && IsReserve()))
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

    // DHC AutoHome Join=true: joined while floating free, has a usable dock, nobody flying it -> go dock
    // v3.28: a drone that has never docked and has a dock flies there on its own (first dock), as before
    // with DHC AutoHome Join=true. A drone that has docked before waits for a command.
    if ((cfgJoinHome || !everDocked) && !joinHomed && haveBeacon && dockFound && dConf != 2 && !IsReserve() && !attached && !pfFlight
        && clock - beaconFirst > 5)
    {
        bool piloted = false;
        foreach (var c in dCtrls) if (!c.Closed && c.IsUnderControl) piloted = true;
        if (!piloted) { joinHomed = true; StartHome("Auto HOME: joined " + cfgDest); return; }
    }

    if (autoLatch) return;
    if (cfgAmmoHome && ammoStat == "EMPTY") { autoLatch = true; StartHome("Auto HOME: out of ammo"); return; }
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

// Docked: Recharge only while the dock really feeds power; back to Auto before undocking.
void BattAuto()
{
    foreach (var b in batteries) if (!b.Closed && b.ChargeMode == ChargeMode.Recharge) b.ChargeMode = ChargeMode.Auto;
    weRecharge = false;
}

void ChargeTick()
{
    if (clock - chgT < 2) return;
    chgT = clock;
    if (!IsDocked() || !cfgCharge) { if (weRecharge) BattAuto(); return; }
    if (state != St.Docked) return;
    double cur = 0, max = 0, inp = 0;
    foreach (var b in batteries) if (!b.Closed) { cur += b.CurrentStoredPower; max += b.MaxStoredPower; inp += b.CurrentInput; }
    if (max <= 0) return;
    bool full = cur / max >= 0.995;
    if (!weRecharge)
    {
        if (inp > 0 && !full)
        {
            foreach (var b in batteries) if (!b.Closed && b.ChargeMode == ChargeMode.Auto) b.ChargeMode = ChargeMode.Recharge;
            weRecharge = true;
        }
    }
    else if (inp <= 0 || full) BattAuto();
}

// Attack latch: the relay fires once, so launch each drone the moment it is ready.
void LatchLaunch()
{
    foreach (var e in roster)
    {
        if (e.lost || e.level != 0 || e.st != "Docked") continue;
        if (e.seq > e.ack && clock - e.seqTime < 120) continue;
        if (clock - e.latchT < 20) continue;
        e.latchT = clock;
        IssueOrder("LAUNCH", e.name);
    }
}

// While docked at our own dock: remember exactly how we sit (incl. roll).
void Learn()
{
    if (!IsDocked() || rc == null) return;
    var other = conn.OtherConnector;
    if (other == null) return;
    string dn = Norm(Cfg(other.CustomData, "Connect"));
    if (dn == "" || dn != Target()) return;
    MatrixD inv = MatrixD.Transpose(FaceFrame(other));
    relF = Vector3D.TransformNormal(rc.WorldMatrix.Forward, inv);
    relU = Vector3D.TransformNormal(rc.WorldMatrix.Up, inv);
    learnedFor = dn;
    learnedConn = conn.EntityId;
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
    if (!learned || !learnedHasPose || learnedFor != Target() || !dockFound) return;
    bool moved = Vector3D.Distance(dLP, learnLP) > 1.0
              || Vector3D.Dot(Vector3D.Normalize(dLF), Vector3D.Normalize(learnLF)) < 0.996
              || Vector3D.Dot(Vector3D.Normalize(dLU), Vector3D.Normalize(learnLU)) < 0.996;
    if (!moved) return;
    learned = false; learnedHasPose = false;
    lastMsg = "Dock " + cfgConnect + " moved - orientation will be re-learned on next dock";
}

bool UseLearned()
{
    if (learned && learnedConn != 0 && conn != null && !conn.Closed && conn.EntityId != learnedConn)
    {
        learned = false; learnedHasPose = false;
        lastMsg = "Docking connector changed - old docked orientation forgotten";
    }
    return learned && learnedFor == Target();
}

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
    bool beacon = launchDock != "" && launchDock == Target() && clock - beaconTime < 2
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
            // v3.26: dampeners OFF only when something is set to fly the drone on (LaunchAI or a [DHC] Launched
            // timer). Otherwise nothing takes over, so keep them ON or the drone drifts off with its speed.
            bool someoneFlies = cfgLaunchAI || tLaunched != null;
            Release(someoneFlies ? (bool?)false : true);   // AI takes over, or dampeners hold it
            SetState(St.Idle);
            if (leaving) { leaving = false; SetVisit(""); Release(true); lastMsg = "Left the charger - heading to parking"; return; }
            if (!lastCmdHome) visit = "";
            if (relocating) { relocating = false; StartHome("Relocating to " + cfgConnect); return; }
            lastMsg = "Launched" + (beacon ? "" : " (dead reckoning)");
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
            holdOk = true;
            return;
        }
        ApplyAccel(-myVel * VEL_GAIN);
        SetGyros(Vector3D.Zero);
        warn = "Waiting for homebase signal...";
        return;
    }

    double age = clock - beaconTime;
    if (age > 30) { Fail("Homebase signal lost"); holdOk = true; return; }

    Vector3D dPos = D.Translation, dFwd = D.Forward;
    floorPt = dPos; hasFloor = true;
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
    scL.Clear(); srL.Clear();
    scL.Add(sph); srL.Add(R);
    for (int i = 0; i < obC.Count; i++) { scL.Add(obC[i]); srL.Add(obR[i] + myR + 20); }
    Vector3D transitTgt = state == St.Transit ? TransitTarget(cp, dPos, dFwd, staging, approach, scL, srL) : staging;
    if (state == St.Transit) ScanAhead(cp, myVel, transitTgt, dPos);
    string tk = state + "|" + route + "|" + lastMsg;
    if (tk != traceKey)
    {
        traceKey = tk;
        double th = Vector3D.Dot(cp - dPos, dFwd);
        AddTrace(state + (route != "" ? ": " + route : "") + "  h=" + th.ToString("0") + " side=" + lastLateral.ToString("0")
                 + (state == St.Transit ? " plane=" + lastPh.ToString("0") : "") + " rocks=" + obC.Count
                 + (UseLearned() ? "" : " (orient: connector->dock)"));
        if (lastMsg != "" && !lastMsg.StartsWith("Recall") && !lastMsg.StartsWith("Manual")) AddTrace("   " + lastMsg);
    }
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

    if (dConf == 2)
    {
        ApplyAccel((pointVel - myVel) * VEL_GAIN);
        SetGyros(ang);
        warn = "Dock " + cfgConnect + ": facing unknown at homebase - holding. Set DHC Face= on that connector";
        route = "";
        return;
    }

    if (dStatus == (int)MyShipConnectorStatus.Connected && state != St.Transit)
    {
        Drive(staging, pointVel, 10, cp, myVel, acc);
        warn = "Dock occupied - waiting at staging point";
        return;
    }

    // Contact check: some thruster near full override while we barely move relative to the dock
    // means we're pressing against something. Stop grinding: back out (or stop, in transit).
    if (state != St.Creep)
    {
        float maxO = 0;
        foreach (var t in thrusters) if (!t.Closed && t.ThrustOverridePercentage > maxO) maxO = t.ThrustOverridePercentage;
        if (maxO >= 0.9f && relSpeed < 0.3) stallTime += dt; else stallTime = 0;
        if (stallTime > 3)
        {
            stallTime = 0;
            if (state == St.Transit) { Fail("Blocked - full thrust but not moving (touching something?)"); holdOk = true; return; }
            if (state == St.Abort) { Fail("Blocked while backing out to staging"); return; }
            Retry("Blocked - full thrust but not moving");
            return;
        }
    }

    switch (state)
    {
        case St.Transit:
            if (clock < brakeUntil) { Drive(cp, Vector3D.Zero, 0, cp, myVel, Vector3D.Zero); warn = "Rock ahead - braking"; }
            else Drive(transitTgt, pointVel, cfgSpeed, cp, myVel, acc);
            if (Vector3D.Distance(cp, staging) < 5 && relSpeed < 5) SetState(St.Stage);
            break;

        case St.Stage:                                        // all turning happens out here
            Drive(staging, pointVel, 5, cp, myVel, acc);
            if (Vector3D.Distance(cp, staging) < 3 && angleErr < MathHelper.ToRadians(3) && AngRate(ang) < 0.05 && relSpeed < 1)
            {
                string blocked = CheckColumn(cp, dPos);
                if (blocked != "") { Abort(blocked); break; }
                if (PeerInColumn(cp, predockPt)) { stateTime -= dt; warn = "Drone in the drop column - waiting"; break; }
                // in gravity: can we hold the weight in this docking pose?
                Vector3D gv = rc.GetNaturalGravity() + rc.GetArtificialGravity();
                double lr = gv.LengthSquared() > 0.25 ? Lift(-Vector3D.Normalize(gv), gv.Length()) : 9;
                if (lr < 1.2) { Fail("Dock " + cfgConnect + ": not enough thrust to hold this pose in gravity (" + lr.ToString("0.0") + "x weight)"); break; }
                SetState(St.PreDock);
            }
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
Vector3D TransitTarget(Vector3D cp, Vector3D dPos, Vector3D f, Vector3D staging, double approach, List<Vector3D> sc, List<double> sr)
{
    Vector3D rel = cp - dPos;
    double h = Vector3D.Dot(rel, f);                         // how far in front of the dock face
    Vector3D lat = rel - f * h;
    double latLen = lat.Length();
    Vector3D latDir = latLen > 0.01 ? lat / latLen : Vector3D.Zero;

    // "home" obstacles contain the staging point (the base itself, the asteroid it sits on).
    // The approach plane is pushed out until it clears every one of them completely.
    double ph = approach;
    var home = new bool[sc.Count];
    for (int i = 0; i < sc.Count; i++)
        if ((staging - sc[i]).LengthSquared() < sr[i] * sr[i])
        {
            home[i] = true;
            ph = Math.Max(ph, Vector3D.Dot(sc[i] - dPos, f) + sr[i] + 5);
        }

    lastPh = ph;
    if (h > 0 && latLen < h * 0.45 && h >= ph - 15) { route = "On axis - closing to staging"; onPlane = true; return staging; }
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

    // inside an obstacle: get out first
    for (int i = 0; i < sc.Count; i++)
    {
        Vector3D pc = cp - sc[i];
        double pl = pc.Length();
        if (pl >= sr[i] || pl < 1) continue;
        if (home[i] && h > 0 && !onPlane) { route = "Climbing out in front of dock"; return cp + f * Math.Max(10, ph - h); }
        if (!home[i] || h <= 0) { route = i == 0 ? "Getting clear of homebase" : "Getting clear of asteroid"; return sc[i] + pc / pl * (sr[i] + 10); }
    }
    return AvoidAll(cp, goal, sc, sr, onPlane ? home : null);
}

// Straight line to s, unless it passes through an obstacle sphere: then step ~29 deg around
// the first one in the way.
Vector3D AvoidAll(Vector3D p, Vector3D s, List<Vector3D> sc, List<double> sr, bool[] skip)
{
    Vector3D seg = s - p;
    double sl2 = seg.LengthSquared();
    int best = -1; double bestT = 2;
    for (int i = 0; i < sc.Count; i++)
    {
        if (skip != null && skip[i]) continue;      // on/above the approach plane: the column to our dock is meant to be entered
        double t = sl2 > 0 ? MathHelper.Clamp(Vector3D.Dot(sc[i] - p, seg) / sl2, 0.0, 1.0) : 0;
        if ((p + seg * t - sc[i]).LengthSquared() < sr[i] * sr[i] && t < bestT) { bestT = t; best = i; }
    }
    if (best < 0) return s;
    if (best > 0) route = "Routing around asteroid";
    Vector3D c = sc[best];
    double R = sr[best];
    Vector3D pc = p - c;
    double pl = pc.Length();
    Vector3D dp = pc / pl, ds = Vector3D.Normalize(s - c);
    Vector3D perp = ds - dp * Vector3D.Dot(ds, dp);
    if (perp.LengthSquared() < 1e-6) perp = Vector3D.CalculatePerpendicularVector(dp);
    perp.Normalize();
    return c + (dp * Math.Cos(0.5) + perp * Math.Sin(0.5)) * (R * 1.15);
}

// Before going in: raycast from staging to the dock with any camera that can see it.
// Rock in between = the lane is blocked (overhang, crater wall...). Returns "" when clear / can't tell.
string CheckColumn(Vector3D cp, Vector3D dock)
{
    double dist = Vector3D.Distance(cp, dock);
    foreach (var cam in cams)
    {
        if (cam.Closed || !cam.IsFunctional || !cam.CanScan(dock)) continue;
        var hit = cam.Raycast(dock);
        if (hit.IsEmpty() || !hit.HitPosition.HasValue) return "";
        double hd = Vector3D.Distance(cp, hit.HitPosition.Value);
        if (hit.Type == MyDetectedEntityType.Asteroid && hd < dist - 3)
            return "Lane blocked: rock " + hd.ToString("0") + " m along the way to the dock";
        return "";
    }
    return "";
}

void AddTrace(string t)
{
    trace.Add("+" + (clock - homeTime).ToString("0") + "s " + t);
    if (trace.Count > 10) trace.RemoveAt(0);
}

// Raycast ahead with forward cameras, taking turns: along our velocity, toward where we're
// heading, toward the dock. An asteroid hit is remembered as a sphere (its bounding box).
void ScanAhead(Vector3D cp, Vector3D myVel, Vector3D goal, Vector3D dock)
{
    if (cams.Count == 0) return;
    scanIdx = (scanIdx + 1) % 3;
    double v = myVel.Length();
    double stop = v * v / (2 * Math.Max(brakeAcc, 0.1));
    Vector3D dir; double range;
    if (scanIdx == 0)
    {
        if (v < 2) return;
        dir = myVel / v; range = MathHelper.Clamp(stop * 1.5 + 100, 150, 3000);
    }
    else
    {
        Vector3D to = (scanIdx == 1 ? goal : dock) - cp;
        double tl = to.Length();
        if (tl < 20) return;
        dir = to / tl; range = Math.Min(tl, 3000);
    }
    Vector3D tgt = cp + dir * range;
    foreach (var cam in cams)
    {
        if (cam.Closed || !cam.IsFunctional || !cam.CanScan(tgt)) continue;
        var hit = cam.Raycast(tgt);
        if (hit.IsEmpty() || hit.Type != MyDetectedEntityType.Asteroid) return;
        if (!obId.Contains(hit.EntityId))
        {
            var bb = hit.BoundingBox;
            obId.Add(hit.EntityId); obC.Add(bb.Center); obR.Add(bb.HalfExtents.Length());
            if (obId.Count > 8) { obId.RemoveAt(0); obC.RemoveAt(0); obR.RemoveAt(0); }
            lastMsg = "Asteroid spotted (" + (bb.HalfExtents.Length() / 1000).ToString("0.0") + " km) - routing around it";
        }
        if (scanIdx == 0 && hit.HitPosition.HasValue && Vector3D.Distance(cp, hit.HitPosition.Value) < stop + 40)
            brakeUntil = clock + 1;
        return;
    }
}

// =====================================================================
// DRONE ROLE - thrust and gyros
// =====================================================================

void Drive(Vector3D target, Vector3D refVel, double vmax, Vector3D cp, Vector3D myVel, Vector3D refAcc)
{
    PeerSteer(ref target, ref vmax, cp, myVel, refVel);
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
                if (autoBest != "" && Norm(autoBest) == Norm(h.Item1) && autoSrc != msg.Source) autoDup = true;   // two bases, same name
                if (dd < autoBestDist) { autoBestDist = dd; autoBest = h.Item1; autoSrc = msg.Source; }
            }
            continue;
        }
        if (Norm(h.Item1) != Norm(cfgDest)) continue;
        if (h.Item2 != cfgKey) { keyMismatch = true; continue; }
        keyMismatch = false;
        if (haveBeacon && homeAddr != 0 && msg.Source != homeAddr && clock - beaconTime < 5) { dupTime = clock; continue; }   // second base with our name+key: keep the first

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
        if (!haveBeacon) beaconFirst = clock;
        beaconTime = clock; haveBeacon = true;

        hbGap = d.Item5.Item1; hbSpacing = d.Item5.Item2;

        dockFound = false;
        occNames.Clear(); occPos.Clear(); occGroups.Clear();
        string want = Target();
        foreach (var k in d.Item4)
        {
            if ((k.Item5 & 15) == (int)MyShipConnectorStatus.Connected)
            {
                occNames.Add(k.Item1); occPos.Add(k.Item2); occGroups.Add(k.Item6.Item2);
            }
            if (k.Item1 == want) { dLP = k.Item2; dLF = k.Item3; dLU = k.Item4; dStatus = k.Item5 & 15; dConf = k.Item5 >> 4; dApproach = k.Item6.Item1; dockFound = true; }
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
        else if (msg.Tag == TAG_RANK && msg.Data is int) { if (msg.Source == homeAddr) myRank = (int)msg.Data; }
        else if (msg.Tag == TAG_VISIT && msg.Data is MyTuple<string, string, string, Vector3D>)
        {
            var v = (MyTuple<string, string, string, Vector3D>)msg.Data;
            if (Norm(v.Item1) == Norm(cfgDest) && v.Item2 == cfgKey && msg.Source == homeAddr) HandleVisit(v.Item3, v.Item4);
        }
        else if (msg.Tag == TAG_ASSIGN && msg.Data is MyTuple<string, string, string, string, string>)
        {
            var a = (MyTuple<string, string, string, string, string>)msg.Data;
            if (Norm(a.Item1) != Norm(cfgDest) || a.Item2 != cfgKey) continue;
            if (homeAddr != 0 && msg.Source != homeAddr) continue;
            HandleAssign(a.Item3, a.Item4, a.Item5);
        }
    }

    while (peerL.HasPendingMessage)
    {
        var msg = peerL.AcceptMessage();
        if (droneOn && msg.Source != IGC.Me) HandlePeer(msg.Data);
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
        if (p[0] == "L" && p.Length >= 5)      // v3.37: a remembered hangar/path light (cell + kind); present is re-read on the next scan
        {
            int x, y, z;
            if (int.TryParse(p[1], out x) && int.TryParse(p[2], out y) && int.TryParse(p[3], out z) && LightKind(p[4]) != null)
                hLights.Add(new HLight { cell = new Vector3I(x, y, z), kind = LightKind(p[4]), present = false });
            continue;
        }
        if (p[0] == "A" && p.Length >= 4)      // v3.35: an antenna we raised for the leash - restore it later
        {
            long.TryParse(p[1], out antId); float.TryParse(p[2], out antNormal); float.TryParse(p[3], out antSet);
            continue;
        }
        if ((p[0] == "DH2" || p[0] == "DH3") && p.Length >= 4)
        {
            Vector3D f, u;
            if (!ParseV(p[2], out f) || !ParseV(p[3], out u)) continue;
            learnedFor = p[1]; relF = f; relU = u; learned = true;
            learnedHasPose = false;
            Vector3D lp, lf, lu;
            learnedConn = 0;
            if (p[0] == "DH3" && p.Length >= 9) long.TryParse(p[8], out learnedConn);
            if (learnedConn == 0) { learned = false; continue; }   // pre-3.2 data: connector unknown, re-learn
            if (p[0] == "DH3" && p.Length >= 8 && p[4] == "1"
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
            everDocked = p.Length >= 5 && p[4] == "1";
            joinedAuto = p.Length >= 6 && p[5] == "1";
        }
        else if (p[0] == "O" && p.Length >= 2) long.TryParse(p[1], out orderSeq);
        else if (p[0] == "R" && p.Length >= 6)
        {
            var e = new RE();
            if (!long.TryParse(p[1], out e.id)) continue;
            e.name = p[2]; e.dock = p[3]; e.managed = p[4] == "1"; e.lost = p[5] == "1";
            if (p.Length >= 7) e.visit = p[6];
            if (p.Length >= 8) int.TryParse(p[7], out e.rank);
            if (p.Length >= 9) e.claim = p[8];
            dockSeq = Math.Max(dockSeq, e.rank);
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
    cfgPeers = Flag(cd, "Peers", true);
    cfgRing = Num(cd, "Ring", 500, 50, 10000);
    cfgCombat = Flag(cd, "Combat", true);
    cfgRename = Flag(cd, "Rename", true);
    cfgAiSetup = Flag(cd, "AI Setup", true);
    cfgRelocate = Flag(cd, "Relocate", true);
    cfgJoinHome = Flag(cd, "AutoHome Join", false);
    cfgAiSpeed = Num(cd, "AI Speed", 30, 5, 1000);
    cfgFirstDock = Flag(cd, "FirstDock", true);
    cfgCharge = Flag(cd, "Charge", true);
    cfgAmmoGate = Flag(cd, "AmmoGate", true);
    cfgAmmoHome = Flag(cd, "AutoHome Ammo", true);
    cfgAiOverride = Flag(cd, "AI Override", false);
    cfgAiPrecision = Flag(cd, "AI Precision", false);
    cfgAiAvoid = Flag(cd, "AI Avoid", true);
    cfgAiScan = (int)Num(cd, "AI Scan", 5, 1, 120);
    cfgAiPattern = Cfg(cd, "AI Pattern");
    cfgAiPriority = Cfg(cd, "AI Priority");
    cfgName = Cfg(cd, "Name");
    string bp = Cfg(cd, "BlockPattern");
    cfgBlockPattern = bp.Contains("<drone>") && bp.Contains("<block>") ? bp : "<drone> - <block>";
    string dp = Cfg(cd, "DockPattern");
    cfgDockPattern = dp != "" ? dp : "Dock-##";
    string np = Cfg(cd, "NamePattern");
    cfgNamePattern = np != "" ? np : "Drone-##";
    cfgLease = Num(cd, "Lease", 600, 30, 86400);
    cfgChargeLeave = Num(cd, "ChargeLeave", 50, 5, 100);
    cfgChargeMin = Num(cd, "ChargeMin", 25, 0, 95);
    cfgChargeGap = Num(cd, "ChargeGap", 20, 0, 90);
    cfgChargeStay = Num(cd, "ChargeStay", 60, 0, 3600);
    cfgPark = Cfg(cd, "Park");
    cfgParkSpacing = Num(cd, "ParkSpacing", 40, 10, 500);
    defaultsText = DefaultsSection(Me.CustomData);

    hostOn = hostName != "";
    droneOn = cfgDest != "";

    string sig = cd.Replace("\r", "");
    if (!first && sig != cfgSig) lastMsg = "Config updated";
    if (Norm(oldDest) != Norm(cfgDest) || Norm(oldConnect) != Norm(cfgConnect))
    {
        haveBeacon = false; dockFound = false; homeAddr = 0; cAcc = Vector3D.Zero; connSince = clock;
        if (Norm(oldDest) != Norm(cfgDest) && !first) { lastSeq = 0; obId.Clear(); obC.Clear(); obR.Clear(); }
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
    foreach (var c in ctrls) if (c is IMyRemoteControl && c.CustomName.Contains("[DHC]")) { rc = c; break; }
    if (rc == null) foreach (var c in ctrls) if (c is IMyRemoteControl) { rc = c; break; }
    if (rc == null && ctrls.Count > 0) rc = ctrls[0];
    if (rc == null) setupErr += "No Remote Control or cockpit\n";
    dCtrls = ctrls;

    // the drone's own docking connector: never one of this ship's homebase docks
    var cons = new List<IMyShipConnector>();
    GridTerminalSystem.GetBlocksOfType(cons, b => b.IsSameConstructAs(Me) && Cfg(b.CustomData, "Connect") == "");
    conn = null;
    foreach (var c in cons) if (c.CustomName.Contains("[DHC]")) { conn = c; break; }
    if (conn == null && cons.Count == 1) conn = cons[0];
    if (conn == null) setupErr += cons.Count == 0 ? "No connector\n" : "Several connectors - add [DHC] to the docking one\n";

    GridTerminalSystem.GetBlocksOfType(thrusters, b => b.IsSameConstructAs(Me));
    GridTerminalSystem.GetBlocksOfType(gyros, b => b.IsSameConstructAs(Me));
    GridTerminalSystem.GetBlocksOfType(batteries, b => b.IsSameConstructAs(Me));
    for (int i = 0; i < 6; i++) thrDir[i].Clear();
    if (rc != null)
        foreach (var t in thrusters)
            thrDir[(int)rc.WorldMatrix.GetClosestDirection(t.WorldMatrix.Backward)].Add(t);
    if (thrusters.Count == 0) setupErr += "No thrusters\n";
    if (gyros.Count == 0) setupErr += "No gyros\n";
    if (cfgConnect == "") setupErr += "Set 'DHC Connect=<dock>' (or auto) in this PB's Custom Data\n";

    var ai = new List<IMyFunctionalBlock>();
    GridTerminalSystem.GetBlocksOfType(ai, b => b.IsSameConstructAs(Me) && IsAI(b));
    aiBlocks = ai;

    var timers = new List<IMyTimerBlock>();
    GridTerminalSystem.GetBlocksOfType(timers, b => b.IsSameConstructAs(Me) && b.CustomName.Contains("[DHC]"));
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
    cams.Clear();
    if (rc != null)
    {
        var allCams = new List<IMyCameraBlock>();
        GridTerminalSystem.GetBlocksOfType(allCams, b => b.IsSameConstructAs(Me));
        foreach (var c in allCams)
            { c.EnableRaycast = true; cams.Add(c); }     // all cameras: each ray uses one that can see that way
    }
    ScanDroneScreens();
    if (rebase) Baseline();
}

// PB screen always; LCD panels with [DHC] in the name; any block with [DHC:n] -> its screen n.
// Cockpits used as the [DHC] controller need [DHC:n] (a bare [DHC] there means "use this controller").
void ScanDroneScreens()
{
    droneSurfs.Clear();
    droneSurfs.Add(Me.GetSurface(0));
    var provs = new List<IMyTerminalBlock>();
    GridTerminalSystem.GetBlocksOfType(provs, b => b.IsSameConstructAs(Me) && b is IMyTextSurfaceProvider && b != Me
                                                    && b.CustomName.Contains("[DHC"));
    foreach (var b in provs)
    {
        var sp = (IMyTextSurfaceProvider)b;
        string n = b.CustomName;
        if (b is IMyTextPanel && n.Contains("[DHC]")) { droneSurfs.Add((IMyTextSurface)b); continue; }
        int i = 0;
        while ((i = n.IndexOf("[DHC:", i)) >= 0)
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
        pfMissing.Add(setupErr.Contains("Several connectors") ? "MISSING: tag the docking connector [DHC]" : "MISSING: Connector");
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
            double ratio = Lift(-grav / gl, gl);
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
        if (!cfgLaunchAI && tLaunched == null) pfWarn.Add("No [DHC] Launched timer - AI won't turn on after launch");
        foreach (var b in aiBlocks)
        {
            var fmb = b as IMyFlightMovementBlock;
            if (fmb == null || fmb.Closed) continue;
            double sp = cfgAiSetup ? cfgAiSpeed : fmb.SpeedLimit;
            if (sp < 15) pfWarn.Add("AI Flight speed limit " + sp.ToString("0") + " m/s - drone will be slow in combat");
        }
        if (cfgAiSetup) pfOk.Add("AI setup " + cfgAiSpeed.ToString("0") + "m/s scan " + cfgAiScan + "s");
        if (cfgLaunchAI && (fm || oc) && !canBehave) pfWarn.Add("Script can't switch AI behavior on here - keep a [DHC] Launched timer");
        int w = 0;
        foreach (var gn in guns) if (!gn.Closed && gn.IsFunctional) w++;
        if (w == 0) pfWarn.Add("No weapons - AI Offensive has nothing to fire");
        else pfOk.Add("Weapons " + w);
    }

    if (cfgConnect == "") { pfMissing.Add("Not set: DHC Connect (dock name or auto)"); other = true; }
    int camOk = 0;
    foreach (var c in cams) if (!c.Closed && c.IsFunctional) camOk++;
    if (camOk == 0) pfWarn.Add("No camera - can't see asteroids on the way home");
    else pfOk.Add("Cameras " + camOk);

    // --- situation
    if (attached) pfWarn.Add("Attached (" + attachWhy + ") - waiting for release");
    if (IsAutoDest()) pfWarn.Add("Looking for a homebase (Homedest=auto)");
    else if (keyMismatch) pfWarn.Add("KEY MISMATCH with homebase '" + cfgDest + "'");
    else if (clock - dupTime < 10) pfWarn.Add("Two homebases named '" + cfgDest + "' with the same key - ignoring the second. Rename one.");
    else if (!haveBeacon || clock - beaconTime > 10) pfWarn.Add("No signal from homebase '" + cfgDest + "'");
    else if (!IsReserve() && !dockFound) pfWarn.Add("Dock '" + cfgConnect + "' not found on homebase");
    else if (!IsReserve() && dConf == 2) pfWarn.Add("Dock '" + cfgConnect + "' facing UNKNOWN - won't approach it (set DHC Face=)");
    else if (!IsReserve() && dConf == 1) pfWarn.Add("Dock '" + cfgConnect + "' facing is a guess (unconfirmed)");
    if (IsReserve()) pfWarn.Add(Norm(cfgConnect) == "auto" ? "Waiting for the homebase to assign a dock" : "Reserve - no dock assigned");
    if (!IsDocked())
        foreach (var b in batteries)
            if (!b.Closed && b.ChargeMode == ChargeMode.Recharge) { pfWarn.Add("Battery on Recharge: " + b.CustomName); break; }
    var ch = new List<string>();
    foreach (var r in relays) if (!r.Closed && r.IsFunctional) ch.Add(r.Channel.ToString());
    if (ch.Count > 0) pfOk.Add("Relays ch " + string.Join("/", ch));

    bool needDock = false;
    ammoStat = "";
    if (cfgAmmoGate)
    {
        var apbs = new List<IMyProgrammableBlock>();
        GridTerminalSystem.GetBlocksOfType(apbs, b => b != Me && b.IsSameConstructAs(Me));
        foreach (var ab in apbs) { string a = Cfg(ab.CustomData, "AmmoStatus").Trim().ToUpper(); if (a != "") { ammoStat = a.Split(' ')[0]; break; } }
        if (ammoStat == "EMPTY") { pfMissing.Add("OUT OF AMMO - reload first"); needDock = true; }
        else if (ammoStat == "LOW") pfWarn.Add("Ammo low");
    }
    if (cfgFirstDock && !everDocked) { pfMissing.Add("NEVER DOCKED - dock once at a DHC dock first"); needDock = true; }
    // --- level
    if (!flight && !other) { pfLevel = 0; everReady = true; }
    else if (!everReady) pfLevel = 1;
    else pfLevel = flight ? 3 : 2;
    if (attached && pfLevel == 0) pfLevel = 1;
    if (needDock && pfLevel == 0) pfLevel = 1;
    pfFlight = flight;
}

// =====================================================================
// DRONE ROLE - fleet membership (auto join, name/dock assignment, orders)
// =====================================================================

// Which pads this drone fits: from DHC Connector Type=, else where its connector sits on the hull.
string ConnType()
{
    string t = Cfg(MainSection(Me.CustomData), "Connector Type");
    if (t != "") return t;
    if (rc == null || conn == null || rc.Closed || conn.Closed) return "";
    var d = rc.WorldMatrix.GetClosestDirection(conn.WorldMatrix.Forward);
    return d == Base6Directions.Direction.Down ? "Up" : d == Base6Directions.Direction.Up ? "Down" : "Side";
}

bool IsAutoDest() { return Norm(cfgDest) == "auto"; }
bool IsReserve() { string c = Norm(cfgConnect); return c == "auto" || c == "reserve"; }
bool Managed() { return cfgName != "" || IsReserve() || joinedAuto; }

// While merged to anything (printer, welding ship, base) the other ship is part of this grid:
// don't join, rename or fly until released.
string attachWhy = "";
bool AttachedToHomebase()
{
    attachWhy = "";
    if (!Flag(MainSection(Me.CustomData), "IgnoreMerge", false))
    {
        var merges = new List<IMyShipMergeBlock>();
        GridTerminalSystem.GetBlocksOfType(merges, b => b.IsSameConstructAs(Me));
        foreach (var m in merges)
            if (!m.Closed && m.IsConnected) { attachWhy = "merge block '" + m.CustomName + "' is locked"; return true; }
    }
    var pbs = new List<IMyProgrammableBlock>();
    GridTerminalSystem.GetBlocksOfType(pbs, b => b != Me && b.IsSameConstructAs(Me));
    foreach (var pb in pbs)
        if (Cfg(MainSection(pb.CustomData), "Homebase") != "") { attachWhy = "joined to homebase PB '" + pb.CustomName + "'"; return true; }
    return false;
}

void SendStat()
{
    lastStat = clock;
    if (!droneOn || IsAutoDest() || attached) return;
    double cur = 0, max = 0;
    foreach (var b in batteries) if (!b.Closed) { cur += b.CurrentStoredPower; max += b.MaxStoredPower; }
    string name = Managed() ? cfgName : Me.CubeGrid.CustomName;
    string st = !IsReserve() ? state.ToString() : !lastCmdHome ? "Out" : state == St.Idle ? "Reserve" : state.ToString();
    if (state == St.Idle && !lastCmdHome) st = "Out";
    else if ((state == St.Abort || state == St.Idle) && !IsDocked() && lastCmdHome && !IsReserve() && holdOk
             && !dCtrls.Exists(c => !c.Closed && c.IsUnderControl)) st = "Holding";
    string why = pfMissing.Count == 0 ? "" : pfMissing.Count == 1 ? pfMissing[0] : pfMissing[0] + " (+" + (pfMissing.Count - 1) + ")";
    IGC.SendBroadcastMessage(TAG_STAT,
        new MyTuple<MyTuple<string, string, long, string, string, bool>, MyTuple<int, string, string, string>, MyTuple<Vector3D, double, long, Vector3D>>(
            new MyTuple<string, string, long, string, string, bool>(cfgDest, cfgKey, Me.EntityId, name, cfgConnect, Managed()),
            new MyTuple<int, string, string, string>(pfLevel, st, why, ConnType()),
            new MyTuple<Vector3D, double, long, Vector3D>(Me.GetPosition(), max > 0 ? cur / max : -1, lastSeq, PoseLift())));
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
    bool force = defs != null && defs.StartsWith(FORCE_MARK);
    int added = ApplyDefaults(defs, force);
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
        leaving = false;
        if (!IsReserve())
        {
            visit = ""; parkOrder = false;
            if (state == St.Parking) { Release(true); SetState(St.Idle); }
        }
        lastMsg += IsReserve() ? "Reserve (no usable pad)" : "Dock " + cfgConnect;
        if (Homing())
        {
            if (IsReserve()) ReserveHold("Dock taken away - reserve");
            else { homeTime = clock; onPlane = false; retries = 0; SetState(St.Transit); }
        }
        else if (state == St.Idle && !IsDocked() && lastCmdHome && !IsReserve())
            StartHome("Promoted to dock " + cfgConnect);
    }
    int bang = defs.LastIndexOf("\n!");                              // homebase refused a move: say why here too
    if (bang >= 0 && bang + 2 < defs.Length) lastMsg = defs.Substring(bang + 2);
    ScanBlocks(false);
    Preflight();
    SendStat();
}

// Waiting reserve: AI Flight (Move) off, AI Offensive stays on for enemies that spawn.
void WatchMode()
{
    if (!cfgDisableAI) return;
    foreach (var b in aiBlocks)
    {
        if (b.Closed) continue;
        bool on = b.BlockDefinition.TypeIdString.Contains("OffensiveCombat");
        if (b.Enabled == on) continue;
        b.Enabled = on;
        if (!on) continue;
        if (b.GetProperty("ActivateBehavior") != null) b.SetValueBool("ActivateBehavior", true);
        else { var a = b.GetActionWithName("ActivateBehavior_On"); if (a != null) a.Apply(b); }
    }
}

// Order from the homebase, repeated every few seconds: dock = charger to use, "" = wait at park.
void HandleVisit(string dock, Vector3D park)
{
    if (!IsReserve() || attached || !lastCmdHome || Launching() || state == St.LaunchWait) return;
    var oc = IsDocked() ? conn.OtherConnector : null;
    string here = oc != null ? Cfg(oc.CustomData, "Connect") : "";
    if (dock != "")
    {
        parkOrder = false; leaving = false;
        bool changed = Norm(dock) != Norm(visit);
        if (changed)
        {
            if (Homing() || state == St.Parking) { Release(true); SetState(St.Idle); }
            SetVisit(dock);
        }
        if (state == St.Idle && !IsDocked() && (changed || clock - visitTry > 30))
        {
            visitTry = clock;
            StartHome("Charging at " + dock);
        }
        return;
    }
    parkOrder = true; parkPt = park;
    if (IsDocked())
    {
        // only leave a charger; a drone parked by hand on another pad stays there
        if (state == St.Docked && Norm(here).StartsWith("charging"))
        {
            visit = here; leaving = true; lastMsg = "Giving up " + here;
            BeginLaunch();
        }
        return;
    }
    if (visit != "")
    {
        if (Homing()) { Release(true); SetState(St.Idle); }
        SetVisit("");
    }
    if (state == St.Idle)
    {
        WatchMode();
        if (Vector3D.Distance(Me.GetPosition(), park) > 40 && clock - parkTry > 10) GoPark();
    }
    else if (state == St.Parking && Vector3D.Distance(parkGoal, park) > 25) GoPark();
}

// Fly to the parking point on the Remote Control's own autopilot (collision avoidance on).
void GoPark()
{
    parkTry = clock;
    var r = rc as IMyRemoteControl;
    if (r == null || r.Closed || pfFlight) { lastMsg = "Can't fly to parking - holding here"; return; }
    foreach (var c in dCtrls) if (!c.Closed && c.IsUnderControl) return;
    Release(true);
    foreach (var t in thrusters) if (!t.Closed) t.Enabled = true;
    parkGoal = parkPt;
    r.ClearWaypoints();
    r.AddWaypoint(parkGoal, "DHC Park");
    r.FlightMode = FlightMode.OneWay;
    r.SetCollisionAvoidance(true);
    r.SetDockingMode(false);
    r.SpeedLimit = (float)cfgSpeed;
    r.SetAutoPilotEnabled(true);
    lastMsg = "Flying to parking";
    SetState(St.Parking);
}

void ControlPark()
{
    var r = rc as IMyRemoteControl;
    if (r == null || r.Closed || conn == null || conn.Closed) { Fail("Lost Remote Control or connector"); return; }
    if (IsDocked()) { Release(null); SetState(St.Docked); return; }
    WatchMode();
    double d = Vector3D.Distance(r.GetPosition(), parkGoal);
    lastDist = d;
    if (d < 10 || stateTime > 900 || (stateTime > 2 && !r.IsAutoPilotEnabled))
    {
        Release(true);
        SetState(St.Idle);
        lastMsg = d < 40 ? "Parked - waiting for a charger" : "Parking flight stopped - will retry";
    }
}

void ReserveHold(string why)
{
    if (IsAutoDest()) KeepAIOff(); else WatchMode();
    Release(true);
    lastCmdHome = true;
    lastMsg = why + " - holding position";
    SetState(St.Idle);
}

// Fill in "DHC ..." lines from the homebase's [Drone Defaults] that this drone doesn't have yet.
// PUSH FORCE (force=true) overwrites values the drone already has; plain joins only fill blanks.
int ApplyDefaults(string defs, bool force)
{
    if (string.IsNullOrEmpty(defs)) return 0;
    int n = 0;
    foreach (var raw in defs.Split('\n'))
    {
        int eq = raw.IndexOf('=');
        if (eq < 0) continue;
        string k = raw.Substring(0, eq).Trim();
        if (k.Length < 4 || !k.ToLower().StartsWith("dhc")) continue;   // "DHC <key>"
        k = k.Substring(3).Trim();
        string nk = Norm(k);
        if (nk == "homebase" || nk == "homedest" || nk == "connect" || nk == "name" || nk == "key") continue;
        string val = raw.Substring(eq + 1).Trim();
        string have = Cfg(MainSection(Me.CustomData), k);
        if (!force && have != "") continue;
        if (have == val) continue;
        SetCfgLine(k, val);
        n++;
    }
    return n;
}

// Set "DHC <key>=<value>" in this PB's Custom Data (replace the line, or add it).
void SetCfgLine(string key, string value)
{
    string want = ("dhc" + key).Replace(" ", "").ToLower();
    var lines = new List<string>(Me.CustomData.Replace("\r", "").Split('\n'));
    int lim = lines.Count;
    for (int i = 0; i < lines.Count; i++)
        if (lines[i].Trim().ToLower().StartsWith("[drone defaults")) { lim = i; break; }
    string line = "DHC " + key + "=" + value;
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

// Combat setup for the AI blocks, applied at launch just before the AI takes over.
// Only touches what differs; pattern / priority only when set (DHC AI Pattern= / DHC AI Priority=).
void ApplyAiProfile()
{
    if (!cfgAiSetup) { aiReport = ""; return; }
    var notes = new List<string>();
    foreach (var b in aiBlocks)
    {
        if (b.Closed || !b.IsFunctional) continue;
        var fm = b as IMyFlightMovementBlock;
        if (fm != null)
        {
            if (Math.Abs(fm.SpeedLimit - cfgAiSpeed) > 0.5) fm.SpeedLimit = (float)cfgAiSpeed;
            if (fm.PrecisionMode != cfgAiPrecision) fm.PrecisionMode = cfgAiPrecision;
            if (fm.CollisionAvoidance != cfgAiAvoid) fm.CollisionAvoidance = cfgAiAvoid;
            continue;
        }
        var oc = b as IMyOffensiveCombatBlock;
        if (oc == null) continue;
        if (oc.GetProperty("OffensiveCombatIntercept_OverrideCollisionAvoidance") != null)
            oc.SetValueBool("OffensiveCombatIntercept_OverrideCollisionAvoidance", cfgAiOverride);
        if (oc.UpdateTargetInterval != cfgAiScan) oc.UpdateTargetInterval = cfgAiScan;
        string pr = Norm(cfgAiPriority);
        if (pr == "closest") oc.TargetPriority = OffensiveCombatTargetPriority.Closest;
        else if (pr == "largest") oc.TargetPriority = OffensiveCombatTargetPriority.Largest;
        else if (pr == "smallest") oc.TargetPriority = OffensiveCombatTargetPriority.Smallest;
        else if (pr != "") notes.Add("AI Priority '" + cfgAiPriority + "'? use Closest/Largest/Smallest");
        if (cfgAiPattern != "")
        {
            var ids = new List<long>();
            oc.GetAttackPatternIds(ids);
            var names = new List<string>();
            long pick = -1;
            foreach (var id in ids)
            {
                IMyAttackPatternComponent comp;
                if (!oc.TryGetSelectedAttackPattern(id, out comp)) continue;
                string n = comp.AttackPatternName.ToString();
                names.Add(n);
                if (pick < 0 && Norm(n).Contains(Norm(cfgAiPattern))) pick = id;
            }
            if (pick >= 0) { if (oc.SelectedAttackPattern != pick) oc.SelectedAttackPattern = pick; }
            else notes.Add("AI Pattern '" + cfgAiPattern + "' not found. Have: " + string.Join(", ", names));
        }
    }
    aiReport = "AI set: " + cfgAiSpeed.ToString("0") + " m/s, scan " + cfgAiScan + "s"
             + (cfgAiPattern != "" ? ", " + cfgAiPattern : "") + (cfgAiPriority != "" ? ", " + cfgAiPriority : "")
             + (notes.Count > 0 ? "\n  WARN: " + string.Join("\n  WARN: ", notes) : "");
    lastMsg = aiReport.Split('\n')[0];
}

// Handoff to the AI after launch: optional power-on by script, then the user's timer.
void Handoff()
{
    ApplyAiProfile();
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

// v3.35 antenna follows the leash. Drones only hear RECALL and the base beacon inside the base
// antenna's range, and the drone leash needs that beacon. So while drones are out, a base antenna
// shorter than DHC Leash ([Drone Defaults]) is raised to leash + 10%; it goes back to its normal
// range once every drone is docked or close in. One antenna is managed: the longest broadcasting one.
void AntennaTick()
{
    antInfo = "";
    double leash = Num(defaultsText, "Leash", 0, 0, 100000);
    GridTerminalSystem.GetBlocksOfType(baseAnts, a => a.IsSameConstructAs(Me) && a.IsFunctional && a.Enabled && a.EnableBroadcasting);
    IMyRadioAntenna mine = null, best = null;
    foreach (var a in baseAnts)
    {
        if (a.EntityId == antId) mine = a;
        if (best == null || a.Radius > best.Radius) best = a;
    }
    if (antId != 0 && mine == null) { antId = 0; antHandHold = false; Save(); }   // gone or switched off: nothing to restore

    // hand edit while raised: the player's value is the new normal range, no more raising this sortie
    if (mine != null && Math.Abs(mine.Radius - antSet) > 1)
    {
        Log("Antenna set by hand to " + Km(mine.Radius) + " - kept as its normal range");
        antId = 0; antHandHold = true; mine = null; Save();
    }

    float normal = mine != null ? antNormal : (best != null ? best.Radius : 0);
    double homeR = Math.Min(ANT_HOME, normal * 0.8), homeSq = homeR * homeR;
    Vector3D here = Me.GetPosition();
    bool anyOut = false;
    foreach (var r in roster)
        if (!r.lost && r.heard > 0 && r.st != "Docked" && Vector3D.DistanceSquared(r.pos, here) > homeSq)   // heard 0 = not since reload, no position yet { anyOut = true; break; }
    if (!anyOut) antHandHold = false;

    if (mine != null)
    {
        if (!anyOut || leash <= 0)
        {
            mine.Radius = antNormal;
            Log("Antenna back to " + Km(antNormal) + (anyOut ? " (leash off)" : " - drones home"));
            antId = 0; Save();
            return;
        }
        antInfo = "Antenna: " + Km(mine.Radius) + " for leash " + Km(leash) + " (normal " + Km(antNormal) + ")"
                  + (mine.Radius < leash ? " - CAPPED, below the leash" : "");
        return;
    }
    if (best == null || leash <= 0) return;
    if (best.Radius >= leash) { antInfo = "Antenna: " + Km(best.Radius) + " covers leash " + Km(leash); return; }
    if (!anyOut || antHandHold) { antInfo = "Antenna: " + Km(best.Radius) + " (raised to " + Km(leash * (1 + ANT_MARGIN)) + " while drones are out)"; return; }

    antNormal = best.Radius;
    best.Radius = (float)(leash * (1 + ANT_MARGIN));
    antSet = best.Radius;                 // the game caps it at the block's maximum
    antId = best.EntityId;
    Log("Antenna " + Km(antNormal) + " -> " + Km(antSet) + " for leash " + Km(leash) + (antSet < leash ? " (block maximum)" : ""));
    Save();
}

static string Km(double m) { return m >= 1000 ? (m / 1000).ToString("0.#") + " km" : m.ToString("0") + " m"; }

void HandleStat(MyIGCMessage msg)
{
    if (!(msg.Data is MyTuple<MyTuple<string, string, long, string, string, bool>, MyTuple<int, string, string, string>, MyTuple<Vector3D, double, long, Vector3D>>)) return;
    var d = (MyTuple<MyTuple<string, string, long, string, string, bool>, MyTuple<int, string, string, string>, MyTuple<Vector3D, double, long, Vector3D>>)msg.Data;
    var h = d.Item1;
    if (Norm(h.Item1) != Norm(hostName) || h.Item2 != cfgKey) return;

    RE e = null;
    foreach (var r in roster) if (r.id == h.Item3) { e = r; break; }
    bool isNew = e == null;
    if (isNew) { e = new RE(); e.id = h.Item3; e.joined = clock; roster.Add(e); }
    bool wasLost = e.lost, wasUnheard = e.addr == 0, wasUnmanaged = !e.managed;
    int oldLevel = e.level;

    e.addr = msg.Source; e.heard = clock; e.lost = false; e.managed = h.Item6;
    e.level = Math.Max(0, Math.Min(3, d.Item2.Item1)); e.st = d.Item2.Item2; e.why = d.Item2.Item3; e.ctype = d.Item2.Item4;
    e.pos = d.Item3.Item1; e.batt = d.Item3.Item2; e.ack = d.Item3.Item3; e.lift = d.Item3.Item4;
    if (e.ack > orderSeq) orderSeq = e.ack;
    string rName = h.Item4, rDock = h.Item5;

    if (!e.managed) { e.name = rName; e.dock = IsReservedWord(rDock) ? "" : rDock; }
    else if (isNew || wasLost || wasUnheard || wasUnmanaged)     // v3.29: joined by auto -> name from the base
    {
        // adopt what the drone says it is, as long as nobody else has it
        if (isNew || wasLost || e.name == "")
            e.name = rName != "" && !NameTaken(rName, e) ? rName : NextName(e);
        else if (NameTaken(e.name, e)) e.name = NextName(e);
        string want = isNew || wasLost ? rDock : (e.dock != "" ? e.dock : rDock);
        e.dock = !IsReservedWord(want) && DockIndex(want) >= 0 && !DockTaken(want, e) ? dockLabels[DockIndex(want)] : "";
        roster.RemoveAll(r => r != e && r.lost && Norm(r.name) == Norm(e.name));
        if (e.dock == "" && e.claim == "") e.dock = DockedPad(e) ?? "";                 // already parked on a free pad: that's its home
        if (e.dock == "" && e.claim == "" && e.level <= 1) e.dock = FreeDock(e) ?? "";
    }
    else if (!IsReservedWord(rDock) && Norm(rDock) != Norm(e.dock) && clock - e.lastAssign > 8)
    {
        // the drone reports a different dock than we gave it, and not just because it hasn't
        // caught up with our last assignment: someone changed its DHC Connect= by hand -> a move request
        string why = TryMove(e, rDock);
        if (why != "")
        {
            Log(e.name + ": can't move to " + rDock + " (" + why + ") - kept " + (e.dock == "" ? "reserve" : e.dock));
            e.note = "Can't move to " + rDock + ": " + why;
            e.lastAssign = -99;
        }
    }

    if (e.rank == 0 && e.st == "Docked" && OnOurDock(e)) { e.rank = ++dockSeq; Save(); }
    IGC.SendUnicastMessage(e.addr, TAG_RANK, e.rank > 0 ? e.rank : 100000 + roster.IndexOf(e));

    if (isNew) Log(e.name + " joined" + (e.managed ? (e.dock != "" ? " -> " + e.dock : " (reserve)") : " (hand-set " + rDock + ")"));
    else if (wasLost) Log(e.name + " is back");
    else if (oldLevel != e.level && !wasUnheard) Log(e.name + ": " + LEVEL[e.level] + (e.why != "" ? " - " + e.why : ""));

    if (e.managed && (rName != e.name || Norm(rDock) != Norm(e.dock == "" ? "reserve" : e.dock))) SendAssign(e);
}

// "DHC Connect=All" (or Any): give each such connector a unique dock name and write it back,
// so names never shift. Numbered in block-grid order, skipping names already used.
static bool IsPoolWord(string s) { string n = Norm(s); return n == "all" || n == "any"; }

void NamePoolDocks(List<IMyShipConnector> cons)
{
    var pool = new List<IMyShipConnector>();
    var used = new HashSet<string>();
    foreach (var c in cons)
    {
        string l = Cfg(c.CustomData, "Connect");
        if (l == "") continue;
        if (IsPoolWord(l)) pool.Add(c); else used.Add(Norm(l));
    }
    // chargers: number a plain "Charging" once there's a 2nd charger, and renumber a copied Charging_N
    var chg = new List<IMyShipConnector>();
    var seen = new HashSet<string>();
    int chargers = 0;
    foreach (var c in cons)
    {
        string l = Norm(Cfg(c.CustomData, "Connect"));
        if (l != "charging" && !l.StartsWith("charging_")) continue;
        chargers++;
        if (l == "charging" || !seen.Add(l)) chg.Add(c);
    }
    if (chargers > 1) pool.AddRange(chg);
    if (pool.Count == 0) return;
    pool.Sort((a, b) =>
    {
        if (a.Position.X != b.Position.X) return a.Position.X - b.Position.X;
        if (a.Position.Y != b.Position.Y) return a.Position.Y - b.Position.Y;
        return a.Position.Z - b.Position.Z;
    });
    int n = 1, cn = 1;
    foreach (var c in pool)
    {
        bool ch = Norm(Cfg(c.CustomData, "Connect")).StartsWith("charging");
        string nm;
        do { nm = ch ? "Charging_" + cn++ : FormatPattern(cfgDockPattern, n++); } while (used.Contains(Norm(nm)));
        used.Add(Norm(nm));
        SetBlockCfg(c, "Connect", nm);
        Log(c.CustomName + ": DHC Connect -> " + nm);
    }
}

// one of our own blocks right in front of side a of this pad (a = unit vector along a block axis)
bool Blocked(IMyShipConnector c, Vector3D a)
{
    var g = c.CubeGrid;
    double ext = Math.Abs(Vector3D.Dot(g.GridIntegerToWorld(c.Max) - g.GridIntegerToWorld(c.Min), a));
    return g.CubeExists(g.WorldToGridInteger(c.GetPosition() + a * (ext / 2 + g.GridSize)));
}

void DelBlockCfg(IMyTerminalBlock b, string key)
{
    string want = ("dhc" + key).ToLower();
    var keep = new List<string>();
    foreach (var l in b.CustomData.Replace("\r", "").Split('\n'))
    {
        int eq = l.IndexOf('=');
        if (eq < 0 || l.Substring(0, eq).Replace(" ", "").ToLower() != want) keep.Add(l);
    }
    b.CustomData = string.Join("\n", keep);
}

void SetBlockCfg(IMyTerminalBlock b, string key, string value)
{
    string want = ("dhc" + key).Replace(" ", "").ToLower();
    var lines = new List<string>(b.CustomData.Replace("\r", "").Split('\n'));
    string line = "DHC " + key + "=" + value;
    for (int i = 0; i < lines.Count; i++)
    {
        int eq = lines[i].IndexOf('=');
        if (eq >= 0 && lines[i].Substring(0, eq).Replace(" ", "").ToLower() == want) { lines[i] = line; b.CustomData = string.Join("\n", lines); return; }
    }
    if (lines.Count == 1 && lines[0].Trim() == "") lines[0] = line; else lines.Add(line);
    b.CustomData = string.Join("\n", lines);
}

static int DirIndex(string s)
{
    string n = Norm(s);
    for (int i = 0; i < 6; i++) if (n == DIRN[i].ToLower()) return i;
    return -1;
}

// "Up" that goes with a dock face: the block's Up, or its Forward when the face is Up/Down.
// Base and drone both use this rule, so they agree on the dock frame.
static Vector3D FaceUp(Vector3D face, MatrixD b)
{
    Vector3D u = Math.Abs(Vector3D.Dot(face, b.Up)) < 0.5 ? b.Up : b.Forward;
    return Vector3D.Normalize(u - face * Vector3D.Dot(u, face));
}

// Drone side, while docked: the dock frame = face toward us (opposite of our connector), FaceUp rule.
MatrixD FaceFrame(IMyShipConnector other)
{
    Vector3D f = -conn.WorldMatrix.Forward;
    return MatrixD.CreateWorld(other.GetPosition(), f, FaceUp(f, other.WorldMatrix));
}

static bool IsReservedWord(string d) { string n = Norm(d); return n == "" || n == "auto" || n == "reserve"; }

// Forgiving lookup for hand-typed names: "Dock 13", "dock13" or just "13" all find Dock_13.
int DockIndex(string label)
{
    string k = Norm(label);
    int i = dockNames.IndexOf(k), num, x, hit = -1, hits = 0;
    if (i >= 0) return i;
    k = k.Replace("_", "").Replace("-", "");
    bool isNum = int.TryParse(k, out num);
    for (i = 0; i < dockNames.Count; i++)
    {
        string d = dockNames[i].Replace("_", "").Replace("-", "");
        if (d == k) return i;
        int t = d.Length;
        while (t > 0 && char.IsDigit(d[t - 1])) t--;
        if (isNum && int.TryParse(d.Substring(t), out x) && x == num) { hit = i; hits++; }
    }
    return hits == 1 ? hit : -1;
}

bool NameTaken(string name, RE except)
{
    foreach (var r in roster) if (r != except && !r.lost && Norm(r.name) == Norm(name)) return true;
    return false;
}

bool DockTaken(string dock, RE except)
{
    foreach (var r in roster)
        if (r != except && !r.lost && r.level != 3 && (Norm(r.dock) == Norm(dock) && r.dock != "" || Norm(r.claim) == Norm(dock) && r.claim != "")) return true;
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

string FormatName(int n) { return FormatPattern(cfgNamePattern, n); }

static string FormatPattern(string p, int n)
{
    int a = p.IndexOf('#');
    if (a < 0) return p + n;
    int b = a;
    while (b < p.Length && p[b] == '#') b++;
    return p.Substring(0, a) + n.ToString().PadLeft(b - a, '0') + p.Substring(b);
}

// Re-send a pending PUSH every 2 s until each drone has had it 3 times (ASSIGN is idempotent).
void PushTick()
{
    foreach (var e in roster)
    {
        if (e.pushLeft <= 0 || e.addr == 0 || e.lost) continue;
        if (clock - e.lastAssign < 2) continue;
        SendAssign(e);
        e.pushLeft--;
        if (e.pushLeft == 0) e.pushForce = false;
    }
}

void SendAssign(RE e)
{
    if (e.addr == 0 || clock - e.lastAssign < 2) return;
    e.lastAssign = clock;
    IGC.SendUnicastMessage(e.addr, TAG_ASSIGN,
        new MyTuple<string, string, string, string, string>(hostName, cfgKey, e.name, e.dock,
            (e.pushForce ? FORCE_MARK + "\n" : "") + defaultsText + "\n!" + e.note));
    e.note = "";
}

// Every 2 s: mark silent drones LOST, release docks of LOST / nonfunctional drones,
// then hand free docks to READY reserves, most battery first.
void Allocate()
{
    foreach (var e in roster)
    {
        if (e.lost) continue;
        if (clock - e.heard > cfgLease)
        {
            e.lost = true;
            Log(e.name + " LOST (silent " + (cfgLease / 60).ToString("0.#") + " min)" + (e.dock != "" ? " - " + e.dock + " released" : ""));
            if (e.managed) { e.dock = ""; e.claim = ""; }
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

    // v3.26: NOT READY drones (level 1: never docked, no ammo, no power yet) get a dock too - docking is how
    // they become ready. Damaged / nonfunctional (level 2-3) still wait.
    var wait = roster.FindAll(r => !r.lost && r.managed && r.dock == "" && r.claim == "" && (r.level <= 1 || DockedPad(r) != null) && r.addr != 0);
    wait.Sort((x, y) => x.batt != y.batt ? y.batt.CompareTo(x.batt) : x.joined.CompareTo(y.joined));
    foreach (var e in wait)
    {
        string d = DockedPad(e) ?? FreeDock(e);
        if (d == null) continue;                              // another drone may still fit something
        e.dock = d; e.lastAssign = -99;
        Log(e.name + " assigned " + d);
        SendAssign(e);
    }
}

// A broken or missing dock sends its drone to parking; a repaired or rebuilt one takes it back.
// A drone left holding near the base with its own dock empty is called in again, one at a time.
void CheckDocks()
{
    foreach (var e in roster)
    {
        if (e.lost || !e.managed) continue;
        if (e.claim != "")
        {
            int k = dockNames.IndexOf(Norm(e.claim));
            if (k < 0 || !docks[k].IsWorking || e.level == 3) continue;
            e.dock = dockLabels[k]; e.claim = ""; e.visit = ""; e.lastAssign = -99;
            Log(e.dock + " works again - " + e.name + " takes it back");
            SendAssign(e);
            continue;
        }
        if (e.dock == "") continue;
        int i = dockNames.IndexOf(Norm(e.dock));
        if (i >= 0 && (docks[i].IsWorking || docks[i].Status == MyShipConnectorStatus.Connected)) { e.broken = -1; continue; }
        if (e.broken < 0) { e.broken = clock; continue; }
        if (clock - e.broken < 10) continue;                  // a short power cut is not a lost dock
        e.claim = e.dock; e.dock = ""; e.broken = -1; e.lastAssign = -99;
        Log(e.claim + " broken or missing - " + e.name + " waits at parking");
        SendAssign(e);
    }

    var sphere = Me.CubeGrid.WorldVolume;
    foreach (var e in roster)
    {
        if (e.lost || e.dock == "" || e.st != "Holding" || clock - e.heard > 15 || clock - e.nudged < 60 || e.level >= 2) continue;
        int i = dockNames.IndexOf(Norm(e.dock));
        if (i < 0 || !docks[i].IsWorking || docks[i].Status == MyShipConnectorStatus.Connected) continue;
        if (Vector3D.Distance(e.pos, sphere.Center) - sphere.Radius > cfgRing) continue;
        Vector3D at = docks[i].GetPosition();
        double near = dockApproach[i] + 20;
        if (roster.Exists(r => r != e && !r.lost && clock - r.heard < 15 && r.st != "Docked" && r.st != "Holding" && r.st != "Abort"
                               && Vector3D.Distance(r.pos, at) < near)) continue;
        e.nudged = clock;
        Log(e.dock + " empty - calling " + e.name + " in");
        IssueOrder("HOME", e.name);
        break;                                                // one call per check
    }
}

// Reserves take turns on the Charging connectors: the emptiest one waiting gets a free charger,
// the fullest one docked gives its charger up; everyone else waits at the parking point.
void Rotate()
{
    var chg = new List<int>();
    for (int i = 0; i < docks.Count; i++)
        if (!docks[i].Closed && docks[i].IsWorking && dockNames[i].StartsWith("charging") && dockConf[i] != 2) chg.Add(i);
    var res = new List<RE>();
    foreach (var e in roster)
    {
        bool use = !e.lost && e.managed && e.dock == "" && e.level < 3 && e.st != "Out";
        if (!use) { e.visit = ""; e.slot = -1; e.since = -1; }
        else if (e.addr != 0 && clock - e.heard < 15) res.Add(e);
    }
    if (attackOn || (chg.Count == 0 && cfgPark == "")) return;

    // who is really on a charger
    bool leavingNow = false;
    foreach (var e in res)
    {
        var pb = GridTerminalSystem.GetBlockWithId(e.id) as IMyProgrammableBlock;
        int on = -1;
        if (pb != null)
            foreach (int i in chg)
                if (docks[i].Status == MyShipConnectorStatus.Connected && docks[i].OtherConnector != null
                    && docks[i].OtherConnector.CubeGrid == pb.CubeGrid) { on = i; break; }
        if (clock - e.leaveT < 30) { if (on >= 0) leavingNow = true; continue; }
        if (on >= 0)
        {
            if (e.since < 0 || Norm(e.visit) != dockNames[on]) { e.visit = dockLabels[on]; e.since = clock; }
            e.visitT = clock;
        }
        else
        {
            e.since = -1;
            if (e.visit != "" && (!chg.Exists(i => dockNames[i] == Norm(e.visit)) || clock - e.visitT > 300)) e.visit = "";
        }
    }

    // free chargers go to the emptiest waiting drone that fits
    bool anyFree = false;
    foreach (int i in chg)
    {
        if (docks[i].Status == MyShipConnectorStatus.Connected || res.Exists(r => Norm(r.visit) == dockNames[i])) continue;
        anyFree = true;
        var w = Emptiest(res, i);
        if (w == null) continue;
        w.visit = dockLabels[i]; w.visitT = clock; w.lastVisit = -99;
        Log(w.name + " -> " + w.visit + " (charge " + Pct(w) + "%)");
    }

    // all chargers taken: the fullest docked drone makes room (one at a time)
    if (!anyFree && !leavingNow)
        foreach (int i in chg)
        {
            var on = res.Find(r => Norm(r.visit) == dockNames[i] && r.since >= 0);
            var w = Emptiest(res, i);
            if (on == null || w == null || clock - on.since < cfgChargeStay) continue;
            if (res.Exists(r => r.since >= 0 && r.batt > on.batt && clock - r.since >= cfgChargeStay)) continue;
            if ((Pct(on) < cfgChargeLeave && Pct(w) >= cfgChargeMin) || Pct(on) - Pct(w) < cfgChargeGap) continue;
            Log(on.name + " leaves " + on.visit + " (" + Pct(on) + "%) for " + w.name + " (" + Pct(w) + "%)");
            on.visit = ""; on.since = -1; on.leaveT = clock; on.lastVisit = -99;
            break;
        }

    foreach (var e in res) if (e.visit != "") e.slot = -1;
    foreach (var e in res)
    {
        if (e.visit == "" && e.slot < 0)
        {
            int n = 0;
            while (roster.Exists(r => r != e && r.slot == n)) n++;
            e.slot = n;
        }
        if (clock - e.lastVisit < 4) continue;
        e.lastVisit = clock;
        IGC.SendUnicastMessage(e.addr, TAG_VISIT,
            new MyTuple<string, string, string, Vector3D>(hostName, cfgKey, e.visit, ParkPoint(Math.Max(0, e.slot))));
    }
}

static int Pct(RE e) { return e.batt < 0 ? 100 : (int)(e.batt * 100); }

RE Emptiest(List<RE> res, int dock)
{
    string cls = DockClass(dock);
    RE best = null;
    foreach (var r in res)
    {
        if (r.visit != "" || clock - r.leaveT < 30 || (r.claim != "" && Pct(r) >= cfgChargeMin)) continue;
        double lift = cls == "Up" ? r.lift.X : cls == "Down" ? r.lift.Z : r.lift.Y;
        if (lift < 1.2) continue;
        if (best == null || Pct(r) < Pct(best)) best = r;
    }
    return best;
}

// DHC Park= "GPS:name:x:y:z:" or offsets from this PB, e.g. "Up 200, Forward 100". Unset = Up 200.
// Drones are laid out in rows of five around that point.
Vector3D ParkPoint(int slot)
{
    MatrixD m = Me.WorldMatrix;
    Vector3D up = baseUpKnown ? baseUp : m.Up;
    Vector3D fwd = Math.Abs(Vector3D.Dot(m.Forward, up)) < 0.7 ? m.Forward : m.Up;
    fwd = Vector3D.Normalize(fwd - up * Vector3D.Dot(fwd, up));
    Vector3D right = Vector3D.Cross(fwd, up);
    Vector3D p = m.Translation;
    var g = cfgPark.Split(':');
    double x, y, z;
    if (g.Length >= 5 && Norm(g[0]) == "gps" && double.TryParse(g[2], out x) && double.TryParse(g[3], out y) && double.TryParse(g[4], out z))
        p = new Vector3D(x, y, z);
    else
    {
        bool any = false;
        foreach (var part in cfgPark.Split(','))
        {
            var w = part.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            double d;
            if (w.Length < 2 || !double.TryParse(w[1], out d)) continue;
            string k = w[0].ToLower();
            Vector3D v = k == "up" ? up : k == "down" ? -up : k == "forward" ? fwd : k == "back" ? -fwd
                       : k == "right" ? right : k == "left" ? -right : Vector3D.Zero;
            p += v * d; any |= v != Vector3D.Zero;
        }
        if (!any) p += up * 200;
    }
    int col = slot % 5;
    double side = (col + 1) / 2 * (col % 2 == 1 ? 1 : -1);
    return p + right * (side * cfgParkSpacing) + fwd * (slot / 5 * cfgParkSpacing);
}

// Pad class from its facing, relative to the base's "up": Up / Down / Side ("" = facing unknown)
string DockClass(int i)
{
    if (dockConf[i] == 2) return "";
    string pc = Cfg(docks[i].CustomData, "PadClass");
    if (pc != "") return Norm(pc) == "up" ? "Up" : Norm(pc) == "down" ? "Down" : Norm(pc) == "side" ? "Side" : pc;
    Vector3D f = docks[i].WorldMatrix.GetDirectionVector((Base6Directions.Direction)dockFace[i]);
    double d = Vector3D.Dot(f, baseUp);
    return d > 0.7 ? "Up" : d < -0.7 ? "Down" : "Side";
}

static bool TypeFits(string ctype, string cls)
{
    string t = Norm(ctype);
    return t == "" || t == "any" || t == Norm(cls);
}

// A matching pad first. Then, once "up" is really known, any pad whose pose the drone can hold
// (no gravity: every pose). Not before: a docked belly / roof drone is what teaches "up".
string FreeDock(RE e)
{
    var idx = new List<int>();
    for (int i = 0; i < docks.Count; i++) idx.Add(i);
    idx.Sort((a, b) => NatCmp(dockNames[a], dockNames[b]));
    for (int pass = 0; pass < (baseUpKnown ? 2 : 1); pass++)
        foreach (int i in idx)
        {
            if (docks[i].Closed || !docks[i].IsWorking) continue;
            if (dockNames[i].StartsWith("charging")) continue;
            if (dockConf[i] == 2) continue;                                  // facing unknown: don't send anyone there
            string cls = DockClass(i);
            if (pass == 0 && !TypeFits(e.ctype, cls)) continue;
            if (pass == 1 && cls != "Up" && cls != "Side" && cls != "Down") continue;   // custom pad class
            double lift = cls == "Up" ? e.lift.X : cls == "Down" ? e.lift.Z : e.lift.Y;
            if (lift < 1.2) continue;                                        // can't hold that pose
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

// The free dock this drone is physically locked to right now (its PB is reachable while docked).
string DockedPad(RE e)
{
    var pb = GridTerminalSystem.GetBlockWithId(e.id) as IMyProgrammableBlock;
    if (pb == null) return null;
    for (int i = 0; i < docks.Count; i++)
    {
        var oc = docks[i].OtherConnector;
        if (docks[i].Status != MyShipConnectorStatus.Connected || oc == null || oc.CubeGrid != pb.CubeGrid) continue;
        if (DockTaken(dockLabels[i], e) || dockNames[i].StartsWith("charging")) return null;
        return dockLabels[i];
    }
    return null;
}

bool OnOurDock(RE e)
{
    var pb = GridTerminalSystem.GetBlockWithId(e.id) as IMyProgrammableBlock;
    if (pb == null) return false;
    foreach (var d in docks)
        if (d.Status == MyShipConnectorStatus.Connected && d.OtherConnector != null && d.OtherConnector.CubeGrid == pb.CubeGrid) return true;
    return false;
}

// Move a drone to another dock. Returns "" when done, else why not.
string TryMove(RE e, string dock)
{
    int di = DockIndex(dock);
    if (di < 0) return "no such dock";
    if (DockTaken(dockLabels[di], e)) return "taken";
    if (dockConf[di] == 2) return "facing unknown";
    if (dockNames[di].StartsWith("charging")) return "charging dock";
    if (e.level == 3) return "drone nonfunctional";
    Log(e.name + " moved " + (e.dock == "" ? "reserve" : e.dock) + " -> " + dockLabels[di]);
    e.dock = dockLabels[di];
    e.lastAssign = -99;
    SendAssign(e);
    return "";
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
    bool tick = clock - lastScroll >= 3;
    if (tick) lastScroll = clock;
    foreach (var b in baseDisplays)
    {
        if (b.Closed) continue;
        string kind = Norm(Cfg(b.CustomData, "Display"));
        int scr = (int)Num(b.CustomData, "Screen", 1, 1, 10);
        IMyTextSurface surf;
        if (b is IMyTextPanel) surf = (IMyTextSurface)b;
        else
        {
            var sp = (IMyTextSurfaceProvider)b;
            if (scr > sp.SurfaceCount) continue;
            surf = sp.GetSurface(scr - 1);
        }
        surf.ContentType = VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;
        surf.Font = "Monospace";
        List<string> lines;
        int pin = 0;                                         // header lines that never scroll
        if (kind.StartsWith("roster")) { lines = RosterLines(); pin = 2; kind = "ROSTER"; }
        else if (kind.StartsWith("diag") || kind.StartsWith("docks")) { lines = DiagLines(); kind = "DIAG"; }
        else if (kind.StartsWith("log")) { lines = new List<string>(logLines); lines.Reverse(); kind = "LOG"; }
        else { lines = new List<string> { "Unknown DHC Display=" + Cfg(b.CustomData, "Display"), "Use Roster, Diag or Log" }; kind = "?"; }

        // how many lines fit: measured from the screen, or DHC Lines= to override
        int fit = Cfg(b.CustomData, "Lines") != "" ? (int)Num(b.CustomData, "Lines", 15, 3, 200) : FitLines(surf);
        int room = Math.Max(1, fit - 1 - pin), body = Math.Max(0, lines.Count - pin);
        long key = b.EntityId * 10 + scr;
        int at;
        scrollAt.TryGetValue(key, out at);
        if (body <= room) at = 0;
        else if (tick) at = at >= body - room ? 0 : Math.Min(at + Math.Max(1, room / 3), body - room);
        scrollAt[key] = at;

        var sb = new StringBuilder();
        sb.AppendLine(hostName + " - " + kind + (body > room ? "  " + (at + 1) + "-" + Math.Min(body, at + room) + "/" + body : ""));
        for (int i = 0; i < pin && i < lines.Count; i++) sb.AppendLine(lines[i]);
        for (int i = pin + at; i < Math.Min(lines.Count, pin + at + room); i++) sb.AppendLine(lines[i]);
        surf.WriteText(sb.ToString());
    }
}

// lines of text that fit on this screen at its current font size
static int FitLines(IMyTextSurface s)
{
    var sz = s.MeasureStringInPixels(new StringBuilder("Xg"), s.Font, s.FontSize);
    if (sz.Y < 1) return 15;
    float h = s.SurfaceSize.Y * (1 - s.TextPadding / 50f);
    return Math.Max(3, (int)(h / sz.Y));
}

// Diag view: what's wrong first, then the state of everything, then recent events
List<string> DiagLines()
{
    var o = new List<string>();
    var iss = new List<string>();
    foreach (var w in hostWarn.Split('\n')) if (w.Trim() != "") iss.Add(w.Replace("WARNING: ", ""));
    foreach (var w in hWarn.Split('\n')) if (w.Trim() != "") iss.Add(w);
    if (!baseUpKnown) iss.Add("Up is assumed (" + baseUpSrc + ") - DHC PadClass=Up on a standard connector facing up, or DHC BaseUp=");
    if (velSource.StartsWith("Estimated")) iss.Add("Moving base without Remote Control - docking less precise");
    foreach (var r in roster)
    {
        if (r.lost) { iss.Add(r.name + ": LOST"); continue; }
        if (r.level != 0) iss.Add(r.name + ": " + LEVEL[r.level] + (r.why != "" ? " - " + r.why : ""));
        if (r.conflict) iss.Add(r.name + ": dock conflict on " + r.dock);
        if (r.dock != "" && DockIndex(r.dock) < 0) iss.Add(r.name + ": asks for dock '" + r.dock + "' - no dock by that name");
        if (NameTaken(r.name, r)) iss.Add(r.name + ": two drones use this name - give one a different DHC Name=");
        if (r.seq > r.ack && clock - r.seqTime < 120) iss.Add(r.name + ": hasn't confirmed " + (r.cmd == "LAUNCH" ? "ATTACK" : "RECALL") + " yet");
    }
    o.Add(iss.Count == 0 ? "No issues" : "ISSUES (" + iss.Count + ")");
    foreach (var i in iss) o.Add(" ! " + i);
    o.Add("");
    o.Add("Up: " + baseUpSrc + "   Velocity: " + velSource);
    if (hLines.Count > 0) foreach (var hl in hLines) o.Add(hl);
    else o.Add("Hangar / paths: no lights found (DHC Light=node on a block)");
    var dl = DockLines();
    for (int i = 1; i < dl.Count; i++) o.Add(dl[i]);
    foreach (var kv in typeFace) o.Add("Pad type " + kv.Key + ": face " + DIRN[kv.Value] + " (from " + typeFrom[kv.Key] + ")");
    var defs = defaultsText.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
    o.Add("Drone defaults: " + defs.Length + " line(s)");
    foreach (var d in defs) o.Add("   " + d);
    o.Add("Script: " + Runtime.LastRunTimeMs.ToString("0.00") + " ms  " + Runtime.CurrentInstructionCount + "/" + Runtime.MaxInstructionCount + " instr");
    o.Add("Recent:");
    for (int i = logLines.Count - 1; i >= 0 && i >= logLines.Count - 5; i--) o.Add("   " + logLines[i]);
    return o;
}

// =====================================================================
// HANGAR + LIGHT PATHS (v3.37, base side) - measures and routes only. Drones do not fly these yet.
// Lights: any block on this grid with "DHC Light=node | node in | node out | path" in its Custom Data.
// Remembered by grid cell, so a destroyed light keeps its place in the route until FORGETLIGHTS.
// =====================================================================
class HLight { public Vector3I cell; public string kind = ""; public bool present; }
class HLink { public int u, v; public double metres; public double width; }   // width: narrowest clear width (m); -1 = no wall within 40 blocks; -2 = dock link
class HPair { public bool dock; public int u, v; }                            // light-light (u,v = light indices) or dock-light (u = dock index, v = light)

List<HLight> hLights = new List<HLight>();
List<HLink> hLinks = new List<HLink>();
List<HPair> hJob = new List<HPair>();
int hJobTotal = 0;
List<string> hLines = new List<string>();     // what Diag shows for the hangar and paths
List<double> hCeil = new List<double>();      // per dock: metres of free air above the pad, -1 = none within 60 blocks
string hSig = "", hWarn = "";
bool hangarOn = false;

static string LightKind(string raw)
{
    string n = string.Join(" ", (raw ?? "").ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
    return (n == "node" || n == "node in" || n == "node out" || n == "path") ? n : null;
}

HLight FindLight(Vector3I c)
{
    foreach (var h in hLights) if (h.cell.X == c.X && h.cell.Y == c.Y && h.cell.Z == c.Z) return h;
    return null;
}

static Vector3D CellPos(Vector3I c, float gs) { return new Vector3D(c.X * gs, c.Y * gs, c.Z * gs); }

static Vector3I RoundCell(Vector3D p, float gs)
{
    return new Vector3I((int)Math.Round(p.X / gs), (int)Math.Round(p.Y / gs), (int)Math.Round(p.Z / gs));
}

// Half-cell steps along a..b; any block in between means the line is not clear.
// Centreline only for now: the tube is not yet widened to the biggest drone.
bool LineClear(Vector3D a, Vector3D b, IMyCubeGrid g, float gs)
{
    double len = (b - a).Length();
    int steps = Math.Max(1, (int)Math.Ceiling(len / (gs * 0.5)));
    for (int k = 1; k < steps; k++)
    {
        Vector3D p = a + (b - a) * ((double)k / steps);
        if (g.CubeExists(RoundCell(p, gs))) return false;
    }
    return true;
}

// Narrowest clear width of a leg, sampled every block. Walks sideways on the grid axis most
// perpendicular to the leg (grid Y preferred, so horizontal legs measure their side walls).
double LegWidth(Vector3D a, Vector3D b, IMyCubeGrid g, float gs)
{
    Vector3D d = b - a;
    double len = d.Length();
    if (len < 1e-6) return -1;
    d /= len;
    Vector3D perp = Vector3D.Cross(d, Vector3D.UnitY);
    if (perp.LengthSquared() < 0.1) perp = Vector3D.Cross(d, Vector3D.UnitX);
    int axis = 0;
    if (Math.Abs(perp.Y) >= Math.Abs(perp.X) && Math.Abs(perp.Y) >= Math.Abs(perp.Z)) axis = 1;
    else if (Math.Abs(perp.Z) >= Math.Abs(perp.X)) axis = 2;
    double best = -1;
    int samples = Math.Max(1, (int)Math.Ceiling(len / gs));
    for (int s = 0; s <= samples; s++)
    {
        Vector3I c = RoundCell(a + (b - a) * ((double)s / samples), gs);
        int[] sides = new int[2];
        bool capped = false;
        for (int sg = 0; sg < 2; sg++)
        {
            int dir = sg == 0 ? 1 : -1, k = 1;
            for (; k <= 40; k++)
            {
                Vector3I p = c;
                if (axis == 0) p.X += dir * k; else if (axis == 1) p.Y += dir * k; else p.Z += dir * k;
                if (g.CubeExists(p)) break;
            }
            if (k > 40) capped = true;
            sides[sg] = k - 1;
        }
        if (capped) continue;                     // no wall within 40 blocks on one side: this sample proves nothing
        double w = (sides[0] + sides[1] + 1) * gs;
        if (best < 0 || w < best) best = w;
    }
    return best;
}

// Metres of free air above a dock, walking straight out of its face. -1 = no block within 60 cells.
double CeilingAbove(IMyShipConnector c, int i)
{
    var g = Me.CubeGrid;
    float gs = g.GridSize;
    Vector3D w = (i >= 0 && i < dockFace.Count) ? c.WorldMatrix.GetDirectionVector((Base6Directions.Direction)dockFace[i]) : c.WorldMatrix.Forward;
    Vector3D gd = Vector3D.TransformNormal(w, MatrixD.Transpose(g.WorldMatrix));
    Vector3I step = new Vector3I(0, 0, 0);
    double ax = Math.Abs(gd.X), ay = Math.Abs(gd.Y), az = Math.Abs(gd.Z);
    if (ax >= ay && ax >= az) step.X = gd.X >= 0 ? 1 : -1;
    else if (ay >= az) step.Y = gd.Y >= 0 ? 1 : -1;
    else step.Z = gd.Z >= 0 ? 1 : -1;
    for (int k = 1; k <= 60; k++)
    {
        var p = new Vector3I(c.Position.X + step.X * k, c.Position.Y + step.Y * k, c.Position.Z + step.Z * k);
        if (g.CubeExists(p)) return (k - 1) * gs;
    }
    return -1;
}

// Called from the 5 s timer on a homebase. Re-reads the lights, updates memory, and starts a route scan when anything moved.
void ScanLights()
{
    hWarn = "";
    hangarOn = Flag(MainSection(Me.CustomData), "Hangar", false);
    var blocks = new List<IMyTerminalBlock>();
    GridTerminalSystem.GetBlocksOfType(blocks, b => Cfg(b.CustomData, "Light") != "");
    foreach (var h in hLights) h.present = false;
    foreach (var b in blocks)
    {
        string raw = Cfg(b.CustomData, "Light");
        if (b.CubeGrid != Me.CubeGrid) { hWarn += "light '" + b.CustomName + "' is on another grid - not used\n"; continue; }
        string kind = LightKind(raw);
        if (kind == null) { hWarn += "light '" + b.CustomName + "': unknown DHC Light=" + raw + " (node, node in, node out, path)\n"; continue; }
        HLight h = FindLight(b.Position);
        if (h == null) { h = new HLight { cell = b.Position }; hLights.Add(h); }
        h.kind = kind; h.present = true;
    }
    if (hangarOn && !hLights.Exists(h => h.kind.StartsWith("node") && h.present))
        hWarn += "DHC Hangar=yes but no present node light (DHC Light=node / node in / node out)\n";

    var sb = new StringBuilder();
    foreach (var h in hLights) sb.Append(h.cell.X + "," + h.cell.Y + "," + h.cell.Z + ":" + h.kind + ":" + (h.present ? "1" : "0") + ";");
    foreach (var c in docks) sb.Append("D" + c.Position.X + "," + c.Position.Y + "," + c.Position.Z + ";");
    string sig = sb.ToString();
    if (sig != hSig)
    {
        hSig = sig;
        Save();
        QueueRouteScan();
    }
}

// Queue: each light to its K nearest lights, and each dock to its K nearest lights.
void QueueRouteScan()
{
    hJob.Clear(); hLinks.Clear();
    int n = hLights.Count;
    float gs = Me.CubeGrid.GridSize;
    const int K = 6;
    var seen = new HashSet<string>();
    for (int i = 0; i < n; i++)
    {
        var near = new List<int>();
        for (int j = 0; j < n; j++) if (j != i) near.Add(j);
        Vector3D pi = CellPos(hLights[i].cell, gs);
        near.Sort((x, y) => (CellPos(hLights[x].cell, gs) - pi).LengthSquared().CompareTo((CellPos(hLights[y].cell, gs) - pi).LengthSquared()));
        for (int k = 0; k < Math.Min(K, near.Count); k++)
        {
            int lo = Math.Min(i, near[k]), hi = Math.Max(i, near[k]);
            if (seen.Add(lo + "-" + hi)) hJob.Add(new HPair { dock = false, u = lo, v = hi });
        }
    }
    for (int d = 0; d < docks.Count; d++)
    {
        Vector3D dp = CellPos(docks[d].Position, gs);
        var near = new List<int>();
        for (int j = 0; j < n; j++) near.Add(j);
        near.Sort((x, y) => (CellPos(hLights[x].cell, gs) - dp).LengthSquared().CompareTo((CellPos(hLights[y].cell, gs) - dp).LengthSquared()));
        for (int k = 0; k < Math.Min(K, near.Count); k++) hJob.Add(new HPair { dock = true, u = d, v = near[k] });
    }
    hJobTotal = hJob.Count;
    if (hJob.Count == 0) FinishRoutes();
}

// One pair per tick, so the scan never reaches the instruction limit.
void RunRouteJob()
{
    if (hJob.Count == 0) return;
    var p = hJob[0];
    hJob.RemoveAt(0);
    var g = Me.CubeGrid;
    float gs = g.GridSize;
    int n = hLights.Count;
    if (p.dock)
    {
        Vector3D a = CellPos(docks[p.u].Position, gs), b = CellPos(hLights[p.v].cell, gs);
        if (LineClear(a, b, g, gs))
            hLinks.Add(new HLink { u = n + p.u, v = p.v, metres = (b - a).Length(), width = -2 });
    }
    else
    {
        Vector3D a = CellPos(hLights[p.u].cell, gs), b = CellPos(hLights[p.v].cell, gs);
        if (LineClear(a, b, g, gs))
            hLinks.Add(new HLink { u = p.u, v = p.v, metres = (b - a).Length(), width = LegWidth(a, b, g, gs) });
    }
    if (hJob.Count == 0) FinishRoutes();
}

// Shortest route from a dock node to a node light. mode 0 = home (inbound: "node", "node in"); 1 = launch ("node", "node out").
// Routes never pass through a dock. Returns the light indices in order, or null.
List<int> RouteFrom(int src, int mode, out double metres)
{
    metres = 0;
    int n = hLights.Count, total = n + docks.Count;
    var dist = new double[total];
    var prev = new int[total];
    var done = new bool[total];
    for (int i = 0; i < total; i++) { dist[i] = double.MaxValue; prev[i] = -1; }
    dist[src] = 0;
    for (int it = 0; it < total; it++)
    {
        int best = -1;
        for (int i = 0; i < total; i++)
            if (!done[i] && dist[i] < double.MaxValue && (best < 0 || dist[i] < dist[best])) best = i;
        if (best < 0) break;
        done[best] = true;
        foreach (var L in hLinks)
        {
            int other = -1;
            if (L.u == best) other = L.v; else if (L.v == best) other = L.u;
            if (other < 0 || other >= n) continue;               // never route through a dock node
            double nd = dist[best] + L.metres;
            if (nd < dist[other]) { dist[other] = nd; prev[other] = best; }
        }
    }
    int tgt = -1;
    for (int i = 0; i < n; i++)
    {
        bool isTarget = hLights[i].kind == "node" || hLights[i].kind == (mode == 0 ? "node in" : "node out");
        if (isTarget && dist[i] < double.MaxValue && (tgt < 0 || dist[i] < dist[tgt])) tgt = i;
    }
    if (tgt < 0) return null;
    var path = new List<int>();
    for (int x = tgt; x >= 0 && x < n; x = prev[x]) path.Insert(0, x);
    metres = dist[tgt];
    return path;
}

// Everything Diag shows for the hangar: ceilings, routes, leg widths, missing lights.
void FinishRoutes()
{
    hLines.Clear();
    int n = hLights.Count;
    hCeil.Clear();
    for (int d = 0; d < docks.Count; d++) hCeil.Add(CeilingAbove(docks[d], d));

    int present = hLights.FindAll(h => h.present).Count;
    hLines.Add("Hangar: " + (hangarOn ? "ON (DHC Hangar=yes)" : "off (set DHC Hangar=yes on this PB)"));
    hLines.Add("Lights: " + n + " remembered, " + present + " present");
    foreach (var h in hLights) if (!h.present) hLines.Add("  light at " + h.cell.X + "," + h.cell.Y + "," + h.cell.Z + " (" + h.kind + ") missing - route uses memory");
    for (int d = 0; d < docks.Count; d++)
    {
        string line = dockLabels[d] + ": ";
        line += hCeil[d] < 0 ? "no ceiling within 60 blocks" + (hangarOn ? " (low-hangar mode)" : "") : "ceiling " + hCeil[d].ToString("0.0") + " m above the pad";
        hLines.Add(line);
        double m;
        var home = RouteFrom(n + d, 0, out m);
        hLines.Add("   home: " + (home == null ? "no route to a node in" : home.Count + " light(s), " + m.ToString("0.0") + " m to node in/node"));
        var launch = RouteFrom(n + d, 1, out m);
        hLines.Add("   launch: " + (launch == null ? "no route to a node out" : launch.Count + " light(s), " + m.ToString("0.0") + " m to node out/node"));
    }
    int shown = 0;
    foreach (var L in hLinks)
    {
        if (L.width == -2 || shown >= 12) continue;
        shown++;
        hLines.Add("leg " + L.u + "-" + L.v + ": " + L.metres.ToString("0.0") + " m, " + (L.width < 0 ? "no wall within 40 blocks" : "narrowest " + L.width.ToString("0.0") + " m"));
    }
    hLines.Add("route scan done");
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
        o.Add(Pad(e.name, 10) + " " + Pad(e.dock != "" ? e.dock : e.lost ? "-" : e.visit != "" ? "charge" : "reserve", 8) + " " + Pad(lvl, 15) + " "
              + Pad(e.lost ? "" : e.st, 10) + " " + bat);
        double ago = clock - e.heard;
        if (e.visit != "") o.Add("   " + (e.since >= 0 ? "on " : "going to ") + e.visit);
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

// Pad class as a word (LCD fonts have no arrows): Up / Down / Side; "?" after = guessed, "?" alone = unknown
string DockWord(int i)
{
    return dockConf[i] == 2 ? "?" : DockClass(i) + (dockConf[i] == 1 ? "?" : "");
}

// Docks LCD: the full detail (facing axis + where it came from, class, approach, owner, connector)
List<string> DockLines()
{
    var o = new List<string>();
    var idx = new List<int>();
    for (int i = 0; i < docks.Count; i++) idx.Add(i);
    idx.Sort((a, b) => NatCmp(dockNames[a], dockNames[b]));
    o.Add("Up: " + baseUpSrc);
    foreach (int i in idx)
    {
        if (docks[i].Closed) continue;
        string owner = dockNames[i].StartsWith("charging") ? "(charging)" : "free";
        foreach (var r in roster)
            if (!r.lost && Norm(r.dock != "" ? r.dock : r.visit) == dockNames[i]) { owner = r.name + (r.level == 3 ? "!" : ""); break; }
        o.Add(dockLabels[i] + "  " + owner + "  " + docks[i].Status);
        o.Add("   faces " + (dockConf[i] == 2 ? "?" : DIRN[dockFace[i]]) + " (" + dockFaceSrc[i] + ")"
              + (DockClass(i) != "" ? "  " + DockClass(i) + "-pad" : "")
              + "  " + (docks[i].Min == docks[i].Max ? "connector" : "pad block") + "  approach " + dockApproach[i].ToString("0") + " m"
              + (dockGroups[i] != "" ? "  group " + dockGroups[i] : ""));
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

// A homebase with no [Drone Defaults] header gets an empty one with commented examples, so the list is
// visible in Custom Data. The examples are "# ..." lines: drones skip them (no "DHC " prefix).
void EnsureDefaultsSection()
{
    if (Me.CustomData.ToLower().IndexOf("[drone defaults") >= 0) return;
    Me.CustomData = Me.CustomData.TrimEnd() + "\n\n[Drone Defaults]\n"
        + "# Lines here go to every drone that joins. Remove the # to use one:\n"
        + "# DHC Speed=60\n# DHC LaunchClear=30\n# DHC Leash=5000\n"
        + "# After editing: PUSH (fills blanks on drones) or PUSH FORCE (overwrites their values)\n";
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
    if (Runtime.UpdateFrequency == UpdateFrequency.Update1 && ++showCount < 10) { Echo(lastShown); return; }   // keep info text for DHC Diag
    showCount = 0;
    var sb = new StringBuilder();
    sb.AppendLine("DHC Home v3.37");

    if (!hostOn && !droneOn)
    {
        sb.AppendLine("No role set. Add to this PB's Custom Data:");
        sb.AppendLine(" Homebase:  DHC Homebase=<name>");
        sb.AppendLine("            + DHC Connect=<dock> on each dock connector");
        sb.AppendLine(" Drone:     DHC Homedest=<homebase name>");
        sb.AppendLine("            DHC Connect=<dock>");
    }

    if (hostOn)
    {
        sb.AppendLine("== HOMEBASE: " + hostName + " ==");
        if (attackOn) sb.AppendLine("ATTACK LATCH ON - launching drones as they become ready (RECALL clears)");
        sb.AppendLine("Key: " + (cfgKey == "" ? "none" : "set") + "   Velocity: " + velSource);
        sb.AppendLine("Docks: " + docks.Count + "   Up: " + baseUpSrc + (baseUpKnown ? "" : " - DHC PadClass=Up on a standard connector facing up"));
        for (int i = 0; i < docks.Count; i++)
            if (!docks[i].Closed)
            {
                string owner = "";
                foreach (var r in roster) if (!r.lost && r.dock != "" && Norm(r.dock) == dockNames[i]) { owner = " | " + r.name; break; }
                sb.AppendLine(Pad(dockLabels[i], 8) + " | " + Pad(docks[i].Status.ToString(), 11) + " | " + Pad(DockWord(i), 5)
                    + " | " + Pad(docks[i].Min == docks[i].Max ? "Connector" : "Pad", 9)
                    + " | " + dockApproach[i].ToString("0") + " m"
                    + (dockGroups[i] != "" ? " | group " + dockGroups[i] : "") + owner);
            }
        int crew = 0, res = 0, lost = 0, bad = 0;
        foreach (var r in roster) { if (r.lost) lost++; else { if (r.dock == "") res++; else crew++; if (r.level != 0) bad++; } }
        sb.AppendLine("Roster: " + crew + " docked crew, " + res + " reserve, " + lost + " lost" + (bad > 0 ? ", " + bad + " not ready/damaged" : ""));
        if (antInfo != "") sb.AppendLine(antInfo);
        sb.AppendLine("Status screens: " + baseDisplays.Count + (baseDisplays.Count == 0 ? " (DHC Display=Roster / Diag on an LCD)" : ""));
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
        sb.AppendLine("State: " + (IsReserve() && state == St.Idle ? "Reserve (idle)" : state.ToString())
            + (IsReserve() && visit != "" ? " - charger " + visit : ""));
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
        if (obC.Count > 0) sb.AppendLine("Asteroids known: " + obC.Count);
        if (trace.Count > 0 && (state == St.Abort || lastMsg.StartsWith("FAILED") || lastMsg.StartsWith("ABORT") || (Homing() && retries > 0)))
        {
            sb.AppendLine("Trace (last flight home):");
            foreach (var t in trace) sb.AppendLine(" " + t);
        }
    }

    if (warn != "") sb.AppendLine(warn);
    if (lastMsg != "") sb.AppendLine("Last: " + lastMsg);
    string s = sb.ToString();
    lastShown = s;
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
// DRONE TRAFFIC - boxes of other drones; wait, split up/down, or back up
// =====================================================================

void OwnBox(out Vector3D c, out Vector3D ax, out Vector3D ay, out Vector3D az)
{
    var g = rc.CubeGrid;
    MatrixD m = g.WorldMatrix;
    Vector3I lo = g.Min, hi = g.Max;
    c = (g.GridIntegerToWorld(lo) + g.GridIntegerToWorld(hi)) * 0.5;
    ax = m.Right * ((hi.X - lo.X + 1) * g.GridSize / 2);
    ay = m.Up * ((hi.Y - lo.Y + 1) * g.GridSize / 2);
    az = m.Backward * ((hi.Z - lo.Z + 1) * g.GridSize / 2);
}

// seconds since we came within DHC Ring of the base (0 = not there): the latest arrival gives way
double ArriveAge()
{
    bool near = haveBeacon && Vector3D.Distance(rc.GetPosition(), cSphere) - cRadius < cfgRing;
    if (!near) arrivedAt = -1; else if (arrivedAt < 0) arrivedAt = clock;
    return arrivedAt < 0 ? 0 : clock - arrivedAt;
}

void SendPeer()
{
    if (!cfgPeers || rc == null || rc.Closed || attached || IsDocked() || clock - lastPeerSend < 0.5) return;
    lastPeerSend = clock;
    Vector3D c, ax, ay, az;
    OwnBox(out c, out ax, out ay, out az);
    bool final = state == St.PreDock || state == St.Align || state == St.Creep;
    IGC.SendBroadcastMessage(TAG_PEER, new MyTuple<MyTuple<long, string, int, bool, double>, MyTuple<Vector3D, Vector3D, Vector3D>, MyTuple<Vector3D, Vector3D, Vector3D>>(
        new MyTuple<long, string, int, bool, double>(Me.EntityId, cfgKey, myRank, final, ArriveAge()),
        new MyTuple<Vector3D, Vector3D, Vector3D>(c, rc.GetShipVelocities().LinearVelocity, myPath),
        new MyTuple<Vector3D, Vector3D, Vector3D>(ax, ay, az)));
}

void HandlePeer(object data)
{
    if (!(data is MyTuple<MyTuple<long, string, int, bool, double>, MyTuple<Vector3D, Vector3D, Vector3D>, MyTuple<Vector3D, Vector3D, Vector3D>>)) return;
    var d = (MyTuple<MyTuple<long, string, int, bool, double>, MyTuple<Vector3D, Vector3D, Vector3D>, MyTuple<Vector3D, Vector3D, Vector3D>>)data;
    if (d.Item1.Item2 != cfgKey) return;
    Peer p = null;
    foreach (var q in peers) if (q.id == d.Item1.Item1) { p = q; break; }
    if (p == null) { p = new Peer(); p.id = d.Item1.Item1; peers.Add(p); }
    p.rank = d.Item1.Item3; p.final = d.Item1.Item4; p.age = d.Item1.Item5;
    p.c = d.Item2.Item1; p.v = d.Item2.Item2; p.path = d.Item2.Item3;
    p.ax = d.Item3.Item1; p.ay = d.Item3.Item2; p.az = d.Item3.Item3;
    p.heard = clock;
}

// common axes so every drone judges up / down the same way: gravity, else the base PB's up
void TrafficFrame(out Vector3D u, out Vector3D f, out Vector3D r)
{
    Vector3D g = rc.GetNaturalGravity() + rc.GetArtificialGravity();
    u = g.LengthSquared() > 0.25 ? -Vector3D.Normalize(g) : cRef.Up;
    f = cRef.Forward - u * Vector3D.Dot(cRef.Forward, u);
    if (f.LengthSquared() < 0.1) f = cRef.Right - u * Vector3D.Dot(cRef.Right, u);
    f = Vector3D.Normalize(f);
    r = Vector3D.Cross(f, u);
}

// half size of a (turned) box along axis n
static double Ext(Vector3D ax, Vector3D ay, Vector3D az, Vector3D n)
{
    return Math.Abs(Vector3D.Dot(ax, n)) + Math.Abs(Vector3D.Dot(ay, n)) + Math.Abs(Vector3D.Dot(az, n));
}

// does a point moving from 'o' by 'path' enter the box of half size h? (o relative to the box centre)
static bool Sweep(Vector3D o, Vector3D path, Vector3D h)
{
    double t0 = 0, t1 = 1;
    if (!Slab(o.X, path.X, h.X, ref t0, ref t1) || !Slab(o.Y, path.Y, h.Y, ref t0, ref t1) || !Slab(o.Z, path.Z, h.Z, ref t0, ref t1)) return false;
    // already touching at the start: only a problem if we'd get closer
    if (Math.Abs(o.X) < h.X && Math.Abs(o.Y) < h.Y && Math.Abs(o.Z) < h.Z) return Vector3D.Dot(path, o) < 0;
    return true;
}

static bool Slab(double o, double d, double h, ref double t0, ref double t1)
{
    if (Math.Abs(d) < 1e-9) return Math.Abs(o) < h;
    double a = (-h - o) / d, b = (h - o) / d;
    t0 = Math.Max(t0, Math.Min(a, b)); t1 = Math.Min(t1, Math.Max(a, b));
    return t0 <= t1;
}

static Vector3D Loc(Vector3D v, Vector3D r, Vector3D u, Vector3D f) { return new Vector3D(Vector3D.Dot(v, r), Vector3D.Dot(v, u), Vector3D.Dot(v, f)); }

bool PeerInColumn(Vector3D cp, Vector3D to)
{
    if (!cfgPeers) return false;
    Vector3D u, f, r, c, ax, ay, az;
    TrafficFrame(out u, out f, out r);
    OwnBox(out c, out ax, out ay, out az);
    Vector3D my = new Vector3D(Ext(ax, ay, az, r), Ext(ax, ay, az, u), Ext(ax, ay, az, f));
    foreach (var p in peers)
    {
        if (clock - p.heard > 3) continue;
        Vector3D h = my + new Vector3D(Ext(p.ax, p.ay, p.az, r), Ext(p.ax, p.ay, p.az, u), Ext(p.ax, p.ay, p.az, f));
        if (Sweep(Loc(c - p.c - p.v * (clock - p.heard), r, u, f), Loc(to - cp, r, u, f), h)) return true;
    }
    return false;
}

// Changes where Drive() flies when another drone is in the way.
void PeerSteer(ref Vector3D target, ref double vmax, Vector3D cp, Vector3D myVel, Vector3D refVel)
{
    for (int i = peers.Count - 1; i >= 0; i--) if (clock - peers[i].heard > 3) peers.RemoveAt(i);
    Vector3D basePt = haveBeacon ? cRef.Translation : Vector3D.Zero;
    if (clock - lastCrumb >= 1)
    {
        lastCrumb = clock;
        if (crumbs.Count == 0 || Vector3D.Distance(crumbs[crumbs.Count - 1], cp - basePt) > 2) crumbs.Add(cp - basePt);
        if (crumbs.Count > 15) crumbs.RemoveAt(0);
    }
    Vector3D to = target - cp;
    double d = to.Length();
    if (!cfgPeers || vmax <= 0 || d < 0.3) { dodgeId = 0; return; }
    if (peers.Count == 0 && clock >= backUntil) { dodgeId = 0; return; }

    Vector3D u, f, r, c, ax, ay, az;
    TrafficFrame(out u, out f, out r);
    OwnBox(out c, out ax, out ay, out az);
    Vector3D my = new Vector3D(Ext(ax, ay, az, r) + PEER_GAP, Ext(ax, ay, az, u) + PEER_GAP, Ext(ax, ay, az, f));
    my.Z += PEER_GAP;

    if (clock < backUntil)          // backed off: go there, sit out the minute
    {
        target = backPt + basePt; vmax = Math.Min(vmax, 5);
        foreach (var p in peers)
        {
            Vector3D hh = my + new Vector3D(Ext(p.ax, p.ay, p.az, r), Ext(p.ax, p.ay, p.az, u), Ext(p.ax, p.ay, p.az, f));
            if (Sweep(Loc(c - p.c - p.v * (clock - p.heard), r, u, f), Loc(target - cp, r, u, f), hh)) { target = cp; vmax = 0; break; }
        }
        myPath = vmax <= 0 ? Vector3D.Zero : target - cp;
        warn = "Backed off - trying again in " + (backUntil - clock).ToString("0") + " s";
        stateTime -= peerDt; stuckTime = 0; stallTime = 0; yielding = true;
        return;
    }

    // the part of the way we could not stop short of
    double s = Math.Max((myVel - refVel).Length(), Math.Min(vmax, Math.Sqrt(2 * brakeAcc * d) * 0.8));
    double look = Math.Min(d, s * s / (2 * brakeAcc) + 4);
    myPath = to / d * look;
    Vector3D path = Loc(myPath, r, u, f);
    double ts = s / brakeAcc + 1;           // time to stop, plus a late broadcast: the others keep moving
    bool final = state == St.PreDock || state == St.Align || state == St.Creep;

    Peer block = null, dodge = null;
    Vector3D rel = Vector3D.Zero, h = Vector3D.Zero;
    foreach (var p in peers)
    {
        Vector3D pc = p.c + p.v * (clock - p.heard);
        Vector3D o = Loc(c - pc, r, u, f);
        Vector3D hh = my + new Vector3D(Ext(p.ax, p.ay, p.az, r), Ext(p.ax, p.ay, p.az, u), Ext(p.ax, p.ay, p.az, f));
        bool mine = Sweep(o, path - Loc(p.v - refVel, r, u, f) * ts, hh);
        if (p.id == dodgeId && (mine || (Math.Abs(o.X) < hh.X && Math.Abs(o.Z) < hh.Z))) { dodge = p; rel = o; h = hh; }
        if (!mine) continue;
        block = p;
        bool mutual = Sweep(-o, Loc(p.path - (myVel - refVel) * ts, r, u, f), hh);
        // a drone in its final drop keeps right of way; the other one does all the moving
        if (dodge == null && !final && (mutual || p.final || yieldT > 15))
        {
            dodge = p; rel = o; h = hh; dodgeId = p.id; dodgeT = 0;
            bool senior = myRank < p.rank || (myRank == p.rank && Me.EntityId < p.id);
            bool up = p.final || senior;
            double sep = h.Y + 0.5;
            // half each: meet in the middle of the two heights, then go apart
            double mid = p.final ? Vector3D.Dot(pc - basePt, u) : Vector3D.Dot((c + pc) * 0.5 - basePt, u);
            double off = p.final ? sep : sep / 2;
            dodgeAlt = mid + (up ? off : -off) + Vector3D.Dot(cp - c, u);
        }
    }

    // still stuck: the one that arrived last backs off 1.5 boxes along its own track, once
    Peer stuck = dodge ?? block;
    if (stuck != null && !final && !backedOff && yieldT > 20)
    {
        double age = ArriveAge();
        bool junior = !(myRank < stuck.rank || (myRank == stuck.rank && Me.EntityId < stuck.id));
        if (age < stuck.age - 1 || (age < stuck.age + 1 && junior))
        {
            double len = 3 * Math.Max(my.X, Math.Max(my.Y, my.Z));
            backPt = cp - to / d * len - basePt;
            for (int i = crumbs.Count - 1; i >= 0; i--)
                if (Vector3D.Distance(crumbs[i] + basePt, cp) >= len) { backPt = crumbs[i] + basePt - cp; backPt = cp + Vector3D.Normalize(backPt) * len - basePt; break; }
            backUntil = clock + 65; backedOff = true; yieldT = 0; dodgeId = 0;
            target = cp; vmax = 0; myPath = Vector3D.Zero; Yield();
            return;
        }
    }

    if (dodge != null)
    {
        dodgeT += peerDt;
        double alt = Vector3D.Dot(cp - basePt, u);
        Vector3D goal = target + u * (dodgeAlt - Vector3D.Dot(target - basePt, u));
        bool apart = Math.Abs(rel.Y) >= h.Y;
        if (!apart && dodgeT > 3)          // the other one isn't moving its half: take the whole gap
        {
            double pa = Vector3D.Dot(dodge.c + dodge.v * (clock - dodge.heard) - basePt, u) + Vector3D.Dot(cp - c, u);
            dodgeAlt = pa + (dodgeAlt >= pa ? 1 : -1) * (h.Y + 0.5);
        }
        // can't go down into the dock area, or not getting apart: retrace our own track
        bool floor = dodgeAlt < alt && hasFloor && dodgeAlt < Vector3D.Dot(floorPt - basePt, u) + my.Y + 2;
        if (!apart && (floor || dodgeT > 8))
        {
            Vector3D back = cp - to / d * (h.X + h.Z);
            Vector3D pc = dodge.c + dodge.v * (clock - dodge.heard);
            for (int i = crumbs.Count - 1; i >= 0; i--)
            {
                back = crumbs[i] + basePt;
                if (!Sweep(Loc(back + (c - cp) - pc, r, u, f), Loc(dodge.path, r, u, f), h)
                    && Vector3D.Distance(back, cp) > 3) break;
            }
            target = back; warn = "Drone in the way - backing up";
        }
        else if (!apart) { target = cp + u * (dodgeAlt - alt); warn = "Drone ahead - moving " + (dodgeAlt > alt ? "up" : "down"); }
        else { target = goal; warn = "Passing a drone"; }
        vmax = Math.Min(vmax, 10);
        Yield();
        // whatever we picked, never fly into a third box
        Vector3D np = target - cp;
        foreach (var p in peers)
        {
            if (p == dodge) continue;
            Vector3D hh = my + new Vector3D(Ext(p.ax, p.ay, p.az, r), Ext(p.ax, p.ay, p.az, u), Ext(p.ax, p.ay, p.az, f));
            if (Sweep(Loc(c - p.c - p.v * (clock - p.heard), r, u, f), Loc(np, r, u, f), hh)) { target = cp; vmax = 0; break; }
        }
        double nl = (target - cp).Length();
        myPath = vmax <= 0 || nl < 0.01 ? Vector3D.Zero : (target - cp) * (Math.Min(nl, look) / nl);
        return;
    }
    dodgeId = 0;
    if (block == null) return;
    target = cp; vmax = 0; myPath = Vector3D.Zero;
    warn = "Drone ahead - waiting";
    Yield();
}

// waiting on traffic must not trip the stuck / timeout checks; after 90 s give up
void Yield()
{
    yielding = true;
    stateTime -= peerDt; stuckTime = 0; stallTime = 0;
    yieldT += peerDt;
    if (yieldT < (backedOff ? 20 : 100)) return;
    yieldT = 0; dodgeId = 0; gaveUp = true;          // acted on after this run's flight code
}

// =====================================================================
// HELPERS
// =====================================================================

// "DHC Some Key=value" lookup; case and spaces in the key are ignored
static string Cfg(string data, string name)
{
    if (string.IsNullOrEmpty(data)) return "";
    string want = ("dhc" + name).Replace(" ", "").ToLower();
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
