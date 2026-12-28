// DHC Home v3.37 (test build - full commented source: DHC_Home.cs)
// QUICK SETUP: base PB DHC Homebase=<name> | connectors DHC Connect=<name> or All
// UP: DHC PadClass=Up on ONE standard connector facing up (ships: Remote Control top), or DHC BaseUp= on base PB. Landing pads: dock one by hand once.
// Drone: DHC Homedest=auto  DHC Connect=auto   |  Move a drone: base arg MOVE <drone> <dock>, or edit the drone's DHC Connect=
// Reserves: add DHC Connect=Charging connectors; base DHC Park=Up 200 (or GPS:...) = where the rest wait
// 
const string A="DHC_HOME",B="DHC_CMD",C="DHC_STAT",E="DHC_ASSIGN",G="DHC_VISIT",H="DHC_PEER",I="#force",J="DHC_RANK";
const double M=1.5,N=2.0,O=1.0,P=0.7,Q=1.5,S=9.5492966;const int T=5,U=3;static readonly Vector3D W=new Vector3D(1,-1,-1);// state names are shown on screen: MDK2 must not rename them
enum St { Idle, Transit, Stage, PreDock, Align, Creep, Abort, Docked, LaunchWait, LaunchOut, LaunchHold, Parking }
string ª="",µ="",º="",À="";double Á=0,Â=0,Ã=-99,Ä=-1,Å=0,Æ=60,Ç=0.5,È=0,É=0,Ê=100,Ë=0.5,Ì=30,Í=10,Î=0,Ï=3,Ð=30,Ñ=-999,Ò,
Ó=50,Ô=-1,Õ=-1,Ö=0,Ø=0,Ù=-99,Ú=-99,Û=0,Ü=0,Ý=0,Þ=0,ß=double.MaxValue,à=0,á=Math.PI,â=-1,ã=0,ä=-99,å=1,æ=0.05,ç=30,è=-1,é=
0,ê=-99,ë=double.MaxValue,ì=-99,í=0,î=-1;int ï=0,ð,ñ,ò=0,ó=0,ô=0,õ=0,ö=5,ø=1,ù=0;string ú="",û="",ü="",ý="",þ="",ÿ="",Ā=
"",ā="",Ă="",ă="",Ą="",ą="",Ć="<drone> - <block>",ć="",Ĉ="",ĉ="",Ċ="",ċ="",Č="";bool č=false;IMyShipController Ď,ď;List<
IMyShipConnector>Đ=new List<IMyShipConnector>();List<string>đ=new List<string>(),Ē=new List<string>(),ē=new List<string>(),Ĕ=new List<
string>(),ĕ=new List<string>(),Ė=new List<string>(),ė=new List<string>(),Ę=new List<string>();List<double>ę=new List<double>()
,Ě=new List<double>(),ě=new List<double>();List<int>Ĝ=new List<int>();List<int>ĝ=new List<int>();Vector3D Ğ,ğ,Ġ,ġ,Ģ,ģ,Ĥ,ĥ
,Ħ,ħ,Ĩ,ĩ,Ī,ī,Ĭ,ĭ,Į,į,İ,ı,Ĳ,ĳ;Dictionary<string,int>Ĵ=new Dictionary<string,int>();Dictionary<string,string>ĵ=new
Dictionary<string,string>();Dictionary<long,int>Ķ=new Dictionary<long,int>();bool ķ=false,ĸ=false,Ĺ=false,ĺ=false,Ļ=false,ļ=true,Ľ
=false,ľ=false,Ŀ=false,ŀ=false,Ł=false,ł=false,Ń=true,ń=true,Ņ=true,ņ=true,Ň=false,ň=false,ŉ=false,Ŋ=false,ŋ=true,Ō=true,
ō=false,Ŏ=false,ŏ=false,Ő=false,ő=true,Œ=false,œ=true,Ŕ=false,ŕ=false;List<MyTuple<string,Vector3D,Vector3D,Vector3D,int,
MyTuple<double,string>>>Ŗ=new List<MyTuple<string,Vector3D,Vector3D,Vector3D,int,MyTuple<double,string>>>();bool ŗ=false;
IMyBroadcastListener Ř,ř;IMyShipConnector Ś;List<IMyThrust>ś=new List<IMyThrust>();List<IMyThrust>[]Ŝ=new List<IMyThrust>[6];List<IMyGyro>ŝ=
new List<IMyGyro>();List<IMyBatteryBlock>Ş=new List<IMyBatteryBlock>();List<IMyFunctionalBlock>ş=new List<
IMyFunctionalBlock>();List<IMyTerminalBlock>Š=new List<IMyTerminalBlock>();IMyTimerBlock š,Ţ,ţ,Ť;bool ť=false,Ŧ=false,ŧ=false;long Ũ=0,ũ=0
,Ū=0,ū=0;MatrixD Ŭ;List<string>ŭ=new List<string>();List<Vector3D>Ů=new List<Vector3D>(),ů=new List<Vector3D>(),Ű=new
List<Vector3D>();bool ű=false;MatrixD Ų;string ų="";St Ŵ=St.Idle;double[]ŵ=new double[6];IMyBroadcastListener Ŷ;bool ŷ=true,
Ÿ=false,Ź=true;bool ź=false;List<IMyShipController>Ż=new List<IMyShipController>();List<IMyTextSurface>ż=new List<
IMyTextSurface>();List<IMyRadioAntenna>Ž=new List<IMyRadioAntenna>();List<IMyPowerProducer>ž=new List<IMyPowerProducer>();List<
IMyUserControllableGun>ſ=new List<IMyUserControllableGun>();List<IMyTransponder>ƀ=new List<IMyTransponder>();List<IMyCameraBlock>Ɓ=new List<
IMyCameraBlock>();List<long>Ƃ=new List<long>();List<string>ƃ=new List<string>();static string[]Ƅ={"READY","NOT READY","DAMAGED",
"<nonfunctional>","LOST"};class Ɛ{public long ƅ;public Vector3D Ɔ,Ƈ,ƈ,Ɖ,Ɗ,Ƌ;public int ƌ;public bool ƍ;public double Ǝ,Ə;}List<Ɛ>Ƒ=new
List<Ɛ>();IMyBroadcastListener ƒ;bool Ɠ=true,Ɣ=false,ƕ=false,Ɩ=false,Ɨ=true,Ƙ=false;int ƙ=int.MaxValue,ƚ=0;long ƛ=0;double Ɯ
=-1,Ɲ=-1,ƞ=500,Ɵ=0,Ơ=0,ơ=0,Ƣ=-99,ƣ=-99,Ƥ=0;Vector3D ƥ,Ʀ,Ƨ;List<Vector3D>ƨ=new List<Vector3D>();class Ǌ{public string Ʃ=""
,ƪ="",ƫ="",Ƭ="",ƭ="",Ʈ="",Ư="",ư="",Ʊ="",ų="";public double Ʋ=-1,Ƴ=-999,Ǝ,ƴ,Ƶ=-1,ƶ=-99,Ʒ=-999,Ƹ=-99,ƹ=-99,ƺ=-1,ƻ,Ƽ=-99,ƽ=
-99;public int ƌ,ƾ=1,ƿ=-1,ǀ;public long ƅ,ǁ,ǂ,ǃ;public Vector3D Ǆ,ǅ=new Vector3D(9,9,9);public bool ǆ,Ǉ,ǈ,ǉ;}List<Ǌ>ǋ=new
List<Ǌ>();List<string>ǌ=new List<string>();long Ǎ=0,ǎ=0;double Ǐ=-99,ǐ=600,Ǒ=-99,ǒ=50,Ǔ=25,ǔ=20,Ǖ=60,ǖ=40;string Ǘ=
"Drone-##",ǘ="Dock-##",Ǚ="",ǚ="",Ǜ="";List<IMyTerminalBlock>ǜ=new List<IMyTerminalBlock>();List<IMyRadioAntenna>ǝ=new List<
IMyRadioAntenna>();float Ǟ=0,ǟ=0;bool Ǡ=false;const double ǡ=0.10,Ǣ=1000;public
 Program
(){for(int ǣ=0;ǣ<6;ǣ++)Ŝ[ǣ]=new List<IMyThrust>();Ř=IGC.RegisterBroadcastListener(A);ř=IGC.RegisterBroadcastListener(B);Ŷ
=IGC.RegisterBroadcastListener(C);ƒ=IGC.RegisterBroadcastListener(H);Ǥ();ǥ(true);Ǧ();ǧ(true);if(ŗ)ŏ=Ǩ();if(č)ǩ();Ǫ();ǫ(Ǭ(
)?St.Docked:St.Idle);}void
 Save
(){var ǭ=new StringBuilder();ǭ.Append(ű?"DH3|"+ā+"|"+Ǯ(Ĩ)+"|"+Ǯ(ĩ)+"|"+(Ľ?"1":"0")+"|"+Ǯ(Ī)+"|"+Ǯ(ī)+"|"+Ǯ(Ĭ)+"|"+ũ:"-");
ǭ.Append("\nS|"+Ū+"|"+(Ő?"1":"0")+"|"+ć.Replace("|","")+"|"+(ł?"1":"0")+"|"+(ź?"1":"0"));ǭ.Append("\nO|"+Ǎ);foreach(var ǯ
in ǋ)ǭ.Append("\nR|"+ǯ.ƅ+"|"+ǯ.ƪ.Replace("|","")+"|"+ǯ.ƫ.Replace("|","")+"|"+(ǯ.ǆ?"1":"0")+"|"+(ǯ.Ǉ?"1":"0")+"|"+ǯ.ų.
Replace("|","")+"|"+ǯ.ƌ+"|"+ǯ.Ʃ.Replace("|",""));if(ǎ!=0)ǭ.Append("\nA|"+ǎ+"|"+Ǟ.ToString("0")+"|"+ǟ.ToString("0"));foreach(var
Ǳ in ǰ)ǭ.Append("\nL|"+Ǳ.ǲ.X+"|"+Ǳ.ǲ.Y+"|"+Ǳ.ǲ.Z+"|"+Ǳ.ǳ);Storage=ǭ.ToString();}void
 Main
(string Ǵ,UpdateType ǵ){double Ƕ=Runtime.TimeSinceLastRun.TotalSeconds;Á+=Ƕ;Û+=Ƕ;Â+=Ƕ;À="";Ʀ=Vector3D.Zero;Ɣ=false;Ƥ=Ƕ;Ƙ=
false;Ƿ();if(!string.IsNullOrWhiteSpace(Ǵ))Ǹ(Ǵ.Trim());if(č)ǹ();if(č)Ǻ();if(Â>=5){Â=0;ǥ(false);if(č)ǻ();Ǧ();if(č)Ǽ();if(č)ǩ()
;if(ŗ){ŏ=Ǩ();if(Ŵ==St.Idle||Ŵ==St.Docked)ǧ(false);if(ǽ()&&!ŏ&&ċ!=""&&!Ŕ){Ǿ("Homedest",ċ);ź=true;Save();Ū=0;ǥ(false);º=
"Joined homebase "+ÿ;}if(Ŕ)º="Two homebases named "+ċ+" - not joining";ċ="";ë=double.MaxValue;Ŕ=false;if(ą!=""&&!ŏ)ǿ(ć,ą);if(!ŏ&&Ȁ(ȁ(Me.
CustomData),"Connector Type")==""&&Ȃ()!="")Ǿ("Connector Type",Ȃ());Ǫ();}}double ȃ=Me.CubeGrid.IsStatic?1.0:0.15;if(č&&Á-Ä>=ȃ){Ä=Á;
Ȅ();}if(č&&ĸ)ȅ();if(č&&Á-Ǐ>=2){Ǐ=Á;Ȇ();ȇ();Ȉ();ȉ();if(ŉ)Ȋ();ȋ();}if(ŗ)Ȍ();if(ŗ&&Á-ê>=3)ȍ();if(ŗ&&ŕ&&(Ȏ()||ȏ()))Ȑ(
"NONFUNCTIONAL: "+(Ė.Count>0?Ė[0]:"?"));if(ŗ){if(Ŵ==St.Idle||Ŵ==St.Docked)ȑ();else if(Ŵ==St.LaunchWait){if(!Ǭ()){if(ď!=null&&!ď.Closed)ď.
DampenersOverride=true;º="Launch wait cancelled - undocked by hand, dampeners ON";ǫ(St.Idle);}else if(Á>=Ø)Ȓ();}else if(Ŵ==St.LaunchOut||
Ŵ==St.LaunchHold)ȓ(Ƕ);else if(Ŵ==St.Parking)Ȕ();else ȕ(Ƕ);if(ƕ){ƕ=false;if(ȏ())Ȑ("Another drone stayed in the way");else
if(Ȏ()&&Ŵ!=St.Abort){Ȗ("Another drone stayed in the way");Ɨ=true;}}if(!Ɣ)ơ=Math.Max(0,ơ-Ƕ);ȗ();}else if(Ŵ!=St.Idle&&Ŵ!=St.
Docked)Ș("Drone role removed from Custom Data");ș();}void Ǹ(string Ț){var ț=Ț.Split(new[]{' '},2,StringSplitOptions.
RemoveEmptyEntries);string Ʈ=ț[0].ToUpper();switch(Ʈ){case"LAUNCH":if(!ŗ){º="Set DHC Homedest= and DHC Connect= first";return;}Ȝ();break;
case"HOME":if(!ŗ){º="Set DHC Homedest= and DHC Connect= first";return;}ȝ("Manual HOME");break;case"ATTACK":if(č){if(ț.Length
<=1||Ȟ(ț[1])=="all"){if(!ŉ)ȟ("Attack latch ON");ŉ=true;}Ƞ("LAUNCH",ț.Length>1?ț[1]:"");}else if(ŗ)Ȝ();break;case"MOVE":{if
(!č){º="This PB is not a homebase (set DHC Homebase=)";return;}var ȡ=(ț.Length>1?ț[1]:"").Split(new[]{' '},
StringSplitOptions.RemoveEmptyEntries);if(ȡ.Length<2){º="Usage: MOVE <drone> <dock>";return;}var ȣ=Ȣ(ȡ[0]);if(ȣ==null||!ȣ.ǆ){º=
"MOVE: no auto drone named '"+ȡ[0]+"'";return;}string ƭ=Ȥ(ȣ,ȡ[1]);º=ƭ==""?"MOVE "+ȣ.ƪ+" -> "+ȣ.ƫ:"MOVE refused: "+ƭ;break;}case"RELEASE":case"FORGET"
:{if(!č){º="This PB is not a homebase (set DHC Homebase=)";return;}var ǯ=ț.Length>1?Ȣ(ț[1]):null;if(ǯ==null){º=Ʈ+
": no drone or dock named '"+(ț.Length>1?ț[1]:"")+"'";return;}if(Ʈ=="FORGET"){ǋ.Remove(ǯ);ȟ(ǯ.ƪ+" removed from roster");}else{ȟ(ǯ.ƪ+
" released by hand"+(ǯ.ƫ!=""?" - "+ǯ.ƫ+" free":""));ǯ.Ǉ=true;if(ǯ.ǆ)ǯ.ƫ="";}º=Ʈ+" "+ǯ.ƪ;break;}case"STOP":ľ=false;if(ȥ())ő=false;Ș(
"Stopped - full control returned");è=Á+3;foreach(var Ȧ in ş)if(!Ȧ.Closed)Ȧ.Enabled=false;{var ȧ=ď as IMyRemoteControl;if(ȧ!=null)ȧ.SetAutoPilotEnabled(
false);}º+=" ("+ŝ.Count+" gyros, "+ś.Count+" thrusters released, AI off)";break;case"RELEARN":ű=false;Ľ=false;ũ=0;ł=false;º=
"Docked orientation forgotten - will point the connector at the dock and re-learn when docked";break;case"STRIPNAME":{if(ț.Length<2){º="Usage: STRIPNAME <name>   e.g. STRIPNAME Drone-03";return;}int Ȩ=Ć.IndexOf(
"<block>");string ȩ=Ć.Substring(0,Ȩ).Replace("<drone>",ț[1].Trim());string Ȫ=Ć.Substring(Ȩ+7).Replace("<drone>",ț[1].Trim());var
ȫ=new List<IMyTerminalBlock>();GridTerminalSystem.GetBlocksOfType(ȫ,Ȧ=>Ȧ.IsSameConstructAs(Me));int Ȭ=0;foreach(var Ȧ in
ȫ){string Ȯ=ȭ(Ȧ.CustomName,ȩ,Ȫ);if(Ȯ!=null&&Ȯ!=""){Ȧ.CustomName=Ȯ;Ȭ++;}}º="STRIPNAME: "+Ȭ+
" block names cleaned (rename the grid in the Info tab by hand)";break;}case"PUSH":{if(!č){º="This PB is not a homebase (set DHC Homebase=)";return;}if(Ǚ.Trim()==""){º=
"No [Drone Defaults] lines to push - add some under [Drone Defaults] in Custom Data";return;}var ȯ=(ț.Length>1?ț[1]:"").Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);bool Ȱ=ȯ.Length>0&&Ȟ(ȯ[0])==
"force";string ȱ=Ȱ?(ȯ.Length>1?ȯ[1]:"all"):(ȯ.Length>0?ȯ[0]:"all");string Ȳ=Ȟ(ȱ);int Ȭ=0;foreach(var ǯ in ǋ){if(ǯ.Ǉ||ǯ.ǁ==0)
continue;if(!(Ȳ=="all"||Ȟ(ǯ.ƪ)==Ȳ||(ǯ.ƫ!=""&&Ȟ(ǯ.ƫ)==Ȳ)))continue;ǯ.ǀ=3;ǯ.ǉ=Ȱ;ǯ.ƶ=-99;Ȭ++;}ȟ("PUSH"+(Ȱ?" FORCE":"")+" "+ȱ+
": defaults sent to "+Ȭ+" drone(s)");º="PUSH"+(Ȱ?" FORCE":"")+" "+ȱ+": "+Ȭ+" drone(s)";break;}case"FORGETLIGHTS":if(!č){º=
"This PB is not a homebase (set DHC Homebase=)";return;}ǰ.Clear();ȳ="";Ǽ();Save();º="Light memory cleared ("+ǰ.Count+" light(s) found again)";break;case"RESCAN":ǧ(true
);Ǧ();º="Blocks rescanned";break;case"RELOAD":ǥ(false);Ǧ();º="Config reloaded";break;case"RECALL":if(!č){º=
"This PB is not a homebase (set DHC Homebase=)";return;}if(ț.Length<=1||Ȟ(ț[1])=="all"){if(ŉ)ȟ("Attack latch OFF");ŉ=false;}Ƞ("HOME",ț.Length>1?ț[1]:"");break;default:
º="Unknown argument: "+Ț;break;}}void Ǧ(){ü="";Đ.Clear();đ.Clear();Ē.Clear();ę.Clear();ē.Clear();Ĝ.Clear();Ĕ.Clear();ĝ.
Clear();if(!č)return;var ȴ=new List<IMyShipController>();GridTerminalSystem.GetBlocksOfType(ȴ,Ȧ=>Ȧ.IsSameConstructAs(Me)&&Ȧ.
IsFunctional);Ď=null;foreach(var Ɔ in ȴ)if(Ɔ is IMyRemoteControl){Ď=Ɔ;break;}if(Ď==null&&ȴ.Count>0)Ď=ȴ[0];var ȵ=new List<
IMyShipConnector>();GridTerminalSystem.GetBlocksOfType(ȵ,Ȧ=>Ȧ.IsSameConstructAs(Me));ȶ(ȵ);ȵ.Sort((Ț,Ȧ)=>ȷ(Ȟ(Ȁ(Ț.CustomData,"Connect")),Ȟ
(Ȁ(Ȧ.CustomData,"Connect"))));foreach(var Ɔ in ȵ){string ȸ=Ȁ(Ɔ.CustomData,"Connect");if(ȸ=="")continue;string Ȭ=Ȟ(ȸ);if(đ
.Contains(Ȭ)){ü+="WARNING: duplicate dock '"+ȸ+"' on "+Ɔ.CustomName+"\n";continue;}double ȹ;if(!double.TryParse(Ȁ(Ɔ.
CustomData,"Approach"),out ȹ)||ȹ<5)ȹ=50;Đ.Add(Ɔ);đ.Add(Ȭ);Ē.Add(ȸ);ę.Add(ȹ);ē.Add(Ȟ(Ȁ(Ɔ.CustomData,"Group")));int Ȼ=Ⱥ(Ȁ(Ɔ.
CustomData,"Face"));if(Ȁ(Ɔ.CustomData,"FaceLearned")!="")ȼ(Ɔ,"FaceLearned");int Ƚ=Ⱥ(Ȁ(Ɔ.CustomData,"FaceDocked"));ĝ.Add(0);if(Ȼ>=0
){Ĝ.Add(Ȼ);Ĕ.Add("set");}else if(Ƚ>=0){Ĝ.Add(Ƚ);Ĕ.Add("learned");}else{Ĝ.Add(0);Ĕ.Add("default");}}if(Đ.Count==0)ü+=
"No connectors with 'DHC Connect=<name>' in their Custom Data\n";ĸ=true;Ĵ.Clear();ĵ.Clear();for(int ǣ=0;ǣ<Đ.Count;ǣ++){string Ƭ=Đ[ǣ].BlockDefinition.SubtypeId;if((Ĕ[ǣ]=="set"||Ĕ[ǣ]==
"learned")&&!Ĵ.ContainsKey(Ƭ)){Ĵ[Ƭ]=Ĝ[ǣ];ĵ[Ƭ]=Ē[ǣ];}}for(int ǣ=0;ǣ<Đ.Count;ǣ++){if(Ĕ[ǣ]!="default")continue;string Ƭ=Đ[ǣ].
BlockDefinition.SubtypeId;int Ⱦ;if(!Ĵ.TryGetValue(Ƭ,out Ⱦ))continue;Ĝ[ǣ]=Ⱦ;Ĕ[ǣ]="learned via "+ĵ[Ƭ];ĝ[ǣ]=0;}Ğ=Me.WorldMatrix.Up;þ=
"PB up (assumed)";bool ȿ=false;int ɀ=Ⱥ(Ȁ(ȁ(Me.CustomData),"BaseUp"));if(ɀ>=0){Ğ=Me.WorldMatrix.GetDirectionVector((Base6Directions.
Direction)ɀ);þ="DHC BaseUp";ȿ=true;}foreach(var Ɔ in ȵ){if(ȿ)break;string Ɂ=Ȟ(Ȁ(Ɔ.CustomData,"PadClass"));if(Ɂ!="up"&&Ɂ!="down")
continue;int ǣ=Đ.IndexOf(Ɔ),ɂ;if(ǣ>=0){if(ĝ[ǣ]!=0||(Ĕ[ǣ]=="default"&&Ɔ.Min!=Ɔ.Max))continue;ɂ=Ĝ[ǣ];}else if(Ɔ.Min==Ɔ.Max){ɂ=Ⱥ(Ȁ(
Ɔ.CustomData,"Face"));if(ɂ<0)ɂ=0;}else continue;Vector3D Ƈ=Ɔ.WorldMatrix.GetDirectionVector((Base6Directions.Direction)ɂ)
;Ğ=Ɂ=="up"?Ƈ:-Ƈ;þ="set by "+(ǣ>=0?Ē[ǣ]:Ɔ.CustomName);ȿ=true;}if(!ȿ&&!Me.CubeGrid.IsStatic&&Ď!=null&&!Ď.Closed){Ğ=Ď.
WorldMatrix.Up;þ=Ď.CustomName+" top (assumed)";}else if(!ȿ&&Ď!=null&&!Ď.Closed){Vector3D Ƀ=Ď.GetArtificialGravity();if(Ƀ.
LengthSquared()>0.25){Ğ=-Vector3D.Normalize(Ƀ);þ="gravity (assumed)";}}ķ=ȿ;for(int ǣ=0;ǣ<Đ.Count;ǣ++)if(Ĕ[ǣ]=="default"&&Đ[ǣ].Min!=Đ[
ǣ].Max){Ĕ[ǣ]="UNKNOWN";ĝ[ǣ]=2;}var Ʉ=new List<string>();for(int ǣ=0;ǣ<Đ.Count;ǣ++){if(ĝ[ǣ]!=2)continue;Ʉ.Add(Ē[ǣ]);}if(Ʉ.
Count>0)ü+="WARNING: "+Ʉ.Count+" landing pad(s) not confirmed - not used: "+string.Join(", ",Ʉ)+
". Dock a ship on one by hand (same pad type = all), or set DHC Face= on one\n";for(int ǣ=0;ǣ<Đ.Count;ǣ++){var Ɔ=Đ[ǣ];if(!Ĕ[ǣ].StartsWith("learned via"))continue;Vector3D ɂ=Ɔ.WorldMatrix.
GetDirectionVector((Base6Directions.Direction)Ĝ[ǣ]);if(Ʌ(Ɔ,ɂ)&&!Ʌ(Ɔ,-ɂ))ü+="WARNING: "+Ē[ǣ]+" docking side "+Ɇ[Ĝ[ǣ]]+
" is against the hull - mounted flipped? Set DHC Face="+Ɇ[Ĝ[ǣ]^1]+" on it\n";}}void ȅ(){ĸ=false;if(!ķ){for(int ǣ=0;ǣ<Đ.Count;ǣ++){if(ĝ[ǣ]!=0||Đ[ǣ].Closed||Đ[ǣ].Status!=
MyShipConnectorStatus.Connected)continue;var ɇ=Đ[ǣ].OtherConnector;string Ɉ=ɇ!=null?ɇ.CubeGrid.CustomName:"";foreach(var ȧ in ǋ){string Ȳ=Ȟ(ȧ
.ư);if(ȧ.Ǉ||(Ȳ!="up"&&Ȳ!="down"))continue;if(Ȟ(ȧ.ƫ)!=đ[ǣ]&&ȧ.ƪ!=Ɉ)continue;ɉ(Đ[ǣ],"PadClass",Ȳ=="up"?"Up":"Down");ȟ(
"Base up set by "+ȧ.ƪ+" docked on "+Ē[ǣ]);return;}}return;}for(int ǣ=0;ǣ<Đ.Count;ǣ++){if(ĝ[ǣ]!=0||Đ[ǣ].Closed||Ȁ(Đ[ǣ].CustomData,
"PadClass")!="")continue;string ɋ=Ɋ(ǣ);if(ɋ!="")ɉ(Đ[ǣ],"PadClass",ɋ);}}void Ȅ(){MatrixD Ɍ=Me.WorldMatrix;Vector3D ɍ=Vector3D.Zero,
Ɏ=Vector3D.Zero,ɏ=Me.CubeGrid.WorldVolume.Center;if(Me.CubeGrid.IsStatic)ý="Static grid";else if(Ď!=null&&!Ď.Closed&&Ď.
IsFunctional){var ɐ=Ď.GetShipVelocities();ɍ=ɐ.LinearVelocity;Ɏ=ɐ.AngularVelocity;ɏ=Ď.CenterOfMass;ý="Ship controller";}else{double ɑ
=Á-Å;if(Ĺ&&ɑ>0.01)ɍ=(Ɍ.Translation-ğ)/ɑ;ý="Estimated - add a Remote Control";}ğ=Ɍ.Translation;Å=Á;Ĺ=true;MatrixD ɒ=
MatrixD.Transpose(Ɍ);Ŗ.Clear();for(int ǣ=0;ǣ<Đ.Count;ǣ++){var Ɔ=Đ[ǣ];if(Ɔ.Closed||!Ɔ.IsWorking)continue;if(Ɔ.Status==
MyShipConnectorStatus.Connected&&Ɔ.OtherConnector!=null&&Ĕ[ǣ]!="set"){int ɓ=(int)Ɔ.WorldMatrix.GetClosestDirection(-Ɔ.OtherConnector.
WorldMatrix.Forward);if(ɓ!=Ĝ[ǣ]||Ĕ[ǣ]!="learned"){if(ɓ!=Ĝ[ǣ])ȟ(Ē[ǣ]+": connector face learned = "+Ɇ[ɓ]);Ĝ[ǣ]=ɓ;Ĕ[ǣ]="learned";ĝ[ǣ]=
0;if(Ⱥ(Ȁ(Ɔ.CustomData,"FaceDocked"))!=ɓ)ɉ(Ɔ,"FaceDocked",Ɇ[ɓ]);}}Vector3D ɔ=Ɔ.WorldMatrix.GetDirectionVector((
Base6Directions.Direction)Ĝ[ǣ]);Ŗ.Add(new MyTuple<string,Vector3D,Vector3D,Vector3D,int,MyTuple<double,string>>(đ[ǣ],Vector3D.
TransformNormal(Ɔ.GetPosition()-Ɍ.Translation,ɒ),Vector3D.TransformNormal(ɔ,ɒ),Vector3D.TransformNormal(ɕ(ɔ,Ɔ.WorldMatrix),ɒ),(int)Ɔ.
Status|(ĝ[ǣ]<<4),new MyTuple<double,string>(ę[ǣ],ē[ǣ])));}double ɖ,ɗ;if(!double.TryParse(Ȁ(ȁ(Me.CustomData),"LaunchGap"),out ɖ
)||ɖ<0)ɖ=-1;if(!double.TryParse(Ȁ(ȁ(Me.CustomData),"LaunchSpacing"),out ɗ)||ɗ<0)ɗ=-1;var ɘ=Me.CubeGrid.WorldVolume;var ə=
new MyTuple<string,string,MatrixD,Vector3D,Vector3D,Vector3D>(û,ª,Ɍ,ɍ,Ɏ,ɏ);IGC.SendBroadcastMessage(A,new MyTuple<MyTuple<
string,string,MatrixD,Vector3D,Vector3D,Vector3D>,Vector3D,double,ImmutableArray<MyTuple<string,Vector3D,Vector3D,Vector3D,int
,MyTuple<double,string>>>,MyTuple<double,double>>(ə,ɘ.Center,ɘ.Radius,Ŗ.ToImmutableArray(),new MyTuple<double,double>(ɖ,ɗ
)));}bool Ȏ()=>Ŵ==St.Transit||Ŵ==St.Stage||Ŵ==St.PreDock||Ŵ==St.Align||Ŵ==St.Creep||Ŵ==St.Abort;bool ȏ()=>Ŵ==St.LaunchOut
||Ŵ==St.LaunchHold;bool Ǭ()=>Ś!=null&&!Ś.Closed&&Ś.Status==MyShipConnectorStatus.Connected;void Ȝ(){if(ȏ()||Ŵ==St.
LaunchWait){º="Already launching";return;}ľ=false;if(ŏ){º="Can't launch: still attached to the homebase";return;}if(ŕ||ø==1){º=
"Can't launch - preflight "+Ƅ[ø]+": "+(Ė.Count>0?Ė[0]:"");ɚ(ţ);return;}ő=false;if(Ŵ==St.Parking){ɛ(!(Ŋ||Ť!=null));ǫ(St.Idle);}if(Ȏ()){ɛ(false);º=
"LAUNCH: HOME cancelled";ǫ(St.Idle);ɜ();return;}ǧ(false);if(Ą!=""){º="Can't launch: "+Ą.Split('\n')[0];ɚ(ţ);return;}if(!Ǭ()){º=
"LAUNCH while undocked - AI handover";ɜ();return;}ɝ();double ɟ=ò*ɞ();if(ɟ>0.05){Ø=Á+ɟ;º="LAUNCH queued: slot "+(ò+1)+" of "+ó;ǫ(St.LaunchWait);return;}Ȓ();}
double ɞ()=>ĺ?Ï:(Ô>=0?Ô:3);double ɠ()=>Ļ?Ð:(Õ>=0?Õ:30);void ɝ(){ò=0;ó=1;if(!ť||Á-Ñ>5||ŭ.Count==0)return;var ɡ=new List<string>
();var ɢ=new List<string>();var ɣ=new List<List<int>>();for(int ǣ=0;ǣ<ŭ.Count;ǣ++){string ɤ=ĕ[ǣ]!=""?"g:"+ĕ[ǣ]:"d:"+ŭ[ǣ];
int ɥ=ɡ.IndexOf(ɤ);if(ɥ<0){ɡ.Add(ɤ);ɢ.Add(ŭ[ǣ]);ɣ.Add(new List<int>());ɥ=ɡ.Count-1;}else if(ȷ(ŭ[ǣ],ɢ[ɥ])<0)ɢ[ɥ]=ŭ[ǣ];ɣ[ɥ].
Add(ǣ);}var ɦ=new List<int>();for(int ɥ=0;ɥ<ɡ.Count;ɥ++)ɦ.Add(ɥ);ɦ.Sort((ɧ,ɨ)=>ȷ(ɢ[ɧ],ɢ[ɨ]));double ɩ=ď!=null?ď.CubeGrid.
WorldVolume.Radius:5;double ǈ=2*ɩ+ɠ();double ɪ=ǈ*ǈ;var ɫ=new int[ɡ.Count];string ɭ=ɬ();int ɮ=0,ɯ=0;for(int Ț=0;Ț<ɦ.Count;Ț++){int ɰ
=ɦ[Ț],ɱ=0;while(true){bool ɲ=false;for(int Ȧ=0;Ȧ<Ț&&!ɲ;Ȧ++){int ɳ=ɦ[Ȧ];if(ɫ[ɳ]!=ɱ)continue;foreach(int ǣ in ɣ[ɰ]){foreach
(int ɴ in ɣ[ɳ])if((Ů[ǣ]-Ů[ɴ]).LengthSquared()<ɪ){ɲ=true;break;}if(ɲ)break;}}if(!ɲ)break;ɱ++;}ɫ[ɰ]=ɱ;if(ɱ>ɯ)ɯ=ɱ;foreach(
int ǣ in ɣ[ɰ])if(ŭ[ǣ]==ɭ)ɮ=ɱ;}ò=ɮ;ó=ɯ+1;}void Ȓ(){if(!Ǭ()){º="Launch cancelled - not docked";ǫ(St.Idle);return;}var ɵ=Ś.
OtherConnector;if(ɵ==null){º="Can't launch: dock connector not readable";return;}MatrixD ɷ=ɶ(ɵ);Ų=ɷ;var ɐ=ď.GetShipVelocities();ĭ=ɐ.
LinearVelocity;Į=ɐ.AngularVelocity;į=ď.CenterOfMass;Ö=Á;MatrixD ɒ=MatrixD.Transpose(ɷ);İ=Vector3D.TransformNormal(ď.WorldMatrix.
Forward,ɒ);ı=Vector3D.TransformNormal(ď.WorldMatrix.Up,ɒ);Ă=Ȟ(Ȁ(ɵ.CustomData,"Connect"));ɸ();foreach(var Ȳ in ś)if(!Ȳ.Closed)Ȳ.
Enabled=true;ɹ();for(int ǣ=0;ǣ<6;ǣ++)if(ŵ[ǣ]<=0){Ȑ("No thrust toward "+(Base6Directions.Direction)ǣ+" - can't launch safely");
return;}var ȧ=ď as IMyRemoteControl;if(ȧ!=null)ȧ.SetAutoPilotEnabled(false);ď.DampenersOverride=false;ɺ();Ś.Disconnect();º=
"Launching";ǫ(St.LaunchOut);}void ȝ(string ƭ){if(Ȏ()&&Ŵ!=St.Abort){º="Already homing";return;}ő=true;if(Ǭ()){ǫ(St.Docked);º=
"Already docked";return;}if(ŏ){º="Can't home: still attached to the homebase";return;}if(ǽ()){ɻ("No homebase yet (Homedest=auto)");
return;}if(ȥ()&&ų==""){ɻ("Reserve: no dock assigned");return;}if(ŕ){º="Can't home - NONFUNCTIONAL: "+(Ė.Count>0?Ė[0]:"");ɚ(ţ);
return;}ǧ(false);if(Ą!=""){º="Can't home: "+Ą.Split('\n')[0];ɚ(ţ);return;}if(Ǭ()){ǫ(St.Docked);º="Already docked";return;}
foreach(var Ȳ in ś)if(!Ȳ.Closed)Ȳ.Enabled=true;ɹ();for(int ǣ=0;ǣ<6;ǣ++)if(ŵ[ǣ]<=0){Ȑ("No thrust toward "+(Base6Directions.
Direction)ǣ+" - can't dock safely");return;}var ȧ=ď as IMyRemoteControl;if(ȧ!=null)ȧ.SetAutoPilotEnabled(false);ď.
DampenersOverride=false;ɼ();ô=0;Ü=Á;º=ƭ;ɽ=false;Ɨ=true;Ɩ=false;Ɲ=-1;ơ=0;ƃ.Clear();Č="";ǫ(St.Transit);ɚ(š);}void Ș(string ƭ){Ɨ=false;bool
ɾ=Ǭ();ɛ(ɾ?(bool?)null:true);º=ƭ;ǫ(ɾ?St.Docked:St.Idle);}void Ȑ(string ƭ){Ɨ=false;ɛ(true);º="FAILED: "+ƭ;ǫ(St.Idle);ɚ(ţ);}
void Ȗ(string ƭ){Ɨ=false;º="ABORT: "+ƭ+" - holding at staging point";ǫ(St.Abort);ɚ(ţ);}void ɿ(string ƭ){ô++;if(ô>U){Ȗ(
"Docking failed ("+ƭ+")");return;}º=ƭ+" - retry "+ô+"/"+U;Ý=0;ǫ(St.Stage);}string ɬ()=>ȥ()&&ų!=""?Ȟ(ų):Ȟ(Ā);void ʀ(string Ƈ){if(Ȟ(Ƈ)==Ȟ(ų)
)return;ų=Ƈ;Ŧ=false;}bool ʁ()=>ť&&Ġ.LengthSquared()<0.01&&ġ.LengthSquared()<1e-6;void ʃ(){ɛ(ʁ());ŀ=false;Ł=false;ʂ();ɸ();
º="Docked";Ɯ=-1;Ɩ=false;Ɲ=-1;ǫ(St.Docked);ɚ(Ţ);}void ɛ(bool?ʄ){var ȹ=ď as IMyRemoteControl;if(ȹ!=null&&!ȹ.Closed&&Ŵ==St.
Parking)ȹ.SetAutoPilotEnabled(false);foreach(var Ȳ in ś)if(!Ȳ.Closed)Ȳ.ThrustOverridePercentage=0f;foreach(var ʅ in ŝ){if(ʅ.
Closed)continue;ʅ.SetValueFloat("Pitch",0f);ʅ.SetValueFloat("Yaw",0f);ʅ.SetValueFloat("Roll",0f);ʅ.GyroOverride=false;}if(ʄ.
HasValue&&ď!=null&&!ď.Closed)ď.DampenersOverride=ʄ.Value;}double ʈ(Vector3D ʆ,double ʅ){double ǅ=0;foreach(var ʇ in ś)if(!ʇ.
Closed&&ʇ.IsFunctional)ǅ+=ʇ.MaxEffectiveThrust*Math.Max(0,Vector3D.Dot(ʇ.WorldMatrix.Backward,ʆ));return ǅ/(Math.Max(1,ď.
CalculateShipMass().PhysicalMass)*ʅ);}Vector3D ʎ(){var ʉ=new Vector3D(9,9,9);if(ď==null||ď.Closed||Ś==null||Ś.Closed)return ʉ;Vector3D ʊ=
ď.GetNaturalGravity()+ď.GetArtificialGravity();if(ʊ.LengthSquared()<=0.25)return ʉ;double ʅ=ʊ.Length();MatrixD Ɍ=ď.
WorldMatrix;Vector3D ɂ=Ś.WorldMatrix.Forward;double ʋ=Math.Min(Math.Min(ʈ(Ɍ.Forward,ʅ),ʈ(Ɍ.Backward,ʅ)),Math.Min(ʈ(Ɍ.Left,ʅ),ʈ(Ɍ.
Right,ʅ)));double ʆ=ʈ(-ɂ,ʅ),ʌ=ʈ(ɂ,ʅ);double ʍ=Math.Abs(Vector3D.Dot(ɂ,Ɍ.Up))<0.5?ʈ(Ɍ.Up,ʅ):ʋ;if(Vector3D.Dot(ɂ,Ɍ.Up)>0.5)ʆ=
Math.Min(ʆ,ʋ);if(Vector3D.Dot(ɂ,Ɍ.Up)<-0.5)ʌ=Math.Min(ʌ,ʋ);return new Vector3D(ʆ,ʍ,ʌ);}void ɼ(){if(!ļ)return;foreach(var Ȧ
in ş)if(!Ȧ.Closed&&Ȧ.Enabled)Ȧ.Enabled=false;}void ǫ(St ɱ){Ŵ=ɱ;Û=0;ʏ();}void ʏ(){bool ʐ=Ŵ==St.PreDock||Ŵ==St.Align||Ŵ==St.
Creep||ȏ();bool ʑ=Ŵ==St.Parking||Ŵ==St.Transit||Ŵ==St.Stage||Ŵ==St.Abort||Ŵ==St.LaunchWait;if(ŗ&&ʐ)Runtime.UpdateFrequency=
UpdateFrequency.Update1;else if(č||(ŗ&&ʑ))Runtime.UpdateFrequency=UpdateFrequency.Update10;else Runtime.UpdateFrequency=UpdateFrequency
.Update100;}static void ɚ(IMyTimerBlock Ȳ){if(Ȳ!=null&&!Ȳ.Closed)Ȳ.Trigger();}void ȑ(){bool ɾ=Ǭ();if(Á<è&&(Ŵ==St.Idle||Ŵ
==St.Docked))ɛ(null);if(ɾ&&!ł&&Ś.OtherConnector!=null&&Ȁ(Ś.OtherConnector.CustomData,"Connect")!=""){ł=true;Save();}if(ɾ)ō
=true;if(ɾ&&Ŵ!=St.Docked){ǫ(St.Docked);ŀ=false;Ł=false;ʂ();}else if(!ɾ&&Ŵ==St.Docked){ɺ();if(ď!=null&&!ď.Closed&&!ď.
DampenersOverride){ď.DampenersOverride=true;º="Undocked by hand - dampeners ON";}else º="Undocked";Ɨ=false;ǫ(St.Idle);}if(ɾ){ɼ();var ɇ=Ś
!=null?Ś.OtherConnector:null;string ʒ=ɇ!=null?Ȁ(ɇ.CustomData,"Connect"):"";bool ʓ=ʒ==""||Ȟ(ʒ)==ɬ();if(ʓ){ɸ();return;}if(œ
&&!ȥ()&&ť&&Ŧ&&ñ!=2&&!ŏ&&!ŕ&&ð!=(int)MyShipConnectorStatus.Connected&&Ŵ==St.Docked&&Á-Þ>8){Œ=true;º="Relocating "+ʒ+" -> "+
Ā;Ȓ();}return;}if(Ŵ!=St.Idle)return;if(Î>0&&ť&&Á-Ñ<5&&!(Ŀ&&ȥ())){double ʔ=Vector3D.Distance(Me.GetPosition(),Ŭ.
Translation);if(ʔ<Î*0.8)Ł=false;else if(ʔ>Î&&!Ł){Ł=true;ȝ("Leash: "+(ʔ/1000).ToString("0.0")+" km from home");return;}}if((Ŏ||!ł)&&
!ō&&ť&&Ŧ&&ñ!=2&&!ȥ()&&!ŏ&&!ŕ&&Á-é>5){bool ʕ=false;foreach(var Ɔ in Ż)if(!Ɔ.Closed&&Ɔ.IsUnderControl)ʕ=true;if(!ʕ){ō=true;
ȝ("Auto HOME: joined "+ÿ);return;}}if(ŀ)return;if(ņ&&ă=="EMPTY"){ŀ=true;ȝ("Auto HOME: out of ammo");return;}if(É>0&&Ş.
Count>0){double ʖ=0,ʗ=0;foreach(var Ȧ in Ş)if(!Ȧ.Closed){ʖ+=Ȧ.CurrentStoredPower;ʗ+=Ȧ.MaxStoredPower;}if(ʗ>0&&ʖ/ʗ*100<É){ŀ=
true;ȝ("Auto HOME: battery low");return;}}if(È>0&&Š.Count>0){int ʘ=0;foreach(var Ȧ in Š)if(!Ȧ.Closed&&Ȧ.IsFunctional)ʘ++;
double Ǉ=100.0*(Š.Count-ʘ)/Š.Count;if(Ǉ>=È){ŀ=true;ȝ("Auto HOME: damage "+Ǉ.ToString("0")+"%");}}}void ɺ(){foreach(var Ȧ in Ş)
if(!Ȧ.Closed&&Ȧ.ChargeMode==ChargeMode.Recharge)Ȧ.ChargeMode=ChargeMode.Auto;ň=false;}void Ȍ(){if(Á-ä<2)return;ä=Á;if(!Ǭ()
||!ń){if(ň)ɺ();return;}if(Ŵ!=St.Docked)return;double ʖ=0,ʗ=0,ʙ=0;foreach(var Ȧ in Ş)if(!Ȧ.Closed){ʖ+=Ȧ.CurrentStoredPower;
ʗ+=Ȧ.MaxStoredPower;ʙ+=Ȧ.CurrentInput;}if(ʗ<=0)return;bool ʚ=ʖ/ʗ>=0.995;if(!ň){if(ʙ>0&&!ʚ){foreach(var Ȧ in Ş)if(!Ȧ.
Closed&&Ȧ.ChargeMode==ChargeMode.Auto)Ȧ.ChargeMode=ChargeMode.Recharge;ň=true;}}else if(ʙ<=0||ʚ)ɺ();}void Ȋ(){foreach(var ǯ in
ǋ){if(ǯ.Ǉ||ǯ.ƾ!=0||ǯ.Ƭ!="Docked")continue;if(ǯ.ǃ>ǯ.ǂ&&Á-ǯ.Ʒ<120)continue;if(Á-ǯ.ƹ<20)continue;ǯ.ƹ=Á;Ƞ("LAUNCH",ǯ.ƪ);}}
void ɸ(){if(!Ǭ()||ď==null)return;var ɵ=Ś.OtherConnector;if(ɵ==null)return;string ʛ=Ȟ(Ȁ(ɵ.CustomData,"Connect"));if(ʛ==""||ʛ
!=ɬ())return;MatrixD ɒ=MatrixD.Transpose(ɶ(ɵ));Ĩ=Vector3D.TransformNormal(ď.WorldMatrix.Forward,ɒ);ĩ=Vector3D.
TransformNormal(ď.WorldMatrix.Up,ɒ);ā=ʛ;ũ=Ś.EntityId;ű=true;if(Ŧ&&ť&&Á-Ñ<5){Ī=ĥ;ī=Ħ;Ĭ=ħ;Ľ=true;}}void ʝ(){if(!ű||!Ľ||ā!=ɬ()||!Ŧ)return;
bool ʜ=Vector3D.Distance(ĥ,Ī)>1.0||Vector3D.Dot(Vector3D.Normalize(Ħ),Vector3D.Normalize(ī))<0.996||Vector3D.Dot(Vector3D.
Normalize(ħ),Vector3D.Normalize(Ĭ))<0.996;if(!ʜ)return;ű=false;Ľ=false;º="Dock "+Ā+
" moved - orientation will be re-learned on next dock";}bool ʞ(){if(ű&&ũ!=0&&Ś!=null&&!Ś.Closed&&Ś.EntityId!=ũ){ű=false;Ľ=false;º=
"Docking connector changed - old docked orientation forgotten";}return ű&&ā==ɬ();}bool ʧ(out MatrixD ʟ,out Vector3D ʠ,out Vector3D Ɏ,out Vector3D ʡ){ʟ=MatrixD.Identity;ʠ=Vector3D.
Zero;Ɏ=Vector3D.Zero;ʡ=Vector3D.Zero;if(!ť||!Ŧ)return false;double Ə=Math.Max(0,Math.Min(Á-Ñ,2.0));ʡ=Á-Ñ<2?ģ:Vector3D.Zero;Ɏ
=ġ;Vector3D ɍ=Ġ+ʡ*Ə;Vector3D ɏ=Ģ+Ġ*Ə+ʡ*(0.5*Ə*Ə);Vector3D Ǆ=Ŭ.Translation+Ġ*Ə+ʡ*(0.5*Ə*Ə),ɂ=Ŭ.Forward,ɥ=Ŭ.Up;double ʢ=ġ.
Length(),ʇ=ʢ*Ə;if(ʇ>1e-6){Vector3D Ȩ=ġ/ʢ;Ǆ=ɏ+ʣ(Ŭ.Translation-Ģ,Ȩ,ʇ);ɂ=ʣ(ɂ,Ȩ,ʇ);ɥ=ʣ(ɥ,Ȩ,ʇ);}MatrixD Ɍ=MatrixD.CreateWorld(Ǆ,ɂ,ɥ
);Vector3D ʤ=Ɍ.Translation+Vector3D.TransformNormal(ĥ,Ɍ);Vector3D ʥ=Vector3D.Normalize(Vector3D.TransformNormal(Ħ,Ɍ));
Vector3D ʦ=Vector3D.Normalize(Vector3D.TransformNormal(ħ,Ɍ));ʟ=MatrixD.CreateWorld(ʤ,ʥ,ʦ);ʠ=ɍ+Vector3D.Cross(Ɏ,ʤ-ɏ);return true;
}void ʨ(out MatrixD ʟ,out Vector3D ʠ,out Vector3D Ɏ){double Ə=Á-Ö;Ɏ=Į;Vector3D ɏ=į+ĭ*Ə;Vector3D ʤ=Ų.Translation+ĭ*Ə,ɂ=Ų.
Forward,ɥ=Ų.Up;double ʢ=Į.Length(),ʇ=ʢ*Ə;if(ʇ>1e-6){Vector3D Ȩ=Į/ʢ;ʤ=ɏ+ʣ(Ų.Translation-į,Ȩ,ʇ);ɂ=ʣ(ɂ,Ȩ,ʇ);ɥ=ʣ(ɥ,Ȩ,ʇ);}ʟ=MatrixD.
CreateWorld(ʤ,ɂ,ɥ);ʠ=ĭ+Vector3D.Cross(Į,ʤ-ɏ);}void ȓ(double Ƕ){if(ď==null||ď.Closed||Ś==null||Ś.Closed){Ȑ(
"Lost Remote Control or connector");return;}if(Ś.Status==MyShipConnectorStatus.Connected){Ś.Disconnect();return;}ɹ();Vector3D ʩ=ď.GetShipVelocities().
LinearVelocity;MatrixD ʟ=MatrixD.Identity;Vector3D ʠ=Vector3D.Zero,Ɏ=Vector3D.Zero,ʡ=Vector3D.Zero;bool ʪ=Ă!=""&&Ă==ɬ()&&Á-Ñ<2&&ʧ(out
ʟ,out ʠ,out Ɏ,out ʡ);if(!ʪ){ʨ(out ʟ,out ʠ,out Ɏ);ʡ=Vector3D.Zero;}Vector3D ʫ=ʟ.Translation,ʬ=ʟ.Forward;double ɩ=ď.
CubeGrid.WorldVolume.Radius;double ʭ=Math.Max(Ì,4*ɩ);Vector3D ʮ=Ś.GetPosition();double ʯ=Vector3D.Dot(ʮ-ʫ,ʬ);Vector3D Ư=ʫ+ʬ*ʭ;â=
ʯ;á=ʰ(ď.WorldMatrix.Forward,Vector3D.TransformNormal(İ,ʟ),ď.WorldMatrix.Up,Vector3D.TransformNormal(ı,ʟ),true,Ɏ);if(Ŵ==St
.LaunchOut){double ʱ=Math.Max(2,ɩ);ʲ(Ư,ʠ,ʯ<ʱ?1.0:Í,ʮ,ʩ,ʡ);if(ʯ>=ʭ-1)ǫ(St.LaunchHold);else if(Û>60)Ȑ("Launch timed out");}
else{ʲ(Ư,ʠ,2,ʮ,ʩ,ʡ);double ʳ=(ʩ-ʠ).Length();if((ʳ<1&&Û>0.5)||Û>3){bool ʴ=Ŋ||Ť!=null;ɛ(ʴ?(bool?)false:true);ǫ(St.Idle);if(ľ){
ľ=false;ʀ("");ɛ(true);º="Left the charger - heading to parking";return;}if(!ő)ų="";if(Œ){Œ=false;ȝ("Relocating to "+Ā);
return;}º="Launched"+(ʪ?"":" (dead reckoning)");ɜ();}}}void ȕ(double Ƕ){if(ď==null||ď.Closed||Ś==null||Ś.Closed){Ȑ(
"Lost Remote Control or connector");return;}if(Ś.Status==MyShipConnectorStatus.Connected){ʃ();return;}ɼ();ɹ();Vector3D ʩ=ď.GetShipVelocities().
LinearVelocity;MatrixD ʟ;Vector3D ʵ,Ɏ,ʡ;if(!ʧ(out ʟ,out ʵ,out Ɏ,out ʡ)){if(Á-Ü>10){Ȑ(!ť?"No signal from homebase '"+ÿ+"'":"Dock '"+Ā+
"' not found on homebase");Ɨ=true;return;}ʶ(-ʩ*Q);ʷ(Vector3D.Zero);À="Waiting for homebase signal...";return;}double Ə=Á-Ñ;if(Ə>30){Ȑ(
"Homebase signal lost");Ɨ=true;return;}Vector3D ʫ=ʟ.Translation,ʬ=ʟ.Forward;Ƨ=ʫ;Ƙ=true;Vector3D ʸ=Ĥ+Ġ*Math.Min(Ə,2);double ɩ=ď.CubeGrid.
WorldVolume.Radius;double ʹ=Ò+ɩ+5;double ʺ=Math.Max(3,1.2*ɩ);double ʻ=Math.Max(Ó,ʺ+10);Vector3D ʼ=ʫ+ʬ*ʻ;Vector3D ʽ=ʫ+ʬ*ʺ;Vector3D ʮ
=Ś.GetPosition();double ʾ=(ʩ-ʵ).Length();Vector3D ʿ=ʮ-ʫ;ã=(ʿ-ʬ*Vector3D.Dot(ʿ,ʬ)).Length();â=ʿ.Length();Ű.Clear();ě.Clear
();Ű.Add(ʸ);ě.Add(ʹ);for(int ǣ=0;ǣ<ů.Count;ǣ++){Ű.Add(ů[ǣ]);ě.Add(Ě[ǣ]+ɩ+20);}Vector3D ˁ=Ŵ==St.Transit?ˀ(ʮ,ʫ,ʬ,ʼ,ʻ,Ű,ě):ʼ
;if(Ŵ==St.Transit)ˆ(ʮ,ʩ,ˁ,ʫ);string ˈ=Ŵ+"|"+ˇ+"|"+º;if(ˈ!=Č){Č=ˈ;double ʇ=Vector3D.Dot(ʮ-ʫ,ʬ);ˉ(Ŵ+(ˇ!=""?": "+ˇ:"")+
"  h="+ʇ.ToString("0")+" side="+ã.ToString("0")+(Ŵ==St.Transit?" plane="+í.ToString("0"):"")+" rocks="+ů.Count+(ʞ()?"":
" (orient: connector->dock)"));if(º!=""&&!º.StartsWith("Recall")&&!º.StartsWith("Manual"))ˉ("   "+º);}if(Ŵ!=St.Transit)ˇ="";Vector3D ˊ=ˁ-ʮ;bool ˋ=Ŵ
==St.Transit&&Vector3D.Distance(ʮ,ʼ)>Ê&&ˊ.LengthSquared()>100;if(ˋ)ʰ(ď.WorldMatrix.Forward,Vector3D.Normalize(ˊ),Vector3D.
Zero,Vector3D.Zero,false,Ɏ);else á=ˌ(ʟ,Ɏ);if(Ə>2){ʶ((ʵ-ʩ)*Q);À="Homebase signal weak - holding";return;}if(ñ==2){ʶ((ʵ-ʩ)*Q);
ʷ(Ɏ);À="Dock "+Ā+": facing unknown at homebase - holding. Set DHC Face= on that connector";ˇ="";return;}if(ð==(int)
MyShipConnectorStatus.Connected&&Ŵ!=St.Transit){ʲ(ʼ,ʵ,10,ʮ,ʩ,ʡ);À="Dock occupied - waiting at staging point";return;}if(Ŵ!=St.Creep){float ˍ=
0;foreach(var Ȳ in ś)if(!Ȳ.Closed&&Ȳ.ThrustOverridePercentage>ˍ)ˍ=Ȳ.ThrustOverridePercentage;if(ˍ>=0.9f&&ʾ<0.3)Ý+=Ƕ;else
Ý=0;if(Ý>3){Ý=0;if(Ŵ==St.Transit){Ȑ("Blocked - full thrust but not moving (touching something?)");Ɨ=true;return;}if(Ŵ==St
.Abort){Ȑ("Blocked while backing out to staging");return;}ɿ("Blocked - full thrust but not moving");return;}}switch(Ŵ){
case St.Transit:if(Á<î){ʲ(ʮ,Vector3D.Zero,0,ʮ,ʩ,Vector3D.Zero);À="Rock ahead - braking";}else ʲ(ˁ,ʵ,Æ,ʮ,ʩ,ʡ);if(Vector3D.
Distance(ʮ,ʼ)<5&&ʾ<5)ǫ(St.Stage);break;case St.Stage:ʲ(ʼ,ʵ,5,ʮ,ʩ,ʡ);if(Vector3D.Distance(ʮ,ʼ)<3&&á<MathHelper.ToRadians(3)&&ˎ(Ɏ)
<0.05&&ʾ<1){string ː=ˏ(ʮ,ʫ);if(ː!=""){Ȗ(ː);break;}if(ˑ(ʮ,ʽ)){Û-=Ƕ;À="Drone in the drop column - waiting";break;}Vector3D
ʊ=ď.GetNaturalGravity()+ď.GetArtificialGravity();double ˠ=ʊ.LengthSquared()>0.25?ʈ(-Vector3D.Normalize(ʊ),ʊ.Length()):9;
if(ˠ<1.2){Ȑ("Dock "+Ā+": not enough thrust to hold this pose in gravity ("+ˠ.ToString("0.0")+"x weight)");break;}ǫ(St.
PreDock);}else if(Û>45)Ȗ("Could not turn to docking orientation");break;case St.PreDock:ʲ(ʽ,ʵ,10,ʮ,ʩ,ʡ);if(Vector3D.Distance(ʮ,
ʽ)<0.5&&ʾ<0.5)ǫ(St.Align);else if(Û>60)ɿ("Could not reach pre-dock point");break;case St.Align:ʲ(ʽ,ʵ,2,ʮ,ʩ,ʡ);if(á<
MathHelper.ToRadians(2)&&ˎ(Ɏ)<0.05){ß=double.MaxValue;à=0;õ=0;ǫ(St.Creep);}else if(Û>30)ɿ("Could not align");break;case St.Creep:
if(á>MathHelper.ToRadians(5)){ǫ(St.Align);break;}if(ã>Ë&&Ś.Status!=MyShipConnectorStatus.Connectable){ɿ("Drifted "+ã.
ToString("0.00")+" m off the lane");break;}if(Ś.Status==MyShipConnectorStatus.Connectable){ʲ(ʮ,ʵ,0,ʮ,ʩ,ʡ);if(++õ>=T)Ś.Connect();
}else{õ=0;ʲ(ʫ,ʵ,Ç,ʮ,ʩ,ʡ);}double ɓ=Vector3D.Distance(ʮ,ʫ);if(ɓ<ß-0.05){ß=ɓ;à=0;}else à+=Ƕ;if(à>5)ɿ(
"No progress on final approach");break;case St.Abort:ʲ(ʼ,ʵ,10,ʮ,ʩ,ʡ);break;}}double ˎ(Vector3D ˡ)=>(ď.GetShipVelocities().AngularVelocity-ˡ).Length();
double ˌ(MatrixD ʟ,Vector3D Ɏ){if(ʞ())return ʰ(ď.WorldMatrix.Forward,Vector3D.TransformNormal(Ĩ,ʟ),ď.WorldMatrix.Up,Vector3D.
TransformNormal(ĩ,ʟ),true,Ɏ);return ʰ(Ś.WorldMatrix.Forward,-ʟ.Forward,Vector3D.Zero,Vector3D.Zero,false,Ɏ);}bool ɽ=false;string ˇ="";
Vector3D ˀ(Vector3D ʮ,Vector3D ʫ,Vector3D ɂ,Vector3D ʼ,double ʻ,List<Vector3D>ˢ,List<double>ˣ){Vector3D ʳ=ʮ-ʫ;double Ǳ=Vector3D.
Dot(ʳ,ɂ);Vector3D ˤ=ʳ-ɂ*Ǳ;double ˬ=ˤ.Length();Vector3D ˮ=ˬ>0.01?ˤ/ˬ:Vector3D.Zero;double Ͱ=ʻ;var ͱ=new bool[ˢ.Count];for(
int ǣ=0;ǣ<ˢ.Count;ǣ++)if((ʼ-ˢ[ǣ]).LengthSquared()<ˣ[ǣ]*ˣ[ǣ]){ͱ[ǣ]=true;Ͱ=Math.Max(Ͱ,Vector3D.Dot(ˢ[ǣ]-ʫ,ɂ)+ˣ[ǣ]+5);}í=Ͱ;if(
Ǳ>0&&ˬ<Ǳ*0.45&&Ǳ>=Ͱ-15){ˇ="On axis - closing to staging";ɽ=true;return ʼ;}if(Ǳ>0&&ˬ<Ǳ*0.45&&Ǳ<=Ͱ+5){ˇ=
"On axis - closing to staging";ɽ=true;return ʼ;}if(ɽ&&Ǳ<Ͱ-15)ɽ=false;if(!ɽ&&Ǳ>=Ͱ-5)ɽ=true;Vector3D Ͳ;if(ɽ){Ͳ=ˬ>5?ʫ+ɂ*Math.Max(Ͱ,Math.Min(Ǳ,Ͱ+50)):ʼ;ˇ=
ˬ>5?"Lining up in front of dock":"On axis - closing to staging";}else{double ͳ=Ͱ-Ǳ;double ʹ=ˬ<=ʻ?ˬ:Math.Max(ʻ,ˬ-ͳ);Ͳ=ʫ+ɂ*
Ͱ+ˮ*ʹ;ˇ="Moving out in front of dock";}for(int ǣ=0;ǣ<ˢ.Count;ǣ++){Vector3D Ɂ=ʮ-ˢ[ǣ];double Ͷ=Ɂ.Length();if(Ͷ>=ˣ[ǣ]||Ͷ<1)
continue;if(ͱ[ǣ]&&Ǳ>0&&!ɽ){ˇ="Climbing out in front of dock";return ʮ+ɂ*Math.Max(10,Ͱ-Ǳ);}if(!ͱ[ǣ]||Ǳ<=0){ˇ=ǣ==0?
"Getting clear of homebase":"Getting clear of asteroid";return ˢ[ǣ]+Ɂ/Ͷ*(ˣ[ǣ]+10);}}return ͷ(ʮ,Ͳ,ˢ,ˣ,ɽ?ͱ:null);}Vector3D ͷ(Vector3D ʤ,Vector3D ɱ,
List<Vector3D>ˢ,List<double>ˣ,bool[]ͺ){Vector3D ͻ=ɱ-ʤ;double ͼ=ͻ.LengthSquared();int ͽ=-1;double Ά=2;for(int ǣ=0;ǣ<ˢ.Count;ǣ
++){if(ͺ!=null&&ͺ[ǣ])continue;double Ȳ=ͼ>0?MathHelper.Clamp(Vector3D.Dot(ˢ[ǣ]-ʤ,ͻ)/ͼ,0.0,1.0):0;if((ʤ+ͻ*Ȳ-ˢ[ǣ]).
LengthSquared()<ˣ[ǣ]*ˣ[ǣ]&&Ȳ<Ά){Ά=Ȳ;ͽ=ǣ;}}if(ͽ<0)return ɱ;if(ͽ>0)ˇ="Routing around asteroid";Vector3D Ɔ=ˢ[ͽ];double ʹ=ˣ[ͽ];Vector3D Ɂ
=ʤ-Ɔ;double Ͷ=Ɂ.Length();Vector3D Έ=Ɂ/Ͷ,Ή=Vector3D.Normalize(ɱ-Ɔ);Vector3D Ί=Ή-Έ*Vector3D.Dot(Ή,Έ);if(Ί.LengthSquared()<
1e-6)Ί=Vector3D.CalculatePerpendicularVector(Έ);Ί.Normalize();return Ɔ+(Έ*Math.Cos(0.5)+Ί*Math.Sin(0.5))*(ʹ*1.15);}string ˏ(
Vector3D ʮ,Vector3D ƫ){double ʔ=Vector3D.Distance(ʮ,ƫ);foreach(var Ό in Ɓ){if(Ό.Closed||!Ό.IsFunctional||!Ό.CanScan(ƫ))continue;
var Ύ=Ό.Raycast(ƫ);if(Ύ.IsEmpty()||!Ύ.HitPosition.HasValue)return"";double Ώ=Vector3D.Distance(ʮ,Ύ.HitPosition.Value);if(Ύ.
Type==MyDetectedEntityType.Asteroid&&Ώ<ʔ-3)return"Lane blocked: rock "+Ώ.ToString("0")+" m along the way to the dock";return
"";}return"";}void ˉ(string Ȳ){ƃ.Add("+"+(Á-Ü).ToString("0")+"s "+Ȳ);if(ƃ.Count>10)ƃ.RemoveAt(0);}void ˆ(Vector3D ʮ,
Vector3D ʩ,Vector3D Ͳ,Vector3D ƫ){if(Ɓ.Count==0)return;ù=(ù+1)%3;double Ƈ=ʩ.Length();double ΐ=Ƈ*Ƈ/(2*Math.Max(æ,0.1));Vector3D Α
;double Β;if(ù==0){if(Ƈ<2)return;Α=ʩ/Ƈ;Β=MathHelper.Clamp(ΐ*1.5+100,150,3000);}else{Vector3D Γ=(ù==1?Ͳ:ƫ)-ʮ;double Δ=Γ.
Length();if(Δ<20)return;Α=Γ/Δ;Β=Math.Min(Δ,3000);}Vector3D Ε=ʮ+Α*Β;foreach(var Ό in Ɓ){if(Ό.Closed||!Ό.IsFunctional||!Ό.
CanScan(Ε))continue;var Ύ=Ό.Raycast(Ε);if(Ύ.IsEmpty()||Ύ.Type!=MyDetectedEntityType.Asteroid)return;if(!Ƃ.Contains(Ύ.EntityId))
{var Ζ=Ύ.BoundingBox;Ƃ.Add(Ύ.EntityId);ů.Add(Ζ.Center);Ě.Add(Ζ.HalfExtents.Length());if(Ƃ.Count>8){Ƃ.RemoveAt(0);ů.
RemoveAt(0);Ě.RemoveAt(0);}º="Asteroid spotted ("+(Ζ.HalfExtents.Length()/1000).ToString("0.0")+" km) - routing around it";}if(ù
==0&&Ύ.HitPosition.HasValue&&Vector3D.Distance(ʮ,Ύ.HitPosition.Value)<ΐ+40)î=Á+1;return;}}void ʲ(Vector3D Ư,Vector3D Η,
double Θ,Vector3D ʮ,Vector3D ʩ,Vector3D Ι){Κ(ref Ư,ref Θ,ʮ,ʩ,Η);Vector3D Γ=Ư-ʮ;double ɓ=Γ.Length();double ɱ=0;if(ɓ>0.02)ɱ=Math
.Min(Θ,Math.Min(Math.Sqrt(2*æ*ɓ)*0.8,2*ɓ));Vector3D Λ=Η+(ɓ>0.02?Γ/ɓ*ɱ:Vector3D.Zero);ʶ((Λ-ʩ)*Q+Ι);}void ʶ(Vector3D Ț){
Vector3D Μ=(Ț-ď.GetNaturalGravity())*å;MatrixD ʢ=ď.WorldMatrix;for(int ǣ=0;ǣ<6;ǣ++){double Ν=Vector3D.Dot(Μ,ʢ.GetDirectionVector
((Base6Directions.Direction)ǣ));float Ξ=(Ν>0&&ŵ[ǣ]>0)?(float)Math.Min(1.0,Ν/ŵ[ǣ]):0f;foreach(var Ȳ in Ŝ[ǣ])if(!Ȳ.Closed)Ȳ
.ThrustOverridePercentage=Ξ;}}void ɹ(){å=ď.CalculateShipMass().PhysicalMass;if(å<=0)å=1;double Ο=double.MaxValue;for(int
ǣ=0;ǣ<6;ǣ++){double ɱ=0;foreach(var Ȳ in Ŝ[ǣ])if(!Ȳ.Closed&&Ȳ.IsFunctional)ɱ+=Ȳ.MaxEffectiveThrust;ŵ[ǣ]=ɱ;Ο=Math.Min(Ο,ɱ/
å);}æ=Math.Max(0.05,Ο*P);}double ʰ(Vector3D Π,Vector3D Ρ,Vector3D Σ,Vector3D Τ,bool Υ,Vector3D ˡ){double Φ=MathHelper.
Clamp(Vector3D.Dot(Π,Ρ),-1.0,1.0);double Χ=Math.Acos(Φ),Ψ=0;Vector3D Ω=Vector3D.Cross(Π,Ρ);double Ϊ=Ω.Length();Vector3D ʢ=
Vector3D.Zero;if(Ϊ>1e-6)ʢ=Ω/Ϊ*Math.Min(Χ*N,O);else if(Φ<0)ʢ=Vector3D.CalculatePerpendicularVector(Π)*O;if(Υ){Vector3D Ț=Σ-Ρ*
Vector3D.Dot(Σ,Ρ);Vector3D Ȧ=Τ-Ρ*Vector3D.Dot(Τ,Ρ);if(Ț.LengthSquared()>1e-6&&Ȧ.LengthSquared()>1e-6){Ț.Normalize();Ȧ.Normalize(
);double Ϋ=Math.Atan2(Vector3D.Dot(Vector3D.Cross(Ț,Ȧ),Ρ),Vector3D.Dot(Ț,Ȧ));Ψ=Math.Abs(Ϋ);if(Χ<0.5)ʢ+=Ρ*MathHelper.Clamp
(Ϋ*N,-O,O);}}ʷ(ʢ+ˡ);return Math.Max(Χ,Ψ);}void ʷ(Vector3D ʢ){foreach(var ʅ in ŝ){if(ʅ.Closed)continue;Vector3D ά=Vector3D
.TransformNormal(ʢ,MatrixD.Transpose(ʅ.WorldMatrix));ʅ.SetValueFloat("Pitch",(float)(ά.X*W.X*S));ʅ.SetValueFloat("Yaw",(
float)(ά.Y*W.Y*S));ʅ.SetValueFloat("Roll",(float)(ά.Z*W.Z*S));ʅ.GyroOverride=true;}}static Vector3D ʣ(Vector3D Ƈ,Vector3D Ȩ,
double ʇ){double Ɔ=Math.Cos(ʇ),ɱ=Math.Sin(ʇ);return Ƈ*Ɔ+Vector3D.Cross(Ȩ,Ƈ)*ɱ+Ȩ*Vector3D.Dot(Ȩ,Ƈ)*(1-Ɔ);}void Ƿ(){while(Ř.
HasPendingMessage){var έ=Ř.AcceptMessage();if(!ŗ||έ.Source==IGC.Me)continue;if(!(έ.Data is MyTuple<MyTuple<string,string,MatrixD,Vector3D
,Vector3D,Vector3D>,Vector3D,double,ImmutableArray<MyTuple<string,Vector3D,Vector3D,Vector3D,int,MyTuple<double,string>>>
,MyTuple<double,double>>))continue;var ɓ=(MyTuple<MyTuple<string,string,MatrixD,Vector3D,Vector3D,Vector3D>,Vector3D,
double,ImmutableArray<MyTuple<string,Vector3D,Vector3D,Vector3D,int,MyTuple<double,string>>>,MyTuple<double,double>>)έ.Data;
var Ǳ=ɓ.Item1;if(ǽ()){if(Ǳ.Item2==ª){double ή=Vector3D.Distance(Me.GetPosition(),Ǳ.Item3.Translation);if(ċ!=""&&Ȟ(ċ)==Ȟ(Ǳ.
Item1)&&ū!=έ.Source)Ŕ=true;if(ή<ë){ë=ή;ċ=Ǳ.Item1;ū=έ.Source;}}continue;}if(Ȟ(Ǳ.Item1)!=Ȟ(ÿ))continue;if(Ǳ.Item2!=ª){ŧ=true;
continue;}ŧ=false;if(ť&&Ũ!=0&&έ.Source!=Ũ&&Á-Ñ<5){ì=Á;continue;}double ί=Á-Ñ;if(ť&&ί>0.05&&ί<2){Vector3D Ț=(Ǳ.Item4-Ġ)/ί;if(Ț.
LengthSquared()>2500)Ț=Vector3D.Normalize(Ț)*50;ģ=ģ*0.5+Ț*0.5;}else if(ί>=2)ģ=Vector3D.Zero;Ũ=έ.Source;Ŭ=Ǳ.Item3;Ġ=Ǳ.Item4;ġ=Ǳ.Item5;
Ģ=Ǳ.Item6;Ĥ=ɓ.Item2;Ò=ɓ.Item3;if(!ť)é=Á;Ñ=Á;ť=true;Ô=ɓ.Item5.Item1;Õ=ɓ.Item5.Item2;Ŧ=false;ŭ.Clear();Ů.Clear();ĕ.Clear();
string ΰ=ɬ();foreach(var Ȩ in ɓ.Item4){if((Ȩ.Item5&15)==(int)MyShipConnectorStatus.Connected){ŭ.Add(Ȩ.Item1);Ů.Add(Ȩ.Item2);ĕ.
Add(Ȩ.Item6.Item2);}if(Ȩ.Item1==ΰ){ĥ=Ȩ.Item2;Ħ=Ȩ.Item3;ħ=Ȩ.Item4;ð=Ȩ.Item5&15;ñ=Ȩ.Item5>>4;Ó=Ȩ.Item6.Item1;Ŧ=true;}}ʝ();}
while(ř.HasPendingMessage){var έ=ř.AcceptMessage();if(ŗ&&έ.Source!=IGC.Me)α(έ);}while(IGC.UnicastListener.HasPendingMessage){
var έ=IGC.UnicastListener.AcceptMessage();if(!ŗ)continue;if(έ.Tag==B)α(έ);else if(έ.Tag==J&&έ.Data is int){if(έ.Source==Ũ)ƙ
=(int)έ.Data;}else if(έ.Tag==G&&έ.Data is MyTuple<string,string,string,Vector3D>){var Ƈ=(MyTuple<string,string,string,
Vector3D>)έ.Data;if(Ȟ(Ƈ.Item1)==Ȟ(ÿ)&&Ƈ.Item2==ª&&έ.Source==Ũ)β(Ƈ.Item3,Ƈ.Item4);}else if(έ.Tag==E&&έ.Data is MyTuple<string,
string,string,string,string>){var Ț=(MyTuple<string,string,string,string,string>)έ.Data;if(Ȟ(Ț.Item1)!=Ȟ(ÿ)||Ț.Item2!=ª)
continue;if(Ũ!=0&&έ.Source!=Ũ)continue;γ(Ț.Item3,Ț.Item4,Ț.Item5);}}while(ƒ.HasPendingMessage){var έ=ƒ.AcceptMessage();if(ŗ&&έ.
Source!=IGC.Me)δ(έ.Data);}while(Ŷ.HasPendingMessage){var έ=Ŷ.AcceptMessage();if(č&&έ.Source!=IGC.Me)ε(έ);}}void Ǥ(){ű=false;if
(string.IsNullOrEmpty(Storage))return;var ζ=Storage.Split('\n');foreach(var η in ζ){var ʤ=η.Split('|');if(ʤ[0]=="L"&&ʤ.
Length>=5){int ɧ,ɨ,θ;if(int.TryParse(ʤ[1],out ɧ)&&int.TryParse(ʤ[2],out ɨ)&&int.TryParse(ʤ[3],out θ)&&ι(ʤ[4])!=null)ǰ.Add(new
κ{ǲ=new Vector3I(ɧ,ɨ,θ),ǳ=ι(ʤ[4]),λ=false});continue;}if(ʤ[0]=="A"&&ʤ.Length>=4){long.TryParse(ʤ[1],out ǎ);float.TryParse
(ʤ[2],out Ǟ);float.TryParse(ʤ[3],out ǟ);continue;}if((ʤ[0]=="DH2"||ʤ[0]=="DH3")&&ʤ.Length>=4){Vector3D ɂ,ɥ;if(!μ(ʤ[2],out
ɂ)||!μ(ʤ[3],out ɥ))continue;ā=ʤ[1];Ĩ=ɂ;ĩ=ɥ;ű=true;Ľ=false;Vector3D ν,ξ,ο;ũ=0;if(ʤ[0]=="DH3"&&ʤ.Length>=9)long.TryParse(ʤ[
8],out ũ);if(ũ==0){ű=false;continue;}if(ʤ[0]=="DH3"&&ʤ.Length>=8&&ʤ[4]=="1"&&μ(ʤ[5],out ν)&&μ(ʤ[6],out ξ)&&μ(ʤ[7],out ο))
{Ī=ν;ī=ξ;Ĭ=ο;Ľ=true;}}else if(ʤ[0]=="S"&&ʤ.Length>=4){long.TryParse(ʤ[1],out Ū);Ő=ʤ[2]=="1";ć=ʤ[3];ł=ʤ.Length>=5&&ʤ[4]==
"1";ź=ʤ.Length>=6&&ʤ[5]=="1";}else if(ʤ[0]=="O"&&ʤ.Length>=2)long.TryParse(ʤ[1],out Ǎ);else if(ʤ[0]=="R"&&ʤ.Length>=6){var
ǯ=new Ǌ();if(!long.TryParse(ʤ[1],out ǯ.ƅ))continue;ǯ.ƪ=ʤ[2];ǯ.ƫ=ʤ[3];ǯ.ǆ=ʤ[4]=="1";ǯ.Ǉ=ʤ[5]=="1";if(ʤ.Length>=7)ǯ.ų=ʤ[6];
if(ʤ.Length>=8)int.TryParse(ʤ[7],out ǯ.ƌ);if(ʤ.Length>=9)ǯ.Ʃ=ʤ[8];ƚ=Math.Max(ƚ,ǯ.ƌ);ǯ.Ǝ=0;ǯ.ƴ=ǋ.Count;ǯ.ƾ=0;ǯ.Ƭ=
"(not heard since reload)";ǋ.Add(ǯ);}}}void ǥ(bool π){string ρ=ȁ(Me.CustomData);string ς=ÿ,σ=Ā;bool τ=č,υ=ŗ;û=Ȁ(ρ,"Homebase");ÿ=Ȁ(ρ,"Homedest");Ā=
Ȁ(ρ,"Connect");ª=Ȁ(ρ,"Key");Æ=φ(ρ,"Speed",60,5,100);Ç=φ(ρ,"Creep",0.5,0.1,3);Ê=φ(ρ,"AlignDist",100,0,5000);Ë=φ(ρ,
"Lateral",0.5,0.1,5);Ì=φ(ρ,"LaunchClear",30,5,500);Í=φ(ρ,"LaunchSpeed",10,1,50);Ï=φ(ρ,"LaunchGap",3,0,60);Ð=φ(ρ,"LaunchSpacing",
30,0,1000);ĺ=Ȁ(ρ,"LaunchGap")!="";Ļ=Ȁ(ρ,"LaunchSpacing")!="";Î=φ(ρ,"Leash",0,0,100000);È=φ(ρ,"AutoHome Damage",0,0,95);É=φ
(ρ,"AutoHome Battery",0,0,95);ļ=χ(ρ,"DisableAI",true);Ŋ=χ(ρ,"LaunchAI",false);Ɠ=χ(ρ,"Peers",true);ƞ=φ(ρ,"Ring",500,50,
10000);Ō=χ(ρ,"Combat",true);ŋ=χ(ρ,"Rename",true);ŷ=χ(ρ,"AI Setup",true);œ=χ(ρ,"Relocate",true);Ŏ=χ(ρ,"AutoHome Join",false);ç
=φ(ρ,"AI Speed",30,5,1000);Ń=χ(ρ,"FirstDock",true);ń=χ(ρ,"Charge",true);Ņ=χ(ρ,"AmmoGate",true);ņ=χ(ρ,"AutoHome Ammo",true
);Ň=χ(ρ,"AI Override",false);Ÿ=χ(ρ,"AI Precision",false);Ź=χ(ρ,"AI Avoid",true);ö=(int)φ(ρ,"AI Scan",5,1,120);Ĉ=Ȁ(ρ,
"AI Pattern");ĉ=Ȁ(ρ,"AI Priority");ą=Ȁ(ρ,"Name");string ψ=Ȁ(ρ,"BlockPattern");Ć=ψ.Contains("<drone>")&&ψ.Contains("<block>")?ψ:
"<drone> - <block>";string Έ=Ȁ(ρ,"DockPattern");ǘ=Έ!=""?Έ:"Dock-##";string ω=Ȁ(ρ,"NamePattern");Ǘ=ω!=""?ω:"Drone-##";ǐ=φ(ρ,"Lease",600,30,
86400);ǒ=φ(ρ,"ChargeLeave",50,5,100);Ǔ=φ(ρ,"ChargeMin",25,0,95);ǔ=φ(ρ,"ChargeGap",20,0,90);Ǖ=φ(ρ,"ChargeStay",60,0,3600);ǚ=Ȁ(
ρ,"Park");ǖ=φ(ρ,"ParkSpacing",40,10,500);Ǚ=ϊ(Me.CustomData);č=û!="";ŗ=ÿ!="";string ϋ=ρ.Replace("\r","");if(!π&&ϋ!=µ)º=
"Config updated";if(Ȟ(ς)!=Ȟ(ÿ)||Ȟ(σ)!=Ȟ(Ā)){ť=false;Ŧ=false;Ũ=0;ģ=Vector3D.Zero;Þ=Á;if(Ȟ(ς)!=Ȟ(ÿ)&&!π){Ū=0;Ƃ.Clear();ů.Clear();Ě.Clear()
;}}µ=ϋ;if(π||τ!=č||υ!=ŗ)ʏ();}void ǧ(bool ό){Ą="";if(!ŗ)return;var ȴ=new List<IMyShipController>();GridTerminalSystem.
GetBlocksOfType(ȴ,Ȧ=>Ȧ.IsSameConstructAs(Me)&&Ȧ.IsFunctional);ď=null;foreach(var Ɔ in ȴ)if(Ɔ is IMyRemoteControl&&Ɔ.CustomName.Contains
("[DHC]")){ď=Ɔ;break;}if(ď==null)foreach(var Ɔ in ȴ)if(Ɔ is IMyRemoteControl){ď=Ɔ;break;}if(ď==null&&ȴ.Count>0)ď=ȴ[0];if(
ď==null)Ą+="No Remote Control or cockpit\n";Ż=ȴ;var ȵ=new List<IMyShipConnector>();GridTerminalSystem.GetBlocksOfType(ȵ,Ȧ
=>Ȧ.IsSameConstructAs(Me)&&Ȁ(Ȧ.CustomData,"Connect")=="");Ś=null;foreach(var Ɔ in ȵ)if(Ɔ.CustomName.Contains("[DHC]")){Ś=Ɔ
;break;}if(Ś==null&&ȵ.Count==1)Ś=ȵ[0];if(Ś==null)Ą+=ȵ.Count==0?"No connector\n":
"Several connectors - add [DHC] to the docking one\n";GridTerminalSystem.GetBlocksOfType(ś,Ȧ=>Ȧ.IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(ŝ,Ȧ=>Ȧ.
IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(Ş,Ȧ=>Ȧ.IsSameConstructAs(Me));for(int ǣ=0;ǣ<6;ǣ++)Ŝ[ǣ].Clear();if(ď!=null)
foreach(var Ȳ in ś)Ŝ[(int)ď.WorldMatrix.GetClosestDirection(Ȳ.WorldMatrix.Backward)].Add(Ȳ);if(ś.Count==0)Ą+="No thrusters\n";
if(ŝ.Count==0)Ą+="No gyros\n";if(Ā=="")Ą+="Set 'DHC Connect=<dock>' (or auto) in this PB's Custom Data\n";var ύ=new List<
IMyFunctionalBlock>();GridTerminalSystem.GetBlocksOfType(ύ,Ȧ=>Ȧ.IsSameConstructAs(Me)&&ώ(Ȧ));ş=ύ;var Ϗ=new List<IMyTimerBlock>();
GridTerminalSystem.GetBlocksOfType(Ϗ,Ȧ=>Ȧ.IsSameConstructAs(Me)&&Ȧ.CustomName.Contains("[DHC]"));š=Ţ=ţ=Ť=null;foreach(var Ȳ in Ϗ){string Ȭ
=Ȳ.CustomName.ToLower();if(Ȭ.Contains("homing"))š=Ȳ;else if(Ȭ.Contains("docked"))Ţ=Ȳ;else if(Ȭ.Contains("failed"))ţ=Ȳ;
else if(Ȭ.Contains("launched"))Ť=Ȳ;}GridTerminalSystem.GetBlocksOfType(Ž,Ȧ=>Ȧ.IsSameConstructAs(Me));GridTerminalSystem.
GetBlocksOfType(ž,Ȧ=>Ȧ.IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(ſ,Ȧ=>Ȧ.IsSameConstructAs(Me));GridTerminalSystem.
GetBlocksOfType(ƀ,Ȧ=>Ȧ.IsSameConstructAs(Me));Ɓ.Clear();if(ď!=null){var ϐ=new List<IMyCameraBlock>();GridTerminalSystem.GetBlocksOfType
(ϐ,Ȧ=>Ȧ.IsSameConstructAs(Me));foreach(var Ɔ in ϐ){Ɔ.EnableRaycast=true;Ɓ.Add(Ɔ);}}ϑ();if(ό)ʂ();}void ϑ(){ż.Clear();ż.Add
(Me.GetSurface(0));var ϒ=new List<IMyTerminalBlock>();GridTerminalSystem.GetBlocksOfType(ϒ,Ȧ=>Ȧ.IsSameConstructAs(Me)&&Ȧ
is IMyTextSurfaceProvider&&Ȧ!=Me&&Ȧ.CustomName.Contains("[DHC"));foreach(var Ȧ in ϒ){var ϓ=(IMyTextSurfaceProvider)Ȧ;
string Ȭ=Ȧ.CustomName;if(Ȧ is IMyTextPanel&&Ȭ.Contains("[DHC]")){ż.Add((IMyTextSurface)Ȧ);continue;}int ǣ=0;while((ǣ=Ȭ.IndexOf
("[DHC:",ǣ))>=0){int ϔ=Ȭ.IndexOf(']',ǣ);int ϕ;if(ϔ>ǣ&&int.TryParse(Ȭ.Substring(ǣ+4,ϔ-ǣ-4),out ϕ)&&ϕ>=1&&ϕ<=ϓ.SurfaceCount
)ż.Add(ϓ.GetSurface(ϕ-1));ǣ+=4;}}}void ʂ()=>GridTerminalSystem.GetBlocksOfType(Š,Ȧ=>Ȧ.IsSameConstructAs(Me));static bool
ώ(IMyTerminalBlock Ȧ){string Ȳ=Ȧ.BlockDefinition.TypeIdString;return Ȳ.Contains("FlightMovement")||Ȳ.Contains(
"OffensiveCombat")||Ȳ.Contains("DefensiveCombat")||Ȳ.Contains("BasicMission")||Ȳ.Contains("PathRecorder");}static string[]Ɇ={"Forward",
"Backward","Left","Right","Up","Down"};void Ǫ(){Ė.Clear();ė.Clear();Ę.Clear();if(!ŗ){ø=0;ŕ=false;return;}bool ϖ=false,ɵ=false;if(ď
==null||ď.Closed){Ė.Add("MISSING: Remote Control");ϖ=true;}else if(!ď.IsFunctional){Ė.Add("DAMAGED: "+ď.CustomName);ϖ=true
;}else Ę.Add("Control");if(Ś==null||Ś.Closed){Ė.Add(Ą.Contains("Several connectors")?
"MISSING: tag the docking connector [DHC]":"MISSING: Connector");ϖ=true;}else if(!Ś.IsFunctional){Ė.Add("DAMAGED: "+Ś.CustomName);ϖ=true;}else Ę.Add("Connector");
int ʅ=0;foreach(var ϗ in ŝ)if(!ϗ.Closed&&ϗ.IsFunctional)ʅ++;if(ʅ==0){Ė.Add(ŝ.Count==0?"MISSING: Gyroscope":
"DAMAGED: all gyroscopes");ϖ=true;}else Ę.Add("Gyros "+ʅ);double å=ď!=null&&!ď.Closed?Math.Max(1,ď.CalculateShipMass().PhysicalMass):1;if(ď!=null
&&!ď.Closed){var Ϙ=new List<string>();double ϙ=double.MaxValue;for(int ǣ=0;ǣ<6;ǣ++){double Ȳ=0;foreach(var ʇ in Ŝ[ǣ])if(!ʇ
.Closed&&ʇ.IsFunctional)Ȳ+=ʇ.MaxThrust;if(Ȳ<=0)Ϙ.Add(Ɇ[ǣ]);ϙ=Math.Min(ϙ,Ȳ/å);}if(Ϙ.Count>0){Ė.Add(
"MISSING thrust toward: "+string.Join(", ",Ϙ));ϖ=true;}else{Ę.Add("Thrust 6/6");if(ϙ<2)ė.Add("Weak thrust in one direction ("+ϙ.ToString("0.0")+
" m/s2) - slow docking");}Vector3D Ϛ=ď.GetNaturalGravity();double ϛ=Ϛ.Length();if(ϛ>0.5){double Ϝ=ʈ(-Ϛ/ϛ,ϛ);if(Ϝ<1.0){Ė.Add(
"Can't hover: lift "+Ϝ.ToString("0.00")+"x weight");ϖ=true;}else if(Ϝ<1.5)ė.Add("Lift only "+Ϝ.ToString("0.0")+
"x weight - may not hover loaded");}}bool ϝ=false;foreach(var Ϟ in ž){if(Ϟ.Closed||!Ϟ.IsFunctional)continue;var ϟ=Ϟ as IMyBatteryBlock;if(ϟ!=null?ϟ.
CurrentStoredPower>0:Ϟ.MaxOutput>0)ϝ=true;}if(!ϝ){Ė.Add("MISSING: Power (battery / reactor / engine)");ϖ=true;}else Ę.Add("Power");bool Ϡ=
false;foreach(var Ț in Ž)if(!Ț.Closed&&Ț.IsFunctional&&Ț.Enabled&&Ț.EnableBroadcasting)Ϡ=true;if(!Ϡ){Ė.Add(Ž.Count==0?
"MISSING: Antenna":"Antenna off, damaged or not broadcasting");ɵ=true;}else Ę.Add("Antenna");if(Ō){bool ϡ=false,ɇ=false,Ϣ=false;foreach(
var Ȧ in ş){if(Ȧ.Closed||!Ȧ.IsFunctional)continue;string Ȳ=Ȧ.BlockDefinition.TypeIdString;if(Ȳ.Contains("FlightMovement"))ϡ
=true;if(Ȳ.Contains("OffensiveCombat"))ɇ=true;if(Ȧ.GetProperty("ActivateBehavior")!=null||Ȧ.GetActionWithName(
"ActivateBehavior_On")!=null)Ϣ=true;}if(!ϡ){Ė.Add("MISSING: AI Flight (Move) block");ɵ=true;}else Ę.Add("AI Flight");if(!ɇ){Ė.Add(
"MISSING: AI Offensive (Combat) block");ɵ=true;}else Ę.Add("AI Offensive");if(!Ŋ&&Ť==null)ė.Add("No [DHC] Launched timer - AI won't turn on after launch");
foreach(var Ȧ in ş){var ϣ=Ȧ as IMyFlightMovementBlock;if(ϣ==null||ϣ.Closed)continue;double ϓ=ŷ?ç:ϣ.SpeedLimit;if(ϓ<15)ė.Add(
"AI Flight speed limit "+ϓ.ToString("0")+" m/s - drone will be slow in combat");}if(ŷ)Ę.Add("AI setup "+ç.ToString("0")+"m/s scan "+ö+"s");if(Ŋ
&&(ϡ||ɇ)&&!Ϣ)ė.Add("Script can't switch AI behavior on here - keep a [DHC] Launched timer");int ʢ=0;foreach(var Ϥ in ſ)if(
!Ϥ.Closed&&Ϥ.IsFunctional)ʢ++;if(ʢ==0)ė.Add("No weapons - AI Offensive has nothing to fire");else Ę.Add("Weapons "+ʢ);}if
(Ā==""){Ė.Add("Not set: DHC Connect (dock name or auto)");ɵ=true;}int ϥ=0;foreach(var Ɔ in Ɓ)if(!Ɔ.Closed&&Ɔ.IsFunctional
)ϥ++;if(ϥ==0)ė.Add("No camera - can't see asteroids on the way home");else Ę.Add("Cameras "+ϥ);if(ŏ)ė.Add("Attached ("+Ϧ+
") - waiting for release");if(ǽ())ė.Add("Looking for a homebase (Homedest=auto)");else if(ŧ)ė.Add("KEY MISMATCH with homebase '"+ÿ+"'");else if(Á
-ì<10)ė.Add("Two homebases named '"+ÿ+"' with the same key - ignoring the second. Rename one.");else if(!ť||Á-Ñ>10)ė.Add(
"No signal from homebase '"+ÿ+"'");else if(!ȥ()&&!Ŧ)ė.Add("Dock '"+Ā+"' not found on homebase");else if(!ȥ()&&ñ==2)ė.Add("Dock '"+Ā+
"' facing UNKNOWN - won't approach it (set DHC Face=)");else if(!ȥ()&&ñ==1)ė.Add("Dock '"+Ā+"' facing is a guess (unconfirmed)");if(ȥ())ė.Add(Ȟ(Ā)=="auto"?
"Waiting for the homebase to assign a dock":"Reserve - no dock assigned");if(!Ǭ())foreach(var Ȧ in Ş)if(!Ȧ.Closed&&Ȧ.ChargeMode==ChargeMode.Recharge){ė.Add(
"Battery on Recharge: "+Ȧ.CustomName);break;}var ϧ=new List<string>();foreach(var ȧ in ƀ)if(!ȧ.Closed&&ȧ.IsFunctional)ϧ.Add(ȧ.Channel.ToString(
));if(ϧ.Count>0)Ę.Add("Relays ch "+string.Join("/",ϧ));bool Ϩ=false;ă="";if(Ņ){var ϩ=new List<IMyProgrammableBlock>();
GridTerminalSystem.GetBlocksOfType(ϩ,Ȧ=>Ȧ!=Me&&Ȧ.IsSameConstructAs(Me));foreach(var Ϫ in ϩ){string Ț=Ȁ(Ϫ.CustomData,"AmmoStatus").Trim().
ToUpper();if(Ț!=""){ă=Ț.Split(' ')[0];break;}}if(ă=="EMPTY"){Ė.Add("OUT OF AMMO - reload first");Ϩ=true;}else if(ă=="LOW")ė.Add
("Ammo low");}if(Ń&&!ł){Ė.Add("NEVER DOCKED - dock once at a DHC dock first");Ϩ=true;}if(!ϖ&&!ɵ){ø=0;Ő=true;}else if(!Ő)ø
=1;else ø=ϖ?3:2;if(ŏ&&ø==0)ø=1;if(Ϩ&&ø==0)ø=1;ŕ=ϖ;}string Ȃ(){string Ȳ=Ȁ(ȁ(Me.CustomData),"Connector Type");if(Ȳ!="")
return Ȳ;if(ď==null||Ś==null||ď.Closed||Ś.Closed)return"";var ɓ=ď.WorldMatrix.GetClosestDirection(Ś.WorldMatrix.Forward);
return ɓ==Base6Directions.Direction.Down?"Up":ɓ==Base6Directions.Direction.Up?"Down":"Side";}bool ǽ()=>Ȟ(ÿ)=="auto";bool ȥ(){
string Ɔ=Ȟ(Ā);return Ɔ=="auto"||Ɔ=="reserve";}bool ϫ()=>ą!=""||ȥ()||ź;string Ϧ="";bool Ǩ(){Ϧ="";if(!χ(ȁ(Me.CustomData),
"IgnoreMerge",false)){var Ϭ=new List<IMyShipMergeBlock>();GridTerminalSystem.GetBlocksOfType(Ϭ,Ȧ=>Ȧ.IsSameConstructAs(Me));foreach(
var Ɍ in Ϭ)if(!Ɍ.Closed&&Ɍ.IsConnected){Ϧ="merge block '"+Ɍ.CustomName+"' is locked";return true;}}var ϭ=new List<
IMyProgrammableBlock>();GridTerminalSystem.GetBlocksOfType(ϭ,Ȧ=>Ȧ!=Me&&Ȧ.IsSameConstructAs(Me));foreach(var Ϯ in ϭ)if(Ȁ(ȁ(Ϯ.CustomData),
"Homebase")!=""){Ϧ="joined to homebase PB '"+Ϯ.CustomName+"'";return true;}return false;}void ȍ(){ê=Á;if(!ŗ||ǽ()||ŏ)return;double
ʖ=0,ʗ=0;foreach(var Ȧ in Ş)if(!Ȧ.Closed){ʖ+=Ȧ.CurrentStoredPower;ʗ+=Ȧ.MaxStoredPower;}string ƪ=ϫ()?ą:Me.CubeGrid.
CustomName;string Ƭ=!ȥ()?Ŵ.ToString():!ő?"Out":Ŵ==St.Idle?"Reserve":Ŵ.ToString();if(Ŵ==St.Idle&&!ő)Ƭ="Out";else if((Ŵ==St.Abort||Ŵ
==St.Idle)&&!Ǭ()&&ő&&!ȥ()&&Ɨ&&!Ż.Exists(Ɔ=>!Ɔ.Closed&&Ɔ.IsUnderControl))Ƭ="Holding";string ƭ=Ė.Count==0?"":Ė.Count==1?Ė[0]
:Ė[0]+" (+"+(Ė.Count-1)+")";IGC.SendBroadcastMessage(C,new MyTuple<MyTuple<string,string,long,string,string,bool>,MyTuple
<int,string,string,string>,MyTuple<Vector3D,double,long,Vector3D>>(new MyTuple<string,string,long,string,string,bool>(ÿ,ª
,Me.EntityId,ƪ,Ā,ϫ()),new MyTuple<int,string,string,string>(ø,Ƭ,ƭ,Ȃ()),new MyTuple<Vector3D,double,long,Vector3D>(Me.
GetPosition(),ʗ>0?ʖ/ʗ:-1,Ū,ʎ())));}void α(MyIGCMessage έ){if(!(έ.Data is MyTuple<string,string,string,string,long>))return;var Ɔ=(
MyTuple<string,string,string,string,long>)έ.Data;if(Ȟ(Ɔ.Item1)!=Ȟ(ÿ)||Ɔ.Item2!=ª)return;if(Ũ==0||έ.Source!=Ũ)return;if(Ɔ.Item5
<=Ū)return;string Ȳ=Ɔ.Item3;bool ɭ=Ȳ=="all"||(ą!=""&&Ȳ==Ȟ(ą))||Ȳ==Ȟ(Ā)||Ȳ==Ȟ(Me.CubeGrid.CustomName);if(!ɭ)return;Ū=Ɔ.
Item5;if(Ɔ.Item4=="LAUNCH")Ȝ();else if(Ɔ.Item4=="HOME"){if(Ŵ==St.Docked)ő=true;else ȝ("Recall from homebase");}ȍ();}void γ(
string ƪ,string ƫ,string ϯ){if(ŏ)return;string ϰ=ą,ϱ=Ā;bool Ȱ=ϯ!=null&&ϯ.StartsWith(I);int ϳ=ϲ(ϯ,Ȱ);string ϴ=ƫ==""?"reserve":ƫ
;bool ϵ=Ȟ(ƪ)!=Ȟ(ϰ),Ϸ=Ȟ(ϴ)!=Ȟ(ϱ);if(ϵ)Ǿ("Name",ƪ);if(Ϸ)Ǿ("Connect",ϴ);if(!ϵ&&!Ϸ&&ϳ==0)return;ǥ(false);º="";if(ϳ>0)º=ϳ+
" default setting(s) from homebase. ";if(ϵ){ǿ(ć!=""?ć:ϰ,ą);º+="Named "+ą+". ";}if(Ϸ){ľ=false;if(!ȥ()){ų="";Ŀ=false;if(Ŵ==St.Parking){ɛ(true);ǫ(St.Idle);}}º+=
ȥ()?"Reserve (no usable pad)":"Dock "+Ā;if(Ȏ()){if(ȥ())ɻ("Dock taken away - reserve");else{Ü=Á;ɽ=false;ô=0;ǫ(St.Transit);
}}else if(Ŵ==St.Idle&&!Ǭ()&&ő&&!ȥ())ȝ("Promoted to dock "+Ā);}int ϸ=ϯ.LastIndexOf("\n!");if(ϸ>=0&&ϸ+2<ϯ.Length)º=ϯ.
Substring(ϸ+2);ǧ(false);Ǫ();ȍ();}void Ϻ(){if(!ļ)return;foreach(var Ȧ in ş){if(Ȧ.Closed)continue;bool Ϲ=Ȧ.BlockDefinition.
TypeIdString.Contains("OffensiveCombat");if(Ȧ.Enabled==Ϲ)continue;Ȧ.Enabled=Ϲ;if(!Ϲ)continue;if(Ȧ.GetProperty("ActivateBehavior")!=
null)Ȧ.SetValueBool("ActivateBehavior",true);else{var Ț=Ȧ.GetActionWithName("ActivateBehavior_On");if(Ț!=null)Ț.Apply(Ȧ);}}}
void β(string ƫ,Vector3D ϻ){if(!ȥ()||ŏ||!ő||ȏ()||Ŵ==St.LaunchWait)return;var ɇ=Ǭ()?Ś.OtherConnector:null;string ʒ=ɇ!=null?Ȁ(
ɇ.CustomData,"Connect"):"";if(ƫ!=""){Ŀ=false;ľ=false;bool ϼ=Ȟ(ƫ)!=Ȟ(ų);if(ϼ){if(Ȏ()||Ŵ==St.Parking){ɛ(true);ǫ(St.Idle);}ʀ
(ƫ);}if(Ŵ==St.Idle&&!Ǭ()&&(ϼ||Á-Ù>30)){Ù=Á;ȝ("Charging at "+ƫ);}return;}Ŀ=true;Ĳ=ϻ;if(Ǭ()){if(Ŵ==St.Docked&&Ȟ(ʒ).
StartsWith("charging")){ų=ʒ;ľ=true;º="Giving up "+ʒ;Ȓ();}return;}if(ų!=""){if(Ȏ()){ɛ(true);ǫ(St.Idle);}ʀ("");}if(Ŵ==St.Idle){Ϻ();
if(Vector3D.Distance(Me.GetPosition(),ϻ)>40&&Á-Ú>10)Ͻ();}else if(Ŵ==St.Parking&&Vector3D.Distance(ĳ,ϻ)>25)Ͻ();}void Ͻ(){Ú=
Á;var ȧ=ď as IMyRemoteControl;if(ȧ==null||ȧ.Closed||ŕ){º="Can't fly to parking - holding here";return;}foreach(var Ɔ in Ż
)if(!Ɔ.Closed&&Ɔ.IsUnderControl)return;ɛ(true);foreach(var Ȳ in ś)if(!Ȳ.Closed)Ȳ.Enabled=true;ĳ=Ĳ;ȧ.ClearWaypoints();ȧ.
AddWaypoint(ĳ,"DHC Park");ȧ.FlightMode=FlightMode.OneWay;ȧ.SetCollisionAvoidance(true);ȧ.SetDockingMode(false);ȧ.SpeedLimit=(float)
Æ;ȧ.SetAutoPilotEnabled(true);º="Flying to parking";ǫ(St.Parking);}void Ȕ(){var ȧ=ď as IMyRemoteControl;if(ȧ==null||ȧ.
Closed||Ś==null||Ś.Closed){Ȑ("Lost Remote Control or connector");return;}if(Ǭ()){ɛ(null);ǫ(St.Docked);return;}Ϻ();double ɓ=
Vector3D.Distance(ȧ.GetPosition(),ĳ);â=ɓ;if(ɓ<10||Û>900||(Û>2&&!ȧ.IsAutoPilotEnabled)){ɛ(true);ǫ(St.Idle);º=ɓ<40?
"Parked - waiting for a charger":"Parking flight stopped - will retry";}}void ɻ(string ƭ){if(ǽ())ɼ();else Ϻ();ɛ(true);ő=true;º=ƭ+" - holding position";ǫ
(St.Idle);}int ϲ(string ϯ,bool Ȱ){if(string.IsNullOrEmpty(ϯ))return 0;int Ȭ=0;foreach(var Ͼ in ϯ.Split('\n')){int Ͽ=Ͼ.
IndexOf('=');if(Ͽ<0)continue;string Ȩ=Ͼ.Substring(0,Ͽ).Trim();if(Ȩ.Length<4||!Ȩ.ToLower().StartsWith("dhc"))continue;Ȩ=Ȩ.
Substring(3).Trim();string Ѐ=Ȟ(Ȩ);if(Ѐ=="homebase"||Ѐ=="homedest"||Ѐ=="connect"||Ѐ=="name"||Ѐ=="key")continue;string Ё=Ͼ.
Substring(Ͽ+1).Trim();string Ђ=Ȁ(ȁ(Me.CustomData),Ȩ);if(!Ȱ&&Ђ!="")continue;if(Ђ==Ё)continue;Ǿ(Ȩ,Ё);Ȭ++;}return Ȭ;}void Ǿ(string ɤ
,string Ѓ){string ΰ=("dhc"+ɤ).Replace(" ","").ToLower();var ζ=new List<string>(Me.CustomData.Replace("\r","").Split('\n')
);int Є=ζ.Count;for(int ǣ=0;ǣ<ζ.Count;ǣ++)if(ζ[ǣ].Trim().ToLower().StartsWith("[drone defaults")){Є=ǣ;break;}string η=
"DHC "+ɤ+"="+Ѓ;for(int ǣ=0;ǣ<Є;ǣ++){int Ͽ=ζ[ǣ].IndexOf('=');if(Ͽ<0)continue;if(ζ[ǣ].Substring(0,Ͽ).Replace(" ","").ToLower()==
ΰ){ζ[ǣ]=η;Me.CustomData=string.Join("\n",ζ);return;}}if(ζ.Count==1&&ζ[0].Trim()=="")ζ[0]=η;else ζ.Insert(Є,η);Me.
CustomData=string.Join("\n",ζ);}void ǿ(string ϰ,string Ѕ){if(!ŋ||Ѕ==""||ŏ)return;if(Me.CubeGrid.CustomName!=Ѕ)Me.CubeGrid.
CustomName=Ѕ;int Ȩ=Ć.IndexOf("<block>");string І=Ć.Substring(0,Ȩ),Ї=Ć.Substring(Ȩ+7);string ȩ=І.Replace("<drone>",Ѕ),Ȫ=Ї.Replace(
"<drone>",Ѕ);bool Ј=ϰ!=""&&ϰ!=Ѕ;string Љ=Ј?І.Replace("<drone>",ϰ):"",Њ=Ј?Ї.Replace("<drone>",ϰ):"";var ȫ=new List<
IMyTerminalBlock>();GridTerminalSystem.GetBlocksOfType(ȫ,Ȧ=>Ȧ.IsSameConstructAs(Me));foreach(var Ȧ in ȫ){string Ȭ=Ȧ.CustomName;string Ȯ=
ȭ(Ȭ,ȩ,Ȫ);if(Ȯ==null&&Ј)Ȯ=ȭ(Ȭ,Љ,Њ);if(Ȯ==null)Ȯ=Ȭ;string ΰ=ȩ+Ȯ+Ȫ;if(Ȭ!=ΰ)Ȧ.CustomName=ΰ;}ć=Ѕ;}static string ȭ(string Ȭ,
string ȩ,string Ȫ){if(ȩ.Length+Ȫ.Length==0||Ȭ.Length<ȩ.Length+Ȫ.Length)return null;if(Ȭ.StartsWith(ȩ)&&Ȭ.EndsWith(Ȫ))return Ȭ.
Substring(ȩ.Length,Ȭ.Length-ȩ.Length-Ȫ.Length);return null;}void Б(){if(!ŷ){Ċ="";return;}var Ћ=new List<string>();foreach(var Ȧ
in ş){if(Ȧ.Closed||!Ȧ.IsFunctional)continue;var ϡ=Ȧ as IMyFlightMovementBlock;if(ϡ!=null){if(Math.Abs(ϡ.SpeedLimit-ç)>0.5)
ϡ.SpeedLimit=(float)ç;if(ϡ.PrecisionMode!=Ÿ)ϡ.PrecisionMode=Ÿ;if(ϡ.CollisionAvoidance!=Ź)ϡ.CollisionAvoidance=Ź;continue;
}var ɇ=Ȧ as IMyOffensiveCombatBlock;if(ɇ==null)continue;if(ɇ.GetProperty(
"OffensiveCombatIntercept_OverrideCollisionAvoidance")!=null)ɇ.SetValueBool("OffensiveCombatIntercept_OverrideCollisionAvoidance",Ň);if(ɇ.UpdateTargetInterval!=ö)ɇ.
UpdateTargetInterval=ö;string Ќ=Ȟ(ĉ);if(Ќ=="closest")ɇ.TargetPriority=OffensiveCombatTargetPriority.Closest;else if(Ќ=="largest")ɇ.
TargetPriority=OffensiveCombatTargetPriority.Largest;else if(Ќ=="smallest")ɇ.TargetPriority=OffensiveCombatTargetPriority.Smallest;
else if(Ќ!="")Ћ.Add("AI Priority '"+ĉ+"'? use Closest/Largest/Smallest");if(Ĉ!=""){var Ѝ=new List<long>();ɇ.
GetAttackPatternIds(Ѝ);var Ў=new List<string>();long Џ=-1;foreach(var ƅ in Ѝ){IMyAttackPatternComponent А;if(!ɇ.TryGetSelectedAttackPattern
(ƅ,out А))continue;string Ȭ=А.AttackPatternName.ToString();Ў.Add(Ȭ);if(Џ<0&&Ȟ(Ȭ).Contains(Ȟ(Ĉ)))Џ=ƅ;}if(Џ>=0){if(ɇ.
SelectedAttackPattern!=Џ)ɇ.SelectedAttackPattern=Џ;}else Ћ.Add("AI Pattern '"+Ĉ+"' not found. Have: "+string.Join(", ",Ў));}}Ċ="AI set: "+ç.
ToString("0")+" m/s, scan "+ö+"s"+(Ĉ!=""?", "+Ĉ:"")+(ĉ!=""?", "+ĉ:"")+(Ћ.Count>0?"\n  WARN: "+string.Join("\n  WARN: ",Ћ):"");º=
Ċ.Split('\n')[0];}void ɜ(){Б();if(Ŋ)foreach(var Ȧ in ş){if(Ȧ.Closed)continue;string Ȳ=Ȧ.BlockDefinition.TypeIdString;if(!
(Ȳ.Contains("FlightMovement")||Ȳ.Contains("OffensiveCombat")||Ȳ.Contains("DefensiveCombat")))continue;Ȧ.Enabled=true;if(Ȧ
.GetProperty("ActivateBehavior")!=null)Ȧ.SetValueBool("ActivateBehavior",true);else{var Ț=Ȧ.GetActionWithName(
"ActivateBehavior_On");if(Ț!=null)Ț.Apply(Ȧ);}}ɚ(Ť);}void ȋ(){Ǜ="";double В=φ(Ǚ,"Leash",0,0,100000);GridTerminalSystem.GetBlocksOfType(ǝ,Ț=>Ț
.IsSameConstructAs(Me)&&Ț.IsFunctional&&Ț.Enabled&&Ț.EnableBroadcasting);IMyRadioAntenna Г=null,ͽ=null;foreach(var Ț in ǝ
){if(Ț.EntityId==ǎ)Г=Ț;if(ͽ==null||Ț.Radius>ͽ.Radius)ͽ=Ț;}if(ǎ!=0&&Г==null){ǎ=0;Ǡ=false;Save();}if(Г!=null&&Math.Abs(Г.
Radius-ǟ)>1){ȟ("Antenna set by hand to "+Д(Г.Radius)+" - kept as its normal range");ǎ=0;Ǡ=true;Г=null;Save();}float Е=Г!=null?
Ǟ:(ͽ!=null?ͽ.Radius:0);double Ж=Math.Min(Ǣ,Е*0.8),З=Ж*Ж;Vector3D ʒ=Me.GetPosition();bool И=false;foreach(var ȧ in ǋ)if(!ȧ
.Ǉ&&ȧ.Ǝ>0&&ȧ.Ƭ!="Docked"&&Vector3D.DistanceSquared(ȧ.Ǆ,ʒ)>З)if(!И)Ǡ=false;if(Г!=null){if(!И||В<=0){Г.Radius=Ǟ;ȟ(
"Antenna back to "+Д(Ǟ)+(И?" (leash off)":" - drones home"));ǎ=0;Save();return;}Ǜ="Antenna: "+Д(Г.Radius)+" for leash "+Д(В)+" (normal "+Д
(Ǟ)+")"+(Г.Radius<В?" - CAPPED, below the leash":"");return;}if(ͽ==null||В<=0)return;if(ͽ.Radius>=В){Ǜ="Antenna: "+Д(ͽ.
Radius)+" covers leash "+Д(В);return;}if(!И||Ǡ){Ǜ="Antenna: "+Д(ͽ.Radius)+" (raised to "+Д(В*(1+ǡ))+" while drones are out)";
return;}Ǟ=ͽ.Radius;ͽ.Radius=(float)(В*(1+ǡ));ǟ=ͽ.Radius;ǎ=ͽ.EntityId;ȟ("Antenna "+Д(Ǟ)+" -> "+Д(ǟ)+" for leash "+Д(В)+(ǟ<В?
" (block maximum)":""));Save();}static string Д(double Ɍ)=>Ɍ>=1000?(Ɍ/1000).ToString("0.#")+" km":Ɍ.ToString("0")+" m";void ε(MyIGCMessage
έ){if(!(έ.Data is MyTuple<MyTuple<string,string,long,string,string,bool>,MyTuple<int,string,string,string>,MyTuple<
Vector3D,double,long,Vector3D>>))return;var ɓ=(MyTuple<MyTuple<string,string,long,string,string,bool>,MyTuple<int,string,string,
string>,MyTuple<Vector3D,double,long,Vector3D>>)έ.Data;var Ǳ=ɓ.Item1;if(Ȟ(Ǳ.Item1)!=Ȟ(û)||Ǳ.Item2!=ª)return;Ǌ ǯ=null;foreach(
var ȧ in ǋ)if(ȧ.ƅ==Ǳ.Item3){ǯ=ȧ;break;}bool Й=ǯ==null;if(Й){ǯ=new Ǌ();ǯ.ƅ=Ǳ.Item3;ǯ.ƴ=Á;ǋ.Add(ǯ);}bool К=ǯ.Ǉ,Л=ǯ.ǁ==0,М=!ǯ.
ǆ;int Н=ǯ.ƾ;ǯ.ǁ=έ.Source;ǯ.Ǝ=Á;ǯ.Ǉ=false;ǯ.ǆ=Ǳ.Item6;ǯ.ƾ=Math.Max(0,Math.Min(3,ɓ.Item2.Item1));ǯ.Ƭ=ɓ.Item2.Item2;ǯ.ƭ=ɓ.
Item2.Item3;ǯ.ư=ɓ.Item2.Item4;ǯ.Ǆ=ɓ.Item3.Item1;ǯ.Ƶ=ɓ.Item3.Item2;ǯ.ǂ=ɓ.Item3.Item3;ǯ.ǅ=ɓ.Item3.Item4;if(ǯ.ǂ>Ǎ)Ǎ=ǯ.ǂ;string О
=Ǳ.Item4,П=Ǳ.Item5;if(!ǯ.ǆ){ǯ.ƪ=О;ǯ.ƫ=Р(П)?"":П;}else if(Й||К||Л||М){if(Й||К||ǯ.ƪ=="")ǯ.ƪ=О!=""&&!С(О,ǯ)?О:Т(ǯ);else if(С
(ǯ.ƪ,ǯ))ǯ.ƪ=Т(ǯ);string ΰ=Й||К?П:(ǯ.ƫ!=""?ǯ.ƫ:П);ǯ.ƫ=!Р(ΰ)&&У(ΰ)>=0&&!Ф(ΰ,ǯ)?Ē[У(ΰ)]:"";ǋ.RemoveAll(ȧ=>ȧ!=ǯ&&ȧ.Ǉ&&Ȟ(ȧ.ƪ)
==Ȟ(ǯ.ƪ));if(ǯ.ƫ==""&&ǯ.Ʃ=="")ǯ.ƫ=Х(ǯ)??"";if(ǯ.ƫ==""&&ǯ.Ʃ==""&&ǯ.ƾ<=1)ǯ.ƫ=Ц(ǯ)??"";}else if(!Р(П)&&Ȟ(П)!=Ȟ(ǯ.ƫ)&&Á-ǯ.ƶ>8)
{string ƭ=Ȥ(ǯ,П);if(ƭ!=""){ȟ(ǯ.ƪ+": can't move to "+П+" ("+ƭ+") - kept "+(ǯ.ƫ==""?"reserve":ǯ.ƫ));ǯ.Ʊ="Can't move to "+П+
": "+ƭ;ǯ.ƶ=-99;}}if(ǯ.ƌ==0&&ǯ.Ƭ=="Docked"&&Ч(ǯ)){ǯ.ƌ=++ƚ;Save();}IGC.SendUnicastMessage(ǯ.ǁ,J,ǯ.ƌ>0?ǯ.ƌ:100000+ǋ.IndexOf(ǯ))
;if(Й)ȟ(ǯ.ƪ+" joined"+(ǯ.ǆ?(ǯ.ƫ!=""?" -> "+ǯ.ƫ:" (reserve)"):" (hand-set "+П+")"));else if(К)ȟ(ǯ.ƪ+" is back");else if(Н
!=ǯ.ƾ&&!Л)ȟ(ǯ.ƪ+": "+Ƅ[ǯ.ƾ]+(ǯ.ƭ!=""?" - "+ǯ.ƭ:""));if(ǯ.ǆ&&(О!=ǯ.ƪ||Ȟ(П)!=Ȟ(ǯ.ƫ==""?"reserve":ǯ.ƫ)))Ш(ǯ);}static bool Щ(
string ɱ){string Ȭ=Ȟ(ɱ);return Ȭ=="all"||Ȭ=="any";}void ȶ(List<IMyShipConnector>ȵ){var Ъ=new List<IMyShipConnector>();var Ы=
new HashSet<string>();foreach(var Ɔ in ȵ){string ά=Ȁ(Ɔ.CustomData,"Connect");if(ά=="")continue;if(Щ(ά))Ъ.Add(Ɔ);else Ы.Add(
Ȟ(ά));}var Ь=new List<IMyShipConnector>();var Э=new HashSet<string>();int Ю=0;foreach(var Ɔ in ȵ){string ά=Ȟ(Ȁ(Ɔ.
CustomData,"Connect"));if(ά!="charging"&&!ά.StartsWith("charging_"))continue;Ю++;if(ά=="charging"||!Э.Add(ά))Ь.Add(Ɔ);}if(Ю>1)Ъ.
AddRange(Ь);if(Ъ.Count==0)return;Ъ.Sort((Ț,Ȧ)=>{if(Ț.Position.X!=Ȧ.Position.X)return Ț.Position.X-Ȧ.Position.X;if(Ț.Position.Y!=
Ȧ.Position.Y)return Ț.Position.Y-Ȧ.Position.Y;return Ț.Position.Z-Ȧ.Position.Z;});int Ȭ=1,Я=1;foreach(var Ɔ in Ъ){bool ϧ=
Ȟ(Ȁ(Ɔ.CustomData,"Connect")).StartsWith("charging");string а;do{а=ϧ?"Charging_"+Я++:б(ǘ,Ȭ++);}while(Ы.Contains(Ȟ(а)));Ы.
Add(Ȟ(а));ɉ(Ɔ,"Connect",а);ȟ(Ɔ.CustomName+": DHC Connect -> "+а);}}bool Ʌ(IMyShipConnector Ɔ,Vector3D Ț){var ʅ=Ɔ.CubeGrid;
double в=Math.Abs(Vector3D.Dot(ʅ.GridIntegerToWorld(Ɔ.Max)-ʅ.GridIntegerToWorld(Ɔ.Min),Ț));return ʅ.CubeExists(ʅ.
WorldToGridInteger(Ɔ.GetPosition()+Ț*(в/2+ʅ.GridSize)));}void ȼ(IMyTerminalBlock Ȧ,string ɤ){string ΰ=("dhc"+ɤ).ToLower();var г=new List<
string>();foreach(var ά in Ȧ.CustomData.Replace("\r","").Split('\n')){int Ͽ=ά.IndexOf('=');if(Ͽ<0||ά.Substring(0,Ͽ).Replace(
" ","").ToLower()!=ΰ)г.Add(ά);}Ȧ.CustomData=string.Join("\n",г);}void ɉ(IMyTerminalBlock Ȧ,string ɤ,string Ѓ){string ΰ=(
"dhc"+ɤ).Replace(" ","").ToLower();var ζ=new List<string>(Ȧ.CustomData.Replace("\r","").Split('\n'));string η="DHC "+ɤ+"="+Ѓ;
for(int ǣ=0;ǣ<ζ.Count;ǣ++){int Ͽ=ζ[ǣ].IndexOf('=');if(Ͽ>=0&&ζ[ǣ].Substring(0,Ͽ).Replace(" ","").ToLower()==ΰ){ζ[ǣ]=η;Ȧ.
CustomData=string.Join("\n",ζ);return;}}if(ζ.Count==1&&ζ[0].Trim()=="")ζ[0]=η;else ζ.Add(η);Ȧ.CustomData=string.Join("\n",ζ);}
static int Ⱥ(string ɱ){string Ȭ=Ȟ(ɱ);for(int ǣ=0;ǣ<6;ǣ++)if(Ȭ==Ɇ[ǣ].ToLower())return ǣ;return-1;}static Vector3D ɕ(Vector3D ɔ,
MatrixD Ȧ){Vector3D ɥ=Math.Abs(Vector3D.Dot(ɔ,Ȧ.Up))<0.5?Ȧ.Up:Ȧ.Forward;return Vector3D.Normalize(ɥ-ɔ*Vector3D.Dot(ɥ,ɔ));}
MatrixD ɶ(IMyShipConnector ɵ){Vector3D ɂ=-Ś.WorldMatrix.Forward;return MatrixD.CreateWorld(ɵ.GetPosition(),ɂ,ɕ(ɂ,ɵ.WorldMatrix)
);}static bool Р(string ɓ){string Ȭ=Ȟ(ɓ);return Ȭ==""||Ȭ=="auto"||Ȭ=="reserve";}int У(string ȸ){string Ȩ=Ȟ(ȸ);int ǣ=đ.
IndexOf(Ȩ),д,ɧ,Ύ=-1,е=0;if(ǣ>=0)return ǣ;Ȩ=Ȩ.Replace("_","").Replace("-","");bool ж=int.TryParse(Ȩ,out д);for(ǣ=0;ǣ<đ.Count;ǣ++
){string ɓ=đ[ǣ].Replace("_","").Replace("-","");if(ɓ==Ȩ)return ǣ;int Ȳ=ɓ.Length;while(Ȳ>0&&char.IsDigit(ɓ[Ȳ-1]))Ȳ--;if(ж
&&int.TryParse(ɓ.Substring(Ȳ),out ɧ)&&ɧ==д){Ύ=ǣ;е++;}}return е==1?Ύ:-1;}bool С(string ƪ,Ǌ з){foreach(var ȧ in ǋ)if(ȧ!=з&&!
ȧ.Ǉ&&Ȟ(ȧ.ƪ)==Ȟ(ƪ))return true;return false;}bool Ф(string ƫ,Ǌ з){foreach(var ȧ in ǋ)if(ȧ!=з&&!ȧ.Ǉ&&ȧ.ƾ!=3&&(Ȟ(ȧ.ƫ)==Ȟ(ƫ)
&&ȧ.ƫ!=""||Ȟ(ȧ.Ʃ)==Ȟ(ƫ)&&ȧ.Ʃ!=""))return true;return false;}string Т(Ǌ з){for(int Ȭ=1;Ȭ<1000;Ȭ++){string а=и(Ȭ);if(!С(а,з)
){ǋ.RemoveAll(ȧ=>ȧ!=з&&ȧ.Ǉ&&Ȟ(ȧ.ƪ)==Ȟ(а));return а;}}return"Drone-"+з.ƅ;}string и(int Ȭ)=>б(Ǘ,Ȭ);static string б(string ʤ
,int Ȭ){int Ț=ʤ.IndexOf('#');if(Ț<0)return ʤ+Ȭ;int Ȧ=Ț;while(Ȧ<ʤ.Length&&ʤ[Ȧ]=='#')Ȧ++;return ʤ.Substring(0,Ț)+Ȭ.ToString
().PadLeft(Ȧ-Ț,'0')+ʤ.Substring(Ȧ);}void ǹ(){foreach(var ǯ in ǋ){if(ǯ.ǀ<=0||ǯ.ǁ==0||ǯ.Ǉ)continue;if(Á-ǯ.ƶ<2)continue;Ш(ǯ)
;ǯ.ǀ--;if(ǯ.ǀ==0)ǯ.ǉ=false;}}void Ш(Ǌ ǯ){if(ǯ.ǁ==0||Á-ǯ.ƶ<2)return;ǯ.ƶ=Á;IGC.SendUnicastMessage(ǯ.ǁ,E,new MyTuple<string,
string,string,string,string>(û,ª,ǯ.ƪ,ǯ.ƫ,(ǯ.ǉ?I+"\n":"")+Ǚ+"\n!"+ǯ.Ʊ));ǯ.Ʊ="";}void Ȇ(){foreach(var ǯ in ǋ){if(ǯ.Ǉ)continue;if
(Á-ǯ.Ǝ>ǐ){ǯ.Ǉ=true;ȟ(ǯ.ƪ+" LOST (silent "+(ǐ/60).ToString("0.#")+" min)"+(ǯ.ƫ!=""?" - "+ǯ.ƫ+" released":""));if(ǯ.ǆ){ǯ.ƫ=
"";ǯ.Ʃ="";}continue;}if(ǯ.ǆ&&ǯ.ƾ==3&&ǯ.ƫ!=""){ȟ(ǯ.ƪ+" nonfunctional - "+ǯ.ƫ+" released");ǯ.ƫ="";ǯ.ƶ=-99;Ш(ǯ);}}foreach(var
ǯ in ǋ)ǯ.ǈ=!ǯ.Ǉ&&ǯ.ƫ!=""&&Ф(ǯ.ƫ,ǯ);var й=ǋ.FindAll(ȧ=>!ȧ.Ǉ&&ȧ.ǆ&&ȧ.ƫ==""&&ȧ.Ʃ==""&&(ȧ.ƾ<=1||Х(ȧ)!=null)&&ȧ.ǁ!=0);й.Sort((
ɧ,ɨ)=>ɧ.Ƶ!=ɨ.Ƶ?ɨ.Ƶ.CompareTo(ɧ.Ƶ):ɧ.ƴ.CompareTo(ɨ.ƴ));foreach(var ǯ in й){string ɓ=Х(ǯ)??Ц(ǯ);if(ɓ==null)continue;ǯ.ƫ=ɓ;ǯ
.ƶ=-99;ȟ(ǯ.ƪ+" assigned "+ɓ);Ш(ǯ);}}void ȇ(){foreach(var ǯ in ǋ){if(ǯ.Ǉ||!ǯ.ǆ)continue;if(ǯ.Ʃ!=""){int Ȩ=đ.IndexOf(Ȟ(ǯ.Ʃ)
);if(Ȩ<0||!Đ[Ȩ].IsWorking||ǯ.ƾ==3)continue;ǯ.ƫ=Ē[Ȩ];ǯ.Ʃ="";ǯ.ų="";ǯ.ƶ=-99;ȟ(ǯ.ƫ+" works again - "+ǯ.ƪ+" takes it back");Ш
(ǯ);continue;}if(ǯ.ƫ=="")continue;int ǣ=đ.IndexOf(Ȟ(ǯ.ƫ));if(ǣ>=0&&(Đ[ǣ].IsWorking||Đ[ǣ].Status==MyShipConnectorStatus.
Connected)){ǯ.Ʋ=-1;continue;}if(ǯ.Ʋ<0){ǯ.Ʋ=Á;continue;}if(Á-ǯ.Ʋ<10)continue;ǯ.Ʃ=ǯ.ƫ;ǯ.ƫ="";ǯ.Ʋ=-1;ǯ.ƶ=-99;ȟ(ǯ.Ʃ+
" broken or missing - "+ǯ.ƪ+" waits at parking");Ш(ǯ);}var ɘ=Me.CubeGrid.WorldVolume;foreach(var ǯ in ǋ){if(ǯ.Ǉ||ǯ.ƫ==""||ǯ.Ƭ!="Holding"||Á-ǯ.Ǝ
>15||Á-ǯ.Ƴ<60||ǯ.ƾ>=2)continue;int ǣ=đ.IndexOf(Ȟ(ǯ.ƫ));if(ǣ<0||!Đ[ǣ].IsWorking||Đ[ǣ].Status==MyShipConnectorStatus.
Connected)continue;if(Vector3D.Distance(ǯ.Ǆ,ɘ.Center)-ɘ.Radius>ƞ)continue;Vector3D к=Đ[ǣ].GetPosition();double л=ę[ǣ]+20;if(ǋ.
Exists(ȧ=>ȧ!=ǯ&&!ȧ.Ǉ&&Á-ȧ.Ǝ<15&&ȧ.Ƭ!="Docked"&&ȧ.Ƭ!="Holding"&&ȧ.Ƭ!="Abort"&&Vector3D.Distance(ȧ.Ǆ,к)<л))continue;ǯ.Ƴ=Á;ȟ(ǯ.ƫ+
" empty - calling "+ǯ.ƪ+" in");Ƞ("HOME",ǯ.ƪ);break;}}void Ȉ(){var Ь=new List<int>();for(int ǣ=0;ǣ<Đ.Count;ǣ++)if(!Đ[ǣ].Closed&&Đ[ǣ].
IsWorking&&đ[ǣ].StartsWith("charging")&&ĝ[ǣ]!=2)Ь.Add(ǣ);var м=new List<Ǌ>();foreach(var ǯ in ǋ){bool н=!ǯ.Ǉ&&ǯ.ǆ&&ǯ.ƫ==""&&ǯ.ƾ<3
&&ǯ.Ƭ!="Out";if(!н){ǯ.ų="";ǯ.ƿ=-1;ǯ.ƺ=-1;}else if(ǯ.ǁ!=0&&Á-ǯ.Ǝ<15)м.Add(ǯ);}if(ŉ||(Ь.Count==0&&ǚ==""))return;bool о=false
;foreach(var ǯ in м){var Ϯ=GridTerminalSystem.GetBlockWithId(ǯ.ƅ)as IMyProgrammableBlock;int Ϲ=-1;if(Ϯ!=null)foreach(int
ǣ in Ь)if(Đ[ǣ].Status==MyShipConnectorStatus.Connected&&Đ[ǣ].OtherConnector!=null&&Đ[ǣ].OtherConnector.CubeGrid==Ϯ.
CubeGrid){Ϲ=ǣ;break;}if(Á-ǯ.Ƽ<30){if(Ϲ>=0)о=true;continue;}if(Ϲ>=0){if(ǯ.ƺ<0||Ȟ(ǯ.ų)!=đ[Ϲ]){ǯ.ų=Ē[Ϲ];ǯ.ƺ=Á;}ǯ.ƻ=Á;}else{ǯ.ƺ=-1;
if(ǯ.ų!=""&&(!Ь.Exists(ǣ=>đ[ǣ]==Ȟ(ǯ.ų))||Á-ǯ.ƻ>300))ǯ.ų="";}}bool п=false;foreach(int ǣ in Ь){if(Đ[ǣ].Status==
MyShipConnectorStatus.Connected||м.Exists(ȧ=>Ȟ(ȧ.ų)==đ[ǣ]))continue;п=true;var ʢ=р(м,ǣ);if(ʢ==null)continue;ʢ.ų=Ē[ǣ];ʢ.ƻ=Á;ʢ.ƽ=-99;ȟ(ʢ.ƪ+
" -> "+ʢ.ų+" (charge "+с(ʢ)+"%)");}if(!п&&!о)foreach(int ǣ in Ь){var Ϲ=м.Find(ȧ=>Ȟ(ȧ.ų)==đ[ǣ]&&ȧ.ƺ>=0);var ʢ=р(м,ǣ);if(Ϲ==null
||ʢ==null||Á-Ϲ.ƺ<Ǖ)continue;if(м.Exists(ȧ=>ȧ.ƺ>=0&&ȧ.Ƶ>Ϲ.Ƶ&&Á-ȧ.ƺ>=Ǖ))continue;if((с(Ϲ)<ǒ&&с(ʢ)>=Ǔ)||с(Ϲ)-с(ʢ)<ǔ)continue;
ȟ(Ϲ.ƪ+" leaves "+Ϲ.ų+" ("+с(Ϲ)+"%) for "+ʢ.ƪ+" ("+с(ʢ)+"%)");Ϲ.ų="";Ϲ.ƺ=-1;Ϲ.Ƽ=Á;Ϲ.ƽ=-99;break;}foreach(var ǯ in м)if(ǯ.ų
!="")ǯ.ƿ=-1;foreach(var ǯ in м){if(ǯ.ų==""&&ǯ.ƿ<0){int Ȭ=0;while(ǋ.Exists(ȧ=>ȧ!=ǯ&&ȧ.ƿ==Ȭ))Ȭ++;ǯ.ƿ=Ȭ;}if(Á-ǯ.ƽ<4)continue;
ǯ.ƽ=Á;IGC.SendUnicastMessage(ǯ.ǁ,G,new MyTuple<string,string,string,Vector3D>(û,ª,ǯ.ų,т(Math.Max(0,ǯ.ƿ))));}}static int с
(Ǌ ǯ)=>ǯ.Ƶ<0?100:(int)(ǯ.Ƶ*100);Ǌ р(List<Ǌ>м,int ƫ){string ɋ=Ɋ(ƫ);Ǌ ͽ=null;foreach(var ȧ in м){if(ȧ.ų!=""||Á-ȧ.Ƽ<30||(ȧ.Ʃ
!=""&&с(ȧ)>=Ǔ))continue;double ǅ=ɋ=="Up"?ȧ.ǅ.X:ɋ=="Down"?ȧ.ǅ.Z:ȧ.ǅ.Y;if(ǅ<1.2)continue;if(ͽ==null||с(ȧ)<с(ͽ))ͽ=ȧ;}return ͽ
;}Vector3D т(int ƿ){MatrixD Ɍ=Me.WorldMatrix;Vector3D ʆ=ķ?Ğ:Ɍ.Up;Vector3D у=Math.Abs(Vector3D.Dot(Ɍ.Forward,ʆ))<0.7?Ɍ.
Forward:Ɍ.Up;у=Vector3D.Normalize(у-ʆ*Vector3D.Dot(у,ʆ));Vector3D ф=Vector3D.Cross(у,ʆ);Vector3D ʤ=Ɍ.Translation;var ʅ=ǚ.Split(
':');double ɧ,ɨ,θ;if(ʅ.Length>=5&&Ȟ(ʅ[0])=="gps"&&double.TryParse(ʅ[2],out ɧ)&&double.TryParse(ʅ[3],out ɨ)&&double.TryParse
(ʅ[4],out θ))ʤ=new Vector3D(ɧ,ɨ,θ);else{bool х=false;foreach(var ц in ǚ.Split(',')){var ʢ=ц.Trim().Split(new[]{' '},
StringSplitOptions.RemoveEmptyEntries);double ɓ;if(ʢ.Length<2||!double.TryParse(ʢ[1],out ɓ))continue;string Ȩ=ʢ[0].ToLower();Vector3D Ƈ=Ȩ
=="up"?ʆ:Ȩ=="down"?-ʆ:Ȩ=="forward"?у:Ȩ=="back"?-у:Ȩ=="right"?ф:Ȩ=="left"?-ф:Vector3D.Zero;ʤ+=Ƈ*ɓ;х|=Ƈ!=Vector3D.Zero;}if(!
х)ʤ+=ʆ*200;}int ч=ƿ%5;double ʍ=(ч+1)/2*(ч%2==1?1:-1);return ʤ+ф*(ʍ*ǖ)+у*(ƿ/5*ǖ);}string Ɋ(int ǣ){if(ĝ[ǣ]==2)return"";
string Ɂ=Ȁ(Đ[ǣ].CustomData,"PadClass");if(Ɂ!="")return Ȟ(Ɂ)=="up"?"Up":Ȟ(Ɂ)=="down"?"Down":Ȟ(Ɂ)=="side"?"Side":Ɂ;Vector3D ɂ=Đ[
ǣ].WorldMatrix.GetDirectionVector((Base6Directions.Direction)Ĝ[ǣ]);double ɓ=Vector3D.Dot(ɂ,Ğ);return ɓ>0.7?"Up":ɓ<-0.7?
"Down":"Side";}static bool ш(string ư,string ɋ){string Ȳ=Ȟ(ư);return Ȳ==""||Ȳ=="any"||Ȳ==Ȟ(ɋ);}string Ц(Ǌ ǯ){var ϕ=new List<
int>();for(int ǣ=0;ǣ<Đ.Count;ǣ++)ϕ.Add(ǣ);ϕ.Sort((Ț,Ȧ)=>ȷ(đ[Ț],đ[Ȧ]));for(int щ=0;щ<(ķ?2:1);щ++)foreach(int ǣ in ϕ){if(Đ[ǣ]
.Closed||!Đ[ǣ].IsWorking)continue;if(đ[ǣ].StartsWith("charging"))continue;if(ĝ[ǣ]==2)continue;string ɋ=Ɋ(ǣ);if(щ==0&&!ш(ǯ
.ư,ɋ))continue;if(щ==1&&ɋ!="Up"&&ɋ!="Side"&&ɋ!="Down")continue;double ǅ=ɋ=="Up"?ǯ.ǅ.X:ɋ=="Down"?ǯ.ǅ.Z:ǯ.ǅ.Y;if(ǅ<1.2)
continue;if(Ф(Ē[ǣ],null))continue;if(Đ[ǣ].Status==MyShipConnectorStatus.Connected)continue;return Ē[ǣ];}return null;}void Ƞ(
string Ʈ,string Ư){string Ȳ=Ư==""?"all":Ȟ(Ư);Ǎ++;int Ȭ=0;foreach(var ǯ in ǋ){if(ǯ.Ǉ||!(Ȳ=="all"||Ȟ(ǯ.ƪ)==Ȳ||(ǯ.ƫ!=""&&Ȟ(ǯ.ƫ)==
Ȳ)))continue;ǯ.Ʈ=Ʈ;ǯ.ǃ=Ǎ;ǯ.Ʒ=Á;ǯ.Ư=Ȳ;ǯ.Ƹ=-99;Ȭ++;}IGC.SendBroadcastMessage(B,new MyTuple<string,string,string,string,long
>(û,ª,Ȳ,Ʈ,Ǎ));ȉ();º=(Ʈ=="LAUNCH"?"ATTACK ":"RECALL ")+Ȳ+" sent to "+Ȭ+" drone(s)";ȟ(º);}void ȉ(){foreach(var ǯ in ǋ){if(ǯ
.Ǉ||ǯ.ǁ==0||ǯ.ǃ==0||ǯ.ǂ>=ǯ.ǃ)continue;if(Á-ǯ.Ʒ>120||Á-ǯ.Ƹ<4)continue;ǯ.Ƹ=Á;IGC.SendUnicastMessage(ǯ.ǁ,B,new MyTuple<
string,string,string,string,long>(û,ª,ǯ.Ư,ǯ.Ʈ,ǯ.ǃ));}}string Х(Ǌ ǯ){var Ϯ=GridTerminalSystem.GetBlockWithId(ǯ.ƅ)as
IMyProgrammableBlock;if(Ϯ==null)return null;for(int ǣ=0;ǣ<Đ.Count;ǣ++){var ɇ=Đ[ǣ].OtherConnector;if(Đ[ǣ].Status!=MyShipConnectorStatus.
Connected||ɇ==null||ɇ.CubeGrid!=Ϯ.CubeGrid)continue;if(Ф(Ē[ǣ],ǯ)||đ[ǣ].StartsWith("charging"))return null;return Ē[ǣ];}return
null;}bool Ч(Ǌ ǯ){var Ϯ=GridTerminalSystem.GetBlockWithId(ǯ.ƅ)as IMyProgrammableBlock;if(Ϯ==null)return false;foreach(var ɓ
in Đ)if(ɓ.Status==MyShipConnectorStatus.Connected&&ɓ.OtherConnector!=null&&ɓ.OtherConnector.CubeGrid==Ϯ.CubeGrid)return
true;return false;}string Ȥ(Ǌ ǯ,string ƫ){int ъ=У(ƫ);if(ъ<0)return"no such dock";if(Ф(Ē[ъ],ǯ))return"taken";if(ĝ[ъ]==2)
return"facing unknown";if(đ[ъ].StartsWith("charging"))return"charging dock";if(ǯ.ƾ==3)return"drone nonfunctional";ȟ(ǯ.ƪ+
" moved "+(ǯ.ƫ==""?"reserve":ǯ.ƫ)+" -> "+Ē[ъ]);ǯ.ƫ=Ē[ъ];ǯ.ƶ=-99;Ш(ǯ);return"";}Ǌ Ȣ(string ɤ){string Ȩ=Ȟ(ɤ);foreach(var ȧ in ǋ)if(
Ȟ(ȧ.ƪ)==Ȩ)return ȧ;foreach(var ȧ in ǋ)if(ȧ.ƫ!=""&&Ȟ(ȧ.ƫ)==Ȩ)return ȧ;return null;}void ȟ(string Ɍ){ǌ.Add(DateTime.Now.
ToString("HH:mm")+" "+Ɍ);if(ǌ.Count>60)ǌ.RemoveAt(0);}void ǩ()=>GridTerminalSystem.GetBlocksOfType(ǜ,Ȧ=>Ȧ.IsSameConstructAs(Me)
&&Ȧ is IMyTextSurfaceProvider&&Ȁ(Ȧ.CustomData,"Display")!="");void ѕ(){bool ы=Á-Ã>=3;if(ы)Ã=Á;foreach(var Ȧ in ǜ){if(Ȧ.
Closed)continue;string ǳ=Ȟ(Ȁ(Ȧ.CustomData,"Display"));int ь=(int)φ(Ȧ.CustomData,"Screen",1,1,10);IMyTextSurface э;if(Ȧ is
IMyTextPanel)э=(IMyTextSurface)Ȧ;else{var ϓ=(IMyTextSurfaceProvider)Ȧ;if(ь>ϓ.SurfaceCount)continue;э=ϓ.GetSurface(ь-1);}э.
ContentType=VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;э.Font="Monospace";List<string>ζ;int ю=0;if(ǳ.StartsWith("roster"))
{ζ=я();ю=2;ǳ="ROSTER";}else if(ǳ.StartsWith("diag")||ǳ.StartsWith("docks")){ζ=ѐ();ǳ="DIAG";}else if(ǳ.StartsWith("log")){
ζ=new List<string>(ǌ);ζ.Reverse();ǳ="LOG";}else{ζ=new List<string>{"Unknown DHC Display="+Ȁ(Ȧ.CustomData,"Display"),
"Use Roster, Diag or Log"};ǳ="?";}int ђ=Ȁ(Ȧ.CustomData,"Lines")!=""?(int)φ(Ȧ.CustomData,"Lines",15,3,200):ё(э);int ѓ=Math.Max(1,ђ-1-ю),є=Math.Max
(0,ζ.Count-ю);long ɤ=Ȧ.EntityId*10+ь;int к;Ķ.TryGetValue(ɤ,out к);if(є<=ѓ)к=0;else if(ы)к=к>=є-ѓ?0:Math.Min(к+Math.Max(1,
ѓ/3),є-ѓ);Ķ[ɤ]=к;var ǭ=new StringBuilder();ǭ.AppendLine(û+" - "+ǳ+(є>ѓ?"  "+(к+1)+"-"+Math.Min(є,к+ѓ)+"/"+є:""));for(int
ǣ=0;ǣ<ю&&ǣ<ζ.Count;ǣ++)ǭ.AppendLine(ζ[ǣ]);for(int ǣ=ю+к;ǣ<Math.Min(ζ.Count,ю+к+ѓ);ǣ++)ǭ.AppendLine(ζ[ǣ]);э.WriteText(ǭ.
ToString());}}static int ё(IMyTextSurface ɱ){var і=ɱ.MeasureStringInPixels(new StringBuilder("Xg"),ɱ.Font,ɱ.FontSize);if(і.Y<1)
return 15;float Ǳ=ɱ.SurfaceSize.Y*(1-ɱ.TextPadding/50f);return Math.Max(3,(int)(Ǳ/і.Y));}List<string>ѐ(){var ї=new List<string
>();var ј=new List<string>();foreach(var ʢ in ü.Split('\n'))if(ʢ.Trim()!="")ј.Add(ʢ.Replace("WARNING: ",""));foreach(var
ʢ in љ.Split('\n'))if(ʢ.Trim()!="")ј.Add(ʢ);if(!ķ)ј.Add("Up is assumed ("+þ+
") - DHC PadClass=Up on a standard connector facing up, or DHC BaseUp=");if(ý.StartsWith("Estimated"))ј.Add("Moving base without Remote Control - docking less precise");foreach(var ȧ in ǋ){if
(ȧ.Ǉ){ј.Add(ȧ.ƪ+": LOST");continue;}if(ȧ.ƾ!=0)ј.Add(ȧ.ƪ+": "+Ƅ[ȧ.ƾ]+(ȧ.ƭ!=""?" - "+ȧ.ƭ:""));if(ȧ.ǈ)ј.Add(ȧ.ƪ+
": dock conflict on "+ȧ.ƫ);if(ȧ.ƫ!=""&&У(ȧ.ƫ)<0)ј.Add(ȧ.ƪ+": asks for dock '"+ȧ.ƫ+"' - no dock by that name");if(С(ȧ.ƪ,ȧ))ј.Add(ȧ.ƪ+
": two drones use this name - give one a different DHC Name=");if(ȧ.ǃ>ȧ.ǂ&&Á-ȧ.Ʒ<120)ј.Add(ȧ.ƪ+": hasn't confirmed "+(ȧ.Ʈ=="LAUNCH"?"ATTACK":"RECALL")+" yet");}ї.Add(ј.Count==0?
"No issues":"ISSUES ("+ј.Count+")");foreach(var ǣ in ј)ї.Add(" ! "+ǣ);ї.Add("");ї.Add("Up: "+þ+"   Velocity: "+ý);if(њ.Count>0)
foreach(var ћ in њ)ї.Add(ћ);else ї.Add("Hangar / paths: no lights found (DHC Light=node on a block)");var ѝ=ќ();for(int ǣ=1;ǣ<ѝ
.Count;ǣ++)ї.Add(ѝ[ǣ]);foreach(var ў in Ĵ)ї.Add("Pad type "+ў.Key+": face "+Ɇ[ў.Value]+" (from "+ĵ[ў.Key]+")");var ϯ=Ǚ.
Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries);ї.Add("Drone defaults: "+ϯ.Length+" line(s)");foreach(var ɓ in ϯ)ї.
Add("   "+ɓ);ї.Add("Script: "+Runtime.LastRunTimeMs.ToString("0.00")+" ms  "+Runtime.CurrentInstructionCount+"/"+Runtime.
MaxInstructionCount+" instr");ї.Add("Recent:");for(int ǣ=ǌ.Count-1;ǣ>=0&&ǣ>=ǌ.Count-5;ǣ--)ї.Add("   "+ǌ[ǣ]);return ї;}class κ{public
Vector3I ǲ;public string ǳ="";public bool λ;}class ѡ{public int ɥ,Ƈ;public double џ,Ѡ;}class Ѣ{public bool ƫ;public int ɥ,Ƈ;}
List<κ>ǰ=new List<κ>();List<ѡ>ѣ=new List<ѡ>();List<Ѣ>Ѥ=new List<Ѣ>();int ѥ=0;List<string>њ=new List<string>();List<double>Ѧ=
new List<double>();string ȳ="",љ="";bool ѧ=false;static string ι(string Ͼ){string Ȭ=string.Join(" ",(Ͼ??"").ToLower().Split
(new[]{' '},StringSplitOptions.RemoveEmptyEntries));return(Ȭ=="node"||Ȭ=="node in"||Ȭ=="node out"||Ȭ=="path")?Ȭ:null;}κ Ѩ
(Vector3I Ɔ){foreach(var Ǳ in ǰ)if(Ǳ.ǲ.X==Ɔ.X&&Ǳ.ǲ.Y==Ɔ.Y&&Ǳ.ǲ.Z==Ɔ.Z)return Ǳ;return null;}static Vector3D Ѫ(Vector3I Ɔ,
float ѩ)=>new Vector3D(Ɔ.X*ѩ,Ɔ.Y*ѩ,Ɔ.Z*ѩ);static Vector3I ѫ(Vector3D ʤ,float ѩ)=>new Vector3I((int)Math.Round(ʤ.X/ѩ),(int)
Math.Round(ʤ.Y/ѩ),(int)Math.Round(ʤ.Z/ѩ));bool Ѯ(Vector3D Ț,Vector3D Ȧ,IMyCubeGrid ʅ,float ѩ){double Ѭ=(Ȧ-Ț).Length();int ѭ=
Math.Max(1,(int)Math.Ceiling(Ѭ/(ѩ*0.5)));for(int Ȩ=1;Ȩ<ѭ;Ȩ++){Vector3D ʤ=Ț+(Ȧ-Ț)*((double)Ȩ/ѭ);if(ʅ.CubeExists(ѫ(ʤ,ѩ)))
return false;}return true;}double ѳ(Vector3D Ț,Vector3D Ȧ,IMyCubeGrid ʅ,float ѩ){Vector3D ɓ=Ȧ-Ț;double Ѭ=ɓ.Length();if(Ѭ<1e-6)
return-1;ɓ/=Ѭ;Vector3D Ί=Vector3D.Cross(ɓ,Vector3D.UnitY);if(Ί.LengthSquared()<0.1)Ί=Vector3D.Cross(ɓ,Vector3D.UnitX);int Ω=0;
if(Math.Abs(Ί.Y)>=Math.Abs(Ί.X)&&Math.Abs(Ί.Y)>=Math.Abs(Ί.Z))Ω=1;else if(Math.Abs(Ί.Z)>=Math.Abs(Ί.X))Ω=2;double ͽ=-1;int
ѯ=Math.Max(1,(int)Math.Ceiling(Ѭ/ѩ));for(int ɱ=0;ɱ<=ѯ;ɱ++){Vector3I Ɔ=ѫ(Ț+(Ȧ-Ț)*((double)ɱ/ѯ),ѩ);int[]Ѱ=new int[2];bool ѱ
=false;for(int Ѳ=0;Ѳ<2;Ѳ++){int Α=Ѳ==0?1:-1,Ȩ=1;for(;Ȩ<=40;Ȩ++){Vector3I ʤ=Ɔ;if(Ω==0)ʤ.X+=Α*Ȩ;else if(Ω==1)ʤ.Y+=Α*Ȩ;else
ʤ.Z+=Α*Ȩ;if(ʅ.CubeExists(ʤ))break;}if(Ȩ>40)ѱ=true;Ѱ[Ѳ]=Ȩ-1;}if(ѱ)continue;double ʢ=(Ѱ[0]+Ѱ[1]+1)*ѩ;if(ͽ<0||ʢ<ͽ)ͽ=ʢ;}
return ͽ;}double Ѷ(IMyShipConnector Ɔ,int ǣ){var ʅ=Me.CubeGrid;float ѩ=ʅ.GridSize;Vector3D ʢ=(ǣ>=0&&ǣ<Ĝ.Count)?Ɔ.WorldMatrix.
GetDirectionVector((Base6Directions.Direction)Ĝ[ǣ]):Ɔ.WorldMatrix.Forward;Vector3D Ѵ=Vector3D.TransformNormal(ʢ,MatrixD.Transpose(ʅ.
WorldMatrix));Vector3I ѵ=new Vector3I(0,0,0);double ƈ=Math.Abs(Ѵ.X),Ɖ=Math.Abs(Ѵ.Y),Ɗ=Math.Abs(Ѵ.Z);if(ƈ>=Ɖ&&ƈ>=Ɗ)ѵ.X=Ѵ.X>=0?1:-1;
else if(Ɖ>=Ɗ)ѵ.Y=Ѵ.Y>=0?1:-1;else ѵ.Z=Ѵ.Z>=0?1:-1;for(int Ȩ=1;Ȩ<=60;Ȩ++){var ʤ=new Vector3I(Ɔ.Position.X+ѵ.X*Ȩ,Ɔ.Position.Y+
ѵ.Y*Ȩ,Ɔ.Position.Z+ѵ.Z*Ȩ);if(ʅ.CubeExists(ʤ))return(Ȩ-1)*ѩ;}return-1;}void Ǽ(){љ="";ѧ=χ(ȁ(Me.CustomData),"Hangar",false);
var ѷ=new List<IMyTerminalBlock>();GridTerminalSystem.GetBlocksOfType(ѷ,Ȧ=>Ȁ(Ȧ.CustomData,"Light")!="");foreach(var Ǳ in ǰ)
Ǳ.λ=false;foreach(var Ȧ in ѷ){string Ͼ=Ȁ(Ȧ.CustomData,"Light");if(Ȧ.CubeGrid!=Me.CubeGrid){љ+="light '"+Ȧ.CustomName+
"' is on another grid - not used\n";continue;}string ǳ=ι(Ͼ);if(ǳ==null){љ+="light '"+Ȧ.CustomName+"': unknown DHC Light="+Ͼ+
" (node, node in, node out, path)\n";continue;}κ Ǳ=Ѩ(Ȧ.Position);if(Ǳ==null){Ǳ=new κ{ǲ=Ȧ.Position};ǰ.Add(Ǳ);}Ǳ.ǳ=ǳ;Ǳ.λ=true;}if(ѧ&&!ǰ.Exists(Ǳ=>Ǳ.ǳ.
StartsWith("node")&&Ǳ.λ))љ+="DHC Hangar=yes but no present node light (DHC Light=node / node in / node out)\n";var ǭ=new
StringBuilder();foreach(var Ǳ in ǰ)ǭ.Append(Ǳ.ǲ.X+","+Ǳ.ǲ.Y+","+Ǳ.ǲ.Z+":"+Ǳ.ǳ+":"+(Ǳ.λ?"1":"0")+";");foreach(var Ɔ in Đ)ǭ.Append("D"+
Ɔ.Position.X+","+Ɔ.Position.Y+","+Ɔ.Position.Z+";");string ϋ=ǭ.ToString();if(ϋ!=ȳ){ȳ=ϋ;Save();Ѹ();}}void Ѹ(){Ѥ.Clear();ѣ.
Clear();int Ȭ=ǰ.Count;float ѩ=Me.CubeGrid.GridSize;const int ѹ=6;var Э=new HashSet<string>();for(int ǣ=0;ǣ<Ȭ;ǣ++){var л=new
List<int>();for(int ɴ=0;ɴ<Ȭ;ɴ++)if(ɴ!=ǣ)л.Add(ɴ);Vector3D Ѻ=Ѫ(ǰ[ǣ].ǲ,ѩ);л.Sort((ɧ,ɨ)=>(Ѫ(ǰ[ɧ].ǲ,ѩ)-Ѻ).LengthSquared().
CompareTo((Ѫ(ǰ[ɨ].ǲ,ѩ)-Ѻ).LengthSquared()));for(int Ȩ=0;Ȩ<Math.Min(ѹ,л.Count);Ȩ++){int ѻ=Math.Min(ǣ,л[Ȩ]),Ѽ=Math.Max(ǣ,л[Ȩ]);if(Э
.Add(ѻ+"-"+Ѽ))Ѥ.Add(new Ѣ{ƫ=false,ɥ=ѻ,Ƈ=Ѽ});}}for(int ɓ=0;ɓ<Đ.Count;ɓ++){Vector3D Έ=Ѫ(Đ[ɓ].Position,ѩ);var л=new List<int
>();for(int ɴ=0;ɴ<Ȭ;ɴ++)л.Add(ɴ);л.Sort((ɧ,ɨ)=>(Ѫ(ǰ[ɧ].ǲ,ѩ)-Έ).LengthSquared().CompareTo((Ѫ(ǰ[ɨ].ǲ,ѩ)-Έ).LengthSquared())
);for(int Ȩ=0;Ȩ<Math.Min(ѹ,л.Count);Ȩ++)Ѥ.Add(new Ѣ{ƫ=true,ɥ=ɓ,Ƈ=л[Ȩ]});}ѥ=Ѥ.Count;if(Ѥ.Count==0)ѽ();}void Ǻ(){if(Ѥ.Count
==0)return;var ʤ=Ѥ[0];Ѥ.RemoveAt(0);var ʅ=Me.CubeGrid;float ѩ=ʅ.GridSize;int Ȭ=ǰ.Count;if(ʤ.ƫ){Vector3D Ț=Ѫ(Đ[ʤ.ɥ].
Position,ѩ),Ȧ=Ѫ(ǰ[ʤ.Ƈ].ǲ,ѩ);if(Ѯ(Ț,Ȧ,ʅ,ѩ))ѣ.Add(new ѡ{ɥ=Ȭ+ʤ.ɥ,Ƈ=ʤ.Ƈ,џ=(Ȧ-Ț).Length(),Ѡ=-2});}else{Vector3D Ț=Ѫ(ǰ[ʤ.ɥ].ǲ,ѩ),Ȧ=Ѫ(ǰ
[ʤ.Ƈ].ǲ,ѩ);if(Ѯ(Ț,Ȧ,ʅ,ѩ))ѣ.Add(new ѡ{ɥ=ʤ.ɥ,Ƈ=ʤ.Ƈ,џ=(Ȧ-Ț).Length(),Ѡ=ѳ(Ț,Ȧ,ʅ,ѩ)});}if(Ѥ.Count==0)ѽ();}List<int>ҏ(int Ѿ,int
ѿ,out double џ){џ=0;int Ȭ=ǰ.Count,Ҁ=Ȭ+Đ.Count;var ʔ=new double[Ҁ];var ҁ=new int[Ҁ];var Ҋ=new bool[Ҁ];for(int ǣ=0;ǣ<Ҁ;ǣ++)
{ʔ[ǣ]=double.MaxValue;ҁ[ǣ]=-1;}ʔ[Ѿ]=0;for(int ҋ=0;ҋ<Ҁ;ҋ++){int ͽ=-1;for(int ǣ=0;ǣ<Ҁ;ǣ++)if(!Ҋ[ǣ]&&ʔ[ǣ]<double.MaxValue&&(
ͽ<0||ʔ[ǣ]<ʔ[ͽ]))ͽ=ǣ;if(ͽ<0)break;Ҋ[ͽ]=true;foreach(var Ҍ in ѣ){int ɵ=-1;if(Ҍ.ɥ==ͽ)ɵ=Ҍ.Ƈ;else if(Ҍ.Ƈ==ͽ)ɵ=Ҍ.ɥ;if(ɵ<0||ɵ>=Ȭ
)continue;double ҍ=ʔ[ͽ]+Ҍ.џ;if(ҍ<ʔ[ɵ]){ʔ[ɵ]=ҍ;ҁ[ɵ]=ͽ;}}}int Ε=-1;for(int ǣ=0;ǣ<Ȭ;ǣ++){bool Ҏ=ǰ[ǣ].ǳ=="node"||ǰ[ǣ].ǳ==(ѿ==
0?"node in":"node out");if(Ҏ&&ʔ[ǣ]<double.MaxValue&&(Ε<0||ʔ[ǣ]<ʔ[Ε]))Ε=ǣ;}if(Ε<0)return null;var Ƌ=new List<int>();for(
int ɧ=Ε;ɧ>=0&&ɧ<Ȭ;ɧ=ҁ[ɧ])Ƌ.Insert(0,ɧ);џ=ʔ[Ε];return Ƌ;}void ѽ(){њ.Clear();int Ȭ=ǰ.Count;Ѧ.Clear();for(int ɓ=0;ɓ<Đ.Count;ɓ
++)Ѧ.Add(Ѷ(Đ[ɓ],ɓ));int λ=ǰ.FindAll(Ǳ=>Ǳ.λ).Count;њ.Add("Hangar: "+(ѧ?"ON (DHC Hangar=yes)":
"off (set DHC Hangar=yes on this PB)"));њ.Add("Lights: "+Ȭ+" remembered, "+λ+" present");foreach(var Ǳ in ǰ)if(!Ǳ.λ)њ.Add("  light at "+Ǳ.ǲ.X+","+Ǳ.ǲ.Y+","+Ǳ
.ǲ.Z+" ("+Ǳ.ǳ+") missing - route uses memory");for(int ɓ=0;ɓ<Đ.Count;ɓ++){string η=Ē[ɓ]+": ";η+=Ѧ[ɓ]<0?
"no ceiling within 60 blocks"+(ѧ?" (low-hangar mode)":""):"ceiling "+Ѧ[ɓ].ToString("0.0")+" m above the pad";њ.Add(η);double Ɍ;var ͱ=ҏ(Ȭ+ɓ,0,out Ɍ);њ
.Add("   home: "+(ͱ==null?"no route to a node in":ͱ.Count+" light(s), "+Ɍ.ToString("0.0")+" m to node in/node"));var Ґ=ҏ(
Ȭ+ɓ,1,out Ɍ);њ.Add("   launch: "+(Ґ==null?"no route to a node out":Ґ.Count+" light(s), "+Ɍ.ToString("0.0")+
" m to node out/node"));}int ґ=0;foreach(var Ҍ in ѣ){if(Ҍ.Ѡ==-2||ґ>=12)continue;ґ++;њ.Add("leg "+Ҍ.ɥ+"-"+Ҍ.Ƈ+": "+Ҍ.џ.ToString("0.0")+" m, "+
(Ҍ.Ѡ<0?"no wall within 40 blocks":"narrowest "+Ҍ.Ѡ.ToString("0.0")+" m"));}њ.Add("route scan done");}List<string>я(){var
Ғ=new List<Ǌ>(ǋ);Ғ.Sort((Ț,Ȧ)=>{int ғ=Ț.Ǉ?2:Ț.ƫ==""?1:0,Ҕ=Ȧ.Ǉ?2:Ȧ.ƫ==""?1:0;if(ғ!=Ҕ)return ғ-Ҕ;return ғ==0?ȷ(Ȟ(Ț.ƫ),Ȟ(Ȧ.ƫ
)):ȷ(Ȟ(Ț.ƪ),Ȟ(Ȧ.ƪ));});var ї=new List<string>();int ҕ=0,м=0,Ǉ=0;foreach(var ǯ in Ғ){if(ǯ.Ǉ)Ǉ++;else if(ǯ.ƫ=="")м++;else ҕ
++;}ї.Add("Docked crew "+ҕ+"  Reserve "+м+"  Lost "+Ǉ);ї.Add("NAME       DOCK     STATUS          STATE      BATT");
Vector3D ʒ=Me.GetPosition();foreach(var ǯ in Ғ){string Җ=ǯ.Ǉ?Ƅ[4]:Ƅ[ǯ.ƾ];if(ǯ.ǈ)Җ="DOCK CONFLICT";string ϟ=ǯ.Ƶ<0?"  -":(ǯ.Ƶ*100)
.ToString("0").PadLeft(3)+"%";ї.Add(җ(ǯ.ƪ,10)+" "+җ(ǯ.ƫ!=""?ǯ.ƫ:ǯ.Ǉ?"-":ǯ.ų!=""?"charge":"reserve",8)+" "+җ(Җ,15)+" "+җ(ǯ
.Ǉ?"":ǯ.Ƭ,10)+" "+ϟ);double Ҙ=Á-ǯ.Ǝ;if(ǯ.ų!="")ї.Add("   "+(ǯ.ƺ>=0?"on ":"going to ")+ǯ.ų);if(!ǯ.Ǉ&&ǯ.ƭ!=""&&ǯ.ƾ!=0)ї.Add
("   "+ǯ.ƭ);if(!ǯ.Ǉ&&Ҙ>15)ї.Add("   last heard "+ҙ(Ҙ)+" ago");if((ǯ.Ǉ||ǯ.ƾ==3)&&ǯ.Ǆ!=Vector3D.Zero){ї.Add("   "+(Vector3D
.Distance(ʒ,ǯ.Ǆ)/1000).ToString("0.0")+" km  GPS:"+ǯ.ƪ+":"+ǯ.Ǆ.X.ToString("0")+":"+ǯ.Ǆ.Y.ToString("0")+":"+ǯ.Ǆ.Z.ToString
("0")+":");}}if(ǋ.Count==0)ї.Add("(no drones heard yet)");return ї;}string Қ(int ǣ)=>ĝ[ǣ]==2?"?":Ɋ(ǣ)+(ĝ[ǣ]==1?"?":"");
List<string>ќ(){var ї=new List<string>();var ϕ=new List<int>();for(int ǣ=0;ǣ<Đ.Count;ǣ++)ϕ.Add(ǣ);ϕ.Sort((Ț,Ȧ)=>ȷ(đ[Ț],đ[Ȧ])
);ї.Add("Up: "+þ);foreach(int ǣ in ϕ){if(Đ[ǣ].Closed)continue;string қ=đ[ǣ].StartsWith("charging")?"(charging)":"free";
foreach(var ȧ in ǋ)if(!ȧ.Ǉ&&Ȟ(ȧ.ƫ!=""?ȧ.ƫ:ȧ.ų)==đ[ǣ]){қ=ȧ.ƪ+(ȧ.ƾ==3?"!":"");break;}ї.Add(Ē[ǣ]+"  "+қ+"  "+Đ[ǣ].Status);ї.Add(
"   faces "+(ĝ[ǣ]==2?"?":Ɇ[Ĝ[ǣ]])+" ("+Ĕ[ǣ]+")"+(Ɋ(ǣ)!=""?"  "+Ɋ(ǣ)+"-pad":"")+"  "+(Đ[ǣ].Min==Đ[ǣ].Max?"connector":"pad block")+
"  approach "+ę[ǣ].ToString("0")+" m"+(ē[ǣ]!=""?"  group "+ē[ǣ]:""));}return ї;}static string җ(string ɱ,int Ȭ){ɱ=ɱ??"";return ɱ.
Length>=Ȭ?ɱ.Substring(0,Ȭ):ɱ.PadRight(Ȭ);}static string ҙ(double ɱ)=>ɱ<120?ɱ.ToString("0")+" s":ɱ<7200?(ɱ/60).ToString("0")+
" min":(ɱ/3600).ToString("0.0")+" h";static string ȁ(string ρ){if(ρ==null)return"";int ǣ=ρ.ToLower().IndexOf("[drone defaults"
);return ǣ<0?ρ:ρ.Substring(0,ǣ);}void ǻ(){if(Me.CustomData.ToLower().IndexOf("[drone defaults")>=0)return;Me.CustomData=
Me.CustomData.TrimEnd()+"\n\n[Drone Defaults]\n"+"# Lines here go to every drone that joins. Remove the # to use one:\n"+
"# DHC Speed=60\n# DHC LaunchClear=30\n# DHC Leash=5000\n"+"# After editing: PUSH (fills blanks on drones) or PUSH FORCE (overwrites their values)\n";}static string ϊ(string ρ){
if(ρ==null)return"";int ǣ=ρ.ToLower().IndexOf("[drone defaults");if(ǣ<0)return"";int Ҝ=ρ.IndexOf('\n',ǣ);if(Ҝ<0)return"";
string ҝ=ρ.Substring(Ҝ+1);var ǭ=new StringBuilder();foreach(var ά in ҝ.Replace("\r","").Split('\n')){if(ά.TrimStart().
StartsWith("["))break;if(ά.Trim()!="")ǭ.Append(ά.Trim()).Append('\n');}return ǭ.ToString();}void ș(){if(Runtime.UpdateFrequency==
UpdateFrequency.Update1&&++ï<10){Echo(ú);return;}ï=0;var ǭ=new StringBuilder();ǭ.AppendLine("DHC Home v3.37");if(!č&&!ŗ){ǭ.AppendLine(
"No role set. Add to this PB's Custom Data:");ǭ.AppendLine(" Homebase:  DHC Homebase=<name>");ǭ.AppendLine("            + DHC Connect=<dock> on each dock connector"
);ǭ.AppendLine(" Drone:     DHC Homedest=<homebase name>");ǭ.AppendLine("            DHC Connect=<dock>");}if(č){ǭ.
AppendLine("== HOMEBASE: "+û+" ==");if(ŉ)ǭ.AppendLine("ATTACK LATCH ON - launching drones as they become ready (RECALL clears)");ǭ
.AppendLine("Key: "+(ª==""?"none":"set")+"   Velocity: "+ý);ǭ.AppendLine("Docks: "+Đ.Count+"   Up: "+þ+(ķ?"":
" - DHC PadClass=Up on a standard connector facing up"));for(int ǣ=0;ǣ<Đ.Count;ǣ++)if(!Đ[ǣ].Closed){string қ="";foreach(var ȧ in ǋ)if(!ȧ.Ǉ&&ȧ.ƫ!=""&&Ȟ(ȧ.ƫ)==đ[ǣ]){қ=" | "+ȧ.ƪ
;break;}ǭ.AppendLine(җ(Ē[ǣ],8)+" | "+җ(Đ[ǣ].Status.ToString(),11)+" | "+җ(Қ(ǣ),5)+" | "+җ(Đ[ǣ].Min==Đ[ǣ].Max?"Connector":
"Pad",9)+" | "+ę[ǣ].ToString("0")+" m"+(ē[ǣ]!=""?" | group "+ē[ǣ]:"")+қ);}int ҕ=0,м=0,Ǉ=0,Ҟ=0;foreach(var ȧ in ǋ){if(ȧ.Ǉ)Ǉ++;
else{if(ȧ.ƫ=="")м++;else ҕ++;if(ȧ.ƾ!=0)Ҟ++;}}ǭ.AppendLine("Roster: "+ҕ+" docked crew, "+м+" reserve, "+Ǉ+" lost"+(Ҟ>0?", "+Ҟ
+" not ready/damaged":""));if(Ǜ!="")ǭ.AppendLine(Ǜ);ǭ.AppendLine("Status screens: "+ǜ.Count+(ǜ.Count==0?
" (DHC Display=Roster / Diag on an LCD)":""));if(ü!="")ǭ.Append(ü);}if(ŗ){ǭ.AppendLine("== DRONE "+(ą!=""?ą+" ":"")+"-> "+ÿ+" / "+(Ā==""?"(no dock set)":Ā)+
" ==");ǭ.AppendLine("PREFLIGHT: "+Ƅ[ø]);foreach(var Ɍ in Ė)ǭ.AppendLine("  "+Ɍ);foreach(var Ɍ in ė)ǭ.AppendLine("  WARN: "+Ɍ)
;if(ø!=0&&Ę.Count>0)ǭ.AppendLine("  OK: "+string.Join("  ",Ę));ǭ.AppendLine("State: "+(ȥ()&&Ŵ==St.Idle?"Reserve (idle)":Ŵ
.ToString())+(ȥ()&&ų!=""?" - charger "+ų:""));double Ə=Á-Ñ;ǭ.AppendLine("Homebase: "+(ŧ?"KEY MISMATCH":ť?"signal "+Ə.
ToString("0.0")+"s ago":"no signal")+(ť&&!Ŧ&&!ȥ()?"   DOCK NOT FOUND":""));if(!ȥ())ǭ.AppendLine("Docked orientation: "+(ʞ()?
"learned":"NOT learned - dock here once"));if(Ŵ==St.LaunchWait)ǭ.AppendLine("Launch slot "+(ò+1)+" of "+ó+" - releasing in "+Math
.Max(0,Ø-Á).ToString("0.0")+" s");if(Ȏ()||ȏ()){if(â>=0)ǭ.AppendLine((ȏ()?"Out from dock: ":"Distance to dock: ")+â.
ToString("0.0")+" m");if(Ȏ())ǭ.AppendLine("Off-lane: "+ã.ToString("0.00")+" m");if(ˇ!="")ǭ.AppendLine("Route: "+ˇ);ǭ.AppendLine(
"Angle error: "+MathHelper.ToDegrees(á).ToString("0.0")+" deg");if(Ȏ())ǭ.AppendLine("Retries: "+ô+"/"+U);}if(ø==0){ǭ.AppendLine(
"Thrusters: "+ś.Count+"  Gyros: "+ŝ.Count+"  AI blocks: "+ş.Count);ǭ.AppendLine("Connector: "+(Ś==null?"-":Ś.CustomName+" ("+Ś.Status
+")"));}if(Î>0)ǭ.AppendLine("Leash: "+(Î/1000).ToString("0.0")+" km");if(ů.Count>0)ǭ.AppendLine("Asteroids known: "+ů.
Count);if(ƃ.Count>0&&(Ŵ==St.Abort||º.StartsWith("FAILED")||º.StartsWith("ABORT")||(Ȏ()&&ô>0))){ǭ.AppendLine(
"Trace (last flight home):");foreach(var Ȳ in ƃ)ǭ.AppendLine(" "+Ȳ);}}if(À!="")ǭ.AppendLine(À);if(º!="")ǭ.AppendLine("Last: "+º);string ɱ=ǭ.
ToString();ú=ɱ;Echo(ɱ);if(ŗ&&ż.Count>0)foreach(var э in ż){э.ContentType=VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;э.
WriteText(ɱ);}else{var э=Me.GetSurface(0);э.ContentType=VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;э.WriteText(ɱ);}if(č
&&Á-Ǒ>=1){Ǒ=Á;ѕ();}}void ҟ(out Vector3D Ɔ,out Vector3D ƈ,out Vector3D Ɖ,out Vector3D Ɗ){var ʅ=ď.CubeGrid;MatrixD Ɍ=ʅ.
WorldMatrix;Vector3I ѻ=ʅ.Min,Ѽ=ʅ.Max;Ɔ=(ʅ.GridIntegerToWorld(ѻ)+ʅ.GridIntegerToWorld(Ѽ))*0.5;ƈ=Ɍ.Right*((Ѽ.X-ѻ.X+1)*ʅ.GridSize/2);Ɖ
=Ɍ.Up*((Ѽ.Y-ѻ.Y+1)*ʅ.GridSize/2);Ɗ=Ɍ.Backward*((Ѽ.Z-ѻ.Z+1)*ʅ.GridSize/2);}double Ҡ(){bool л=ť&&Vector3D.Distance(ď.
GetPosition(),Ĥ)-Ò<ƞ;if(!л)Ɯ=-1;else if(Ɯ<0)Ɯ=Á;return Ɯ<0?0:Á-Ɯ;}void ȗ(){if(!Ɠ||ď==null||ď.Closed||ŏ||Ǭ()||Á-Ƣ<0.5)return;Ƣ=Á;
Vector3D Ɔ,ƈ,Ɖ,Ɗ;ҟ(out Ɔ,out ƈ,out Ɖ,out Ɗ);bool ƍ=Ŵ==St.PreDock||Ŵ==St.Align||Ŵ==St.Creep;IGC.SendBroadcastMessage(H,new
MyTuple<MyTuple<long,string,int,bool,double>,MyTuple<Vector3D,Vector3D,Vector3D>,MyTuple<Vector3D,Vector3D,Vector3D>>(new
MyTuple<long,string,int,bool,double>(Me.EntityId,ª,ƙ,ƍ,Ҡ()),new MyTuple<Vector3D,Vector3D,Vector3D>(Ɔ,ď.GetShipVelocities().
LinearVelocity,Ʀ),new MyTuple<Vector3D,Vector3D,Vector3D>(ƈ,Ɖ,Ɗ)));}void δ(object ҡ){if(!(ҡ is MyTuple<MyTuple<long,string,int,bool,
double>,MyTuple<Vector3D,Vector3D,Vector3D>,MyTuple<Vector3D,Vector3D,Vector3D>>))return;var ɓ=(MyTuple<MyTuple<long,string,
int,bool,double>,MyTuple<Vector3D,Vector3D,Vector3D>,MyTuple<Vector3D,Vector3D,Vector3D>>)ҡ;if(ɓ.Item1.Item2!=ª)return;Ɛ ʤ=
null;foreach(var Ң in Ƒ)if(Ң.ƅ==ɓ.Item1.Item1){ʤ=Ң;break;}if(ʤ==null){ʤ=new Ɛ();ʤ.ƅ=ɓ.Item1.Item1;Ƒ.Add(ʤ);}ʤ.ƌ=ɓ.Item1.
Item3;ʤ.ƍ=ɓ.Item1.Item4;ʤ.Ə=ɓ.Item1.Item5;ʤ.Ɔ=ɓ.Item2.Item1;ʤ.Ƈ=ɓ.Item2.Item2;ʤ.Ƌ=ɓ.Item2.Item3;ʤ.ƈ=ɓ.Item3.Item1;ʤ.Ɖ=ɓ.Item3
.Item2;ʤ.Ɗ=ɓ.Item3.Item3;ʤ.Ǝ=Á;}void ң(out Vector3D ɥ,out Vector3D ɂ,out Vector3D ȧ){Vector3D ʅ=ď.GetNaturalGravity()+ď.
GetArtificialGravity();ɥ=ʅ.LengthSquared()>0.25?-Vector3D.Normalize(ʅ):Ŭ.Up;ɂ=Ŭ.Forward-ɥ*Vector3D.Dot(Ŭ.Forward,ɥ);if(ɂ.LengthSquared()<0.1
)ɂ=Ŭ.Right-ɥ*Vector3D.Dot(Ŭ.Right,ɥ);ɂ=Vector3D.Normalize(ɂ);ȧ=Vector3D.Cross(ɂ,ɥ);}static double Ҥ(Vector3D ƈ,Vector3D Ɖ
,Vector3D Ɗ,Vector3D Ȭ)=>Math.Abs(Vector3D.Dot(ƈ,Ȭ))+Math.Abs(Vector3D.Dot(Ɖ,Ȭ))+Math.Abs(Vector3D.Dot(Ɗ,Ȭ));static bool
Ҩ(Vector3D ї,Vector3D Ƌ,Vector3D Ǳ){double ҥ=0,Ҧ=1;if(!ҧ(ї.X,Ƌ.X,Ǳ.X,ref ҥ,ref Ҧ)||!ҧ(ї.Y,Ƌ.Y,Ǳ.Y,ref ҥ,ref Ҧ)||!ҧ(ї.Z,Ƌ.
Z,Ǳ.Z,ref ҥ,ref Ҧ))return false;if(Math.Abs(ї.X)<Ǳ.X&&Math.Abs(ї.Y)<Ǳ.Y&&Math.Abs(ї.Z)<Ǳ.Z)return Vector3D.Dot(Ƌ,ї)<0;
return true;}static bool ҧ(double ї,double ɓ,double Ǳ,ref double ҥ,ref double Ҧ){if(Math.Abs(ɓ)<1e-9)return Math.Abs(ї)<Ǳ;
double Ț=(-Ǳ-ї)/ɓ,Ȧ=(Ǳ-ї)/ɓ;ҥ=Math.Max(ҥ,Math.Min(Ț,Ȧ));Ҧ=Math.Min(Ҧ,Math.Max(Ț,Ȧ));return ҥ<=Ҧ;}static Vector3D ҩ(Vector3D Ƈ,
Vector3D ȧ,Vector3D ɥ,Vector3D ɂ)=>new Vector3D(Vector3D.Dot(Ƈ,ȧ),Vector3D.Dot(Ƈ,ɥ),Vector3D.Dot(Ƈ,ɂ));bool ˑ(Vector3D ʮ,
Vector3D Γ){if(!Ɠ)return false;Vector3D ɥ,ɂ,ȧ,Ɔ,ƈ,Ɖ,Ɗ;ң(out ɥ,out ɂ,out ȧ);ҟ(out Ɔ,out ƈ,out Ɖ,out Ɗ);Vector3D Ҫ=new Vector3D(Ҥ(
ƈ,Ɖ,Ɗ,ȧ),Ҥ(ƈ,Ɖ,Ɗ,ɥ),Ҥ(ƈ,Ɖ,Ɗ,ɂ));foreach(var ʤ in Ƒ){if(Á-ʤ.Ǝ>3)continue;Vector3D Ǳ=Ҫ+new Vector3D(Ҥ(ʤ.ƈ,ʤ.Ɖ,ʤ.Ɗ,ȧ),Ҥ(ʤ.ƈ,
ʤ.Ɖ,ʤ.Ɗ,ɥ),Ҥ(ʤ.ƈ,ʤ.Ɖ,ʤ.Ɗ,ɂ));if(Ҩ(ҩ(Ɔ-ʤ.Ɔ-ʤ.Ƈ*(Á-ʤ.Ǝ),ȧ,ɥ,ɂ),ҩ(Γ-ʮ,ȧ,ɥ,ɂ),Ǳ))return true;}return false;}void Κ(ref
Vector3D Ư,ref double Θ,Vector3D ʮ,Vector3D ʩ,Vector3D Η){for(int ǣ=Ƒ.Count-1;ǣ>=0;ǣ--)if(Á-Ƒ[ǣ].Ǝ>3)Ƒ.RemoveAt(ǣ);Vector3D ҫ=ť?
Ŭ.Translation:Vector3D.Zero;if(Á-ƣ>=1){ƣ=Á;if(ƨ.Count==0||Vector3D.Distance(ƨ[ƨ.Count-1],ʮ-ҫ)>2)ƨ.Add(ʮ-ҫ);if(ƨ.Count>15)
ƨ.RemoveAt(0);}Vector3D Γ=Ư-ʮ;double ɓ=Γ.Length();if(!Ɠ||Θ<=0||ɓ<0.3){ƛ=0;return;}if(Ƒ.Count==0&&Á>=Ɲ){ƛ=0;return;}
Vector3D ɥ,ɂ,ȧ,Ɔ,ƈ,Ɖ,Ɗ;ң(out ɥ,out ɂ,out ȧ);ҟ(out Ɔ,out ƈ,out Ɖ,out Ɗ);Vector3D Ҫ=new Vector3D(Ҥ(ƈ,Ɖ,Ɗ,ȧ)+M,Ҥ(ƈ,Ɖ,Ɗ,ɥ)+M,Ҥ(ƈ,Ɖ,Ɗ
,ɂ));Ҫ.Z+=M;if(Á<Ɲ){Ư=ƥ+ҫ;Θ=Math.Min(Θ,5);foreach(var ʤ in Ƒ){Vector3D Ҭ=Ҫ+new Vector3D(Ҥ(ʤ.ƈ,ʤ.Ɖ,ʤ.Ɗ,ȧ),Ҥ(ʤ.ƈ,ʤ.Ɖ,ʤ.Ɗ,ɥ)
,Ҥ(ʤ.ƈ,ʤ.Ɖ,ʤ.Ɗ,ɂ));if(Ҩ(ҩ(Ɔ-ʤ.Ɔ-ʤ.Ƈ*(Á-ʤ.Ǝ),ȧ,ɥ,ɂ),ҩ(Ư-ʮ,ȧ,ɥ,ɂ),Ҭ)){Ư=ʮ;Θ=0;break;}}Ʀ=Θ<=0?Vector3D.Zero:Ư-ʮ;À=
"Backed off - trying again in "+(Ɲ-Á).ToString("0")+" s";Û-=Ƥ;à=0;Ý=0;Ɣ=true;return;}double ɱ=Math.Max((ʩ-Η).Length(),Math.Min(Θ,Math.Sqrt(2*æ*ɓ)*0.8))
;double ҭ=Math.Min(ɓ,ɱ*ɱ/(2*æ)+4);Ʀ=Γ/ɓ*ҭ;Vector3D Ƌ=ҩ(Ʀ,ȧ,ɥ,ɂ);double Ү=ɱ/æ+1;bool ƍ=Ŵ==St.PreDock||Ŵ==St.Align||Ŵ==St.
Creep;Ɛ ү=null,Ұ=null;Vector3D ʳ=Vector3D.Zero,Ǳ=Vector3D.Zero;foreach(var ʤ in Ƒ){Vector3D Ɂ=ʤ.Ɔ+ʤ.Ƈ*(Á-ʤ.Ǝ);Vector3D ї=ҩ(Ɔ-
Ɂ,ȧ,ɥ,ɂ);Vector3D Ҭ=Ҫ+new Vector3D(Ҥ(ʤ.ƈ,ʤ.Ɖ,ʤ.Ɗ,ȧ),Ҥ(ʤ.ƈ,ʤ.Ɖ,ʤ.Ɗ,ɥ),Ҥ(ʤ.ƈ,ʤ.Ɖ,ʤ.Ɗ,ɂ));bool Г=Ҩ(ї,Ƌ-ҩ(ʤ.Ƈ-Η,ȧ,ɥ,ɂ)*Ү,Ҭ);
if(ʤ.ƅ==ƛ&&(Г||(Math.Abs(ї.X)<Ҭ.X&&Math.Abs(ї.Z)<Ҭ.Z))){Ұ=ʤ;ʳ=ї;Ǳ=Ҭ;}if(!Г)continue;ү=ʤ;bool ұ=Ҩ(-ї,ҩ(ʤ.Ƌ-(ʩ-Η)*Ү,ȧ,ɥ,ɂ),Ҭ
);if(Ұ==null&&!ƍ&&(ұ||ʤ.ƍ||ơ>15)){Ұ=ʤ;ʳ=ї;Ǳ=Ҭ;ƛ=ʤ.ƅ;Ơ=0;bool Ҳ=ƙ<ʤ.ƌ||(ƙ==ʤ.ƌ&&Me.EntityId<ʤ.ƅ);bool ʆ=ʤ.ƍ||Ҳ;double ҳ=Ǳ.
Y+0.5;double ʑ=ʤ.ƍ?Vector3D.Dot(Ɂ-ҫ,ɥ):Vector3D.Dot((Ɔ+Ɂ)*0.5-ҫ,ɥ);double ʿ=ʤ.ƍ?ҳ:ҳ/2;Ɵ=ʑ+(ʆ?ʿ:-ʿ)+Vector3D.Dot(ʮ-Ɔ,ɥ);}}
Ɛ Ҵ=Ұ??ү;if(Ҵ!=null&&!ƍ&&!Ɩ&&ơ>20){double Ə=Ҡ();bool ҵ=!(ƙ<Ҵ.ƌ||(ƙ==Ҵ.ƌ&&Me.EntityId<Ҵ.ƅ));if(Ə<Ҵ.Ə-1||(Ə<Ҵ.Ə+1&&ҵ)){
double Ѭ=3*Math.Max(Ҫ.X,Math.Max(Ҫ.Y,Ҫ.Z));ƥ=ʮ-Γ/ɓ*Ѭ-ҫ;for(int ǣ=ƨ.Count-1;ǣ>=0;ǣ--)if(Vector3D.Distance(ƨ[ǣ]+ҫ,ʮ)>=Ѭ){ƥ=ƨ[ǣ]+
ҫ-ʮ;ƥ=ʮ+Vector3D.Normalize(ƥ)*Ѭ-ҫ;break;}Ɲ=Á+65;Ɩ=true;ơ=0;ƛ=0;Ư=ʮ;Θ=0;Ʀ=Vector3D.Zero;Ҷ();return;}}if(Ұ!=null){Ơ+=Ƥ;
double ҷ=Vector3D.Dot(ʮ-ҫ,ɥ);Vector3D Ͳ=Ư+ɥ*(Ɵ-Vector3D.Dot(Ư-ҫ,ɥ));bool Ҹ=Math.Abs(ʳ.Y)>=Ǳ.Y;if(!Ҹ&&Ơ>3){double ҹ=Vector3D.
Dot(Ұ.Ɔ+Ұ.Ƈ*(Á-Ұ.Ǝ)-ҫ,ɥ)+Vector3D.Dot(ʮ-Ɔ,ɥ);Ɵ=ҹ+(Ɵ>=ҹ?1:-1)*(Ǳ.Y+0.5);}bool Һ=Ɵ<ҷ&&Ƙ&&Ɵ<Vector3D.Dot(Ƨ-ҫ,ɥ)+Ҫ.Y+2;if(!Ҹ&&(
Һ||Ơ>8)){Vector3D һ=ʮ-Γ/ɓ*(Ǳ.X+Ǳ.Z);Vector3D Ɂ=Ұ.Ɔ+Ұ.Ƈ*(Á-Ұ.Ǝ);for(int ǣ=ƨ.Count-1;ǣ>=0;ǣ--){һ=ƨ[ǣ]+ҫ;if(!Ҩ(ҩ(һ+(Ɔ-ʮ)-Ɂ,ȧ
,ɥ,ɂ),ҩ(Ұ.Ƌ,ȧ,ɥ,ɂ),Ǳ)&&Vector3D.Distance(һ,ʮ)>3)break;}Ư=һ;À="Drone in the way - backing up";}else if(!Ҹ){Ư=ʮ+ɥ*(Ɵ-ҷ);À=
"Drone ahead - moving "+(Ɵ>ҷ?"up":"down");}else{Ư=Ͳ;À="Passing a drone";}Θ=Math.Min(Θ,10);Ҷ();Vector3D ω=Ư-ʮ;foreach(var ʤ in Ƒ){if(ʤ==Ұ)
continue;Vector3D Ҭ=Ҫ+new Vector3D(Ҥ(ʤ.ƈ,ʤ.Ɖ,ʤ.Ɗ,ȧ),Ҥ(ʤ.ƈ,ʤ.Ɖ,ʤ.Ɗ,ɥ),Ҥ(ʤ.ƈ,ʤ.Ɖ,ʤ.Ɗ,ɂ));if(Ҩ(ҩ(Ɔ-ʤ.Ɔ-ʤ.Ƈ*(Á-ʤ.Ǝ),ȧ,ɥ,ɂ),ҩ(ω,ȧ,ɥ,ɂ
),Ҭ)){Ư=ʮ;Θ=0;break;}}double Ҝ=(Ư-ʮ).Length();Ʀ=Θ<=0||Ҝ<0.01?Vector3D.Zero:(Ư-ʮ)*(Math.Min(Ҝ,ҭ)/Ҝ);return;}ƛ=0;if(ү==null
)return;Ư=ʮ;Θ=0;Ʀ=Vector3D.Zero;À="Drone ahead - waiting";Ҷ();}void Ҷ(){Ɣ=true;Û-=Ƥ;à=0;Ý=0;ơ+=Ƥ;if(ơ<(Ɩ?20:100))return;ơ
=0;ƛ=0;ƕ=true;}static string Ȁ(string ҡ,string ƪ){if(string.IsNullOrEmpty(ҡ))return"";string ΰ=("dhc"+ƪ).Replace(" ","").
ToLower();foreach(var Ͼ in ҡ.Split('\n')){int Ͽ=Ͼ.IndexOf('=');if(Ͽ<0)continue;if(Ͼ.Substring(0,Ͽ).Replace(" ","").ToLower()==ΰ
)return Ͼ.Substring(Ͽ+1).Trim();}return"";}static double φ(string ҡ,string ƪ,double Ҽ,double ҽ,double ʗ){double Ƈ;if(!
double.TryParse(Ȁ(ҡ,ƪ),out Ƈ))return Ҽ;return Math.Max(ҽ,Math.Min(ʗ,Ƈ));}static bool χ(string ҡ,string ƪ,bool Ҽ){string Ƈ=Ȁ(ҡ,
ƪ).ToLower();if(Ƈ=="")return Ҽ;return Ƈ=="true"||Ƈ=="yes"||Ƈ=="1"||Ƈ=="on";}static string Ȟ(string ɱ)=>(ɱ??"").Replace(
" ","").ToLower().Trim();static int ȷ(string Ț,string Ȧ){int ǣ=0,ɴ=0;while(ǣ<Ț.Length&&ɴ<Ȧ.Length){if(char.IsDigit(Ț[ǣ])&&
char.IsDigit(Ȧ[ɴ])){int Ҿ=ǣ,ҿ=ɴ;while(ǣ<Ț.Length&&char.IsDigit(Ț[ǣ]))ǣ++;while(ɴ<Ȧ.Length&&char.IsDigit(Ȧ[ɴ]))ɴ++;string Ӏ=Ț
.Substring(Ҿ,ǣ-Ҿ).TrimStart('0'),Ӂ=Ȧ.Substring(ҿ,ɴ-ҿ).TrimStart('0');if(Ӏ.Length!=Ӂ.Length)return Ӏ.Length-Ӂ.Length;int Ɔ
=string.CompareOrdinal(Ӏ,Ӂ);if(Ɔ!=0)return Ɔ;}else{if(Ț[ǣ]!=Ȧ[ɴ])return Ț[ǣ]-Ȧ[ɴ];ǣ++;ɴ++;}}return(Ț.Length-ǣ)-(Ȧ.Length-
ɴ);}static string Ǯ(Vector3D Ƈ)=>Ƈ.X.ToString("R")+","+Ƈ.Y.ToString("R")+","+Ƈ.Z.ToString("R");static bool μ(string ɱ,out
Vector3D Ƈ){Ƈ=Vector3D.Zero;var ʤ=ɱ.Split(',');double ɧ,ɨ,θ;if(ʤ.Length!=3||!double.TryParse(ʤ[0],out ɧ)||!double.TryParse(ʤ[1],
out ɨ)||!double.TryParse(ʤ[2],out θ))return false;Ƈ=new Vector3D(ɧ,ɨ,θ);return true;}
