// DHC Reset v1.0 - testing helper (not for release)
// Put on a spare PB on the BASE. Run with argument:  RESET
// Every connector on this base that has a "DHC Connect=" line gets its Custom Data wiped
// down to that one line. Everything else (FaceDocked, PadClass, Face, Approach, Group...) is removed.
// Connectors without DHC Connect= (e.g. your up-marker connector) are not touched.
// Docked drones are separate ships, so their connectors are never touched.

public Program() { Echo("DHC Reset: run with argument RESET"); }

public void Main(string arg)
{
    if (arg.Trim().ToUpper() != "RESET") { Echo("DHC Reset: run with argument RESET (nothing changed)"); return; }
    var cons = new List<IMyShipConnector>();
    GridTerminalSystem.GetBlocksOfType(cons, c => c.IsSameConstructAs(Me));
    var sb = new StringBuilder("DHC Reset - done\n");
    int n = 0, skip = 0;
    foreach (var c in cons)
    {
        string name = "";
        foreach (var raw in c.CustomData.Split('\n'))
        {
            string l = raw.Trim();
            int eq = l.IndexOf('=');
            if (eq > 0 && l.Substring(0, eq).Replace(" ", "").ToLower() == "dhconnect") { name = l.Substring(eq + 1).Trim(); break; }
        }
        if (name == "") { skip++; continue; }
        c.CustomData = "DHC Connect=" + name;
        sb.AppendLine("  " + name + "  (" + c.CustomName + ")");
        n++;
    }
    sb.AppendLine(n + " connector(s) reset, " + skip + " without DHC Connect= left alone.");
    sb.AppendLine("Recompile the DHC Home PB to start clean.");
    Echo(sb.ToString());
    Me.CustomData = sb.ToString();
}
