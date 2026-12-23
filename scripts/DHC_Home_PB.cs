// DHC Home v3.34 (test build - full commented source: DHC_Home.cs)
// QUICK SETUP: base PB DHC Homebase=<name> | connectors DHC Connect=<name> or All
// UP: DHC PadClass=Up on ONE standard connector facing up (ships: Remote Control top), or DHC BaseUp= on base PB. Landing pads: dock one by hand once.
// Drone: DHC Homedest=auto  DHC Connect=auto   |  Move a drone: base arg MOVE <drone> <dock>, or edit the drone's DHC Connect=
// Reserves: add DHC Connect=Charging connectors; base DHC Park=Up 200 (or GPS:...) = where the rest wait
// 
const string A="DHC_HOME",B="DHC_CMD",C="DHC_STAT",E="DHC_ASSIGN",G="DHC_VISIT",H="DHC_PEER",I="DHC_RANK";const double J
=1.5,K=2.0,L=1.0,M=0.7,N=1.5,O=9.5492966;const int P=5,Q=3;static readonly Vector3D S=new Vector3D(1,-1,-1);// state names are shown on screen: MDK2 must not rename them
enum St { Idle, Transit, Stage, PreDock, Align, Creep, Abort, Docked, LaunchWait, LaunchOut, LaunchHold, Parking }
string T="",U="",W="",ª="";double µ=0,º=0,À=-99,Á=-1,Â=0,Ã=60,Ä=0.5,Å=0,Æ=0,Ç=100,È=0.5,É=30,Ê=10,Ë=0,Ì=3,Í=30,Î=-999,Ï,
Ð=50,Ñ=-1,Ò=-1,Ó=0,Ô=0,Õ=-99,Ö=-99,Ø=0,Ù=0,Ú=0,Û=0,Ü=double.MaxValue,Ý=0,Þ=Math.PI,ß=-1,à=0,á=-99,â=1,ã=0.05,ä=30,å=-1,æ=
0,ç=-99,è=double.MaxValue,é=-99,ê=0,ë=-1;int ì=0,í,î,ï=0,ð=0,ñ=0,ò=0,ó=5,ô=1,õ=0;string ö="",ø="",ù="",ú="",û="",ü="",ý=
"",þ="",ÿ="",Ā="",ā="",Ă="",ă="<drone> - <block>",Ą="",ą="",Ć="",ć="",Ĉ="",ĉ="";bool Ċ=false;IMyShipController ċ,Č;List<
IMyShipConnector>č=new List<IMyShipConnector>();List<string>Ď=new List<string>(),ď=new List<string>(),Đ=new List<string>(),đ=new List<
string>(),Ē=new List<string>(),ē=new List<string>(),Ĕ=new List<string>(),ĕ=new List<string>();List<double>Ė=new List<double>()
,ė=new List<double>(),Ę=new List<double>();List<int>ę=new List<int>();List<int>Ě=new List<int>();Vector3D ě,Ĝ,ĝ,Ğ,ğ,Ġ,ġ,Ģ
,ģ,Ĥ,ĥ,Ħ,ħ,Ĩ,ĩ,Ī,ī,Ĭ,ĭ,Į,į,İ;Dictionary<string,int>ı=new Dictionary<string,int>();Dictionary<string,string>Ĳ=new
Dictionary<string,string>();Dictionary<long,int>ĳ=new Dictionary<long,int>();bool Ĵ=false,ĵ=false,Ķ=false,ķ=false,ĸ=false,Ĺ=true,ĺ
=false,Ļ=false,ļ=false,Ľ=false,ľ=false,Ŀ=false,ŀ=true,Ł=true,ł=true,Ń=true,ń=false,Ņ=false,ņ=false,Ň=false,ň=true,ŉ=true,
Ŋ=false,ŋ=false,Ō=false,ō=false,Ŏ=true,ŏ=false,Ő=true,ő=false,Œ=false;List<MyTuple<string,Vector3D,Vector3D,Vector3D,int,
MyTuple<double,string>>>œ=new List<MyTuple<string,Vector3D,Vector3D,Vector3D,int,MyTuple<double,string>>>();bool Ŕ=false;
IMyBroadcastListener ŕ,Ŗ;IMyShipConnector ŗ;List<IMyThrust>Ř=new List<IMyThrust>();List<IMyThrust>[]ř=new List<IMyThrust>[6];List<IMyGyro>Ś=
new List<IMyGyro>();List<IMyBatteryBlock>ś=new List<IMyBatteryBlock>();List<IMyFunctionalBlock>Ŝ=new List<
IMyFunctionalBlock>();List<IMyTerminalBlock>ŝ=new List<IMyTerminalBlock>();IMyTimerBlock Ş,ş,Š,š;bool Ţ=false,ţ=false,Ť=false;long ť=0,Ŧ=0
,ŧ=0,Ũ=0;MatrixD ũ;List<string>Ū=new List<string>();List<Vector3D>ū=new List<Vector3D>(),Ŭ=new List<Vector3D>(),ŭ=new
List<Vector3D>();bool Ů=false;MatrixD ů;string Ű="";St ű=St.Idle;double[]Ų=new double[6];IMyBroadcastListener ų;bool Ŵ=true,
ŵ=false,Ŷ=true;bool ŷ=false;List<IMyShipController>Ÿ=new List<IMyShipController>();List<IMyTextSurface>Ź=new List<
IMyTextSurface>();List<IMyRadioAntenna>ź=new List<IMyRadioAntenna>();List<IMyPowerProducer>Ż=new List<IMyPowerProducer>();List<
IMyUserControllableGun>ż=new List<IMyUserControllableGun>();List<IMyTransponder>Ž=new List<IMyTransponder>();List<IMyCameraBlock>ž=new List<
IMyCameraBlock>();List<long>ſ=new List<long>();List<string>ƀ=new List<string>();static string[]Ɓ={"READY","NOT READY","DAMAGED",
"<nonfunctional>","LOST"};class ƍ{public long Ƃ;public Vector3D ƃ,Ƅ,ƅ,Ɔ,Ƈ,ƈ;public int Ɖ;public bool Ɗ;public double Ƌ,ƌ;}List<ƍ>Ǝ=new
List<ƍ>();IMyBroadcastListener Ə;bool Ɛ=true,Ƒ=false,ƒ=false,Ɠ=false,Ɣ=true,ƕ=false;int Ɩ=int.MaxValue,Ɨ=0;long Ƙ=0;double ƙ
=-1,ƚ=-1,ƛ=500,Ɯ=0,Ɲ=0,ƞ=0,Ɵ=-99,Ơ=-99,ơ=0;Vector3D Ƣ,ƣ,Ƥ;List<Vector3D>ƥ=new List<Vector3D>();class ǅ{public string Ʀ=""
,Ƨ="",ƨ="",Ʃ="",ƪ="",ƫ="",Ƭ="",ƭ="",Ʈ="",Ű="";public double Ư=-1,ư=-999,Ƌ,Ʊ,Ʋ=-1,Ƴ=-99,ƴ=-999,Ƶ=-99,ƶ=-99,Ʒ=-1,Ƹ,ƹ=-99,ƺ=
-99;public int Ɖ,ƻ=1,Ƽ=-1;public long Ƃ,ƽ,ƾ,ƿ;public Vector3D ǀ,ǁ=new Vector3D(9,9,9);public bool ǂ,ǃ,Ǆ;}List<ǅ>ǆ=new
List<ǅ>();List<string>Ǉ=new List<string>();long ǈ=0;double ǉ=-99,Ǌ=600,ǋ=-99,ǌ=50,Ǎ=25,ǎ=20,Ǐ=60,ǐ=40;string Ǒ="Drone-##",ǒ=
"Dock-##",Ǔ="",ǔ="";List<IMyTerminalBlock>Ǖ=new List<IMyTerminalBlock>();public
 Program
(){for(int ǖ=0;ǖ<6;ǖ++)ř[ǖ]=new List<IMyThrust>();ŕ=IGC.RegisterBroadcastListener(A);Ŗ=IGC.RegisterBroadcastListener(B);ų
=IGC.RegisterBroadcastListener(C);Ə=IGC.RegisterBroadcastListener(H);Ǘ();ǘ(true);Ǚ();ǚ(true);if(Ŕ)Ō=Ǜ();if(Ċ)ǜ();ǝ();Ǟ(ǟ(
)?St.Docked:St.Idle);}void
 Save
(){var Ǡ=new StringBuilder();Ǡ.Append(Ů?"DH3|"+þ+"|"+ǡ(ĥ)+"|"+ǡ(Ħ)+"|"+(ĺ?"1":"0")+"|"+ǡ(ħ)+"|"+ǡ(Ĩ)+"|"+ǡ(ĩ)+"|"+Ŧ:"-");
Ǡ.Append("\nS|"+ŧ+"|"+(ō?"1":"0")+"|"+Ą.Replace("|","")+"|"+(Ŀ?"1":"0")+"|"+(ŷ?"1":"0"));Ǡ.Append("\nO|"+ǈ);foreach(var Ǣ
in ǆ)Ǡ.Append("\nR|"+Ǣ.Ƃ+"|"+Ǣ.Ƨ.Replace("|","")+"|"+Ǣ.ƨ.Replace("|","")+"|"+(Ǣ.ǂ?"1":"0")+"|"+(Ǣ.ǃ?"1":"0")+"|"+Ǣ.Ű.
Replace("|","")+"|"+Ǣ.Ɖ+"|"+Ǣ.Ʀ.Replace("|",""));Storage=Ǡ.ToString();}void
 Main
(string ǣ,UpdateType Ǥ){double ǥ=Runtime.TimeSinceLastRun.TotalSeconds;µ+=ǥ;Ø+=ǥ;º+=ǥ;ª="";ƣ=Vector3D.Zero;Ƒ=false;ơ=ǥ;ƕ=
false;Ǧ();if(!string.IsNullOrWhiteSpace(ǣ))ǧ(ǣ.Trim());if(º>=5){º=0;ǘ(false);Ǚ();if(Ċ)ǜ();if(Ŕ){Ō=Ǜ();if(ű==St.Idle||ű==St.
Docked)ǚ(false);if(Ǩ()&&!Ō&&Ĉ!=""&&!ő){ǩ("Homedest",Ĉ);ŷ=true;Save();ŧ=0;ǘ(false);W="Joined homebase "+ü;}if(ő)W=
"Two homebases named "+Ĉ+" - not joining";Ĉ="";è=double.MaxValue;ő=false;if(Ă!=""&&!Ō)Ǫ(Ą,Ă);if(!Ō&&ǫ(Ǭ(Me.CustomData),"Connector Type")==""&&
ǭ()!="")ǩ("Connector Type",ǭ());ǝ();}}double Ǯ=Me.CubeGrid.IsStatic?1.0:0.15;if(Ċ&&µ-Á>=Ǯ){Á=µ;ǯ();}if(Ċ&&ĵ)ǰ();if(Ċ&&µ-ǉ
>=2){ǉ=µ;Ǳ();ǲ();ǳ();Ǵ();if(ņ)ǵ();}if(Ŕ)Ƕ();if(Ŕ&&µ-ç>=3)Ƿ();if(Ŕ&&Œ&&(Ǹ()||ǹ()))Ǻ("NONFUNCTIONAL: "+(ē.Count>0?ē[0]:"?"))
;if(Ŕ){if(ű==St.Idle||ű==St.Docked)ǻ();else if(ű==St.LaunchWait){if(!ǟ()){if(Č!=null&&!Č.Closed)Č.DampenersOverride=true;
W="Launch wait cancelled - undocked by hand, dampeners ON";Ǟ(St.Idle);}else if(µ>=Ô)Ǽ();}else if(ű==St.LaunchOut||ű==St.
LaunchHold)ǽ(ǥ);else if(ű==St.Parking)Ǿ();else ǿ(ǥ);if(ƒ){ƒ=false;if(ǹ())Ǻ("Another drone stayed in the way");else if(Ǹ()&&ű!=St.
Abort){Ȁ("Another drone stayed in the way");Ɣ=true;}}if(!Ƒ)ƞ=Math.Max(0,ƞ-ǥ);ȁ();}else if(ű!=St.Idle&&ű!=St.Docked)Ȃ(
"Drone role removed from Custom Data");ȃ();}void ǧ(string Ȅ){var ȅ=Ȅ.Split(new[]{' '},2,StringSplitOptions.RemoveEmptyEntries);string ƫ=ȅ[0].ToUpper();switch
(ƫ){case"LAUNCH":if(!Ŕ){W="Set DHC Homedest= and DHC Connect= first";return;}Ȇ();break;case"HOME":if(!Ŕ){W=
"Set DHC Homedest= and DHC Connect= first";return;}ȇ("Manual HOME");break;case"ATTACK":if(Ċ){if(ȅ.Length<=1||Ȉ(ȅ[1])=="all"){if(!ņ)ȉ("Attack latch ON");ņ=true;}Ȋ(
"LAUNCH",ȅ.Length>1?ȅ[1]:"");}else if(Ŕ)Ȇ();break;case"MOVE":{if(!Ċ){W="This PB is not a homebase (set DHC Homebase=)";return;}
var ȋ=(ȅ.Length>1?ȅ[1]:"").Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);if(ȋ.Length<2){W=
"Usage: MOVE <drone> <dock>";return;}var ȍ=Ȍ(ȋ[0]);if(ȍ==null||!ȍ.ǂ){W="MOVE: no auto drone named '"+ȋ[0]+"'";return;}string ƪ=Ȏ(ȍ,ȋ[1]);W=ƪ==""?
"MOVE "+ȍ.Ƨ+" -> "+ȍ.ƨ:"MOVE refused: "+ƪ;break;}case"RELEASE":case"FORGET":{if(!Ċ){W=
"This PB is not a homebase (set DHC Homebase=)";return;}var Ǣ=ȅ.Length>1?Ȍ(ȅ[1]):null;if(Ǣ==null){W=ƫ+": no drone or dock named '"+(ȅ.Length>1?ȅ[1]:"")+"'";return;}if(
ƫ=="FORGET"){ǆ.Remove(Ǣ);ȉ(Ǣ.Ƨ+" removed from roster");}else{ȉ(Ǣ.Ƨ+" released by hand"+(Ǣ.ƨ!=""?" - "+Ǣ.ƨ+" free":""));Ǣ.
ǃ=true;if(Ǣ.ǂ)Ǣ.ƨ="";}W=ƫ+" "+Ǣ.Ƨ;break;}case"STOP":Ļ=false;if(ȏ())Ŏ=false;Ȃ("Stopped - full control returned");å=µ+3;
foreach(var Ȑ in Ŝ)if(!Ȑ.Closed)Ȑ.Enabled=false;{var ȑ=Č as IMyRemoteControl;if(ȑ!=null)ȑ.SetAutoPilotEnabled(false);}W+=" ("+Ś
.Count+" gyros, "+Ř.Count+" thrusters released, AI off)";break;case"RELEARN":Ů=false;ĺ=false;Ŧ=0;Ŀ=false;W=
"Docked orientation forgotten - will point the connector at the dock and re-learn when docked";break;case"STRIPNAME":{if(ȅ.Length<2){W="Usage: STRIPNAME <name>   e.g. STRIPNAME Drone-03";return;}int Ȓ=ă.IndexOf(
"<block>");string ȓ=ă.Substring(0,Ȓ).Replace("<drone>",ȅ[1].Trim());string Ȕ=ă.Substring(Ȓ+7).Replace("<drone>",ȅ[1].Trim());var
ȕ=new List<IMyTerminalBlock>();GridTerminalSystem.GetBlocksOfType(ȕ,Ȑ=>Ȑ.IsSameConstructAs(Me));int Ȗ=0;foreach(var Ȑ in
ȕ){string Ș=ȗ(Ȑ.CustomName,ȓ,Ȕ);if(Ș!=null&&Ș!=""){Ȑ.CustomName=Ș;Ȗ++;}}W="STRIPNAME: "+Ȗ+
" block names cleaned (rename the grid in the Info tab by hand)";break;}case"RESCAN":ǚ(true);Ǚ();W="Blocks rescanned";break;case"RELOAD":ǘ(false);Ǚ();W="Config reloaded";break;case
"RECALL":if(!Ċ){W="This PB is not a homebase (set DHC Homebase=)";return;}if(ȅ.Length<=1||Ȉ(ȅ[1])=="all"){if(ņ)ȉ(
"Attack latch OFF");ņ=false;}Ȋ("HOME",ȅ.Length>1?ȅ[1]:"");break;default:W="Unknown argument: "+Ȅ;break;}}void Ǚ(){ù="";č.Clear();Ď.Clear()
;ď.Clear();Ė.Clear();Đ.Clear();ę.Clear();đ.Clear();Ě.Clear();if(!Ċ)return;var ș=new List<IMyShipController>();
GridTerminalSystem.GetBlocksOfType(ș,Ȑ=>Ȑ.IsSameConstructAs(Me)&&Ȑ.IsFunctional);ċ=null;foreach(var ƃ in ș)if(ƃ is IMyRemoteControl){ċ=ƃ;
break;}if(ċ==null&&ș.Count>0)ċ=ș[0];var Ț=new List<IMyShipConnector>();GridTerminalSystem.GetBlocksOfType(Ț,Ȑ=>Ȑ.
IsSameConstructAs(Me));ț(Ț);Ț.Sort((Ȅ,Ȑ)=>Ȝ(Ȉ(ǫ(Ȅ.CustomData,"Connect")),Ȉ(ǫ(Ȑ.CustomData,"Connect"))));foreach(var ƃ in Ț){string ȝ=ǫ(ƃ.
CustomData,"Connect");if(ȝ=="")continue;string Ȗ=Ȉ(ȝ);if(Ď.Contains(Ȗ)){ù+="WARNING: duplicate dock '"+ȝ+"' on "+ƃ.CustomName+"\n"
;continue;}double Ȟ;if(!double.TryParse(ǫ(ƃ.CustomData,"Approach"),out Ȟ)||Ȟ<5)Ȟ=50;č.Add(ƃ);Ď.Add(Ȗ);ď.Add(ȝ);Ė.Add(Ȟ);Đ
.Add(Ȉ(ǫ(ƃ.CustomData,"Group")));int Ƞ=ȟ(ǫ(ƃ.CustomData,"Face"));if(ǫ(ƃ.CustomData,"FaceLearned")!="")ȡ(ƃ,"FaceLearned");
int Ȣ=ȟ(ǫ(ƃ.CustomData,"FaceDocked"));Ě.Add(0);if(Ƞ>=0){ę.Add(Ƞ);đ.Add("set");}else if(Ȣ>=0){ę.Add(Ȣ);đ.Add("learned");}
else{ę.Add(0);đ.Add("default");}}if(č.Count==0)ù+="No connectors with 'DHC Connect=<name>' in their Custom Data\n";ĵ=true;ı.
Clear();Ĳ.Clear();for(int ǖ=0;ǖ<č.Count;ǖ++){string Ʃ=č[ǖ].BlockDefinition.SubtypeId;if((đ[ǖ]=="set"||đ[ǖ]=="learned")&&!ı.
ContainsKey(Ʃ)){ı[Ʃ]=ę[ǖ];Ĳ[Ʃ]=ď[ǖ];}}for(int ǖ=0;ǖ<č.Count;ǖ++){if(đ[ǖ]!="default")continue;string Ʃ=č[ǖ].BlockDefinition.
SubtypeId;int ȣ;if(!ı.TryGetValue(Ʃ,out ȣ))continue;ę[ǖ]=ȣ;đ[ǖ]="learned via "+Ĳ[Ʃ];Ě[ǖ]=0;}ě=Me.WorldMatrix.Up;û=
"PB up (assumed)";bool Ȥ=false;int ȥ=ȟ(ǫ(Ǭ(Me.CustomData),"BaseUp"));if(ȥ>=0){ě=Me.WorldMatrix.GetDirectionVector((Base6Directions.
Direction)ȥ);û="DHC BaseUp";Ȥ=true;}foreach(var ƃ in Ț){if(Ȥ)break;string Ȧ=Ȉ(ǫ(ƃ.CustomData,"PadClass"));if(Ȧ!="up"&&Ȧ!="down")
continue;int ǖ=č.IndexOf(ƃ),ȧ;if(ǖ>=0){if(Ě[ǖ]!=0||(đ[ǖ]=="default"&&ƃ.Min!=ƃ.Max))continue;ȧ=ę[ǖ];}else if(ƃ.Min==ƃ.Max){ȧ=ȟ(ǫ(
ƃ.CustomData,"Face"));if(ȧ<0)ȧ=0;}else continue;Vector3D Ƅ=ƃ.WorldMatrix.GetDirectionVector((Base6Directions.Direction)ȧ)
;ě=Ȧ=="up"?Ƅ:-Ƅ;û="set by "+(ǖ>=0?ď[ǖ]:ƃ.CustomName);Ȥ=true;}if(!Ȥ&&!Me.CubeGrid.IsStatic&&ċ!=null&&!ċ.Closed){ě=ċ.
WorldMatrix.Up;û=ċ.CustomName+" top (assumed)";}else if(!Ȥ&&ċ!=null&&!ċ.Closed){Vector3D Ȩ=ċ.GetArtificialGravity();if(Ȩ.
LengthSquared()>0.25){ě=-Vector3D.Normalize(Ȩ);û="gravity (assumed)";}}Ĵ=Ȥ;for(int ǖ=0;ǖ<č.Count;ǖ++)if(đ[ǖ]=="default"&&č[ǖ].Min!=č[
ǖ].Max){đ[ǖ]="UNKNOWN";Ě[ǖ]=2;}var ȩ=new List<string>();for(int ǖ=0;ǖ<č.Count;ǖ++){if(Ě[ǖ]!=2)continue;ȩ.Add(ď[ǖ]);}if(ȩ.
Count>0)ù+="WARNING: "+ȩ.Count+" landing pad(s) not confirmed - not used: "+string.Join(", ",ȩ)+
". Dock a ship on one by hand (same pad type = all), or set DHC Face= on one\n";for(int ǖ=0;ǖ<č.Count;ǖ++){var ƃ=č[ǖ];if(!đ[ǖ].StartsWith("learned via"))continue;Vector3D ȧ=ƃ.WorldMatrix.
GetDirectionVector((Base6Directions.Direction)ę[ǖ]);if(Ȫ(ƃ,ȧ)&&!Ȫ(ƃ,-ȧ))ù+="WARNING: "+ď[ǖ]+" docking side "+ȫ[ę[ǖ]]+
" is against the hull - mounted flipped? Set DHC Face="+ȫ[ę[ǖ]^1]+" on it\n";}}void ǰ(){ĵ=false;if(!Ĵ){for(int ǖ=0;ǖ<č.Count;ǖ++){if(Ě[ǖ]!=0||č[ǖ].Closed||č[ǖ].Status!=
MyShipConnectorStatus.Connected)continue;var Ȭ=č[ǖ].OtherConnector;string ȭ=Ȭ!=null?Ȭ.CubeGrid.CustomName:"";foreach(var ȑ in ǆ){string Ȯ=Ȉ(ȑ
.ƭ);if(ȑ.ǃ||(Ȯ!="up"&&Ȯ!="down"))continue;if(Ȉ(ȑ.ƨ)!=Ď[ǖ]&&ȑ.Ƨ!=ȭ)continue;ȯ(č[ǖ],"PadClass",Ȯ=="up"?"Up":"Down");ȉ(
"Base up set by "+ȑ.Ƨ+" docked on "+ď[ǖ]);return;}}return;}for(int ǖ=0;ǖ<č.Count;ǖ++){if(Ě[ǖ]!=0||č[ǖ].Closed||ǫ(č[ǖ].CustomData,
"PadClass")!="")continue;string ȱ=Ȱ(ǖ);if(ȱ!="")ȯ(č[ǖ],"PadClass",ȱ);}}void ǯ(){MatrixD Ȳ=Me.WorldMatrix;Vector3D ȳ=Vector3D.Zero,
ȴ=Vector3D.Zero,ȵ=Me.CubeGrid.WorldVolume.Center;if(Me.CubeGrid.IsStatic)ú="Static grid";else if(ċ!=null&&!ċ.Closed&&ċ.
IsFunctional){var ȶ=ċ.GetShipVelocities();ȳ=ȶ.LinearVelocity;ȴ=ȶ.AngularVelocity;ȵ=ċ.CenterOfMass;ú="Ship controller";}else{double ȷ
=µ-Â;if(Ķ&&ȷ>0.01)ȳ=(Ȳ.Translation-Ĝ)/ȷ;ú="Estimated - add a Remote Control";}Ĝ=Ȳ.Translation;Â=µ;Ķ=true;MatrixD ȸ=
MatrixD.Transpose(Ȳ);œ.Clear();for(int ǖ=0;ǖ<č.Count;ǖ++){var ƃ=č[ǖ];if(ƃ.Closed||!ƃ.IsWorking)continue;if(ƃ.Status==
MyShipConnectorStatus.Connected&&ƃ.OtherConnector!=null&&đ[ǖ]!="set"){int ȹ=(int)ƃ.WorldMatrix.GetClosestDirection(-ƃ.OtherConnector.
WorldMatrix.Forward);if(ȹ!=ę[ǖ]||đ[ǖ]!="learned"){if(ȹ!=ę[ǖ])ȉ(ď[ǖ]+": connector face learned = "+ȫ[ȹ]);ę[ǖ]=ȹ;đ[ǖ]="learned";Ě[ǖ]=
0;if(ȟ(ǫ(ƃ.CustomData,"FaceDocked"))!=ȹ)ȯ(ƃ,"FaceDocked",ȫ[ȹ]);}}Vector3D Ⱥ=ƃ.WorldMatrix.GetDirectionVector((
Base6Directions.Direction)ę[ǖ]);œ.Add(new MyTuple<string,Vector3D,Vector3D,Vector3D,int,MyTuple<double,string>>(Ď[ǖ],Vector3D.
TransformNormal(ƃ.GetPosition()-Ȳ.Translation,ȸ),Vector3D.TransformNormal(Ⱥ,ȸ),Vector3D.TransformNormal(Ȼ(Ⱥ,ƃ.WorldMatrix),ȸ),(int)ƃ.
Status|(Ě[ǖ]<<4),new MyTuple<double,string>(Ė[ǖ],Đ[ǖ])));}double ȼ,Ƚ;if(!double.TryParse(ǫ(Ǭ(Me.CustomData),"LaunchGap"),out ȼ
)||ȼ<0)ȼ=-1;if(!double.TryParse(ǫ(Ǭ(Me.CustomData),"LaunchSpacing"),out Ƚ)||Ƚ<0)Ƚ=-1;var Ⱦ=Me.CubeGrid.WorldVolume;var ȿ=
new MyTuple<string,string,MatrixD,Vector3D,Vector3D,Vector3D>(ø,T,Ȳ,ȳ,ȴ,ȵ);IGC.SendBroadcastMessage(A,new MyTuple<MyTuple<
string,string,MatrixD,Vector3D,Vector3D,Vector3D>,Vector3D,double,ImmutableArray<MyTuple<string,Vector3D,Vector3D,Vector3D,int
,MyTuple<double,string>>>,MyTuple<double,double>>(ȿ,Ⱦ.Center,Ⱦ.Radius,œ.ToImmutableArray(),new MyTuple<double,double>(ȼ,Ƚ
)));}bool Ǹ()=>ű==St.Transit||ű==St.Stage||ű==St.PreDock||ű==St.Align||ű==St.Creep||ű==St.Abort;bool ǹ()=>ű==St.LaunchOut
||ű==St.LaunchHold;bool ǟ()=>ŗ!=null&&!ŗ.Closed&&ŗ.Status==MyShipConnectorStatus.Connected;void Ȇ(){if(ǹ()||ű==St.
LaunchWait){W="Already launching";return;}Ļ=false;if(Ō){W="Can't launch: still attached to the homebase";return;}if(Œ||ô==1){W=
"Can't launch - preflight "+Ɓ[ô]+": "+(ē.Count>0?ē[0]:"");ɀ(Š);return;}Ŏ=false;if(ű==St.Parking){Ɂ(!(Ň||š!=null));Ǟ(St.Idle);}if(Ǹ()){Ɂ(false);W=
"LAUNCH: HOME cancelled";Ǟ(St.Idle);ɂ();return;}ǚ(false);if(ā!=""){W="Can't launch: "+ā.Split('\n')[0];ɀ(Š);return;}if(!ǟ()){W=
"LAUNCH while undocked - AI handover";ɂ();return;}Ƀ();double Ʌ=ï*Ʉ();if(Ʌ>0.05){Ô=µ+Ʌ;W="LAUNCH queued: slot "+(ï+1)+" of "+ð;Ǟ(St.LaunchWait);return;}Ǽ();}
double Ʉ()=>ķ?Ì:(Ñ>=0?Ñ:3);double Ɇ()=>ĸ?Í:(Ò>=0?Ò:30);void Ƀ(){ï=0;ð=1;if(!Ţ||µ-Î>5||Ū.Count==0)return;var ɇ=new List<string>
();var Ɉ=new List<string>();var ɉ=new List<List<int>>();for(int ǖ=0;ǖ<Ū.Count;ǖ++){string Ɋ=Ē[ǖ]!=""?"g:"+Ē[ǖ]:"d:"+Ū[ǖ];
int ɋ=ɇ.IndexOf(Ɋ);if(ɋ<0){ɇ.Add(Ɋ);Ɉ.Add(Ū[ǖ]);ɉ.Add(new List<int>());ɋ=ɇ.Count-1;}else if(Ȝ(Ū[ǖ],Ɉ[ɋ])<0)Ɉ[ɋ]=Ū[ǖ];ɉ[ɋ].
Add(ǖ);}var Ɍ=new List<int>();for(int ɋ=0;ɋ<ɇ.Count;ɋ++)Ɍ.Add(ɋ);Ɍ.Sort((ɍ,Ɏ)=>Ȝ(Ɉ[ɍ],Ɉ[Ɏ]));double ɏ=Č!=null?Č.CubeGrid.
WorldVolume.Radius:5;double Ǆ=2*ɏ+Ɇ();double ɐ=Ǆ*Ǆ;var ɑ=new int[ɇ.Count];string ɓ=ɒ();int ɔ=0,ɕ=0;for(int Ȅ=0;Ȅ<Ɍ.Count;Ȅ++){int ɖ
=Ɍ[Ȅ],ɗ=0;while(true){bool ɘ=false;for(int Ȑ=0;Ȑ<Ȅ&&!ɘ;Ȑ++){int ə=Ɍ[Ȑ];if(ɑ[ə]!=ɗ)continue;foreach(int ǖ in ɉ[ɖ]){foreach
(int ɚ in ɉ[ə])if((ū[ǖ]-ū[ɚ]).LengthSquared()<ɐ){ɘ=true;break;}if(ɘ)break;}}if(!ɘ)break;ɗ++;}ɑ[ɖ]=ɗ;if(ɗ>ɕ)ɕ=ɗ;foreach(
int ǖ in ɉ[ɖ])if(Ū[ǖ]==ɓ)ɔ=ɗ;}ï=ɔ;ð=ɕ+1;}void Ǽ(){if(!ǟ()){W="Launch cancelled - not docked";Ǟ(St.Idle);return;}var ɛ=ŗ.
OtherConnector;if(ɛ==null){W="Can't launch: dock connector not readable";return;}MatrixD ɝ=ɜ(ɛ);ů=ɝ;var ȶ=Č.GetShipVelocities();Ī=ȶ.
LinearVelocity;ī=ȶ.AngularVelocity;Ĭ=Č.CenterOfMass;Ó=µ;MatrixD ȸ=MatrixD.Transpose(ɝ);ĭ=Vector3D.TransformNormal(Č.WorldMatrix.
Forward,ȸ);Į=Vector3D.TransformNormal(Č.WorldMatrix.Up,ȸ);ÿ=Ȉ(ǫ(ɛ.CustomData,"Connect"));ɞ();foreach(var Ȯ in Ř)if(!Ȯ.Closed)Ȯ.
Enabled=true;ɟ();for(int ǖ=0;ǖ<6;ǖ++)if(Ų[ǖ]<=0){Ǻ("No thrust toward "+(Base6Directions.Direction)ǖ+" - can't launch safely");
return;}var ȑ=Č as IMyRemoteControl;if(ȑ!=null)ȑ.SetAutoPilotEnabled(false);Č.DampenersOverride=false;ɠ();ŗ.Disconnect();W=
"Launching";Ǟ(St.LaunchOut);}void ȇ(string ƪ){if(Ǹ()&&ű!=St.Abort){W="Already homing";return;}Ŏ=true;if(ǟ()){Ǟ(St.Docked);W=
"Already docked";return;}if(Ō){W="Can't home: still attached to the homebase";return;}if(Ǩ()){ɡ("No homebase yet (Homedest=auto)");
return;}if(ȏ()&&Ű==""){ɡ("Reserve: no dock assigned");return;}if(Œ){W="Can't home - NONFUNCTIONAL: "+(ē.Count>0?ē[0]:"");ɀ(Š);
return;}ǚ(false);if(ā!=""){W="Can't home: "+ā.Split('\n')[0];ɀ(Š);return;}if(ǟ()){Ǟ(St.Docked);W="Already docked";return;}
foreach(var Ȯ in Ř)if(!Ȯ.Closed)Ȯ.Enabled=true;ɟ();for(int ǖ=0;ǖ<6;ǖ++)if(Ų[ǖ]<=0){Ǻ("No thrust toward "+(Base6Directions.
Direction)ǖ+" - can't dock safely");return;}var ȑ=Č as IMyRemoteControl;if(ȑ!=null)ȑ.SetAutoPilotEnabled(false);Č.
DampenersOverride=false;ɢ();ñ=0;Ù=µ;W=ƪ;ɣ=false;Ɣ=true;Ɠ=false;ƚ=-1;ƞ=0;ƀ.Clear();ĉ="";Ǟ(St.Transit);ɀ(Ş);}void Ȃ(string ƪ){Ɣ=false;bool
ɤ=ǟ();Ɂ(ɤ?(bool?)null:true);W=ƪ;Ǟ(ɤ?St.Docked:St.Idle);}void Ǻ(string ƪ){Ɣ=false;Ɂ(true);W="FAILED: "+ƪ;Ǟ(St.Idle);ɀ(Š);}
void Ȁ(string ƪ){Ɣ=false;W="ABORT: "+ƪ+" - holding at staging point";Ǟ(St.Abort);ɀ(Š);}void ɥ(string ƪ){ñ++;if(ñ>Q){Ȁ(
"Docking failed ("+ƪ+")");return;}W=ƪ+" - retry "+ñ+"/"+Q;Ú=0;Ǟ(St.Stage);}string ɒ()=>ȏ()&&Ű!=""?Ȉ(Ű):Ȉ(ý);void ɦ(string Ƅ){if(Ȉ(Ƅ)==Ȉ(Ű)
)return;Ű=Ƅ;ţ=false;}bool ɧ()=>Ţ&&ĝ.LengthSquared()<0.01&&Ğ.LengthSquared()<1e-6;void ɩ(){Ɂ(ɧ());Ľ=false;ľ=false;ɨ();ɞ();
W="Docked";ƙ=-1;Ɠ=false;ƚ=-1;Ǟ(St.Docked);ɀ(ş);}void Ɂ(bool?ɪ){var Ȟ=Č as IMyRemoteControl;if(Ȟ!=null&&!Ȟ.Closed&&ű==St.
Parking)Ȟ.SetAutoPilotEnabled(false);foreach(var Ȯ in Ř)if(!Ȯ.Closed)Ȯ.ThrustOverridePercentage=0f;foreach(var ɫ in Ś){if(ɫ.
Closed)continue;ɫ.SetValueFloat("Pitch",0f);ɫ.SetValueFloat("Yaw",0f);ɫ.SetValueFloat("Roll",0f);ɫ.GyroOverride=false;}if(ɪ.
HasValue&&Č!=null&&!Č.Closed)Č.DampenersOverride=ɪ.Value;}double ɮ(Vector3D ɬ,double ɫ){double ǁ=0;foreach(var ɭ in Ř)if(!ɭ.
Closed&&ɭ.IsFunctional)ǁ+=ɭ.MaxEffectiveThrust*Math.Max(0,Vector3D.Dot(ɭ.WorldMatrix.Backward,ɬ));return ǁ/(Math.Max(1,Č.
CalculateShipMass().PhysicalMass)*ɫ);}Vector3D ɴ(){var ɯ=new Vector3D(9,9,9);if(Č==null||Č.Closed||ŗ==null||ŗ.Closed)return ɯ;Vector3D ɰ=
Č.GetNaturalGravity()+Č.GetArtificialGravity();if(ɰ.LengthSquared()<=0.25)return ɯ;double ɫ=ɰ.Length();MatrixD Ȳ=Č.
WorldMatrix;Vector3D ȧ=ŗ.WorldMatrix.Forward;double ɱ=Math.Min(Math.Min(ɮ(Ȳ.Forward,ɫ),ɮ(Ȳ.Backward,ɫ)),Math.Min(ɮ(Ȳ.Left,ɫ),ɮ(Ȳ.
Right,ɫ)));double ɬ=ɮ(-ȧ,ɫ),ɲ=ɮ(ȧ,ɫ);double ɳ=Math.Abs(Vector3D.Dot(ȧ,Ȳ.Up))<0.5?ɮ(Ȳ.Up,ɫ):ɱ;if(Vector3D.Dot(ȧ,Ȳ.Up)>0.5)ɬ=
Math.Min(ɬ,ɱ);if(Vector3D.Dot(ȧ,Ȳ.Up)<-0.5)ɲ=Math.Min(ɲ,ɱ);return new Vector3D(ɬ,ɳ,ɲ);}void ɢ(){if(!Ĺ)return;foreach(var Ȑ
in Ŝ)if(!Ȑ.Closed&&Ȑ.Enabled)Ȑ.Enabled=false;}void Ǟ(St ɗ){ű=ɗ;Ø=0;ɵ();}void ɵ(){bool ɶ=ű==St.PreDock||ű==St.Align||ű==St.
Creep||ǹ();bool ɷ=ű==St.Parking||ű==St.Transit||ű==St.Stage||ű==St.Abort||ű==St.LaunchWait;if(Ŕ&&ɶ)Runtime.UpdateFrequency=
UpdateFrequency.Update1;else if(Ċ||(Ŕ&&ɷ))Runtime.UpdateFrequency=UpdateFrequency.Update10;else Runtime.UpdateFrequency=UpdateFrequency
.Update100;}static void ɀ(IMyTimerBlock Ȯ){if(Ȯ!=null&&!Ȯ.Closed)Ȯ.Trigger();}void ǻ(){bool ɤ=ǟ();if(µ<å&&(ű==St.Idle||ű
==St.Docked))Ɂ(null);if(ɤ&&!Ŀ&&ŗ.OtherConnector!=null&&ǫ(ŗ.OtherConnector.CustomData,"Connect")!=""){Ŀ=true;Save();}if(ɤ)Ŋ
=true;if(ɤ&&ű!=St.Docked){Ǟ(St.Docked);Ľ=false;ľ=false;ɨ();}else if(!ɤ&&ű==St.Docked){ɠ();if(Č!=null&&!Č.Closed&&!Č.
DampenersOverride){Č.DampenersOverride=true;W="Undocked by hand - dampeners ON";}else W="Undocked";Ɣ=false;Ǟ(St.Idle);}if(ɤ){ɢ();var Ȭ=ŗ
!=null?ŗ.OtherConnector:null;string ɸ=Ȭ!=null?ǫ(Ȭ.CustomData,"Connect"):"";bool ɹ=ɸ==""||Ȉ(ɸ)==ɒ();if(ɹ){ɞ();return;}if(Ő
&&!ȏ()&&Ţ&&ţ&&î!=2&&!Ō&&!Œ&&í!=(int)MyShipConnectorStatus.Connected&&ű==St.Docked&&µ-Û>8){ŏ=true;W="Relocating "+ɸ+" -> "+
ý;Ǽ();}return;}if(ű!=St.Idle)return;if(Ë>0&&Ţ&&µ-Î<5&&!(ļ&&ȏ())){double ɺ=Vector3D.Distance(Me.GetPosition(),ũ.
Translation);if(ɺ<Ë*0.8)ľ=false;else if(ɺ>Ë&&!ľ){ľ=true;ȇ("Leash: "+(ɺ/1000).ToString("0.0")+" km from home");return;}}if((ŋ||!Ŀ)&&
!Ŋ&&Ţ&&ţ&&î!=2&&!ȏ()&&!Ō&&!Œ&&µ-æ>5){bool ɻ=false;foreach(var ƃ in Ÿ)if(!ƃ.Closed&&ƃ.IsUnderControl)ɻ=true;if(!ɻ){Ŋ=true;
ȇ("Auto HOME: joined "+ü);return;}}if(Ľ)return;if(Ń&&Ā=="EMPTY"){Ľ=true;ȇ("Auto HOME: out of ammo");return;}if(Æ>0&&ś.
Count>0){double ɼ=0,ɽ=0;foreach(var Ȑ in ś)if(!Ȑ.Closed){ɼ+=Ȑ.CurrentStoredPower;ɽ+=Ȑ.MaxStoredPower;}if(ɽ>0&&ɼ/ɽ*100<Æ){Ľ=
true;ȇ("Auto HOME: battery low");return;}}if(Å>0&&ŝ.Count>0){int ɾ=0;foreach(var Ȑ in ŝ)if(!Ȑ.Closed&&Ȑ.IsFunctional)ɾ++;
double ǃ=100.0*(ŝ.Count-ɾ)/ŝ.Count;if(ǃ>=Å){Ľ=true;ȇ("Auto HOME: damage "+ǃ.ToString("0")+"%");}}}void ɠ(){foreach(var Ȑ in ś)
if(!Ȑ.Closed&&Ȑ.ChargeMode==ChargeMode.Recharge)Ȑ.ChargeMode=ChargeMode.Auto;Ņ=false;}void Ƕ(){if(µ-á<2)return;á=µ;if(!ǟ()
||!Ł){if(Ņ)ɠ();return;}if(ű!=St.Docked)return;double ɼ=0,ɽ=0,ɿ=0;foreach(var Ȑ in ś)if(!Ȑ.Closed){ɼ+=Ȑ.CurrentStoredPower;
ɽ+=Ȑ.MaxStoredPower;ɿ+=Ȑ.CurrentInput;}if(ɽ<=0)return;bool ʀ=ɼ/ɽ>=0.995;if(!Ņ){if(ɿ>0&&!ʀ){foreach(var Ȑ in ś)if(!Ȑ.
Closed&&Ȑ.ChargeMode==ChargeMode.Auto)Ȑ.ChargeMode=ChargeMode.Recharge;Ņ=true;}}else if(ɿ<=0||ʀ)ɠ();}void ǵ(){foreach(var Ǣ in
ǆ){if(Ǣ.ǃ||Ǣ.ƻ!=0||Ǣ.Ʃ!="Docked")continue;if(Ǣ.ƿ>Ǣ.ƾ&&µ-Ǣ.ƴ<120)continue;if(µ-Ǣ.ƶ<20)continue;Ǣ.ƶ=µ;Ȋ("LAUNCH",Ǣ.Ƨ);}}
void ɞ(){if(!ǟ()||Č==null)return;var ɛ=ŗ.OtherConnector;if(ɛ==null)return;string ʁ=Ȉ(ǫ(ɛ.CustomData,"Connect"));if(ʁ==""||ʁ
!=ɒ())return;MatrixD ȸ=MatrixD.Transpose(ɜ(ɛ));ĥ=Vector3D.TransformNormal(Č.WorldMatrix.Forward,ȸ);Ħ=Vector3D.
TransformNormal(Č.WorldMatrix.Up,ȸ);þ=ʁ;Ŧ=ŗ.EntityId;Ů=true;if(ţ&&Ţ&&µ-Î<5){ħ=Ģ;Ĩ=ģ;ĩ=Ĥ;ĺ=true;}}void ʃ(){if(!Ů||!ĺ||þ!=ɒ()||!ţ)return;
bool ʂ=Vector3D.Distance(Ģ,ħ)>1.0||Vector3D.Dot(Vector3D.Normalize(ģ),Vector3D.Normalize(Ĩ))<0.996||Vector3D.Dot(Vector3D.
Normalize(Ĥ),Vector3D.Normalize(ĩ))<0.996;if(!ʂ)return;Ů=false;ĺ=false;W="Dock "+ý+
" moved - orientation will be re-learned on next dock";}bool ʄ(){if(Ů&&Ŧ!=0&&ŗ!=null&&!ŗ.Closed&&ŗ.EntityId!=Ŧ){Ů=false;ĺ=false;W=
"Docking connector changed - old docked orientation forgotten";}return Ů&&þ==ɒ();}bool ʍ(out MatrixD ʅ,out Vector3D ʆ,out Vector3D ȴ,out Vector3D ʇ){ʅ=MatrixD.Identity;ʆ=Vector3D.
Zero;ȴ=Vector3D.Zero;ʇ=Vector3D.Zero;if(!Ţ||!ţ)return false;double ƌ=Math.Max(0,Math.Min(µ-Î,2.0));ʇ=µ-Î<2?Ġ:Vector3D.Zero;ȴ
=Ğ;Vector3D ȳ=ĝ+ʇ*ƌ;Vector3D ȵ=ğ+ĝ*ƌ+ʇ*(0.5*ƌ*ƌ);Vector3D ǀ=ũ.Translation+ĝ*ƌ+ʇ*(0.5*ƌ*ƌ),ȧ=ũ.Forward,ɋ=ũ.Up;double ʈ=Ğ.
Length(),ɭ=ʈ*ƌ;if(ɭ>1e-6){Vector3D Ȓ=Ğ/ʈ;ǀ=ȵ+ʉ(ũ.Translation-ğ,Ȓ,ɭ);ȧ=ʉ(ȧ,Ȓ,ɭ);ɋ=ʉ(ɋ,Ȓ,ɭ);}MatrixD Ȳ=MatrixD.CreateWorld(ǀ,ȧ,ɋ
);Vector3D ʊ=Ȳ.Translation+Vector3D.TransformNormal(Ģ,Ȳ);Vector3D ʋ=Vector3D.Normalize(Vector3D.TransformNormal(ģ,Ȳ));
Vector3D ʌ=Vector3D.Normalize(Vector3D.TransformNormal(Ĥ,Ȳ));ʅ=MatrixD.CreateWorld(ʊ,ʋ,ʌ);ʆ=ȳ+Vector3D.Cross(ȴ,ʊ-ȵ);return true;
}void ʎ(out MatrixD ʅ,out Vector3D ʆ,out Vector3D ȴ){double ƌ=µ-Ó;ȴ=ī;Vector3D ȵ=Ĭ+Ī*ƌ;Vector3D ʊ=ů.Translation+Ī*ƌ,ȧ=ů.
Forward,ɋ=ů.Up;double ʈ=ī.Length(),ɭ=ʈ*ƌ;if(ɭ>1e-6){Vector3D Ȓ=ī/ʈ;ʊ=ȵ+ʉ(ů.Translation-Ĭ,Ȓ,ɭ);ȧ=ʉ(ȧ,Ȓ,ɭ);ɋ=ʉ(ɋ,Ȓ,ɭ);}ʅ=MatrixD.
CreateWorld(ʊ,ȧ,ɋ);ʆ=Ī+Vector3D.Cross(ī,ʊ-ȵ);}void ǽ(double ǥ){if(Č==null||Č.Closed||ŗ==null||ŗ.Closed){Ǻ(
"Lost Remote Control or connector");return;}if(ŗ.Status==MyShipConnectorStatus.Connected){ŗ.Disconnect();return;}ɟ();Vector3D ʏ=Č.GetShipVelocities().
LinearVelocity;MatrixD ʅ=MatrixD.Identity;Vector3D ʆ=Vector3D.Zero,ȴ=Vector3D.Zero,ʇ=Vector3D.Zero;bool ʐ=ÿ!=""&&ÿ==ɒ()&&µ-Î<2&&ʍ(out
ʅ,out ʆ,out ȴ,out ʇ);if(!ʐ){ʎ(out ʅ,out ʆ,out ȴ);ʇ=Vector3D.Zero;}Vector3D ʑ=ʅ.Translation,ʒ=ʅ.Forward;double ɏ=Č.
CubeGrid.WorldVolume.Radius;double ʓ=Math.Max(É,4*ɏ);Vector3D ʔ=ŗ.GetPosition();double ʕ=Vector3D.Dot(ʔ-ʑ,ʒ);Vector3D Ƭ=ʑ+ʒ*ʓ;ß=
ʕ;Þ=ʖ(Č.WorldMatrix.Forward,Vector3D.TransformNormal(ĭ,ʅ),Č.WorldMatrix.Up,Vector3D.TransformNormal(Į,ʅ),true,ȴ);if(ű==St
.LaunchOut){double ʗ=Math.Max(2,ɏ);ʘ(Ƭ,ʆ,ʕ<ʗ?1.0:Ê,ʔ,ʏ,ʇ);if(ʕ>=ʓ-1)Ǟ(St.LaunchHold);else if(Ø>60)Ǻ("Launch timed out");}
else{ʘ(Ƭ,ʆ,2,ʔ,ʏ,ʇ);double ʙ=(ʏ-ʆ).Length();if((ʙ<1&&Ø>0.5)||Ø>3){bool ʚ=Ň||š!=null;Ɂ(ʚ?(bool?)false:true);Ǟ(St.Idle);if(Ļ){
Ļ=false;ɦ("");Ɂ(true);W="Left the charger - heading to parking";return;}if(!Ŏ)Ű="";if(ŏ){ŏ=false;ȇ("Relocating to "+ý);
return;}W="Launched"+(ʐ?"":" (dead reckoning)");ɂ();}}}void ǿ(double ǥ){if(Č==null||Č.Closed||ŗ==null||ŗ.Closed){Ǻ(
"Lost Remote Control or connector");return;}if(ŗ.Status==MyShipConnectorStatus.Connected){ɩ();return;}ɢ();ɟ();Vector3D ʏ=Č.GetShipVelocities().
LinearVelocity;MatrixD ʅ;Vector3D ʛ,ȴ,ʇ;if(!ʍ(out ʅ,out ʛ,out ȴ,out ʇ)){if(µ-Ù>10){Ǻ(!Ţ?"No signal from homebase '"+ü+"'":"Dock '"+ý+
"' not found on homebase");Ɣ=true;return;}ʜ(-ʏ*N);ʝ(Vector3D.Zero);ª="Waiting for homebase signal...";return;}double ƌ=µ-Î;if(ƌ>30){Ǻ(
"Homebase signal lost");Ɣ=true;return;}Vector3D ʑ=ʅ.Translation,ʒ=ʅ.Forward;Ƥ=ʑ;ƕ=true;Vector3D ʞ=ġ+ĝ*Math.Min(ƌ,2);double ɏ=Č.CubeGrid.
WorldVolume.Radius;double ʟ=Ï+ɏ+5;double ʠ=Math.Max(3,1.2*ɏ);double ʡ=Math.Max(Ð,ʠ+10);Vector3D ʢ=ʑ+ʒ*ʡ;Vector3D ʣ=ʑ+ʒ*ʠ;Vector3D ʔ
=ŗ.GetPosition();double ʤ=(ʏ-ʛ).Length();Vector3D ʥ=ʔ-ʑ;à=(ʥ-ʒ*Vector3D.Dot(ʥ,ʒ)).Length();ß=ʥ.Length();ŭ.Clear();Ę.Clear
();ŭ.Add(ʞ);Ę.Add(ʟ);for(int ǖ=0;ǖ<Ŭ.Count;ǖ++){ŭ.Add(Ŭ[ǖ]);Ę.Add(ė[ǖ]+ɏ+20);}Vector3D ʧ=ű==St.Transit?ʦ(ʔ,ʑ,ʒ,ʢ,ʡ,ŭ,Ę):ʢ
;if(ű==St.Transit)ʨ(ʔ,ʏ,ʧ,ʑ);string ʪ=ű+"|"+ʩ+"|"+W;if(ʪ!=ĉ){ĉ=ʪ;double ɭ=Vector3D.Dot(ʔ-ʑ,ʒ);ʫ(ű+(ʩ!=""?": "+ʩ:"")+
"  h="+ɭ.ToString("0")+" side="+à.ToString("0")+(ű==St.Transit?" plane="+ê.ToString("0"):"")+" rocks="+Ŭ.Count+(ʄ()?"":
" (orient: connector->dock)"));if(W!=""&&!W.StartsWith("Recall")&&!W.StartsWith("Manual"))ʫ("   "+W);}if(ű!=St.Transit)ʩ="";Vector3D ʬ=ʧ-ʔ;bool ʭ=ű
==St.Transit&&Vector3D.Distance(ʔ,ʢ)>Ç&&ʬ.LengthSquared()>100;if(ʭ)ʖ(Č.WorldMatrix.Forward,Vector3D.Normalize(ʬ),Vector3D.
Zero,Vector3D.Zero,false,ȴ);else Þ=ʮ(ʅ,ȴ);if(ƌ>2){ʜ((ʛ-ʏ)*N);ª="Homebase signal weak - holding";return;}if(î==2){ʜ((ʛ-ʏ)*N);
ʝ(ȴ);ª="Dock "+ý+": facing unknown at homebase - holding. Set DHC Face= on that connector";ʩ="";return;}if(í==(int)
MyShipConnectorStatus.Connected&&ű!=St.Transit){ʘ(ʢ,ʛ,10,ʔ,ʏ,ʇ);ª="Dock occupied - waiting at staging point";return;}if(ű!=St.Creep){float ʯ=
0;foreach(var Ȯ in Ř)if(!Ȯ.Closed&&Ȯ.ThrustOverridePercentage>ʯ)ʯ=Ȯ.ThrustOverridePercentage;if(ʯ>=0.9f&&ʤ<0.3)Ú+=ǥ;else
Ú=0;if(Ú>3){Ú=0;if(ű==St.Transit){Ǻ("Blocked - full thrust but not moving (touching something?)");Ɣ=true;return;}if(ű==St
.Abort){Ǻ("Blocked while backing out to staging");return;}ɥ("Blocked - full thrust but not moving");return;}}switch(ű){
case St.Transit:if(µ<ë){ʘ(ʔ,Vector3D.Zero,0,ʔ,ʏ,Vector3D.Zero);ª="Rock ahead - braking";}else ʘ(ʧ,ʛ,Ã,ʔ,ʏ,ʇ);if(Vector3D.
Distance(ʔ,ʢ)<5&&ʤ<5)Ǟ(St.Stage);break;case St.Stage:ʘ(ʢ,ʛ,5,ʔ,ʏ,ʇ);if(Vector3D.Distance(ʔ,ʢ)<3&&Þ<MathHelper.ToRadians(3)&&ʰ(ȴ)
<0.05&&ʤ<1){string ʲ=ʱ(ʔ,ʑ);if(ʲ!=""){Ȁ(ʲ);break;}if(ʳ(ʔ,ʣ)){Ø-=ǥ;ª="Drone in the drop column - waiting";break;}Vector3D
ɰ=Č.GetNaturalGravity()+Č.GetArtificialGravity();double ʴ=ɰ.LengthSquared()>0.25?ɮ(-Vector3D.Normalize(ɰ),ɰ.Length()):9;
if(ʴ<1.2){Ǻ("Dock "+ý+": not enough thrust to hold this pose in gravity ("+ʴ.ToString("0.0")+"x weight)");break;}Ǟ(St.
PreDock);}else if(Ø>45)Ȁ("Could not turn to docking orientation");break;case St.PreDock:ʘ(ʣ,ʛ,10,ʔ,ʏ,ʇ);if(Vector3D.Distance(ʔ,
ʣ)<0.5&&ʤ<0.5)Ǟ(St.Align);else if(Ø>60)ɥ("Could not reach pre-dock point");break;case St.Align:ʘ(ʣ,ʛ,2,ʔ,ʏ,ʇ);if(Þ<
MathHelper.ToRadians(2)&&ʰ(ȴ)<0.05){Ü=double.MaxValue;Ý=0;ò=0;Ǟ(St.Creep);}else if(Ø>30)ɥ("Could not align");break;case St.Creep:
if(Þ>MathHelper.ToRadians(5)){Ǟ(St.Align);break;}if(à>È&&ŗ.Status!=MyShipConnectorStatus.Connectable){ɥ("Drifted "+à.
ToString("0.00")+" m off the lane");break;}if(ŗ.Status==MyShipConnectorStatus.Connectable){ʘ(ʔ,ʛ,0,ʔ,ʏ,ʇ);if(++ò>=P)ŗ.Connect();
}else{ò=0;ʘ(ʑ,ʛ,Ä,ʔ,ʏ,ʇ);}double ȹ=Vector3D.Distance(ʔ,ʑ);if(ȹ<Ü-0.05){Ü=ȹ;Ý=0;}else Ý+=ǥ;if(Ý>5)ɥ(
"No progress on final approach");break;case St.Abort:ʘ(ʢ,ʛ,10,ʔ,ʏ,ʇ);break;}}double ʰ(Vector3D ʵ)=>(Č.GetShipVelocities().AngularVelocity-ʵ).Length();
double ʮ(MatrixD ʅ,Vector3D ȴ){if(ʄ())return ʖ(Č.WorldMatrix.Forward,Vector3D.TransformNormal(ĥ,ʅ),Č.WorldMatrix.Up,Vector3D.
TransformNormal(Ħ,ʅ),true,ȴ);return ʖ(ŗ.WorldMatrix.Forward,-ʅ.Forward,Vector3D.Zero,Vector3D.Zero,false,ȴ);}bool ɣ=false;string ʩ="";
Vector3D ʦ(Vector3D ʔ,Vector3D ʑ,Vector3D ȧ,Vector3D ʢ,double ʡ,List<Vector3D>ʶ,List<double>ʷ){Vector3D ʙ=ʔ-ʑ;double ʸ=Vector3D.
Dot(ʙ,ȧ);Vector3D ʹ=ʙ-ȧ*ʸ;double ʺ=ʹ.Length();Vector3D ʻ=ʺ>0.01?ʹ/ʺ:Vector3D.Zero;double ʼ=ʡ;var ʽ=new bool[ʶ.Count];for(
int ǖ=0;ǖ<ʶ.Count;ǖ++)if((ʢ-ʶ[ǖ]).LengthSquared()<ʷ[ǖ]*ʷ[ǖ]){ʽ[ǖ]=true;ʼ=Math.Max(ʼ,Vector3D.Dot(ʶ[ǖ]-ʑ,ȧ)+ʷ[ǖ]+5);}ê=ʼ;if(
ʸ>0&&ʺ<ʸ*0.45&&ʸ>=ʼ-15){ʩ="On axis - closing to staging";ɣ=true;return ʢ;}if(ʸ>0&&ʺ<ʸ*0.45&&ʸ<=ʼ+5){ʩ=
"On axis - closing to staging";ɣ=true;return ʢ;}if(ɣ&&ʸ<ʼ-15)ɣ=false;if(!ɣ&&ʸ>=ʼ-5)ɣ=true;Vector3D ʾ;if(ɣ){ʾ=ʺ>5?ʑ+ȧ*Math.Max(ʼ,Math.Min(ʸ,ʼ+50)):ʢ;ʩ=
ʺ>5?"Lining up in front of dock":"On axis - closing to staging";}else{double ʿ=ʼ-ʸ;double ˀ=ʺ<=ʡ?ʺ:Math.Max(ʡ,ʺ-ʿ);ʾ=ʑ+ȧ*
ʼ+ʻ*ˀ;ʩ="Moving out in front of dock";}for(int ǖ=0;ǖ<ʶ.Count;ǖ++){Vector3D Ȧ=ʔ-ʶ[ǖ];double ˁ=Ȧ.Length();if(ˁ>=ʷ[ǖ]||ˁ<1)
continue;if(ʽ[ǖ]&&ʸ>0&&!ɣ){ʩ="Climbing out in front of dock";return ʔ+ȧ*Math.Max(10,ʼ-ʸ);}if(!ʽ[ǖ]||ʸ<=0){ʩ=ǖ==0?
"Getting clear of homebase":"Getting clear of asteroid";return ʶ[ǖ]+Ȧ/ˁ*(ʷ[ǖ]+10);}}return ˆ(ʔ,ʾ,ʶ,ʷ,ɣ?ʽ:null);}Vector3D ˆ(Vector3D ʊ,Vector3D ɗ,
List<Vector3D>ʶ,List<double>ʷ,bool[]ˇ){Vector3D ˈ=ɗ-ʊ;double ˉ=ˈ.LengthSquared();int ˊ=-1;double ˋ=2;for(int ǖ=0;ǖ<ʶ.Count;ǖ
++){if(ˇ!=null&&ˇ[ǖ])continue;double Ȯ=ˉ>0?MathHelper.Clamp(Vector3D.Dot(ʶ[ǖ]-ʊ,ˈ)/ˉ,0.0,1.0):0;if((ʊ+ˈ*Ȯ-ʶ[ǖ]).
LengthSquared()<ʷ[ǖ]*ʷ[ǖ]&&Ȯ<ˋ){ˋ=Ȯ;ˊ=ǖ;}}if(ˊ<0)return ɗ;if(ˊ>0)ʩ="Routing around asteroid";Vector3D ƃ=ʶ[ˊ];double ʟ=ʷ[ˊ];Vector3D Ȧ
=ʊ-ƃ;double ˁ=Ȧ.Length();Vector3D ˌ=Ȧ/ˁ,ˍ=Vector3D.Normalize(ɗ-ƃ);Vector3D ˎ=ˍ-ˌ*Vector3D.Dot(ˍ,ˌ);if(ˎ.LengthSquared()<
1e-6)ˎ=Vector3D.CalculatePerpendicularVector(ˌ);ˎ.Normalize();return ƃ+(ˌ*Math.Cos(0.5)+ˎ*Math.Sin(0.5))*(ʟ*1.15);}string ʱ(
Vector3D ʔ,Vector3D ƨ){double ɺ=Vector3D.Distance(ʔ,ƨ);foreach(var ˏ in ž){if(ˏ.Closed||!ˏ.IsFunctional||!ˏ.CanScan(ƨ))continue;
var ː=ˏ.Raycast(ƨ);if(ː.IsEmpty()||!ː.HitPosition.HasValue)return"";double ˑ=Vector3D.Distance(ʔ,ː.HitPosition.Value);if(ː.
Type==MyDetectedEntityType.Asteroid&&ˑ<ɺ-3)return"Lane blocked: rock "+ˑ.ToString("0")+" m along the way to the dock";return
"";}return"";}void ʫ(string Ȯ){ƀ.Add("+"+(µ-Ù).ToString("0")+"s "+Ȯ);if(ƀ.Count>10)ƀ.RemoveAt(0);}void ʨ(Vector3D ʔ,
Vector3D ʏ,Vector3D ʾ,Vector3D ƨ){if(ž.Count==0)return;õ=(õ+1)%3;double Ƅ=ʏ.Length();double ˠ=Ƅ*Ƅ/(2*Math.Max(ã,0.1));Vector3D ˡ
;double ˢ;if(õ==0){if(Ƅ<2)return;ˡ=ʏ/Ƅ;ˢ=MathHelper.Clamp(ˠ*1.5+100,150,3000);}else{Vector3D ˣ=(õ==1?ʾ:ƨ)-ʔ;double ˤ=ˣ.
Length();if(ˤ<20)return;ˡ=ˣ/ˤ;ˢ=Math.Min(ˤ,3000);}Vector3D ˬ=ʔ+ˡ*ˢ;foreach(var ˏ in ž){if(ˏ.Closed||!ˏ.IsFunctional||!ˏ.
CanScan(ˬ))continue;var ː=ˏ.Raycast(ˬ);if(ː.IsEmpty()||ː.Type!=MyDetectedEntityType.Asteroid)return;if(!ſ.Contains(ː.EntityId))
{var ˮ=ː.BoundingBox;ſ.Add(ː.EntityId);Ŭ.Add(ˮ.Center);ė.Add(ˮ.HalfExtents.Length());if(ſ.Count>8){ſ.RemoveAt(0);Ŭ.
RemoveAt(0);ė.RemoveAt(0);}W="Asteroid spotted ("+(ˮ.HalfExtents.Length()/1000).ToString("0.0")+" km) - routing around it";}if(õ
==0&&ː.HitPosition.HasValue&&Vector3D.Distance(ʔ,ː.HitPosition.Value)<ˠ+40)ë=µ+1;return;}}void ʘ(Vector3D Ƭ,Vector3D Ͱ,
double ͱ,Vector3D ʔ,Vector3D ʏ,Vector3D Ͳ){ͳ(ref Ƭ,ref ͱ,ʔ,ʏ,Ͱ);Vector3D ˣ=Ƭ-ʔ;double ȹ=ˣ.Length();double ɗ=0;if(ȹ>0.02)ɗ=Math
.Min(ͱ,Math.Min(Math.Sqrt(2*ã*ȹ)*0.8,2*ȹ));Vector3D ʹ=Ͱ+(ȹ>0.02?ˣ/ȹ*ɗ:Vector3D.Zero);ʜ((ʹ-ʏ)*N+Ͳ);}void ʜ(Vector3D Ȅ){
Vector3D Ͷ=(Ȅ-Č.GetNaturalGravity())*â;MatrixD ʈ=Č.WorldMatrix;for(int ǖ=0;ǖ<6;ǖ++){double ͷ=Vector3D.Dot(Ͷ,ʈ.GetDirectionVector
((Base6Directions.Direction)ǖ));float ͺ=(ͷ>0&&Ų[ǖ]>0)?(float)Math.Min(1.0,ͷ/Ų[ǖ]):0f;foreach(var Ȯ in ř[ǖ])if(!Ȯ.Closed)Ȯ
.ThrustOverridePercentage=ͺ;}}void ɟ(){â=Č.CalculateShipMass().PhysicalMass;if(â<=0)â=1;double ͻ=double.MaxValue;for(int
ǖ=0;ǖ<6;ǖ++){double ɗ=0;foreach(var Ȯ in ř[ǖ])if(!Ȯ.Closed&&Ȯ.IsFunctional)ɗ+=Ȯ.MaxEffectiveThrust;Ų[ǖ]=ɗ;ͻ=Math.Min(ͻ,ɗ/
â);}ã=Math.Max(0.05,ͻ*M);}double ʖ(Vector3D ͼ,Vector3D ͽ,Vector3D Ά,Vector3D Έ,bool Ή,Vector3D ʵ){double Ί=MathHelper.
Clamp(Vector3D.Dot(ͼ,ͽ),-1.0,1.0);double Ό=Math.Acos(Ί),Ύ=0;Vector3D Ώ=Vector3D.Cross(ͼ,ͽ);double ΐ=Ώ.Length();Vector3D ʈ=
Vector3D.Zero;if(ΐ>1e-6)ʈ=Ώ/ΐ*Math.Min(Ό*K,L);else if(Ί<0)ʈ=Vector3D.CalculatePerpendicularVector(ͼ)*L;if(Ή){Vector3D Ȅ=Ά-ͽ*
Vector3D.Dot(Ά,ͽ);Vector3D Ȑ=Έ-ͽ*Vector3D.Dot(Έ,ͽ);if(Ȅ.LengthSquared()>1e-6&&Ȑ.LengthSquared()>1e-6){Ȅ.Normalize();Ȑ.Normalize(
);double Α=Math.Atan2(Vector3D.Dot(Vector3D.Cross(Ȅ,Ȑ),ͽ),Vector3D.Dot(Ȅ,Ȑ));Ύ=Math.Abs(Α);if(Ό<0.5)ʈ+=ͽ*MathHelper.Clamp
(Α*K,-L,L);}}ʝ(ʈ+ʵ);return Math.Max(Ό,Ύ);}void ʝ(Vector3D ʈ){foreach(var ɫ in Ś){if(ɫ.Closed)continue;Vector3D Β=Vector3D
.TransformNormal(ʈ,MatrixD.Transpose(ɫ.WorldMatrix));ɫ.SetValueFloat("Pitch",(float)(Β.X*S.X*O));ɫ.SetValueFloat("Yaw",(
float)(Β.Y*S.Y*O));ɫ.SetValueFloat("Roll",(float)(Β.Z*S.Z*O));ɫ.GyroOverride=true;}}static Vector3D ʉ(Vector3D Ƅ,Vector3D Ȓ,
double ɭ){double ƃ=Math.Cos(ɭ),ɗ=Math.Sin(ɭ);return Ƅ*ƃ+Vector3D.Cross(Ȓ,Ƅ)*ɗ+Ȓ*Vector3D.Dot(Ȓ,Ƅ)*(1-ƃ);}void Ǧ(){while(ŕ.
HasPendingMessage){var Γ=ŕ.AcceptMessage();if(!Ŕ||Γ.Source==IGC.Me)continue;if(!(Γ.Data is MyTuple<MyTuple<string,string,MatrixD,Vector3D
,Vector3D,Vector3D>,Vector3D,double,ImmutableArray<MyTuple<string,Vector3D,Vector3D,Vector3D,int,MyTuple<double,string>>>
,MyTuple<double,double>>))continue;var ȹ=(MyTuple<MyTuple<string,string,MatrixD,Vector3D,Vector3D,Vector3D>,Vector3D,
double,ImmutableArray<MyTuple<string,Vector3D,Vector3D,Vector3D,int,MyTuple<double,string>>>,MyTuple<double,double>>)Γ.Data;
var ʸ=ȹ.Item1;if(Ǩ()){if(ʸ.Item2==T){double Δ=Vector3D.Distance(Me.GetPosition(),ʸ.Item3.Translation);if(Ĉ!=""&&Ȉ(Ĉ)==Ȉ(ʸ.
Item1)&&Ũ!=Γ.Source)ő=true;if(Δ<è){è=Δ;Ĉ=ʸ.Item1;Ũ=Γ.Source;}}continue;}if(Ȉ(ʸ.Item1)!=Ȉ(ü))continue;if(ʸ.Item2!=T){Ť=true;
continue;}Ť=false;if(Ţ&&ť!=0&&Γ.Source!=ť&&µ-Î<5){é=µ;continue;}double Ε=µ-Î;if(Ţ&&Ε>0.05&&Ε<2){Vector3D Ȅ=(ʸ.Item4-ĝ)/Ε;if(Ȅ.
LengthSquared()>2500)Ȅ=Vector3D.Normalize(Ȅ)*50;Ġ=Ġ*0.5+Ȅ*0.5;}else if(Ε>=2)Ġ=Vector3D.Zero;ť=Γ.Source;ũ=ʸ.Item3;ĝ=ʸ.Item4;Ğ=ʸ.Item5;
ğ=ʸ.Item6;ġ=ȹ.Item2;Ï=ȹ.Item3;if(!Ţ)æ=µ;Î=µ;Ţ=true;Ñ=ȹ.Item5.Item1;Ò=ȹ.Item5.Item2;ţ=false;Ū.Clear();ū.Clear();Ē.Clear();
string Ζ=ɒ();foreach(var Ȓ in ȹ.Item4){if((Ȓ.Item5&15)==(int)MyShipConnectorStatus.Connected){Ū.Add(Ȓ.Item1);ū.Add(Ȓ.Item2);Ē.
Add(Ȓ.Item6.Item2);}if(Ȓ.Item1==Ζ){Ģ=Ȓ.Item2;ģ=Ȓ.Item3;Ĥ=Ȓ.Item4;í=Ȓ.Item5&15;î=Ȓ.Item5>>4;Ð=Ȓ.Item6.Item1;ţ=true;}}ʃ();}
while(Ŗ.HasPendingMessage){var Γ=Ŗ.AcceptMessage();if(Ŕ&&Γ.Source!=IGC.Me)Η(Γ);}while(IGC.UnicastListener.HasPendingMessage){
var Γ=IGC.UnicastListener.AcceptMessage();if(!Ŕ)continue;if(Γ.Tag==B)Η(Γ);else if(Γ.Tag==I&&Γ.Data is int){if(Γ.Source==ť)Ɩ
=(int)Γ.Data;}else if(Γ.Tag==G&&Γ.Data is MyTuple<string,string,string,Vector3D>){var Ƅ=(MyTuple<string,string,string,
Vector3D>)Γ.Data;if(Ȉ(Ƅ.Item1)==Ȉ(ü)&&Ƅ.Item2==T&&Γ.Source==ť)Θ(Ƅ.Item3,Ƅ.Item4);}else if(Γ.Tag==E&&Γ.Data is MyTuple<string,
string,string,string,string>){var Ȅ=(MyTuple<string,string,string,string,string>)Γ.Data;if(Ȉ(Ȅ.Item1)!=Ȉ(ü)||Ȅ.Item2!=T)
continue;if(ť!=0&&Γ.Source!=ť)continue;Ι(Ȅ.Item3,Ȅ.Item4,Ȅ.Item5);}}while(Ə.HasPendingMessage){var Γ=Ə.AcceptMessage();if(Ŕ&&Γ.
Source!=IGC.Me)Κ(Γ.Data);}while(ų.HasPendingMessage){var Γ=ų.AcceptMessage();if(Ċ&&Γ.Source!=IGC.Me)Λ(Γ);}}void Ǘ(){Ů=false;if
(string.IsNullOrEmpty(Storage))return;var Μ=Storage.Split('\n');foreach(var Ν in Μ){var ʊ=Ν.Split('|');if((ʊ[0]=="DH2"||ʊ
[0]=="DH3")&&ʊ.Length>=4){Vector3D ȧ,ɋ;if(!Ξ(ʊ[2],out ȧ)||!Ξ(ʊ[3],out ɋ))continue;þ=ʊ[1];ĥ=ȧ;Ħ=ɋ;Ů=true;ĺ=false;Vector3D
Ο,Π,Ρ;Ŧ=0;if(ʊ[0]=="DH3"&&ʊ.Length>=9)long.TryParse(ʊ[8],out Ŧ);if(Ŧ==0){Ů=false;continue;}if(ʊ[0]=="DH3"&&ʊ.Length>=8&&ʊ
[4]=="1"&&Ξ(ʊ[5],out Ο)&&Ξ(ʊ[6],out Π)&&Ξ(ʊ[7],out Ρ)){ħ=Ο;Ĩ=Π;ĩ=Ρ;ĺ=true;}}else if(ʊ[0]=="S"&&ʊ.Length>=4){long.TryParse
(ʊ[1],out ŧ);ō=ʊ[2]=="1";Ą=ʊ[3];Ŀ=ʊ.Length>=5&&ʊ[4]=="1";ŷ=ʊ.Length>=6&&ʊ[5]=="1";}else if(ʊ[0]=="O"&&ʊ.Length>=2)long.
TryParse(ʊ[1],out ǈ);else if(ʊ[0]=="R"&&ʊ.Length>=6){var Ǣ=new ǅ();if(!long.TryParse(ʊ[1],out Ǣ.Ƃ))continue;Ǣ.Ƨ=ʊ[2];Ǣ.ƨ=ʊ[3];Ǣ.
ǂ=ʊ[4]=="1";Ǣ.ǃ=ʊ[5]=="1";if(ʊ.Length>=7)Ǣ.Ű=ʊ[6];if(ʊ.Length>=8)int.TryParse(ʊ[7],out Ǣ.Ɖ);if(ʊ.Length>=9)Ǣ.Ʀ=ʊ[8];Ɨ=
Math.Max(Ɨ,Ǣ.Ɖ);Ǣ.Ƌ=0;Ǣ.Ʊ=ǆ.Count;Ǣ.ƻ=0;Ǣ.Ʃ="(not heard since reload)";ǆ.Add(Ǣ);}}}void ǘ(bool Σ){string Τ=Ǭ(Me.CustomData);
string Υ=ü,Φ=ý;bool Χ=Ċ,Ψ=Ŕ;ø=ǫ(Τ,"Homebase");ü=ǫ(Τ,"Homedest");ý=ǫ(Τ,"Connect");T=ǫ(Τ,"Key");Ã=Ω(Τ,"Speed",60,5,100);Ä=Ω(Τ,
"Creep",0.5,0.1,3);Ç=Ω(Τ,"AlignDist",100,0,5000);È=Ω(Τ,"Lateral",0.5,0.1,5);É=Ω(Τ,"LaunchClear",30,5,500);Ê=Ω(Τ,"LaunchSpeed",
10,1,50);Ì=Ω(Τ,"LaunchGap",3,0,60);Í=Ω(Τ,"LaunchSpacing",30,0,1000);ķ=ǫ(Τ,"LaunchGap")!="";ĸ=ǫ(Τ,"LaunchSpacing")!="";Ë=Ω(
Τ,"Leash",0,0,100000);Å=Ω(Τ,"AutoHome Damage",0,0,95);Æ=Ω(Τ,"AutoHome Battery",0,0,95);Ĺ=Ϊ(Τ,"DisableAI",true);Ň=Ϊ(Τ,
"LaunchAI",false);Ɛ=Ϊ(Τ,"Peers",true);ƛ=Ω(Τ,"Ring",500,50,10000);ŉ=Ϊ(Τ,"Combat",true);ň=Ϊ(Τ,"Rename",true);Ŵ=Ϊ(Τ,"AI Setup",true);
Ő=Ϊ(Τ,"Relocate",true);ŋ=Ϊ(Τ,"AutoHome Join",false);ä=Ω(Τ,"AI Speed",30,5,1000);ŀ=Ϊ(Τ,"FirstDock",true);Ł=Ϊ(Τ,"Charge",
true);ł=Ϊ(Τ,"AmmoGate",true);Ń=Ϊ(Τ,"AutoHome Ammo",true);ń=Ϊ(Τ,"AI Override",false);ŵ=Ϊ(Τ,"AI Precision",false);Ŷ=Ϊ(Τ,
"AI Avoid",true);ó=(int)Ω(Τ,"AI Scan",5,1,120);ą=ǫ(Τ,"AI Pattern");Ć=ǫ(Τ,"AI Priority");Ă=ǫ(Τ,"Name");string Ϋ=ǫ(Τ,"BlockPattern")
;ă=Ϋ.Contains("<drone>")&&Ϋ.Contains("<block>")?Ϋ:"<drone> - <block>";string ˌ=ǫ(Τ,"DockPattern");ǒ=ˌ!=""?ˌ:"Dock-##";
string ά=ǫ(Τ,"NamePattern");Ǒ=ά!=""?ά:"Drone-##";Ǌ=Ω(Τ,"Lease",600,30,86400);ǌ=Ω(Τ,"ChargeLeave",50,5,100);Ǎ=Ω(Τ,"ChargeMin",
25,0,95);ǎ=Ω(Τ,"ChargeGap",20,0,90);Ǐ=Ω(Τ,"ChargeStay",60,0,3600);ǔ=ǫ(Τ,"Park");ǐ=Ω(Τ,"ParkSpacing",40,10,500);Ǔ=έ(Me.
CustomData);Ċ=ø!="";Ŕ=ü!="";string ή=Τ.Replace("\r","");if(!Σ&&ή!=U)W="Config updated";if(Ȉ(Υ)!=Ȉ(ü)||Ȉ(Φ)!=Ȉ(ý)){Ţ=false;ţ=false;
ť=0;Ġ=Vector3D.Zero;Û=µ;if(Ȉ(Υ)!=Ȉ(ü)&&!Σ){ŧ=0;ſ.Clear();Ŭ.Clear();ė.Clear();}}U=ή;if(Σ||Χ!=Ċ||Ψ!=Ŕ)ɵ();}void ǚ(bool ί){ā
="";if(!Ŕ)return;var ș=new List<IMyShipController>();GridTerminalSystem.GetBlocksOfType(ș,Ȑ=>Ȑ.IsSameConstructAs(Me)&&Ȑ.
IsFunctional);Č=null;foreach(var ƃ in ș)if(ƃ is IMyRemoteControl&&ƃ.CustomName.Contains("[DHC]")){Č=ƃ;break;}if(Č==null)foreach(var
ƃ in ș)if(ƃ is IMyRemoteControl){Č=ƃ;break;}if(Č==null&&ș.Count>0)Č=ș[0];if(Č==null)ā+="No Remote Control or cockpit\n";Ÿ
=ș;var Ț=new List<IMyShipConnector>();GridTerminalSystem.GetBlocksOfType(Ț,Ȑ=>Ȑ.IsSameConstructAs(Me)&&ǫ(Ȑ.CustomData,
"Connect")=="");ŗ=null;foreach(var ƃ in Ț)if(ƃ.CustomName.Contains("[DHC]")){ŗ=ƃ;break;}if(ŗ==null&&Ț.Count==1)ŗ=Ț[0];if(ŗ==null)
ā+=Ț.Count==0?"No connector\n":"Several connectors - add [DHC] to the docking one\n";GridTerminalSystem.GetBlocksOfType(Ř
,Ȑ=>Ȑ.IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(Ś,Ȑ=>Ȑ.IsSameConstructAs(Me));GridTerminalSystem.
GetBlocksOfType(ś,Ȑ=>Ȑ.IsSameConstructAs(Me));for(int ǖ=0;ǖ<6;ǖ++)ř[ǖ].Clear();if(Č!=null)foreach(var Ȯ in Ř)ř[(int)Č.WorldMatrix.
GetClosestDirection(Ȯ.WorldMatrix.Backward)].Add(Ȯ);if(Ř.Count==0)ā+="No thrusters\n";if(Ś.Count==0)ā+="No gyros\n";if(ý=="")ā+=
"Set 'DHC Connect=<dock>' (or auto) in this PB's Custom Data\n";var ΰ=new List<IMyFunctionalBlock>();GridTerminalSystem.GetBlocksOfType(ΰ,Ȑ=>Ȑ.IsSameConstructAs(Me)&&α(Ȑ));Ŝ=ΰ;var β=
new List<IMyTimerBlock>();GridTerminalSystem.GetBlocksOfType(β,Ȑ=>Ȑ.IsSameConstructAs(Me)&&Ȑ.CustomName.Contains("[DHC]"));
Ş=ş=Š=š=null;foreach(var Ȯ in β){string Ȗ=Ȯ.CustomName.ToLower();if(Ȗ.Contains("homing"))Ş=Ȯ;else if(Ȗ.Contains("docked")
)ş=Ȯ;else if(Ȗ.Contains("failed"))Š=Ȯ;else if(Ȗ.Contains("launched"))š=Ȯ;}GridTerminalSystem.GetBlocksOfType(ź,Ȑ=>Ȑ.
IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(Ż,Ȑ=>Ȑ.IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(ż,Ȑ=>Ȑ.
IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(Ž,Ȑ=>Ȑ.IsSameConstructAs(Me));ž.Clear();if(Č!=null){var γ=new List<
IMyCameraBlock>();GridTerminalSystem.GetBlocksOfType(γ,Ȑ=>Ȑ.IsSameConstructAs(Me));foreach(var ƃ in γ){ƃ.EnableRaycast=true;ž.Add(ƃ);}
}δ();if(ί)ɨ();}void δ(){Ź.Clear();Ź.Add(Me.GetSurface(0));var ε=new List<IMyTerminalBlock>();GridTerminalSystem.
GetBlocksOfType(ε,Ȑ=>Ȑ.IsSameConstructAs(Me)&&Ȑ is IMyTextSurfaceProvider&&Ȑ!=Me&&Ȑ.CustomName.Contains("[DHC"));foreach(var Ȑ in ε){
var ζ=(IMyTextSurfaceProvider)Ȑ;string Ȗ=Ȑ.CustomName;if(Ȑ is IMyTextPanel&&Ȗ.Contains("[DHC]")){Ź.Add((IMyTextSurface)Ȑ);
continue;}int ǖ=0;while((ǖ=Ȗ.IndexOf("[DHC:",ǖ))>=0){int η=Ȗ.IndexOf(']',ǖ);int θ;if(η>ǖ&&int.TryParse(Ȗ.Substring(ǖ+4,η-ǖ-4),
out θ)&&θ>=1&&θ<=ζ.SurfaceCount)Ź.Add(ζ.GetSurface(θ-1));ǖ+=4;}}}void ɨ()=>GridTerminalSystem.GetBlocksOfType(ŝ,Ȑ=>Ȑ.
IsSameConstructAs(Me));static bool α(IMyTerminalBlock Ȑ){string Ȯ=Ȑ.BlockDefinition.TypeIdString;return Ȯ.Contains("FlightMovement")||Ȯ.
Contains("OffensiveCombat")||Ȯ.Contains("DefensiveCombat")||Ȯ.Contains("BasicMission")||Ȯ.Contains("PathRecorder");}static
string[]ȫ={"Forward","Backward","Left","Right","Up","Down"};void ǝ(){ē.Clear();Ĕ.Clear();ĕ.Clear();if(!Ŕ){ô=0;Œ=false;return;}
bool ι=false,ɛ=false;if(Č==null||Č.Closed){ē.Add("MISSING: Remote Control");ι=true;}else if(!Č.IsFunctional){ē.Add(
"DAMAGED: "+Č.CustomName);ι=true;}else ĕ.Add("Control");if(ŗ==null||ŗ.Closed){ē.Add(ā.Contains("Several connectors")?
"MISSING: tag the docking connector [DHC]":"MISSING: Connector");ι=true;}else if(!ŗ.IsFunctional){ē.Add("DAMAGED: "+ŗ.CustomName);ι=true;}else ĕ.Add("Connector");
int ɫ=0;foreach(var κ in Ś)if(!κ.Closed&&κ.IsFunctional)ɫ++;if(ɫ==0){ē.Add(Ś.Count==0?"MISSING: Gyroscope":
"DAMAGED: all gyroscopes");ι=true;}else ĕ.Add("Gyros "+ɫ);double â=Č!=null&&!Č.Closed?Math.Max(1,Č.CalculateShipMass().PhysicalMass):1;if(Č!=null
&&!Č.Closed){var λ=new List<string>();double μ=double.MaxValue;for(int ǖ=0;ǖ<6;ǖ++){double Ȯ=0;foreach(var ɭ in ř[ǖ])if(!ɭ
.Closed&&ɭ.IsFunctional)Ȯ+=ɭ.MaxThrust;if(Ȯ<=0)λ.Add(ȫ[ǖ]);μ=Math.Min(μ,Ȯ/â);}if(λ.Count>0){ē.Add(
"MISSING thrust toward: "+string.Join(", ",λ));ι=true;}else{ĕ.Add("Thrust 6/6");if(μ<2)Ĕ.Add("Weak thrust in one direction ("+μ.ToString("0.0")+
" m/s2) - slow docking");}Vector3D ν=Č.GetNaturalGravity();double ξ=ν.Length();if(ξ>0.5){double ο=ɮ(-ν/ξ,ξ);if(ο<1.0){ē.Add(
"Can't hover: lift "+ο.ToString("0.00")+"x weight");ι=true;}else if(ο<1.5)Ĕ.Add("Lift only "+ο.ToString("0.0")+
"x weight - may not hover loaded");}}bool π=false;foreach(var ρ in Ż){if(ρ.Closed||!ρ.IsFunctional)continue;var ς=ρ as IMyBatteryBlock;if(ς!=null?ς.
CurrentStoredPower>0:ρ.MaxOutput>0)π=true;}if(!π){ē.Add("MISSING: Power (battery / reactor / engine)");ι=true;}else ĕ.Add("Power");bool σ=
false;foreach(var Ȅ in ź)if(!Ȅ.Closed&&Ȅ.IsFunctional&&Ȅ.Enabled&&Ȅ.EnableBroadcasting)σ=true;if(!σ){ē.Add(ź.Count==0?
"MISSING: Antenna":"Antenna off, damaged or not broadcasting");ɛ=true;}else ĕ.Add("Antenna");if(ŉ){bool τ=false,Ȭ=false,υ=false;foreach(
var Ȑ in Ŝ){if(Ȑ.Closed||!Ȑ.IsFunctional)continue;string Ȯ=Ȑ.BlockDefinition.TypeIdString;if(Ȯ.Contains("FlightMovement"))τ
=true;if(Ȯ.Contains("OffensiveCombat"))Ȭ=true;if(Ȑ.GetProperty("ActivateBehavior")!=null||Ȑ.GetActionWithName(
"ActivateBehavior_On")!=null)υ=true;}if(!τ){ē.Add("MISSING: AI Flight (Move) block");ɛ=true;}else ĕ.Add("AI Flight");if(!Ȭ){ē.Add(
"MISSING: AI Offensive (Combat) block");ɛ=true;}else ĕ.Add("AI Offensive");if(!Ň&&š==null)Ĕ.Add("No [DHC] Launched timer - AI won't turn on after launch");
foreach(var Ȑ in Ŝ){var φ=Ȑ as IMyFlightMovementBlock;if(φ==null||φ.Closed)continue;double ζ=Ŵ?ä:φ.SpeedLimit;if(ζ<15)Ĕ.Add(
"AI Flight speed limit "+ζ.ToString("0")+" m/s - drone will be slow in combat");}if(Ŵ)ĕ.Add("AI setup "+ä.ToString("0")+"m/s scan "+ó+"s");if(Ň
&&(τ||Ȭ)&&!υ)Ĕ.Add("Script can't switch AI behavior on here - keep a [DHC] Launched timer");int ʈ=0;foreach(var χ in ż)if(
!χ.Closed&&χ.IsFunctional)ʈ++;if(ʈ==0)Ĕ.Add("No weapons - AI Offensive has nothing to fire");else ĕ.Add("Weapons "+ʈ);}if
(ý==""){ē.Add("Not set: DHC Connect (dock name or auto)");ɛ=true;}int ψ=0;foreach(var ƃ in ž)if(!ƃ.Closed&&ƃ.IsFunctional
)ψ++;if(ψ==0)Ĕ.Add("No camera - can't see asteroids on the way home");else ĕ.Add("Cameras "+ψ);if(Ō)Ĕ.Add("Attached ("+ω+
") - waiting for release");if(Ǩ())Ĕ.Add("Looking for a homebase (Homedest=auto)");else if(Ť)Ĕ.Add("KEY MISMATCH with homebase '"+ü+"'");else if(µ
-é<10)Ĕ.Add("Two homebases named '"+ü+"' with the same key - ignoring the second. Rename one.");else if(!Ţ||µ-Î>10)Ĕ.Add(
"No signal from homebase '"+ü+"'");else if(!ȏ()&&!ţ)Ĕ.Add("Dock '"+ý+"' not found on homebase");else if(!ȏ()&&î==2)Ĕ.Add("Dock '"+ý+
"' facing UNKNOWN - won't approach it (set DHC Face=)");else if(!ȏ()&&î==1)Ĕ.Add("Dock '"+ý+"' facing is a guess (unconfirmed)");if(ȏ())Ĕ.Add(Ȉ(ý)=="auto"?
"Waiting for the homebase to assign a dock":"Reserve - no dock assigned");if(!ǟ())foreach(var Ȑ in ś)if(!Ȑ.Closed&&Ȑ.ChargeMode==ChargeMode.Recharge){Ĕ.Add(
"Battery on Recharge: "+Ȑ.CustomName);break;}var ϊ=new List<string>();foreach(var ȑ in Ž)if(!ȑ.Closed&&ȑ.IsFunctional)ϊ.Add(ȑ.Channel.ToString(
));if(ϊ.Count>0)ĕ.Add("Relays ch "+string.Join("/",ϊ));bool ϋ=false;Ā="";if(ł){var ό=new List<IMyProgrammableBlock>();
GridTerminalSystem.GetBlocksOfType(ό,Ȑ=>Ȑ!=Me&&Ȑ.IsSameConstructAs(Me));foreach(var ύ in ό){string Ȅ=ǫ(ύ.CustomData,"AmmoStatus").Trim().
ToUpper();if(Ȅ!=""){Ā=Ȅ.Split(' ')[0];break;}}if(Ā=="EMPTY"){ē.Add("OUT OF AMMO - reload first");ϋ=true;}else if(Ā=="LOW")Ĕ.Add
("Ammo low");}if(ŀ&&!Ŀ){ē.Add("NEVER DOCKED - dock once at a DHC dock first");ϋ=true;}if(!ι&&!ɛ){ô=0;ō=true;}else if(!ō)ô
=1;else ô=ι?3:2;if(Ō&&ô==0)ô=1;if(ϋ&&ô==0)ô=1;Œ=ι;}string ǭ(){string Ȯ=ǫ(Ǭ(Me.CustomData),"Connector Type");if(Ȯ!="")
return Ȯ;if(Č==null||ŗ==null||Č.Closed||ŗ.Closed)return"";var ȹ=Č.WorldMatrix.GetClosestDirection(ŗ.WorldMatrix.Forward);
return ȹ==Base6Directions.Direction.Down?"Up":ȹ==Base6Directions.Direction.Up?"Down":"Side";}bool Ǩ()=>Ȉ(ü)=="auto";bool ȏ(){
string ƃ=Ȉ(ý);return ƃ=="auto"||ƃ=="reserve";}bool ώ()=>Ă!=""||ȏ()||ŷ;string ω="";bool Ǜ(){ω="";if(!Ϊ(Ǭ(Me.CustomData),
"IgnoreMerge",false)){var Ϗ=new List<IMyShipMergeBlock>();GridTerminalSystem.GetBlocksOfType(Ϗ,Ȑ=>Ȑ.IsSameConstructAs(Me));foreach(
var Ȳ in Ϗ)if(!Ȳ.Closed&&Ȳ.IsConnected){ω="merge block '"+Ȳ.CustomName+"' is locked";return true;}}var ϐ=new List<
IMyProgrammableBlock>();GridTerminalSystem.GetBlocksOfType(ϐ,Ȑ=>Ȑ!=Me&&Ȑ.IsSameConstructAs(Me));foreach(var ϑ in ϐ)if(ǫ(Ǭ(ϑ.CustomData),
"Homebase")!=""){ω="joined to homebase PB '"+ϑ.CustomName+"'";return true;}return false;}void Ƿ(){ç=µ;if(!Ŕ||Ǩ()||Ō)return;double
ɼ=0,ɽ=0;foreach(var Ȑ in ś)if(!Ȑ.Closed){ɼ+=Ȑ.CurrentStoredPower;ɽ+=Ȑ.MaxStoredPower;}string Ƨ=ώ()?Ă:Me.CubeGrid.
CustomName;string Ʃ=!ȏ()?ű.ToString():!Ŏ?"Out":ű==St.Idle?"Reserve":ű.ToString();if(ű==St.Idle&&!Ŏ)Ʃ="Out";else if((ű==St.Abort||ű
==St.Idle)&&!ǟ()&&Ŏ&&!ȏ()&&Ɣ&&!Ÿ.Exists(ƃ=>!ƃ.Closed&&ƃ.IsUnderControl))Ʃ="Holding";string ƪ=ē.Count==0?"":ē.Count==1?ē[0]
:ē[0]+" (+"+(ē.Count-1)+")";IGC.SendBroadcastMessage(C,new MyTuple<MyTuple<string,string,long,string,string,bool>,MyTuple
<int,string,string,string>,MyTuple<Vector3D,double,long,Vector3D>>(new MyTuple<string,string,long,string,string,bool>(ü,T
,Me.EntityId,Ƨ,ý,ώ()),new MyTuple<int,string,string,string>(ô,Ʃ,ƪ,ǭ()),new MyTuple<Vector3D,double,long,Vector3D>(Me.
GetPosition(),ɽ>0?ɼ/ɽ:-1,ŧ,ɴ())));}void Η(MyIGCMessage Γ){if(!(Γ.Data is MyTuple<string,string,string,string,long>))return;var ƃ=(
MyTuple<string,string,string,string,long>)Γ.Data;if(Ȉ(ƃ.Item1)!=Ȉ(ü)||ƃ.Item2!=T)return;if(ť==0||Γ.Source!=ť)return;if(ƃ.Item5
<=ŧ)return;string Ȯ=ƃ.Item3;bool ɓ=Ȯ=="all"||(Ă!=""&&Ȯ==Ȉ(Ă))||Ȯ==Ȉ(ý)||Ȯ==Ȉ(Me.CubeGrid.CustomName);if(!ɓ)return;ŧ=ƃ.
Item5;if(ƃ.Item4=="LAUNCH")Ȇ();else if(ƃ.Item4=="HOME"){if(ű==St.Docked)Ŏ=true;else ȇ("Recall from homebase");}Ƿ();}void Ι(
string Ƨ,string ƨ,string ϒ){if(Ō)return;string ϓ=Ă,ϔ=ý;int ϖ=ϕ(ϒ);string ϗ=ƨ==""?"reserve":ƨ;bool Ϙ=Ȉ(Ƨ)!=Ȉ(ϓ),ϙ=Ȉ(ϗ)!=Ȉ(ϔ);if
(Ϙ)ǩ("Name",Ƨ);if(ϙ)ǩ("Connect",ϗ);if(!Ϙ&&!ϙ&&ϖ==0)return;ǘ(false);W="";if(ϖ>0)W=ϖ+" default setting(s) from homebase. ";
if(Ϙ){Ǫ(Ą!=""?Ą:ϓ,Ă);W+="Named "+Ă+". ";}if(ϙ){Ļ=false;if(!ȏ()){Ű="";ļ=false;if(ű==St.Parking){Ɂ(true);Ǟ(St.Idle);}}W+=ȏ()
?"Reserve (no usable pad)":"Dock "+ý;if(Ǹ()){if(ȏ())ɡ("Dock taken away - reserve");else{Ù=µ;ɣ=false;ñ=0;Ǟ(St.Transit);}}
else if(ű==St.Idle&&!ǟ()&&Ŏ&&!ȏ())ȇ("Promoted to dock "+ý);}int Ϛ=ϒ.LastIndexOf("\n!");if(Ϛ>=0&&Ϛ+2<ϒ.Length)W=ϒ.Substring(Ϛ
+2);ǚ(false);ǝ();Ƿ();}void Ϝ(){if(!Ĺ)return;foreach(var Ȑ in Ŝ){if(Ȑ.Closed)continue;bool ϛ=Ȑ.BlockDefinition.
TypeIdString.Contains("OffensiveCombat");if(Ȑ.Enabled==ϛ)continue;Ȑ.Enabled=ϛ;if(!ϛ)continue;if(Ȑ.GetProperty("ActivateBehavior")!=
null)Ȑ.SetValueBool("ActivateBehavior",true);else{var Ȅ=Ȑ.GetActionWithName("ActivateBehavior_On");if(Ȅ!=null)Ȅ.Apply(Ȑ);}}}
void Θ(string ƨ,Vector3D ϝ){if(!ȏ()||Ō||!Ŏ||ǹ()||ű==St.LaunchWait)return;var Ȭ=ǟ()?ŗ.OtherConnector:null;string ɸ=Ȭ!=null?ǫ(
Ȭ.CustomData,"Connect"):"";if(ƨ!=""){ļ=false;Ļ=false;bool Ϟ=Ȉ(ƨ)!=Ȉ(Ű);if(Ϟ){if(Ǹ()||ű==St.Parking){Ɂ(true);Ǟ(St.Idle);}ɦ
(ƨ);}if(ű==St.Idle&&!ǟ()&&(Ϟ||µ-Õ>30)){Õ=µ;ȇ("Charging at "+ƨ);}return;}ļ=true;į=ϝ;if(ǟ()){if(ű==St.Docked&&Ȉ(ɸ).
StartsWith("charging")){Ű=ɸ;Ļ=true;W="Giving up "+ɸ;Ǽ();}return;}if(Ű!=""){if(Ǹ()){Ɂ(true);Ǟ(St.Idle);}ɦ("");}if(ű==St.Idle){Ϝ();
if(Vector3D.Distance(Me.GetPosition(),ϝ)>40&&µ-Ö>10)ϟ();}else if(ű==St.Parking&&Vector3D.Distance(İ,ϝ)>25)ϟ();}void ϟ(){Ö=
µ;var ȑ=Č as IMyRemoteControl;if(ȑ==null||ȑ.Closed||Œ){W="Can't fly to parking - holding here";return;}foreach(var ƃ in Ÿ
)if(!ƃ.Closed&&ƃ.IsUnderControl)return;Ɂ(true);foreach(var Ȯ in Ř)if(!Ȯ.Closed)Ȯ.Enabled=true;İ=į;ȑ.ClearWaypoints();ȑ.
AddWaypoint(İ,"DHC Park");ȑ.FlightMode=FlightMode.OneWay;ȑ.SetCollisionAvoidance(true);ȑ.SetDockingMode(false);ȑ.SpeedLimit=(float)
Ã;ȑ.SetAutoPilotEnabled(true);W="Flying to parking";Ǟ(St.Parking);}void Ǿ(){var ȑ=Č as IMyRemoteControl;if(ȑ==null||ȑ.
Closed||ŗ==null||ŗ.Closed){Ǻ("Lost Remote Control or connector");return;}if(ǟ()){Ɂ(null);Ǟ(St.Docked);return;}Ϝ();double ȹ=
Vector3D.Distance(ȑ.GetPosition(),İ);ß=ȹ;if(ȹ<10||Ø>900||(Ø>2&&!ȑ.IsAutoPilotEnabled)){Ɂ(true);Ǟ(St.Idle);W=ȹ<40?
"Parked - waiting for a charger":"Parking flight stopped - will retry";}}void ɡ(string ƪ){if(Ǩ())ɢ();else Ϝ();Ɂ(true);Ŏ=true;W=ƪ+" - holding position";Ǟ
(St.Idle);}int ϕ(string ϒ){if(string.IsNullOrEmpty(ϒ))return 0;int Ȗ=0;foreach(var Ϡ in ϒ.Split('\n')){int ϡ=Ϡ.IndexOf(
'=');if(ϡ<0)continue;string Ȓ=Ϡ.Substring(0,ϡ).Trim();if(Ȓ.Length<3||!Ȓ.ToLower().StartsWith("dh"))continue;Ȓ=Ȓ.Substring(2
).Trim();string Ϣ=Ȉ(Ȓ);if(Ϣ=="homebase"||Ϣ=="homedest"||Ϣ=="connect"||Ϣ=="name"||Ϣ=="key")continue;if(ǫ(Ǭ(Me.CustomData),
Ȓ)!="")continue;ǩ(Ȓ,Ϡ.Substring(ϡ+1).Trim());Ȗ++;}return Ȗ;}void ǩ(string Ɋ,string ϣ){string Ζ=("dh"+Ɋ).Replace(" ","").
ToLower();var Μ=new List<string>(Me.CustomData.Replace("\r","").Split('\n'));int Ϥ=Μ.Count;for(int ǖ=0;ǖ<Μ.Count;ǖ++)if(Μ[ǖ].
Trim().ToLower().StartsWith("[drone defaults")){Ϥ=ǖ;break;}string Ν="DHC "+Ɋ+"="+ϣ;for(int ǖ=0;ǖ<Ϥ;ǖ++){int ϡ=Μ[ǖ].IndexOf(
'=');if(ϡ<0)continue;if(Μ[ǖ].Substring(0,ϡ).Replace(" ","").ToLower()==Ζ){Μ[ǖ]=Ν;Me.CustomData=string.Join("\n",Μ);return;}
}if(Μ.Count==1&&Μ[0].Trim()=="")Μ[0]=Ν;else Μ.Insert(Ϥ,Ν);Me.CustomData=string.Join("\n",Μ);}void Ǫ(string ϓ,string ϥ){if
(!ň||ϥ==""||Ō)return;if(Me.CubeGrid.CustomName!=ϥ)Me.CubeGrid.CustomName=ϥ;int Ȓ=ă.IndexOf("<block>");string Ϧ=ă.
Substring(0,Ȓ),ϧ=ă.Substring(Ȓ+7);string ȓ=Ϧ.Replace("<drone>",ϥ),Ȕ=ϧ.Replace("<drone>",ϥ);bool Ϩ=ϓ!=""&&ϓ!=ϥ;string ϩ=Ϩ?Ϧ.
Replace("<drone>",ϓ):"",Ϫ=Ϩ?ϧ.Replace("<drone>",ϓ):"";var ȕ=new List<IMyTerminalBlock>();GridTerminalSystem.GetBlocksOfType(ȕ,Ȑ
=>Ȑ.IsSameConstructAs(Me));foreach(var Ȑ in ȕ){string Ȗ=Ȑ.CustomName;string Ș=ȗ(Ȗ,ȓ,Ȕ);if(Ș==null&&Ϩ)Ș=ȗ(Ȗ,ϩ,Ϫ);if(Ș==null
)Ș=Ȗ;string Ζ=ȓ+Ș+Ȕ;if(Ȗ!=Ζ)Ȑ.CustomName=Ζ;}Ą=ϥ;}static string ȗ(string Ȗ,string ȓ,string Ȕ){if(ȓ.Length+Ȕ.Length==0||Ȗ.
Length<ȓ.Length+Ȕ.Length)return null;if(Ȗ.StartsWith(ȓ)&&Ȗ.EndsWith(Ȕ))return Ȗ.Substring(ȓ.Length,Ȗ.Length-ȓ.Length-Ȕ.Length)
;return null;}void ϱ(){if(!Ŵ){ć="";return;}var ϫ=new List<string>();foreach(var Ȑ in Ŝ){if(Ȑ.Closed||!Ȑ.IsFunctional)
continue;var τ=Ȑ as IMyFlightMovementBlock;if(τ!=null){if(Math.Abs(τ.SpeedLimit-ä)>0.5)τ.SpeedLimit=(float)ä;if(τ.PrecisionMode
!=ŵ)τ.PrecisionMode=ŵ;if(τ.CollisionAvoidance!=Ŷ)τ.CollisionAvoidance=Ŷ;continue;}var Ȭ=Ȑ as IMyOffensiveCombatBlock;if(Ȭ
==null)continue;if(Ȭ.GetProperty("OffensiveCombatIntercept_OverrideCollisionAvoidance")!=null)Ȭ.SetValueBool(
"OffensiveCombatIntercept_OverrideCollisionAvoidance",ń);if(Ȭ.UpdateTargetInterval!=ó)Ȭ.UpdateTargetInterval=ó;string Ϭ=Ȉ(Ć);if(Ϭ=="closest")Ȭ.TargetPriority=
OffensiveCombatTargetPriority.Closest;else if(Ϭ=="largest")Ȭ.TargetPriority=OffensiveCombatTargetPriority.Largest;else if(Ϭ=="smallest")Ȭ.
TargetPriority=OffensiveCombatTargetPriority.Smallest;else if(Ϭ!="")ϫ.Add("AI Priority '"+Ć+"'? use Closest/Largest/Smallest");if(ą!=
""){var ϭ=new List<long>();Ȭ.GetAttackPatternIds(ϭ);var Ϯ=new List<string>();long ϯ=-1;foreach(var Ƃ in ϭ){
IMyAttackPatternComponent ϰ;if(!Ȭ.TryGetSelectedAttackPattern(Ƃ,out ϰ))continue;string Ȗ=ϰ.AttackPatternName.ToString();Ϯ.Add(Ȗ);if(ϯ<0&&Ȉ(Ȗ).
Contains(Ȉ(ą)))ϯ=Ƃ;}if(ϯ>=0){if(Ȭ.SelectedAttackPattern!=ϯ)Ȭ.SelectedAttackPattern=ϯ;}else ϫ.Add("AI Pattern '"+ą+
"' not found. Have: "+string.Join(", ",Ϯ));}}ć="AI set: "+ä.ToString("0")+" m/s, scan "+ó+"s"+(ą!=""?", "+ą:"")+(Ć!=""?", "+Ć:"")+(ϫ.Count>0?
"\n  WARN: "+string.Join("\n  WARN: ",ϫ):"");W=ć.Split('\n')[0];}void ɂ(){ϱ();if(Ň)foreach(var Ȑ in Ŝ){if(Ȑ.Closed)continue;string Ȯ
=Ȑ.BlockDefinition.TypeIdString;if(!(Ȯ.Contains("FlightMovement")||Ȯ.Contains("OffensiveCombat")||Ȯ.Contains(
"DefensiveCombat")))continue;Ȑ.Enabled=true;if(Ȑ.GetProperty("ActivateBehavior")!=null)Ȑ.SetValueBool("ActivateBehavior",true);else{var Ȅ
=Ȑ.GetActionWithName("ActivateBehavior_On");if(Ȅ!=null)Ȅ.Apply(Ȑ);}}ɀ(š);}void Λ(MyIGCMessage Γ){if(!(Γ.Data is MyTuple<
MyTuple<string,string,long,string,string,bool>,MyTuple<int,string,string,string>,MyTuple<Vector3D,double,long,Vector3D>>))
return;var ȹ=(MyTuple<MyTuple<string,string,long,string,string,bool>,MyTuple<int,string,string,string>,MyTuple<Vector3D,double
,long,Vector3D>>)Γ.Data;var ʸ=ȹ.Item1;if(Ȉ(ʸ.Item1)!=Ȉ(ø)||ʸ.Item2!=T)return;ǅ Ǣ=null;foreach(var ȑ in ǆ)if(ȑ.Ƃ==ʸ.Item3)
{Ǣ=ȑ;break;}bool ϲ=Ǣ==null;if(ϲ){Ǣ=new ǅ();Ǣ.Ƃ=ʸ.Item3;Ǣ.Ʊ=µ;ǆ.Add(Ǣ);}bool ϳ=Ǣ.ǃ,ϴ=Ǣ.ƽ==0,ϵ=!Ǣ.ǂ;int Ϸ=Ǣ.ƻ;Ǣ.ƽ=Γ.Source;
Ǣ.Ƌ=µ;Ǣ.ǃ=false;Ǣ.ǂ=ʸ.Item6;Ǣ.ƻ=Math.Max(0,Math.Min(3,ȹ.Item2.Item1));Ǣ.Ʃ=ȹ.Item2.Item2;Ǣ.ƪ=ȹ.Item2.Item3;Ǣ.ƭ=ȹ.Item2.
Item4;Ǣ.ǀ=ȹ.Item3.Item1;Ǣ.Ʋ=ȹ.Item3.Item2;Ǣ.ƾ=ȹ.Item3.Item3;Ǣ.ǁ=ȹ.Item3.Item4;if(Ǣ.ƾ>ǈ)ǈ=Ǣ.ƾ;string ϸ=ʸ.Item4,Ϲ=ʸ.Item5;if(!Ǣ
.ǂ){Ǣ.Ƨ=ϸ;Ǣ.ƨ=Ϻ(Ϲ)?"":Ϲ;}else if(ϲ||ϳ||ϴ||ϵ){if(ϲ||ϳ||Ǣ.Ƨ=="")Ǣ.Ƨ=ϸ!=""&&!ϻ(ϸ,Ǣ)?ϸ:ϼ(Ǣ);else if(ϻ(Ǣ.Ƨ,Ǣ))Ǣ.Ƨ=ϼ(Ǣ);string
Ζ=ϲ||ϳ?Ϲ:(Ǣ.ƨ!=""?Ǣ.ƨ:Ϲ);Ǣ.ƨ=!Ϻ(Ζ)&&Ͻ(Ζ)>=0&&!Ͼ(Ζ,Ǣ)?ď[Ͻ(Ζ)]:"";ǆ.RemoveAll(ȑ=>ȑ!=Ǣ&&ȑ.ǃ&&Ȉ(ȑ.Ƨ)==Ȉ(Ǣ.Ƨ));if(Ǣ.ƨ==""&&Ǣ.Ʀ
=="")Ǣ.ƨ=Ͽ(Ǣ)??"";if(Ǣ.ƨ==""&&Ǣ.Ʀ==""&&Ǣ.ƻ<=1)Ǣ.ƨ=Ѐ(Ǣ)??"";}else if(!Ϻ(Ϲ)&&Ȉ(Ϲ)!=Ȉ(Ǣ.ƨ)&&µ-Ǣ.Ƴ>8){string ƪ=Ȏ(Ǣ,Ϲ);if(ƪ!=""
){ȉ(Ǣ.Ƨ+": can't move to "+Ϲ+" ("+ƪ+") - kept "+(Ǣ.ƨ==""?"reserve":Ǣ.ƨ));Ǣ.Ʈ="Can't move to "+Ϲ+": "+ƪ;Ǣ.Ƴ=-99;}}if(Ǣ.Ɖ==
0&&Ǣ.Ʃ=="Docked"&&Ё(Ǣ)){Ǣ.Ɖ=++Ɨ;Save();}IGC.SendUnicastMessage(Ǣ.ƽ,I,Ǣ.Ɖ>0?Ǣ.Ɖ:100000+ǆ.IndexOf(Ǣ));if(ϲ)ȉ(Ǣ.Ƨ+" joined"+
(Ǣ.ǂ?(Ǣ.ƨ!=""?" -> "+Ǣ.ƨ:" (reserve)"):" (hand-set "+Ϲ+")"));else if(ϳ)ȉ(Ǣ.Ƨ+" is back");else if(Ϸ!=Ǣ.ƻ&&!ϴ)ȉ(Ǣ.Ƨ+": "+Ɓ[
Ǣ.ƻ]+(Ǣ.ƪ!=""?" - "+Ǣ.ƪ:""));if(Ǣ.ǂ&&(ϸ!=Ǣ.Ƨ||Ȉ(Ϲ)!=Ȉ(Ǣ.ƨ==""?"reserve":Ǣ.ƨ)))Ђ(Ǣ);}static bool Ѓ(string ɗ){string Ȗ=Ȉ(ɗ)
;return Ȗ=="all"||Ȗ=="any";}void ț(List<IMyShipConnector>Ț){var Є=new List<IMyShipConnector>();var Ѕ=new HashSet<string>(
);foreach(var ƃ in Ț){string Β=ǫ(ƃ.CustomData,"Connect");if(Β=="")continue;if(Ѓ(Β))Є.Add(ƃ);else Ѕ.Add(Ȉ(Β));}var І=new
List<IMyShipConnector>();var Ї=new HashSet<string>();int Ј=0;foreach(var ƃ in Ț){string Β=Ȉ(ǫ(ƃ.CustomData,"Connect"));if(Β
!="charging"&&!Β.StartsWith("charging_"))continue;Ј++;if(Β=="charging"||!Ї.Add(Β))І.Add(ƃ);}if(Ј>1)Є.AddRange(І);if(Є.
Count==0)return;Є.Sort((Ȅ,Ȑ)=>{if(Ȅ.Position.X!=Ȑ.Position.X)return Ȅ.Position.X-Ȑ.Position.X;if(Ȅ.Position.Y!=Ȑ.Position.Y)
return Ȅ.Position.Y-Ȑ.Position.Y;return Ȅ.Position.Z-Ȑ.Position.Z;});int Ȗ=1,Љ=1;foreach(var ƃ in Є){bool ϊ=Ȉ(ǫ(ƃ.CustomData,
"Connect")).StartsWith("charging");string Њ;do{Њ=ϊ?"Charging_"+Љ++:Ћ(ǒ,Ȗ++);}while(Ѕ.Contains(Ȉ(Њ)));Ѕ.Add(Ȉ(Њ));ȯ(ƃ,"Connect",Њ)
;ȉ(ƃ.CustomName+": DHC Connect -> "+Њ);}}bool Ȫ(IMyShipConnector ƃ,Vector3D Ȅ){var ɫ=ƃ.CubeGrid;double Ќ=Math.Abs(
Vector3D.Dot(ɫ.GridIntegerToWorld(ƃ.Max)-ɫ.GridIntegerToWorld(ƃ.Min),Ȅ));return ɫ.CubeExists(ɫ.WorldToGridInteger(ƃ.GetPosition(
)+Ȅ*(Ќ/2+ɫ.GridSize)));}void ȡ(IMyTerminalBlock Ȑ,string Ɋ){string Ζ=("dh"+Ɋ).ToLower();var Ѝ=new List<string>();foreach(
var Β in Ȑ.CustomData.Replace("\r","").Split('\n')){int ϡ=Β.IndexOf('=');if(ϡ<0||Β.Substring(0,ϡ).Replace(" ","").ToLower()
!=Ζ)Ѝ.Add(Β);}Ȑ.CustomData=string.Join("\n",Ѝ);}void ȯ(IMyTerminalBlock Ȑ,string Ɋ,string ϣ){string Ζ=("dh"+Ɋ).Replace(" "
,"").ToLower();var Μ=new List<string>(Ȑ.CustomData.Replace("\r","").Split('\n'));string Ν="DHC "+Ɋ+"="+ϣ;for(int ǖ=0;ǖ<Μ.
Count;ǖ++){int ϡ=Μ[ǖ].IndexOf('=');if(ϡ>=0&&Μ[ǖ].Substring(0,ϡ).Replace(" ","").ToLower()==Ζ){Μ[ǖ]=Ν;Ȑ.CustomData=string.Join
("\n",Μ);return;}}if(Μ.Count==1&&Μ[0].Trim()=="")Μ[0]=Ν;else Μ.Add(Ν);Ȑ.CustomData=string.Join("\n",Μ);}static int ȟ(
string ɗ){string Ȗ=Ȉ(ɗ);for(int ǖ=0;ǖ<6;ǖ++)if(Ȗ==ȫ[ǖ].ToLower())return ǖ;return-1;}static Vector3D Ȼ(Vector3D Ⱥ,MatrixD Ȑ){
Vector3D ɋ=Math.Abs(Vector3D.Dot(Ⱥ,Ȑ.Up))<0.5?Ȑ.Up:Ȑ.Forward;return Vector3D.Normalize(ɋ-Ⱥ*Vector3D.Dot(ɋ,Ⱥ));}MatrixD ɜ(
IMyShipConnector ɛ){Vector3D ȧ=-ŗ.WorldMatrix.Forward;return MatrixD.CreateWorld(ɛ.GetPosition(),ȧ,Ȼ(ȧ,ɛ.WorldMatrix));}static bool Ϻ(
string ȹ){string Ȗ=Ȉ(ȹ);return Ȗ==""||Ȗ=="auto"||Ȗ=="reserve";}int Ͻ(string ȝ){string Ȓ=Ȉ(ȝ);int ǖ=Ď.IndexOf(Ȓ),Ў,ɍ,ː=-1,Џ=0;
if(ǖ>=0)return ǖ;Ȓ=Ȓ.Replace("_","").Replace("-","");bool А=int.TryParse(Ȓ,out Ў);for(ǖ=0;ǖ<Ď.Count;ǖ++){string ȹ=Ď[ǖ].
Replace("_","").Replace("-","");if(ȹ==Ȓ)return ǖ;int Ȯ=ȹ.Length;while(Ȯ>0&&char.IsDigit(ȹ[Ȯ-1]))Ȯ--;if(А&&int.TryParse(ȹ.
Substring(Ȯ),out ɍ)&&ɍ==Ў){ː=ǖ;Џ++;}}return Џ==1?ː:-1;}bool ϻ(string Ƨ,ǅ Б){foreach(var ȑ in ǆ)if(ȑ!=Б&&!ȑ.ǃ&&Ȉ(ȑ.Ƨ)==Ȉ(Ƨ))return
true;return false;}bool Ͼ(string ƨ,ǅ Б){foreach(var ȑ in ǆ)if(ȑ!=Б&&!ȑ.ǃ&&ȑ.ƻ!=3&&(Ȉ(ȑ.ƨ)==Ȉ(ƨ)&&ȑ.ƨ!=""||Ȉ(ȑ.Ʀ)==Ȉ(ƨ)&&ȑ.Ʀ
!=""))return true;return false;}string ϼ(ǅ Б){for(int Ȗ=1;Ȗ<1000;Ȗ++){string Њ=В(Ȗ);if(!ϻ(Њ,Б)){ǆ.RemoveAll(ȑ=>ȑ!=Б&&ȑ.ǃ&&
Ȉ(ȑ.Ƨ)==Ȉ(Њ));return Њ;}}return"Drone-"+Б.Ƃ;}string В(int Ȗ)=>Ћ(Ǒ,Ȗ);static string Ћ(string ʊ,int Ȗ){int Ȅ=ʊ.IndexOf('#')
;if(Ȅ<0)return ʊ+Ȗ;int Ȑ=Ȅ;while(Ȑ<ʊ.Length&&ʊ[Ȑ]=='#')Ȑ++;return ʊ.Substring(0,Ȅ)+Ȗ.ToString().PadLeft(Ȑ-Ȅ,'0')+ʊ.
Substring(Ȑ);}void Ђ(ǅ Ǣ){if(Ǣ.ƽ==0||µ-Ǣ.Ƴ<2)return;Ǣ.Ƴ=µ;IGC.SendUnicastMessage(Ǣ.ƽ,E,new MyTuple<string,string,string,string,
string>(ø,T,Ǣ.Ƨ,Ǣ.ƨ,Ǔ+"\n!"+Ǣ.Ʈ));Ǣ.Ʈ="";}void Ǳ(){foreach(var Ǣ in ǆ){if(Ǣ.ǃ)continue;if(µ-Ǣ.Ƌ>Ǌ){Ǣ.ǃ=true;ȉ(Ǣ.Ƨ+
" LOST (silent "+(Ǌ/60).ToString("0.#")+" min)"+(Ǣ.ƨ!=""?" - "+Ǣ.ƨ+" released":""));if(Ǣ.ǂ){Ǣ.ƨ="";Ǣ.Ʀ="";}continue;}if(Ǣ.ǂ&&Ǣ.ƻ==3&&Ǣ.ƨ
!=""){ȉ(Ǣ.Ƨ+" nonfunctional - "+Ǣ.ƨ+" released");Ǣ.ƨ="";Ǣ.Ƴ=-99;Ђ(Ǣ);}}foreach(var Ǣ in ǆ)Ǣ.Ǆ=!Ǣ.ǃ&&Ǣ.ƨ!=""&&Ͼ(Ǣ.ƨ,Ǣ);var
Г=ǆ.FindAll(ȑ=>!ȑ.ǃ&&ȑ.ǂ&&ȑ.ƨ==""&&ȑ.Ʀ==""&&(ȑ.ƻ<=1||Ͽ(ȑ)!=null)&&ȑ.ƽ!=0);Г.Sort((ɍ,Ɏ)=>ɍ.Ʋ!=Ɏ.Ʋ?Ɏ.Ʋ.CompareTo(ɍ.Ʋ):ɍ.Ʊ.
CompareTo(Ɏ.Ʊ));foreach(var Ǣ in Г){string ȹ=Ͽ(Ǣ)??Ѐ(Ǣ);if(ȹ==null)continue;Ǣ.ƨ=ȹ;Ǣ.Ƴ=-99;ȉ(Ǣ.Ƨ+" assigned "+ȹ);Ђ(Ǣ);}}void ǲ(){
foreach(var Ǣ in ǆ){if(Ǣ.ǃ||!Ǣ.ǂ)continue;if(Ǣ.Ʀ!=""){int Ȓ=Ď.IndexOf(Ȉ(Ǣ.Ʀ));if(Ȓ<0||!č[Ȓ].IsWorking||Ǣ.ƻ==3)continue;Ǣ.ƨ=ď[Ȓ]
;Ǣ.Ʀ="";Ǣ.Ű="";Ǣ.Ƴ=-99;ȉ(Ǣ.ƨ+" works again - "+Ǣ.Ƨ+" takes it back");Ђ(Ǣ);continue;}if(Ǣ.ƨ=="")continue;int ǖ=Ď.IndexOf(Ȉ
(Ǣ.ƨ));if(ǖ>=0&&(č[ǖ].IsWorking||č[ǖ].Status==MyShipConnectorStatus.Connected)){Ǣ.Ư=-1;continue;}if(Ǣ.Ư<0){Ǣ.Ư=µ;continue
;}if(µ-Ǣ.Ư<10)continue;Ǣ.Ʀ=Ǣ.ƨ;Ǣ.ƨ="";Ǣ.Ư=-1;Ǣ.Ƴ=-99;ȉ(Ǣ.Ʀ+" broken or missing - "+Ǣ.Ƨ+" waits at parking");Ђ(Ǣ);}var Ⱦ=
Me.CubeGrid.WorldVolume;foreach(var Ǣ in ǆ){if(Ǣ.ǃ||Ǣ.ƨ==""||Ǣ.Ʃ!="Holding"||µ-Ǣ.Ƌ>15||µ-Ǣ.ư<60||Ǣ.ƻ>=2)continue;int ǖ=Ď.
IndexOf(Ȉ(Ǣ.ƨ));if(ǖ<0||!č[ǖ].IsWorking||č[ǖ].Status==MyShipConnectorStatus.Connected)continue;if(Vector3D.Distance(Ǣ.ǀ,Ⱦ.
Center)-Ⱦ.Radius>ƛ)continue;Vector3D Д=č[ǖ].GetPosition();double Е=Ė[ǖ]+20;if(ǆ.Exists(ȑ=>ȑ!=Ǣ&&!ȑ.ǃ&&µ-ȑ.Ƌ<15&&ȑ.Ʃ!="Docked"
&&ȑ.Ʃ!="Holding"&&ȑ.Ʃ!="Abort"&&Vector3D.Distance(ȑ.ǀ,Д)<Е))continue;Ǣ.ư=µ;ȉ(Ǣ.ƨ+" empty - calling "+Ǣ.Ƨ+" in");Ȋ("HOME",Ǣ
.Ƨ);break;}}void ǳ(){var І=new List<int>();for(int ǖ=0;ǖ<č.Count;ǖ++)if(!č[ǖ].Closed&&č[ǖ].IsWorking&&Ď[ǖ].StartsWith(
"charging")&&Ě[ǖ]!=2)І.Add(ǖ);var Ж=new List<ǅ>();foreach(var Ǣ in ǆ){bool З=!Ǣ.ǃ&&Ǣ.ǂ&&Ǣ.ƨ==""&&Ǣ.ƻ<3&&Ǣ.Ʃ!="Out";if(!З){Ǣ.Ű="";Ǣ
.Ƽ=-1;Ǣ.Ʒ=-1;}else if(Ǣ.ƽ!=0&&µ-Ǣ.Ƌ<15)Ж.Add(Ǣ);}if(ņ||(І.Count==0&&ǔ==""))return;bool И=false;foreach(var Ǣ in Ж){var ϑ=
GridTerminalSystem.GetBlockWithId(Ǣ.Ƃ)as IMyProgrammableBlock;int ϛ=-1;if(ϑ!=null)foreach(int ǖ in І)if(č[ǖ].Status==MyShipConnectorStatus
.Connected&&č[ǖ].OtherConnector!=null&&č[ǖ].OtherConnector.CubeGrid==ϑ.CubeGrid){ϛ=ǖ;break;}if(µ-Ǣ.ƹ<30){if(ϛ>=0)И=true;
continue;}if(ϛ>=0){if(Ǣ.Ʒ<0||Ȉ(Ǣ.Ű)!=Ď[ϛ]){Ǣ.Ű=ď[ϛ];Ǣ.Ʒ=µ;}Ǣ.Ƹ=µ;}else{Ǣ.Ʒ=-1;if(Ǣ.Ű!=""&&(!І.Exists(ǖ=>Ď[ǖ]==Ȉ(Ǣ.Ű))||µ-Ǣ.Ƹ>300
))Ǣ.Ű="";}}bool Й=false;foreach(int ǖ in І){if(č[ǖ].Status==MyShipConnectorStatus.Connected||Ж.Exists(ȑ=>Ȉ(ȑ.Ű)==Ď[ǖ]))
continue;Й=true;var ʈ=К(Ж,ǖ);if(ʈ==null)continue;ʈ.Ű=ď[ǖ];ʈ.Ƹ=µ;ʈ.ƺ=-99;ȉ(ʈ.Ƨ+" -> "+ʈ.Ű+" (charge "+Л(ʈ)+"%)");}if(!Й&&!И)
foreach(int ǖ in І){var ϛ=Ж.Find(ȑ=>Ȉ(ȑ.Ű)==Ď[ǖ]&&ȑ.Ʒ>=0);var ʈ=К(Ж,ǖ);if(ϛ==null||ʈ==null||µ-ϛ.Ʒ<Ǐ)continue;if(Ж.Exists(ȑ=>ȑ.Ʒ
>=0&&ȑ.Ʋ>ϛ.Ʋ&&µ-ȑ.Ʒ>=Ǐ))continue;if((Л(ϛ)<ǌ&&Л(ʈ)>=Ǎ)||Л(ϛ)-Л(ʈ)<ǎ)continue;ȉ(ϛ.Ƨ+" leaves "+ϛ.Ű+" ("+Л(ϛ)+"%) for "+ʈ.Ƨ+
" ("+Л(ʈ)+"%)");ϛ.Ű="";ϛ.Ʒ=-1;ϛ.ƹ=µ;ϛ.ƺ=-99;break;}foreach(var Ǣ in Ж)if(Ǣ.Ű!="")Ǣ.Ƽ=-1;foreach(var Ǣ in Ж){if(Ǣ.Ű==""&&Ǣ.Ƽ<
0){int Ȗ=0;while(ǆ.Exists(ȑ=>ȑ!=Ǣ&&ȑ.Ƽ==Ȗ))Ȗ++;Ǣ.Ƽ=Ȗ;}if(µ-Ǣ.ƺ<4)continue;Ǣ.ƺ=µ;IGC.SendUnicastMessage(Ǣ.ƽ,G,new MyTuple<
string,string,string,Vector3D>(ø,T,Ǣ.Ű,М(Math.Max(0,Ǣ.Ƽ))));}}static int Л(ǅ Ǣ)=>Ǣ.Ʋ<0?100:(int)(Ǣ.Ʋ*100);ǅ К(List<ǅ>Ж,int ƨ){
string ȱ=Ȱ(ƨ);ǅ ˊ=null;foreach(var ȑ in Ж){if(ȑ.Ű!=""||µ-ȑ.ƹ<30||(ȑ.Ʀ!=""&&Л(ȑ)>=Ǎ))continue;double ǁ=ȱ=="Up"?ȑ.ǁ.X:ȱ=="Down"?
ȑ.ǁ.Z:ȑ.ǁ.Y;if(ǁ<1.2)continue;if(ˊ==null||Л(ȑ)<Л(ˊ))ˊ=ȑ;}return ˊ;}Vector3D М(int Ƽ){MatrixD Ȳ=Me.WorldMatrix;Vector3D ɬ=
Ĵ?ě:Ȳ.Up;Vector3D Н=Math.Abs(Vector3D.Dot(Ȳ.Forward,ɬ))<0.7?Ȳ.Forward:Ȳ.Up;Н=Vector3D.Normalize(Н-ɬ*Vector3D.Dot(Н,ɬ));
Vector3D О=Vector3D.Cross(Н,ɬ);Vector3D ʊ=Ȳ.Translation;var ɫ=ǔ.Split(':');double ɍ,Ɏ,П;if(ɫ.Length>=5&&Ȉ(ɫ[0])=="gps"&&double.
TryParse(ɫ[2],out ɍ)&&double.TryParse(ɫ[3],out Ɏ)&&double.TryParse(ɫ[4],out П))ʊ=new Vector3D(ɍ,Ɏ,П);else{bool Р=false;foreach(
var С in ǔ.Split(',')){var ʈ=С.Trim().Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);double ȹ;if(ʈ.Length<2||!
double.TryParse(ʈ[1],out ȹ))continue;string Ȓ=ʈ[0].ToLower();Vector3D Ƅ=Ȓ=="up"?ɬ:Ȓ=="down"?-ɬ:Ȓ=="forward"?Н:Ȓ=="back"?-Н:Ȓ==
"right"?О:Ȓ=="left"?-О:Vector3D.Zero;ʊ+=Ƅ*ȹ;Р|=Ƅ!=Vector3D.Zero;}if(!Р)ʊ+=ɬ*200;}int Т=Ƽ%5;double ɳ=(Т+1)/2*(Т%2==1?1:-1);
return ʊ+О*(ɳ*ǐ)+Н*(Ƽ/5*ǐ);}string Ȱ(int ǖ){if(Ě[ǖ]==2)return"";string Ȧ=ǫ(č[ǖ].CustomData,"PadClass");if(Ȧ!="")return Ȉ(Ȧ)==
"up"?"Up":Ȉ(Ȧ)=="down"?"Down":Ȉ(Ȧ)=="side"?"Side":Ȧ;Vector3D ȧ=č[ǖ].WorldMatrix.GetDirectionVector((Base6Directions.
Direction)ę[ǖ]);double ȹ=Vector3D.Dot(ȧ,ě);return ȹ>0.7?"Up":ȹ<-0.7?"Down":"Side";}static bool У(string ƭ,string ȱ){string Ȯ=Ȉ(ƭ)
;return Ȯ==""||Ȯ=="any"||Ȯ==Ȉ(ȱ);}string Ѐ(ǅ Ǣ){var θ=new List<int>();for(int ǖ=0;ǖ<č.Count;ǖ++)θ.Add(ǖ);θ.Sort((Ȅ,Ȑ)=>Ȝ(
Ď[Ȅ],Ď[Ȑ]));for(int Ф=0;Ф<(Ĵ?2:1);Ф++)foreach(int ǖ in θ){if(č[ǖ].Closed||!č[ǖ].IsWorking)continue;if(Ď[ǖ].StartsWith(
"charging"))continue;if(Ě[ǖ]==2)continue;string ȱ=Ȱ(ǖ);if(Ф==0&&!У(Ǣ.ƭ,ȱ))continue;if(Ф==1&&ȱ!="Up"&&ȱ!="Side"&&ȱ!="Down")continue
;double ǁ=ȱ=="Up"?Ǣ.ǁ.X:ȱ=="Down"?Ǣ.ǁ.Z:Ǣ.ǁ.Y;if(ǁ<1.2)continue;if(Ͼ(ď[ǖ],null))continue;if(č[ǖ].Status==
MyShipConnectorStatus.Connected)continue;return ď[ǖ];}return null;}void Ȋ(string ƫ,string Ƭ){string Ȯ=Ƭ==""?"all":Ȉ(Ƭ);ǈ++;int Ȗ=0;foreach(
var Ǣ in ǆ){if(Ǣ.ǃ||!(Ȯ=="all"||Ȉ(Ǣ.Ƨ)==Ȯ||(Ǣ.ƨ!=""&&Ȉ(Ǣ.ƨ)==Ȯ)))continue;Ǣ.ƫ=ƫ;Ǣ.ƿ=ǈ;Ǣ.ƴ=µ;Ǣ.Ƭ=Ȯ;Ǣ.Ƶ=-99;Ȗ++;}IGC.
SendBroadcastMessage(B,new MyTuple<string,string,string,string,long>(ø,T,Ȯ,ƫ,ǈ));Ǵ();W=(ƫ=="LAUNCH"?"ATTACK ":"RECALL ")+Ȯ+" sent to "+Ȗ+
" drone(s)";ȉ(W);}void Ǵ(){foreach(var Ǣ in ǆ){if(Ǣ.ǃ||Ǣ.ƽ==0||Ǣ.ƿ==0||Ǣ.ƾ>=Ǣ.ƿ)continue;if(µ-Ǣ.ƴ>120||µ-Ǣ.Ƶ<4)continue;Ǣ.Ƶ=µ;IGC.
SendUnicastMessage(Ǣ.ƽ,B,new MyTuple<string,string,string,string,long>(ø,T,Ǣ.Ƭ,Ǣ.ƫ,Ǣ.ƿ));}}string Ͽ(ǅ Ǣ){var ϑ=GridTerminalSystem.
GetBlockWithId(Ǣ.Ƃ)as IMyProgrammableBlock;if(ϑ==null)return null;for(int ǖ=0;ǖ<č.Count;ǖ++){var Ȭ=č[ǖ].OtherConnector;if(č[ǖ].Status
!=MyShipConnectorStatus.Connected||Ȭ==null||Ȭ.CubeGrid!=ϑ.CubeGrid)continue;if(Ͼ(ď[ǖ],Ǣ)||Ď[ǖ].StartsWith("charging"))
return null;return ď[ǖ];}return null;}bool Ё(ǅ Ǣ){var ϑ=GridTerminalSystem.GetBlockWithId(Ǣ.Ƃ)as IMyProgrammableBlock;if(ϑ==
null)return false;foreach(var ȹ in č)if(ȹ.Status==MyShipConnectorStatus.Connected&&ȹ.OtherConnector!=null&&ȹ.OtherConnector.
CubeGrid==ϑ.CubeGrid)return true;return false;}string Ȏ(ǅ Ǣ,string ƨ){int Х=Ͻ(ƨ);if(Х<0)return"no such dock";if(Ͼ(ď[Х],Ǣ))return
"taken";if(Ě[Х]==2)return"facing unknown";if(Ď[Х].StartsWith("charging"))return"charging dock";if(Ǣ.ƻ==3)return
"drone nonfunctional";ȉ(Ǣ.Ƨ+" moved "+(Ǣ.ƨ==""?"reserve":Ǣ.ƨ)+" -> "+ď[Х]);Ǣ.ƨ=ď[Х];Ǣ.Ƴ=-99;Ђ(Ǣ);return"";}ǅ Ȍ(string Ɋ){string Ȓ=Ȉ(Ɋ);
foreach(var ȑ in ǆ)if(Ȉ(ȑ.Ƨ)==Ȓ)return ȑ;foreach(var ȑ in ǆ)if(ȑ.ƨ!=""&&Ȉ(ȑ.ƨ)==Ȓ)return ȑ;return null;}void ȉ(string Ȳ){Ǉ.Add(
DateTime.Now.ToString("HH:mm")+" "+Ȳ);if(Ǉ.Count>60)Ǉ.RemoveAt(0);}void ǜ()=>GridTerminalSystem.GetBlocksOfType(Ǖ,Ȑ=>Ȑ.
IsSameConstructAs(Me)&&Ȑ is IMyTextSurfaceProvider&&ǫ(Ȑ.CustomData,"Display")!="");void б(){bool Ц=µ-À>=3;if(Ц)À=µ;foreach(var Ȑ in Ǖ){if
(Ȑ.Closed)continue;string Ч=Ȉ(ǫ(Ȑ.CustomData,"Display"));int Ш=(int)Ω(Ȑ.CustomData,"Screen",1,1,10);IMyTextSurface Щ;if(Ȑ
is IMyTextPanel)Щ=(IMyTextSurface)Ȑ;else{var ζ=(IMyTextSurfaceProvider)Ȑ;if(Ш>ζ.SurfaceCount)continue;Щ=ζ.GetSurface(Ш-1);
}Щ.ContentType=VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;Щ.Font="Monospace";List<string>Μ;int Ъ=0;if(Ч.
StartsWith("roster")){Μ=Ы();Ъ=2;Ч="ROSTER";}else if(Ч.StartsWith("diag")||Ч.StartsWith("docks")){Μ=Ь();Ч="DIAG";}else if(Ч.
StartsWith("log")){Μ=new List<string>(Ǉ);Μ.Reverse();Ч="LOG";}else{Μ=new List<string>{"Unknown DHC Display="+ǫ(Ȑ.CustomData,
"Display"),"Use Roster, Diag or Log"};Ч="?";}int Ю=ǫ(Ȑ.CustomData,"Lines")!=""?(int)Ω(Ȑ.CustomData,"Lines",15,3,200):Э(Щ);int Я=
Math.Max(1,Ю-1-Ъ),а=Math.Max(0,Μ.Count-Ъ);long Ɋ=Ȑ.EntityId*10+Ш;int Д;ĳ.TryGetValue(Ɋ,out Д);if(а<=Я)Д=0;else if(Ц)Д=Д>=а-Я
?0:Math.Min(Д+Math.Max(1,Я/3),а-Я);ĳ[Ɋ]=Д;var Ǡ=new StringBuilder();Ǡ.AppendLine(ø+" - "+Ч+(а>Я?"  "+(Д+1)+"-"+Math.Min(а
,Д+Я)+"/"+а:""));for(int ǖ=0;ǖ<Ъ&&ǖ<Μ.Count;ǖ++)Ǡ.AppendLine(Μ[ǖ]);for(int ǖ=Ъ+Д;ǖ<Math.Min(Μ.Count,Ъ+Д+Я);ǖ++)Ǡ.
AppendLine(Μ[ǖ]);Щ.WriteText(Ǡ.ToString());}}static int Э(IMyTextSurface ɗ){var в=ɗ.MeasureStringInPixels(new StringBuilder("Xg"),
ɗ.Font,ɗ.FontSize);if(в.Y<1)return 15;float ʸ=ɗ.SurfaceSize.Y*(1-ɗ.TextPadding/50f);return Math.Max(3,(int)(ʸ/в.Y));}List
<string>Ь(){var г=new List<string>();var д=new List<string>();foreach(var ʈ in ù.Split('\n'))if(ʈ.Trim()!="")д.Add(ʈ.
Replace("WARNING: ",""));if(!Ĵ)д.Add("Up is assumed ("+û+
") - DHC PadClass=Up on a standard connector facing up, or DHC BaseUp=");if(ú.StartsWith("Estimated"))д.Add("Moving base without Remote Control - docking less precise");foreach(var ȑ in ǆ){if
(ȑ.ǃ){д.Add(ȑ.Ƨ+": LOST");continue;}if(ȑ.ƻ!=0)д.Add(ȑ.Ƨ+": "+Ɓ[ȑ.ƻ]+(ȑ.ƪ!=""?" - "+ȑ.ƪ:""));if(ȑ.Ǆ)д.Add(ȑ.Ƨ+
": dock conflict on "+ȑ.ƨ);if(ȑ.ƨ!=""&&Ͻ(ȑ.ƨ)<0)д.Add(ȑ.Ƨ+": asks for dock '"+ȑ.ƨ+"' - no dock by that name");if(ϻ(ȑ.Ƨ,ȑ))д.Add(ȑ.Ƨ+
": two drones use this name - give one a different DHC Name=");if(ȑ.ƿ>ȑ.ƾ&&µ-ȑ.ƴ<120)д.Add(ȑ.Ƨ+": hasn't confirmed "+(ȑ.ƫ=="LAUNCH"?"ATTACK":"RECALL")+" yet");}г.Add(д.Count==0?
"No issues":"ISSUES ("+д.Count+")");foreach(var ǖ in д)г.Add(" ! "+ǖ);г.Add("");г.Add("Up: "+û+"   Velocity: "+ú);var ж=е();for(int
ǖ=1;ǖ<ж.Count;ǖ++)г.Add(ж[ǖ]);foreach(var з in ı)г.Add("Pad type "+з.Key+": face "+ȫ[з.Value]+" (from "+Ĳ[з.Key]+")");var
ϒ=Ǔ.Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries);г.Add("Drone defaults: "+ϒ.Length+" line(s)");foreach(var ȹ
in ϒ)г.Add("   "+ȹ);г.Add("Script: "+Runtime.LastRunTimeMs.ToString("0.00")+" ms  "+Runtime.CurrentInstructionCount+"/"+
Runtime.MaxInstructionCount+" instr");г.Add("Recent:");for(int ǖ=Ǉ.Count-1;ǖ>=0&&ǖ>=Ǉ.Count-5;ǖ--)г.Add("   "+Ǉ[ǖ]);return г;}
List<string>Ы(){var и=new List<ǅ>(ǆ);и.Sort((Ȅ,Ȑ)=>{int й=Ȅ.ǃ?2:Ȅ.ƨ==""?1:0,к=Ȑ.ǃ?2:Ȑ.ƨ==""?1:0;if(й!=к)return й-к;return й
==0?Ȝ(Ȉ(Ȅ.ƨ),Ȉ(Ȑ.ƨ)):Ȝ(Ȉ(Ȅ.Ƨ),Ȉ(Ȑ.Ƨ));});var г=new List<string>();int л=0,Ж=0,ǃ=0;foreach(var Ǣ in и){if(Ǣ.ǃ)ǃ++;else if(Ǣ
.ƨ=="")Ж++;else л++;}г.Add("Docked crew "+л+"  Reserve "+Ж+"  Lost "+ǃ);г.Add(
"NAME       DOCK     STATUS          STATE      BATT");Vector3D ɸ=Me.GetPosition();foreach(var Ǣ in и){string м=Ǣ.ǃ?Ɓ[4]:Ɓ[Ǣ.ƻ];if(Ǣ.Ǆ)м="DOCK CONFLICT";string ς=Ǣ.Ʋ<0?"  -"
:(Ǣ.Ʋ*100).ToString("0").PadLeft(3)+"%";г.Add(н(Ǣ.Ƨ,10)+" "+н(Ǣ.ƨ!=""?Ǣ.ƨ:Ǣ.ǃ?"-":Ǣ.Ű!=""?"charge":"reserve",8)+" "+н(м,
15)+" "+н(Ǣ.ǃ?"":Ǣ.Ʃ,10)+" "+ς);double о=µ-Ǣ.Ƌ;if(Ǣ.Ű!="")г.Add("   "+(Ǣ.Ʒ>=0?"on ":"going to ")+Ǣ.Ű);if(!Ǣ.ǃ&&Ǣ.ƪ!=""&&Ǣ.
ƻ!=0)г.Add("   "+Ǣ.ƪ);if(!Ǣ.ǃ&&о>15)г.Add("   last heard "+п(о)+" ago");if((Ǣ.ǃ||Ǣ.ƻ==3)&&Ǣ.ǀ!=Vector3D.Zero){г.Add("   "
+(Vector3D.Distance(ɸ,Ǣ.ǀ)/1000).ToString("0.0")+" km  GPS:"+Ǣ.Ƨ+":"+Ǣ.ǀ.X.ToString("0")+":"+Ǣ.ǀ.Y.ToString("0")+":"+Ǣ.ǀ.
Z.ToString("0")+":");}}if(ǆ.Count==0)г.Add("(no drones heard yet)");return г;}string р(int ǖ)=>Ě[ǖ]==2?"?":Ȱ(ǖ)+(Ě[ǖ]==1?
"?":"");List<string>е(){var г=new List<string>();var θ=new List<int>();for(int ǖ=0;ǖ<č.Count;ǖ++)θ.Add(ǖ);θ.Sort((Ȅ,Ȑ)=>Ȝ(Ď
[Ȅ],Ď[Ȑ]));г.Add("Up: "+û);foreach(int ǖ in θ){if(č[ǖ].Closed)continue;string с=Ď[ǖ].StartsWith("charging")?"(charging)":
"free";foreach(var ȑ in ǆ)if(!ȑ.ǃ&&Ȉ(ȑ.ƨ!=""?ȑ.ƨ:ȑ.Ű)==Ď[ǖ]){с=ȑ.Ƨ+(ȑ.ƻ==3?"!":"");break;}г.Add(ď[ǖ]+"  "+с+"  "+č[ǖ].Status);
г.Add("   faces "+(Ě[ǖ]==2?"?":ȫ[ę[ǖ]])+" ("+đ[ǖ]+")"+(Ȱ(ǖ)!=""?"  "+Ȱ(ǖ)+"-pad":"")+"  "+(č[ǖ].Min==č[ǖ].Max?"connector"
:"pad block")+"  approach "+Ė[ǖ].ToString("0")+" m"+(Đ[ǖ]!=""?"  group "+Đ[ǖ]:""));}return г;}static string н(string ɗ,
int Ȗ){ɗ=ɗ??"";return ɗ.Length>=Ȗ?ɗ.Substring(0,Ȗ):ɗ.PadRight(Ȗ);}static string п(double ɗ)=>ɗ<120?ɗ.ToString("0")+" s":ɗ<
7200?(ɗ/60).ToString("0")+" min":(ɗ/3600).ToString("0.0")+" h";static string Ǭ(string Τ){if(Τ==null)return"";int ǖ=Τ.ToLower
().IndexOf("[drone defaults");return ǖ<0?Τ:Τ.Substring(0,ǖ);}static string έ(string Τ){if(Τ==null)return"";int ǖ=Τ.
ToLower().IndexOf("[drone defaults");if(ǖ<0)return"";int т=Τ.IndexOf('\n',ǖ);if(т<0)return"";string у=Τ.Substring(т+1);var Ǡ=
new StringBuilder();foreach(var Β in у.Replace("\r","").Split('\n')){if(Β.TrimStart().StartsWith("["))break;if(Β.Trim()!=""
)Ǡ.Append(Β.Trim()).Append('\n');}return Ǡ.ToString();}void ȃ(){if(Runtime.UpdateFrequency==UpdateFrequency.Update1&&++ì<
10){Echo(ö);return;}ì=0;var Ǡ=new StringBuilder();Ǡ.AppendLine("DHC Home v3.34");if(!Ċ&&!Ŕ){Ǡ.AppendLine(
"No role set. Add to this PB's Custom Data:");Ǡ.AppendLine(" Homebase:  DHC Homebase=<name>");Ǡ.AppendLine("            + DHC Connect=<dock> on each dock connector"
);Ǡ.AppendLine(" Drone:     DHC Homedest=<homebase name>");Ǡ.AppendLine("            DHC Connect=<dock>");}if(Ċ){Ǡ.
AppendLine("== HOMEBASE: "+ø+" ==");if(ņ)Ǡ.AppendLine("ATTACK LATCH ON - launching drones as they become ready (RECALL clears)");Ǡ
.AppendLine("Key: "+(T==""?"none":"set")+"   Velocity: "+ú);Ǡ.AppendLine("Docks: "+č.Count+"   Up: "+û+(Ĵ?"":
" - DHC PadClass=Up on a standard connector facing up"));for(int ǖ=0;ǖ<č.Count;ǖ++)if(!č[ǖ].Closed){string с="";foreach(var ȑ in ǆ)if(!ȑ.ǃ&&ȑ.ƨ!=""&&Ȉ(ȑ.ƨ)==Ď[ǖ]){с=" | "+ȑ.Ƨ
;break;}Ǡ.AppendLine(н(ď[ǖ],8)+" | "+н(č[ǖ].Status.ToString(),11)+" | "+н(р(ǖ),5)+" | "+н(č[ǖ].Min==č[ǖ].Max?"Connector":
"Pad",9)+" | "+Ė[ǖ].ToString("0")+" m"+(Đ[ǖ]!=""?" | group "+Đ[ǖ]:"")+с);}int л=0,Ж=0,ǃ=0,ф=0;foreach(var ȑ in ǆ){if(ȑ.ǃ)ǃ++;
else{if(ȑ.ƨ=="")Ж++;else л++;if(ȑ.ƻ!=0)ф++;}}Ǡ.AppendLine("Roster: "+л+" docked crew, "+Ж+" reserve, "+ǃ+" lost"+(ф>0?", "+ф
+" not ready/damaged":""));Ǡ.AppendLine("Status screens: "+Ǖ.Count+(Ǖ.Count==0?" (DHC Display=Roster / Diag on an LCD)":
""));if(ù!="")Ǡ.Append(ù);}if(Ŕ){Ǡ.AppendLine("== DRONE "+(Ă!=""?Ă+" ":"")+"-> "+ü+" / "+(ý==""?"(no dock set)":ý)+" ==");
Ǡ.AppendLine("PREFLIGHT: "+Ɓ[ô]);foreach(var Ȳ in ē)Ǡ.AppendLine("  "+Ȳ);foreach(var Ȳ in Ĕ)Ǡ.AppendLine("  WARN: "+Ȳ);if
(ô!=0&&ĕ.Count>0)Ǡ.AppendLine("  OK: "+string.Join("  ",ĕ));Ǡ.AppendLine("State: "+(ȏ()&&ű==St.Idle?"Reserve (idle)":ű.
ToString())+(ȏ()&&Ű!=""?" - charger "+Ű:""));double ƌ=µ-Î;Ǡ.AppendLine("Homebase: "+(Ť?"KEY MISMATCH":Ţ?"signal "+ƌ.ToString(
"0.0")+"s ago":"no signal")+(Ţ&&!ţ&&!ȏ()?"   DOCK NOT FOUND":""));if(!ȏ())Ǡ.AppendLine("Docked orientation: "+(ʄ()?"learned":
"NOT learned - dock here once"));if(ű==St.LaunchWait)Ǡ.AppendLine("Launch slot "+(ï+1)+" of "+ð+" - releasing in "+Math.Max(0,Ô-µ).ToString("0.0")+
" s");if(Ǹ()||ǹ()){if(ß>=0)Ǡ.AppendLine((ǹ()?"Out from dock: ":"Distance to dock: ")+ß.ToString("0.0")+" m");if(Ǹ())Ǡ.
AppendLine("Off-lane: "+à.ToString("0.00")+" m");if(ʩ!="")Ǡ.AppendLine("Route: "+ʩ);Ǡ.AppendLine("Angle error: "+MathHelper.
ToDegrees(Þ).ToString("0.0")+" deg");if(Ǹ())Ǡ.AppendLine("Retries: "+ñ+"/"+Q);}if(ô==0){Ǡ.AppendLine("Thrusters: "+Ř.Count+
"  Gyros: "+Ś.Count+"  AI blocks: "+Ŝ.Count);Ǡ.AppendLine("Connector: "+(ŗ==null?"-":ŗ.CustomName+" ("+ŗ.Status+")"));}if(Ë>0)Ǡ.
AppendLine("Leash: "+(Ë/1000).ToString("0.0")+" km");if(Ŭ.Count>0)Ǡ.AppendLine("Asteroids known: "+Ŭ.Count);if(ƀ.Count>0&&(ű==St.
Abort||W.StartsWith("FAILED")||W.StartsWith("ABORT")||(Ǹ()&&ñ>0))){Ǡ.AppendLine("Trace (last flight home):");foreach(var Ȯ in
ƀ)Ǡ.AppendLine(" "+Ȯ);}}if(ª!="")Ǡ.AppendLine(ª);if(W!="")Ǡ.AppendLine("Last: "+W);string ɗ=Ǡ.ToString();ö=ɗ;Echo(ɗ);if(Ŕ
&&Ź.Count>0)foreach(var Щ in Ź){Щ.ContentType=VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;Щ.WriteText(ɗ);}else{var
Щ=Me.GetSurface(0);Щ.ContentType=VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;Щ.WriteText(ɗ);}if(Ċ&&µ-ǋ>=1){ǋ=µ;б(
);}}void ч(out Vector3D ƃ,out Vector3D ƅ,out Vector3D Ɔ,out Vector3D Ƈ){var ɫ=Č.CubeGrid;MatrixD Ȳ=ɫ.WorldMatrix;Vector3I
х=ɫ.Min,ц=ɫ.Max;ƃ=(ɫ.GridIntegerToWorld(х)+ɫ.GridIntegerToWorld(ц))*0.5;ƅ=Ȳ.Right*((ц.X-х.X+1)*ɫ.GridSize/2);Ɔ=Ȳ.Up*((ц.Y
-х.Y+1)*ɫ.GridSize/2);Ƈ=Ȳ.Backward*((ц.Z-х.Z+1)*ɫ.GridSize/2);}double ш(){bool Е=Ţ&&Vector3D.Distance(Č.GetPosition(),ġ)-
Ï<ƛ;if(!Е)ƙ=-1;else if(ƙ<0)ƙ=µ;return ƙ<0?0:µ-ƙ;}void ȁ(){if(!Ɛ||Č==null||Č.Closed||Ō||ǟ()||µ-Ɵ<0.5)return;Ɵ=µ;Vector3D ƃ
,ƅ,Ɔ,Ƈ;ч(out ƃ,out ƅ,out Ɔ,out Ƈ);bool Ɗ=ű==St.PreDock||ű==St.Align||ű==St.Creep;IGC.SendBroadcastMessage(H,new MyTuple<
MyTuple<long,string,int,bool,double>,MyTuple<Vector3D,Vector3D,Vector3D>,MyTuple<Vector3D,Vector3D,Vector3D>>(new MyTuple<long,
string,int,bool,double>(Me.EntityId,T,Ɩ,Ɗ,ш()),new MyTuple<Vector3D,Vector3D,Vector3D>(ƃ,Č.GetShipVelocities().LinearVelocity,
ƣ),new MyTuple<Vector3D,Vector3D,Vector3D>(ƅ,Ɔ,Ƈ)));}void Κ(object щ){if(!(щ is MyTuple<MyTuple<long,string,int,bool,
double>,MyTuple<Vector3D,Vector3D,Vector3D>,MyTuple<Vector3D,Vector3D,Vector3D>>))return;var ȹ=(MyTuple<MyTuple<long,string,
int,bool,double>,MyTuple<Vector3D,Vector3D,Vector3D>,MyTuple<Vector3D,Vector3D,Vector3D>>)щ;if(ȹ.Item1.Item2!=T)return;ƍ ʊ=
null;foreach(var ъ in Ǝ)if(ъ.Ƃ==ȹ.Item1.Item1){ʊ=ъ;break;}if(ʊ==null){ʊ=new ƍ();ʊ.Ƃ=ȹ.Item1.Item1;Ǝ.Add(ʊ);}ʊ.Ɖ=ȹ.Item1.
Item3;ʊ.Ɗ=ȹ.Item1.Item4;ʊ.ƌ=ȹ.Item1.Item5;ʊ.ƃ=ȹ.Item2.Item1;ʊ.Ƅ=ȹ.Item2.Item2;ʊ.ƈ=ȹ.Item2.Item3;ʊ.ƅ=ȹ.Item3.Item1;ʊ.Ɔ=ȹ.Item3
.Item2;ʊ.Ƈ=ȹ.Item3.Item3;ʊ.Ƌ=µ;}void ы(out Vector3D ɋ,out Vector3D ȧ,out Vector3D ȑ){Vector3D ɫ=Č.GetNaturalGravity()+Č.
GetArtificialGravity();ɋ=ɫ.LengthSquared()>0.25?-Vector3D.Normalize(ɫ):ũ.Up;ȧ=ũ.Forward-ɋ*Vector3D.Dot(ũ.Forward,ɋ);if(ȧ.LengthSquared()<0.1
)ȧ=ũ.Right-ɋ*Vector3D.Dot(ũ.Right,ɋ);ȧ=Vector3D.Normalize(ȧ);ȑ=Vector3D.Cross(ȧ,ɋ);}static double ь(Vector3D ƅ,Vector3D Ɔ
,Vector3D Ƈ,Vector3D Ȗ)=>Math.Abs(Vector3D.Dot(ƅ,Ȗ))+Math.Abs(Vector3D.Dot(Ɔ,Ȗ))+Math.Abs(Vector3D.Dot(Ƈ,Ȗ));static bool
ѐ(Vector3D г,Vector3D ƈ,Vector3D ʸ){double э=0,ю=1;if(!я(г.X,ƈ.X,ʸ.X,ref э,ref ю)||!я(г.Y,ƈ.Y,ʸ.Y,ref э,ref ю)||!я(г.Z,ƈ.
Z,ʸ.Z,ref э,ref ю))return false;if(Math.Abs(г.X)<ʸ.X&&Math.Abs(г.Y)<ʸ.Y&&Math.Abs(г.Z)<ʸ.Z)return Vector3D.Dot(ƈ,г)<0;
return true;}static bool я(double г,double ȹ,double ʸ,ref double э,ref double ю){if(Math.Abs(ȹ)<1e-9)return Math.Abs(г)<ʸ;
double Ȅ=(-ʸ-г)/ȹ,Ȑ=(ʸ-г)/ȹ;э=Math.Max(э,Math.Min(Ȅ,Ȑ));ю=Math.Min(ю,Math.Max(Ȅ,Ȑ));return э<=ю;}static Vector3D ё(Vector3D Ƅ,
Vector3D ȑ,Vector3D ɋ,Vector3D ȧ)=>new Vector3D(Vector3D.Dot(Ƅ,ȑ),Vector3D.Dot(Ƅ,ɋ),Vector3D.Dot(Ƅ,ȧ));bool ʳ(Vector3D ʔ,
Vector3D ˣ){if(!Ɛ)return false;Vector3D ɋ,ȧ,ȑ,ƃ,ƅ,Ɔ,Ƈ;ы(out ɋ,out ȧ,out ȑ);ч(out ƃ,out ƅ,out Ɔ,out Ƈ);Vector3D ђ=new Vector3D(ь(
ƅ,Ɔ,Ƈ,ȑ),ь(ƅ,Ɔ,Ƈ,ɋ),ь(ƅ,Ɔ,Ƈ,ȧ));foreach(var ʊ in Ǝ){if(µ-ʊ.Ƌ>3)continue;Vector3D ʸ=ђ+new Vector3D(ь(ʊ.ƅ,ʊ.Ɔ,ʊ.Ƈ,ȑ),ь(ʊ.ƅ,
ʊ.Ɔ,ʊ.Ƈ,ɋ),ь(ʊ.ƅ,ʊ.Ɔ,ʊ.Ƈ,ȧ));if(ѐ(ё(ƃ-ʊ.ƃ-ʊ.Ƅ*(µ-ʊ.Ƌ),ȑ,ɋ,ȧ),ё(ˣ-ʔ,ȑ,ɋ,ȧ),ʸ))return true;}return false;}void ͳ(ref
Vector3D Ƭ,ref double ͱ,Vector3D ʔ,Vector3D ʏ,Vector3D Ͱ){for(int ǖ=Ǝ.Count-1;ǖ>=0;ǖ--)if(µ-Ǝ[ǖ].Ƌ>3)Ǝ.RemoveAt(ǖ);Vector3D ѓ=Ţ?
ũ.Translation:Vector3D.Zero;if(µ-Ơ>=1){Ơ=µ;if(ƥ.Count==0||Vector3D.Distance(ƥ[ƥ.Count-1],ʔ-ѓ)>2)ƥ.Add(ʔ-ѓ);if(ƥ.Count>15)
ƥ.RemoveAt(0);}Vector3D ˣ=Ƭ-ʔ;double ȹ=ˣ.Length();if(!Ɛ||ͱ<=0||ȹ<0.3){Ƙ=0;return;}if(Ǝ.Count==0&&µ>=ƚ){Ƙ=0;return;}
Vector3D ɋ,ȧ,ȑ,ƃ,ƅ,Ɔ,Ƈ;ы(out ɋ,out ȧ,out ȑ);ч(out ƃ,out ƅ,out Ɔ,out Ƈ);Vector3D ђ=new Vector3D(ь(ƅ,Ɔ,Ƈ,ȑ)+J,ь(ƅ,Ɔ,Ƈ,ɋ)+J,ь(ƅ,Ɔ,Ƈ
,ȧ));ђ.Z+=J;if(µ<ƚ){Ƭ=Ƣ+ѓ;ͱ=Math.Min(ͱ,5);foreach(var ʊ in Ǝ){Vector3D є=ђ+new Vector3D(ь(ʊ.ƅ,ʊ.Ɔ,ʊ.Ƈ,ȑ),ь(ʊ.ƅ,ʊ.Ɔ,ʊ.Ƈ,ɋ)
,ь(ʊ.ƅ,ʊ.Ɔ,ʊ.Ƈ,ȧ));if(ѐ(ё(ƃ-ʊ.ƃ-ʊ.Ƅ*(µ-ʊ.Ƌ),ȑ,ɋ,ȧ),ё(Ƭ-ʔ,ȑ,ɋ,ȧ),є)){Ƭ=ʔ;ͱ=0;break;}}ƣ=ͱ<=0?Vector3D.Zero:Ƭ-ʔ;ª=
"Backed off - trying again in "+(ƚ-µ).ToString("0")+" s";Ø-=ơ;Ý=0;Ú=0;Ƒ=true;return;}double ɗ=Math.Max((ʏ-Ͱ).Length(),Math.Min(ͱ,Math.Sqrt(2*ã*ȹ)*0.8))
;double ѕ=Math.Min(ȹ,ɗ*ɗ/(2*ã)+4);ƣ=ˣ/ȹ*ѕ;Vector3D ƈ=ё(ƣ,ȑ,ɋ,ȧ);double і=ɗ/ã+1;bool Ɗ=ű==St.PreDock||ű==St.Align||ű==St.
Creep;ƍ ї=null,ј=null;Vector3D ʙ=Vector3D.Zero,ʸ=Vector3D.Zero;foreach(var ʊ in Ǝ){Vector3D Ȧ=ʊ.ƃ+ʊ.Ƅ*(µ-ʊ.Ƌ);Vector3D г=ё(ƃ-
Ȧ,ȑ,ɋ,ȧ);Vector3D є=ђ+new Vector3D(ь(ʊ.ƅ,ʊ.Ɔ,ʊ.Ƈ,ȑ),ь(ʊ.ƅ,ʊ.Ɔ,ʊ.Ƈ,ɋ),ь(ʊ.ƅ,ʊ.Ɔ,ʊ.Ƈ,ȧ));bool љ=ѐ(г,ƈ-ё(ʊ.Ƅ-Ͱ,ȑ,ɋ,ȧ)*і,є);
if(ʊ.Ƃ==Ƙ&&(љ||(Math.Abs(г.X)<є.X&&Math.Abs(г.Z)<є.Z))){ј=ʊ;ʙ=г;ʸ=є;}if(!љ)continue;ї=ʊ;bool њ=ѐ(-г,ё(ʊ.ƈ-(ʏ-Ͱ)*і,ȑ,ɋ,ȧ),є
);if(ј==null&&!Ɗ&&(њ||ʊ.Ɗ||ƞ>15)){ј=ʊ;ʙ=г;ʸ=є;Ƙ=ʊ.Ƃ;Ɲ=0;bool ћ=Ɩ<ʊ.Ɖ||(Ɩ==ʊ.Ɖ&&Me.EntityId<ʊ.Ƃ);bool ɬ=ʊ.Ɗ||ћ;double ќ=ʸ.
Y+0.5;double ɷ=ʊ.Ɗ?Vector3D.Dot(Ȧ-ѓ,ɋ):Vector3D.Dot((ƃ+Ȧ)*0.5-ѓ,ɋ);double ʥ=ʊ.Ɗ?ќ:ќ/2;Ɯ=ɷ+(ɬ?ʥ:-ʥ)+Vector3D.Dot(ʔ-ƃ,ɋ);}}
ƍ ѝ=ј??ї;if(ѝ!=null&&!Ɗ&&!Ɠ&&ƞ>20){double ƌ=ш();bool ў=!(Ɩ<ѝ.Ɖ||(Ɩ==ѝ.Ɖ&&Me.EntityId<ѝ.Ƃ));if(ƌ<ѝ.ƌ-1||(ƌ<ѝ.ƌ+1&&ў)){
double џ=3*Math.Max(ђ.X,Math.Max(ђ.Y,ђ.Z));Ƣ=ʔ-ˣ/ȹ*џ-ѓ;for(int ǖ=ƥ.Count-1;ǖ>=0;ǖ--)if(Vector3D.Distance(ƥ[ǖ]+ѓ,ʔ)>=џ){Ƣ=ƥ[ǖ]+
ѓ-ʔ;Ƣ=ʔ+Vector3D.Normalize(Ƣ)*џ-ѓ;break;}ƚ=µ+65;Ɠ=true;ƞ=0;Ƙ=0;Ƭ=ʔ;ͱ=0;ƣ=Vector3D.Zero;Ѡ();return;}}if(ј!=null){Ɲ+=ơ;
double ѡ=Vector3D.Dot(ʔ-ѓ,ɋ);Vector3D ʾ=Ƭ+ɋ*(Ɯ-Vector3D.Dot(Ƭ-ѓ,ɋ));bool Ѣ=Math.Abs(ʙ.Y)>=ʸ.Y;if(!Ѣ&&Ɲ>3){double ѣ=Vector3D.
Dot(ј.ƃ+ј.Ƅ*(µ-ј.Ƌ)-ѓ,ɋ)+Vector3D.Dot(ʔ-ƃ,ɋ);Ɯ=ѣ+(Ɯ>=ѣ?1:-1)*(ʸ.Y+0.5);}bool Ѥ=Ɯ<ѡ&&ƕ&&Ɯ<Vector3D.Dot(Ƥ-ѓ,ɋ)+ђ.Y+2;if(!Ѣ&&(
Ѥ||Ɲ>8)){Vector3D ѥ=ʔ-ˣ/ȹ*(ʸ.X+ʸ.Z);Vector3D Ȧ=ј.ƃ+ј.Ƅ*(µ-ј.Ƌ);for(int ǖ=ƥ.Count-1;ǖ>=0;ǖ--){ѥ=ƥ[ǖ]+ѓ;if(!ѐ(ё(ѥ+(ƃ-ʔ)-Ȧ,ȑ
,ɋ,ȧ),ё(ј.ƈ,ȑ,ɋ,ȧ),ʸ)&&Vector3D.Distance(ѥ,ʔ)>3)break;}Ƭ=ѥ;ª="Drone in the way - backing up";}else if(!Ѣ){Ƭ=ʔ+ɋ*(Ɯ-ѡ);ª=
"Drone ahead - moving "+(Ɯ>ѡ?"up":"down");}else{Ƭ=ʾ;ª="Passing a drone";}ͱ=Math.Min(ͱ,10);Ѡ();Vector3D ά=Ƭ-ʔ;foreach(var ʊ in Ǝ){if(ʊ==ј)
continue;Vector3D є=ђ+new Vector3D(ь(ʊ.ƅ,ʊ.Ɔ,ʊ.Ƈ,ȑ),ь(ʊ.ƅ,ʊ.Ɔ,ʊ.Ƈ,ɋ),ь(ʊ.ƅ,ʊ.Ɔ,ʊ.Ƈ,ȧ));if(ѐ(ё(ƃ-ʊ.ƃ-ʊ.Ƅ*(µ-ʊ.Ƌ),ȑ,ɋ,ȧ),ё(ά,ȑ,ɋ,ȧ
),є)){Ƭ=ʔ;ͱ=0;break;}}double т=(Ƭ-ʔ).Length();ƣ=ͱ<=0||т<0.01?Vector3D.Zero:(Ƭ-ʔ)*(Math.Min(т,ѕ)/т);return;}Ƙ=0;if(ї==null
)return;Ƭ=ʔ;ͱ=0;ƣ=Vector3D.Zero;ª="Drone ahead - waiting";Ѡ();}void Ѡ(){Ƒ=true;Ø-=ơ;Ý=0;Ú=0;ƞ+=ơ;if(ƞ<(Ɠ?20:100))return;ƞ
=0;Ƙ=0;ƒ=true;}static string ǫ(string щ,string Ƨ){if(string.IsNullOrEmpty(щ))return"";string Ζ=("dh"+Ƨ).Replace(" ","").
ToLower();foreach(var Ϡ in щ.Split('\n')){int ϡ=Ϡ.IndexOf('=');if(ϡ<0)continue;if(Ϡ.Substring(0,ϡ).Replace(" ","").ToLower()==Ζ
)return Ϡ.Substring(ϡ+1).Trim();}return"";}static double Ω(string щ,string Ƨ,double Ѧ,double ѧ,double ɽ){double Ƅ;if(!
double.TryParse(ǫ(щ,Ƨ),out Ƅ))return Ѧ;return Math.Max(ѧ,Math.Min(ɽ,Ƅ));}static bool Ϊ(string щ,string Ƨ,bool Ѧ){string Ƅ=ǫ(щ,
Ƨ).ToLower();if(Ƅ=="")return Ѧ;return Ƅ=="true"||Ƅ=="yes"||Ƅ=="1"||Ƅ=="on";}static string Ȉ(string ɗ)=>(ɗ??"").Replace(
" ","").ToLower().Trim();static int Ȝ(string Ȅ,string Ȑ){int ǖ=0,ɚ=0;while(ǖ<Ȅ.Length&&ɚ<Ȑ.Length){if(char.IsDigit(Ȅ[ǖ])&&
char.IsDigit(Ȑ[ɚ])){int Ѩ=ǖ,ѩ=ɚ;while(ǖ<Ȅ.Length&&char.IsDigit(Ȅ[ǖ]))ǖ++;while(ɚ<Ȑ.Length&&char.IsDigit(Ȑ[ɚ]))ɚ++;string Ѫ=Ȅ
.Substring(Ѩ,ǖ-Ѩ).TrimStart('0'),ѫ=Ȑ.Substring(ѩ,ɚ-ѩ).TrimStart('0');if(Ѫ.Length!=ѫ.Length)return Ѫ.Length-ѫ.Length;int ƃ
=string.CompareOrdinal(Ѫ,ѫ);if(ƃ!=0)return ƃ;}else{if(Ȅ[ǖ]!=Ȑ[ɚ])return Ȅ[ǖ]-Ȑ[ɚ];ǖ++;ɚ++;}}return(Ȅ.Length-ǖ)-(Ȑ.Length-
ɚ);}static string ǡ(Vector3D Ƅ)=>Ƅ.X.ToString("R")+","+Ƅ.Y.ToString("R")+","+Ƅ.Z.ToString("R");static bool Ξ(string ɗ,out
Vector3D Ƅ){Ƅ=Vector3D.Zero;var ʊ=ɗ.Split(',');double ɍ,Ɏ,П;if(ʊ.Length!=3||!double.TryParse(ʊ[0],out ɍ)||!double.TryParse(ʊ[1],
out Ɏ)||!double.TryParse(ʊ[2],out П))return false;Ƅ=new Vector3D(ɍ,Ɏ,П);return true;}
