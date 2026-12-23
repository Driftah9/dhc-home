// DHC AIProbe v1.2 - testing helper (not for release). READ-ONLY: changes nothing.
// Question it answers: can a Programmable Block set the Follow Home "home" (beacon / grid position)
// on an AI Basic (Task) block? Terminal buttons and lists show up here only if the game exposes them to scripts.
//
// Put on a spare PB on the DRONE (same grid as the AI Block). Run once. The result shows on THIS PB's
// own screen, in pages that flip by themselves every ~5 s (page x/y in the top line). The full text is
// also written to this PB's Custom Data so you can copy it.
// Arguments:  (none) scan and show   all = also list non-AI blocks   hold = stop/resume page flipping
//             next / prev = flip one page by hand
//             full = scan again WITHOUT hiding the generic block properties/actions
// Properties and actions that every block has (found on this PB: name, on/off, font, colours...) are
// hidden and counted, so only what is specific to the AI blocks is listed.

List<string> lines = new List<string>();
int page = 0, tick = 0;
bool hold = false;

public Program()
{
    Runtime.UpdateFrequency = UpdateFrequency.Update100;
    var s = Me.GetSurface(0);
    s.ContentType = VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;
    s.Font = "Monospace";
    s.FontSize = 0.4f;
    s.Alignment = VRage.Game.GUI.TextPanel.TextAlignment.LEFT;
    s.FontColor = new Color(255, 255, 255);
    s.BackgroundColor = new Color(0, 0, 0);
    s.WriteText("DHC AIProbe: press Run (no argument).");
}

public void Main(string arg, UpdateType src)
{
    string a = (arg ?? "").Trim().ToLower();
    if (a == "hold") { hold = !hold; }
    else if (a == "next") { page++; }
    else if (a == "prev") { page--; }
    else if (a == "" && (src & UpdateType.Update100) == 0) { Scan(false, false); }
    else if (a == "all") { Scan(true, false); }
    else if (a == "full") { Scan(false, true); }

    if (lines.Count == 0) return;
    if (!hold && (src & UpdateType.Update100) != 0 && ++tick % 3 == 0) page++;
    Render();
}

void Scan(bool all, bool full)
{
    lines.Clear();
    var gp = new HashSet<string>();
    var ga = new HashSet<string>();
    if (!full)
    {
        var mp = new List<ITerminalProperty>(); Me.GetProperties(mp); foreach (var q in mp) gp.Add(q.Id);
        var ma = new List<ITerminalAction>(); Me.GetActions(ma); foreach (var q in ma) ga.Add(q.Id);
    }
    page = 0;
    var blocks = new List<IMyTerminalBlock>();
    GridTerminalSystem.GetBlocksOfType(blocks, b => b.IsSameConstructAs(Me));
    var raw = new StringBuilder("DHC AIProbe v1.2\n");
    int shown = 0;
    foreach (var b in blocks)
    {
        string t = b.DefinitionDisplayNameText ?? "";
        bool ai = b is IMyFlightMovementBlock || b is IMyOffensiveCombatBlock || b is IMyDefensiveCombatBlock
                  || b is IMyBasicMissionBlock || t.StartsWith("AI ");
        if (!ai && !all) continue;
        shown++;
        raw.AppendLine();
        raw.AppendLine("=== " + b.CustomName + " [" + t + "]");
        var bm = b as IMyBasicMissionBlock;
        if (bm != null) raw.AppendLine("SelectedMissionId=" + bm.SelectedMissionId);

        var props = new List<ITerminalProperty>();
        b.GetProperties(props);
        int hp = 0;
        raw.AppendLine("-- properties");
        foreach (var p in props) { if (gp.Contains(p.Id)) hp++; else raw.AppendLine(" " + p.Id + " (" + p.TypeName + ")"); }
        if (hp > 0) raw.AppendLine(" (+" + hp + " generic hidden)");

        var acts = new List<ITerminalAction>();
        b.GetActions(acts);
        int ha = 0;
        raw.AppendLine("-- actions");
        foreach (var x in acts) { if (ga.Contains(x.Id)) ha++; else raw.AppendLine(" " + x.Id + " \"" + x.Name + "\""); }
        if (ha > 0) raw.AppendLine(" (+" + ha + " generic hidden)");

        raw.AppendLine("-- detailed info");
        raw.AppendLine(b.DetailedInfo);
    }
    if (shown == 0) raw.AppendLine("No AI blocks on this grid. Run with argument: all");
    string text = raw.ToString();
    Me.CustomData = text;

    // wrap to the screen width, so nothing is cut off
    var s = Me.GetSurface(0);
    int cols = Math.Max(10, (int)(s.SurfaceSize.X / s.MeasureStringInPixels(new StringBuilder("M"), s.Font, s.FontSize).X));
    foreach (var l in text.Split('\n'))
    {
        string r = l.TrimEnd('\r');
        if (r.Length == 0) { lines.Add(""); continue; }
        for (int i = 0; i < r.Length; i += cols) lines.Add(r.Substring(i, Math.Min(cols, r.Length - i)));
    }
}

void Render()
{
    var s = Me.GetSurface(0);
    float lh = s.MeasureStringInPixels(new StringBuilder("M"), s.Font, s.FontSize).Y;
    int per = Math.Max(3, (int)(s.SurfaceSize.Y / lh) - 1);          // minus the header line
    int pages = (lines.Count + per - 1) / per;
    page = ((page % pages) + pages) % pages;
    var o = new StringBuilder();
    o.AppendLine("AIProbe page " + (page + 1) + "/" + pages + (hold ? " HELD" : ""));
    for (int i = page * per; i < Math.Min(lines.Count, (page + 1) * per); i++) o.AppendLine(lines[i]);
    s.WriteText(o.ToString());
    Echo("AIProbe page " + (page + 1) + "/" + pages + " | full text is in Custom Data");
}
