// DHC Home v3.35 (test build - full commented source: DHC_Home.cs)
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
List<ǅ>();List<string>Ǉ=new List<string>();long ǈ=0,ǉ=0;double Ǌ=-99,ǋ=600,ǌ=-99,Ǎ=50,ǎ=25,Ǐ=20,ǐ=60,Ǒ=40;string ǒ=
"Drone-##",Ǔ="Dock-##",ǔ="",Ǖ="",ǖ="";List<IMyTerminalBlock>Ǘ=new List<IMyTerminalBlock>();List<IMyRadioAntenna>ǘ=new List<
IMyRadioAntenna>();float Ǚ=0,ǚ=0;bool Ǜ=false;const double ǜ=0.10,ǝ=1000;public
 Program
(){for(int Ǟ=0;Ǟ<6;Ǟ++)ř[Ǟ]=new List<IMyThrust>();ŕ=IGC.RegisterBroadcastListener(A);Ŗ=IGC.RegisterBroadcastListener(B);ų
=IGC.RegisterBroadcastListener(C);Ə=IGC.RegisterBroadcastListener(H);ǟ();Ǡ(true);ǡ();Ǣ(true);if(Ŕ)Ō=ǣ();if(Ċ)Ǥ();ǥ();Ǧ(ǧ(
)?St.Docked:St.Idle);}void
 Save
(){var Ǩ=new StringBuilder();Ǩ.Append(Ů?"DH3|"+þ+"|"+ǩ(ĥ)+"|"+ǩ(Ħ)+"|"+(ĺ?"1":"0")+"|"+ǩ(ħ)+"|"+ǩ(Ĩ)+"|"+ǩ(ĩ)+"|"+Ŧ:"-");
Ǩ.Append("\nS|"+ŧ+"|"+(ō?"1":"0")+"|"+Ą.Replace("|","")+"|"+(Ŀ?"1":"0")+"|"+(ŷ?"1":"0"));Ǩ.Append("\nO|"+ǈ);foreach(var Ǫ
in ǆ)Ǩ.Append("\nR|"+Ǫ.Ƃ+"|"+Ǫ.Ƨ.Replace("|","")+"|"+Ǫ.ƨ.Replace("|","")+"|"+(Ǫ.ǂ?"1":"0")+"|"+(Ǫ.ǃ?"1":"0")+"|"+Ǫ.Ű.
Replace("|","")+"|"+Ǫ.Ɖ+"|"+Ǫ.Ʀ.Replace("|",""));if(ǉ!=0)Ǩ.Append("\nA|"+ǉ+"|"+Ǚ.ToString("0")+"|"+ǚ.ToString("0"));Storage=Ǩ.
ToString();}void
 Main
(string ǫ,UpdateType Ǭ){double ǭ=Runtime.TimeSinceLastRun.TotalSeconds;µ+=ǭ;Ø+=ǭ;º+=ǭ;ª="";ƣ=Vector3D.Zero;Ƒ=false;ơ=ǭ;ƕ=
false;Ǯ();if(!string.IsNullOrWhiteSpace(ǫ))ǯ(ǫ.Trim());if(º>=5){º=0;Ǡ(false);ǡ();if(Ċ)Ǥ();if(Ŕ){Ō=ǣ();if(ű==St.Idle||ű==St.
Docked)Ǣ(false);if(ǰ()&&!Ō&&Ĉ!=""&&!ő){Ǳ("Homedest",Ĉ);ŷ=true;Save();ŧ=0;Ǡ(false);W="Joined homebase "+ü;}if(ő)W=
"Two homebases named "+Ĉ+" - not joining";Ĉ="";è=double.MaxValue;ő=false;if(Ă!=""&&!Ō)ǲ(Ą,Ă);if(!Ō&&ǳ(Ǵ(Me.CustomData),"Connector Type")==""&&
ǵ()!="")Ǳ("Connector Type",ǵ());ǥ();}}double Ƕ=Me.CubeGrid.IsStatic?1.0:0.15;if(Ċ&&µ-Á>=Ƕ){Á=µ;Ƿ();}if(Ċ&&ĵ)Ǹ();if(Ċ&&µ-Ǌ
>=2){Ǌ=µ;ǹ();Ǻ();ǻ();Ǽ();if(ņ)ǽ();Ǿ();}if(Ŕ)ǿ();if(Ŕ&&µ-ç>=3)Ȁ();if(Ŕ&&Œ&&(ȁ()||Ȃ()))ȃ("NONFUNCTIONAL: "+(ē.Count>0?ē[0]:
"?"));if(Ŕ){if(ű==St.Idle||ű==St.Docked)Ȅ();else if(ű==St.LaunchWait){if(!ǧ()){if(Č!=null&&!Č.Closed)Č.DampenersOverride=
true;W="Launch wait cancelled - undocked by hand, dampeners ON";Ǧ(St.Idle);}else if(µ>=Ô)ȅ();}else if(ű==St.LaunchOut||ű==St
.LaunchHold)Ȇ(ǭ);else if(ű==St.Parking)ȇ();else Ȉ(ǭ);if(ƒ){ƒ=false;if(Ȃ())ȃ("Another drone stayed in the way");else if(ȁ(
)&&ű!=St.Abort){ȉ("Another drone stayed in the way");Ɣ=true;}}if(!Ƒ)ƞ=Math.Max(0,ƞ-ǭ);Ȋ();}else if(ű!=St.Idle&&ű!=St.
Docked)ȋ("Drone role removed from Custom Data");Ȍ();}void ǯ(string ȍ){var Ȏ=ȍ.Split(new[]{' '},2,StringSplitOptions.
RemoveEmptyEntries);string ƫ=Ȏ[0].ToUpper();switch(ƫ){case"LAUNCH":if(!Ŕ){W="Set DHC Homedest= and DHC Connect= first";return;}ȏ();break;
case"HOME":if(!Ŕ){W="Set DHC Homedest= and DHC Connect= first";return;}Ȑ("Manual HOME");break;case"ATTACK":if(Ċ){if(Ȏ.Length
<=1||ȑ(Ȏ[1])=="all"){if(!ņ)Ȓ("Attack latch ON");ņ=true;}ȓ("LAUNCH",Ȏ.Length>1?Ȏ[1]:"");}else if(Ŕ)ȏ();break;case"MOVE":{if
(!Ċ){W="This PB is not a homebase (set DHC Homebase=)";return;}var Ȕ=(Ȏ.Length>1?Ȏ[1]:"").Split(new[]{' '},
StringSplitOptions.RemoveEmptyEntries);if(Ȕ.Length<2){W="Usage: MOVE <drone> <dock>";return;}var Ȗ=ȕ(Ȕ[0]);if(Ȗ==null||!Ȗ.ǂ){W=
"MOVE: no auto drone named '"+Ȕ[0]+"'";return;}string ƪ=ȗ(Ȗ,Ȕ[1]);W=ƪ==""?"MOVE "+Ȗ.Ƨ+" -> "+Ȗ.ƨ:"MOVE refused: "+ƪ;break;}case"RELEASE":case"FORGET"
:{if(!Ċ){W="This PB is not a homebase (set DHC Homebase=)";return;}var Ǫ=Ȏ.Length>1?ȕ(Ȏ[1]):null;if(Ǫ==null){W=ƫ+
": no drone or dock named '"+(Ȏ.Length>1?Ȏ[1]:"")+"'";return;}if(ƫ=="FORGET"){ǆ.Remove(Ǫ);Ȓ(Ǫ.Ƨ+" removed from roster");}else{Ȓ(Ǫ.Ƨ+
" released by hand"+(Ǫ.ƨ!=""?" - "+Ǫ.ƨ+" free":""));Ǫ.ǃ=true;if(Ǫ.ǂ)Ǫ.ƨ="";}W=ƫ+" "+Ǫ.Ƨ;break;}case"STOP":Ļ=false;if(Ș())Ŏ=false;ȋ(
"Stopped - full control returned");å=µ+3;foreach(var ș in Ŝ)if(!ș.Closed)ș.Enabled=false;{var Ț=Č as IMyRemoteControl;if(Ț!=null)Ț.SetAutoPilotEnabled(
false);}W+=" ("+Ś.Count+" gyros, "+Ř.Count+" thrusters released, AI off)";break;case"RELEARN":Ů=false;ĺ=false;Ŧ=0;Ŀ=false;W=
"Docked orientation forgotten - will point the connector at the dock and re-learn when docked";break;case"STRIPNAME":{if(Ȏ.Length<2){W="Usage: STRIPNAME <name>   e.g. STRIPNAME Drone-03";return;}int ț=ă.IndexOf(
"<block>");string Ȝ=ă.Substring(0,ț).Replace("<drone>",Ȏ[1].Trim());string ȝ=ă.Substring(ț+7).Replace("<drone>",Ȏ[1].Trim());var
Ȟ=new List<IMyTerminalBlock>();GridTerminalSystem.GetBlocksOfType(Ȟ,ș=>ș.IsSameConstructAs(Me));int ȟ=0;foreach(var ș in
Ȟ){string ȡ=Ƞ(ș.CustomName,Ȝ,ȝ);if(ȡ!=null&&ȡ!=""){ș.CustomName=ȡ;ȟ++;}}W="STRIPNAME: "+ȟ+
" block names cleaned (rename the grid in the Info tab by hand)";break;}case"RESCAN":Ǣ(true);ǡ();W="Blocks rescanned";break;case"RELOAD":Ǡ(false);ǡ();W="Config reloaded";break;case
"RECALL":if(!Ċ){W="This PB is not a homebase (set DHC Homebase=)";return;}if(Ȏ.Length<=1||ȑ(Ȏ[1])=="all"){if(ņ)Ȓ(
"Attack latch OFF");ņ=false;}ȓ("HOME",Ȏ.Length>1?Ȏ[1]:"");break;default:W="Unknown argument: "+ȍ;break;}}void ǡ(){ù="";č.Clear();Ď.Clear()
;ď.Clear();Ė.Clear();Đ.Clear();ę.Clear();đ.Clear();Ě.Clear();if(!Ċ)return;var Ȣ=new List<IMyShipController>();
GridTerminalSystem.GetBlocksOfType(Ȣ,ș=>ș.IsSameConstructAs(Me)&&ș.IsFunctional);ċ=null;foreach(var ƃ in Ȣ)if(ƃ is IMyRemoteControl){ċ=ƃ;
break;}if(ċ==null&&Ȣ.Count>0)ċ=Ȣ[0];var ȣ=new List<IMyShipConnector>();GridTerminalSystem.GetBlocksOfType(ȣ,ș=>ș.
IsSameConstructAs(Me));Ȥ(ȣ);ȣ.Sort((ȍ,ș)=>ȥ(ȑ(ǳ(ȍ.CustomData,"Connect")),ȑ(ǳ(ș.CustomData,"Connect"))));foreach(var ƃ in ȣ){string Ȧ=ǳ(ƃ.
CustomData,"Connect");if(Ȧ=="")continue;string ȟ=ȑ(Ȧ);if(Ď.Contains(ȟ)){ù+="WARNING: duplicate dock '"+Ȧ+"' on "+ƃ.CustomName+"\n"
;continue;}double ȧ;if(!double.TryParse(ǳ(ƃ.CustomData,"Approach"),out ȧ)||ȧ<5)ȧ=50;č.Add(ƃ);Ď.Add(ȟ);ď.Add(Ȧ);Ė.Add(ȧ);Đ
.Add(ȑ(ǳ(ƃ.CustomData,"Group")));int ȩ=Ȩ(ǳ(ƃ.CustomData,"Face"));if(ǳ(ƃ.CustomData,"FaceLearned")!="")Ȫ(ƃ,"FaceLearned");
int ȫ=Ȩ(ǳ(ƃ.CustomData,"FaceDocked"));Ě.Add(0);if(ȩ>=0){ę.Add(ȩ);đ.Add("set");}else if(ȫ>=0){ę.Add(ȫ);đ.Add("learned");}
else{ę.Add(0);đ.Add("default");}}if(č.Count==0)ù+="No connectors with 'DHC Connect=<name>' in their Custom Data\n";ĵ=true;ı.
Clear();Ĳ.Clear();for(int Ǟ=0;Ǟ<č.Count;Ǟ++){string Ʃ=č[Ǟ].BlockDefinition.SubtypeId;if((đ[Ǟ]=="set"||đ[Ǟ]=="learned")&&!ı.
ContainsKey(Ʃ)){ı[Ʃ]=ę[Ǟ];Ĳ[Ʃ]=ď[Ǟ];}}for(int Ǟ=0;Ǟ<č.Count;Ǟ++){if(đ[Ǟ]!="default")continue;string Ʃ=č[Ǟ].BlockDefinition.
SubtypeId;int Ȭ;if(!ı.TryGetValue(Ʃ,out Ȭ))continue;ę[Ǟ]=Ȭ;đ[Ǟ]="learned via "+Ĳ[Ʃ];Ě[Ǟ]=0;}ě=Me.WorldMatrix.Up;û=
"PB up (assumed)";bool ȭ=false;int Ȯ=Ȩ(ǳ(Ǵ(Me.CustomData),"BaseUp"));if(Ȯ>=0){ě=Me.WorldMatrix.GetDirectionVector((Base6Directions.
Direction)Ȯ);û="DHC BaseUp";ȭ=true;}foreach(var ƃ in ȣ){if(ȭ)break;string ȯ=ȑ(ǳ(ƃ.CustomData,"PadClass"));if(ȯ!="up"&&ȯ!="down")
continue;int Ǟ=č.IndexOf(ƃ),Ȱ;if(Ǟ>=0){if(Ě[Ǟ]!=0||(đ[Ǟ]=="default"&&ƃ.Min!=ƃ.Max))continue;Ȱ=ę[Ǟ];}else if(ƃ.Min==ƃ.Max){Ȱ=Ȩ(ǳ(
ƃ.CustomData,"Face"));if(Ȱ<0)Ȱ=0;}else continue;Vector3D Ƅ=ƃ.WorldMatrix.GetDirectionVector((Base6Directions.Direction)Ȱ)
;ě=ȯ=="up"?Ƅ:-Ƅ;û="set by "+(Ǟ>=0?ď[Ǟ]:ƃ.CustomName);ȭ=true;}if(!ȭ&&!Me.CubeGrid.IsStatic&&ċ!=null&&!ċ.Closed){ě=ċ.
WorldMatrix.Up;û=ċ.CustomName+" top (assumed)";}else if(!ȭ&&ċ!=null&&!ċ.Closed){Vector3D ȱ=ċ.GetArtificialGravity();if(ȱ.
LengthSquared()>0.25){ě=-Vector3D.Normalize(ȱ);û="gravity (assumed)";}}Ĵ=ȭ;for(int Ǟ=0;Ǟ<č.Count;Ǟ++)if(đ[Ǟ]=="default"&&č[Ǟ].Min!=č[
Ǟ].Max){đ[Ǟ]="UNKNOWN";Ě[Ǟ]=2;}var Ȳ=new List<string>();for(int Ǟ=0;Ǟ<č.Count;Ǟ++){if(Ě[Ǟ]!=2)continue;Ȳ.Add(ď[Ǟ]);}if(Ȳ.
Count>0)ù+="WARNING: "+Ȳ.Count+" landing pad(s) not confirmed - not used: "+string.Join(", ",Ȳ)+
". Dock a ship on one by hand (same pad type = all), or set DHC Face= on one\n";for(int Ǟ=0;Ǟ<č.Count;Ǟ++){var ƃ=č[Ǟ];if(!đ[Ǟ].StartsWith("learned via"))continue;Vector3D Ȱ=ƃ.WorldMatrix.
GetDirectionVector((Base6Directions.Direction)ę[Ǟ]);if(ȳ(ƃ,Ȱ)&&!ȳ(ƃ,-Ȱ))ù+="WARNING: "+ď[Ǟ]+" docking side "+ȴ[ę[Ǟ]]+
" is against the hull - mounted flipped? Set DHC Face="+ȴ[ę[Ǟ]^1]+" on it\n";}}void Ǹ(){ĵ=false;if(!Ĵ){for(int Ǟ=0;Ǟ<č.Count;Ǟ++){if(Ě[Ǟ]!=0||č[Ǟ].Closed||č[Ǟ].Status!=
MyShipConnectorStatus.Connected)continue;var ȵ=č[Ǟ].OtherConnector;string ȶ=ȵ!=null?ȵ.CubeGrid.CustomName:"";foreach(var Ț in ǆ){string ȷ=ȑ(Ț
.ƭ);if(Ț.ǃ||(ȷ!="up"&&ȷ!="down"))continue;if(ȑ(Ț.ƨ)!=Ď[Ǟ]&&Ț.Ƨ!=ȶ)continue;ȸ(č[Ǟ],"PadClass",ȷ=="up"?"Up":"Down");Ȓ(
"Base up set by "+Ț.Ƨ+" docked on "+ď[Ǟ]);return;}}return;}for(int Ǟ=0;Ǟ<č.Count;Ǟ++){if(Ě[Ǟ]!=0||č[Ǟ].Closed||ǳ(č[Ǟ].CustomData,
"PadClass")!="")continue;string Ⱥ=ȹ(Ǟ);if(Ⱥ!="")ȸ(č[Ǟ],"PadClass",Ⱥ);}}void Ƿ(){MatrixD Ȼ=Me.WorldMatrix;Vector3D ȼ=Vector3D.Zero,
Ƚ=Vector3D.Zero,Ⱦ=Me.CubeGrid.WorldVolume.Center;if(Me.CubeGrid.IsStatic)ú="Static grid";else if(ċ!=null&&!ċ.Closed&&ċ.
IsFunctional){var ȿ=ċ.GetShipVelocities();ȼ=ȿ.LinearVelocity;Ƚ=ȿ.AngularVelocity;Ⱦ=ċ.CenterOfMass;ú="Ship controller";}else{double ɀ
=µ-Â;if(Ķ&&ɀ>0.01)ȼ=(Ȼ.Translation-Ĝ)/ɀ;ú="Estimated - add a Remote Control";}Ĝ=Ȼ.Translation;Â=µ;Ķ=true;MatrixD Ɂ=
MatrixD.Transpose(Ȼ);œ.Clear();for(int Ǟ=0;Ǟ<č.Count;Ǟ++){var ƃ=č[Ǟ];if(ƃ.Closed||!ƃ.IsWorking)continue;if(ƃ.Status==
MyShipConnectorStatus.Connected&&ƃ.OtherConnector!=null&&đ[Ǟ]!="set"){int ɂ=(int)ƃ.WorldMatrix.GetClosestDirection(-ƃ.OtherConnector.
WorldMatrix.Forward);if(ɂ!=ę[Ǟ]||đ[Ǟ]!="learned"){if(ɂ!=ę[Ǟ])Ȓ(ď[Ǟ]+": connector face learned = "+ȴ[ɂ]);ę[Ǟ]=ɂ;đ[Ǟ]="learned";Ě[Ǟ]=
0;if(Ȩ(ǳ(ƃ.CustomData,"FaceDocked"))!=ɂ)ȸ(ƃ,"FaceDocked",ȴ[ɂ]);}}Vector3D Ƀ=ƃ.WorldMatrix.GetDirectionVector((
Base6Directions.Direction)ę[Ǟ]);œ.Add(new MyTuple<string,Vector3D,Vector3D,Vector3D,int,MyTuple<double,string>>(Ď[Ǟ],Vector3D.
TransformNormal(ƃ.GetPosition()-Ȼ.Translation,Ɂ),Vector3D.TransformNormal(Ƀ,Ɂ),Vector3D.TransformNormal(Ʉ(Ƀ,ƃ.WorldMatrix),Ɂ),(int)ƃ.
Status|(Ě[Ǟ]<<4),new MyTuple<double,string>(Ė[Ǟ],Đ[Ǟ])));}double Ʌ,Ɇ;if(!double.TryParse(ǳ(Ǵ(Me.CustomData),"LaunchGap"),out Ʌ
)||Ʌ<0)Ʌ=-1;if(!double.TryParse(ǳ(Ǵ(Me.CustomData),"LaunchSpacing"),out Ɇ)||Ɇ<0)Ɇ=-1;var ɇ=Me.CubeGrid.WorldVolume;var Ɉ=
new MyTuple<string,string,MatrixD,Vector3D,Vector3D,Vector3D>(ø,T,Ȼ,ȼ,Ƚ,Ⱦ);IGC.SendBroadcastMessage(A,new MyTuple<MyTuple<
string,string,MatrixD,Vector3D,Vector3D,Vector3D>,Vector3D,double,ImmutableArray<MyTuple<string,Vector3D,Vector3D,Vector3D,int
,MyTuple<double,string>>>,MyTuple<double,double>>(Ɉ,ɇ.Center,ɇ.Radius,œ.ToImmutableArray(),new MyTuple<double,double>(Ʌ,Ɇ
)));}bool ȁ()=>ű==St.Transit||ű==St.Stage||ű==St.PreDock||ű==St.Align||ű==St.Creep||ű==St.Abort;bool Ȃ()=>ű==St.LaunchOut
||ű==St.LaunchHold;bool ǧ()=>ŗ!=null&&!ŗ.Closed&&ŗ.Status==MyShipConnectorStatus.Connected;void ȏ(){if(Ȃ()||ű==St.
LaunchWait){W="Already launching";return;}Ļ=false;if(Ō){W="Can't launch: still attached to the homebase";return;}if(Œ||ô==1){W=
"Can't launch - preflight "+Ɓ[ô]+": "+(ē.Count>0?ē[0]:"");ɉ(Š);return;}Ŏ=false;if(ű==St.Parking){Ɋ(!(Ň||š!=null));Ǧ(St.Idle);}if(ȁ()){Ɋ(false);W=
"LAUNCH: HOME cancelled";Ǧ(St.Idle);ɋ();return;}Ǣ(false);if(ā!=""){W="Can't launch: "+ā.Split('\n')[0];ɉ(Š);return;}if(!ǧ()){W=
"LAUNCH while undocked - AI handover";ɋ();return;}Ɍ();double Ɏ=ï*ɍ();if(Ɏ>0.05){Ô=µ+Ɏ;W="LAUNCH queued: slot "+(ï+1)+" of "+ð;Ǧ(St.LaunchWait);return;}ȅ();}
double ɍ()=>ķ?Ì:(Ñ>=0?Ñ:3);double ɏ()=>ĸ?Í:(Ò>=0?Ò:30);void Ɍ(){ï=0;ð=1;if(!Ţ||µ-Î>5||Ū.Count==0)return;var ɐ=new List<string>
();var ɑ=new List<string>();var ɒ=new List<List<int>>();for(int Ǟ=0;Ǟ<Ū.Count;Ǟ++){string ɓ=Ē[Ǟ]!=""?"g:"+Ē[Ǟ]:"d:"+Ū[Ǟ];
int ɔ=ɐ.IndexOf(ɓ);if(ɔ<0){ɐ.Add(ɓ);ɑ.Add(Ū[Ǟ]);ɒ.Add(new List<int>());ɔ=ɐ.Count-1;}else if(ȥ(Ū[Ǟ],ɑ[ɔ])<0)ɑ[ɔ]=Ū[Ǟ];ɒ[ɔ].
Add(Ǟ);}var ɕ=new List<int>();for(int ɔ=0;ɔ<ɐ.Count;ɔ++)ɕ.Add(ɔ);ɕ.Sort((ɖ,ɗ)=>ȥ(ɑ[ɖ],ɑ[ɗ]));double ɘ=Č!=null?Č.CubeGrid.
WorldVolume.Radius:5;double Ǆ=2*ɘ+ɏ();double ə=Ǆ*Ǆ;var ɚ=new int[ɐ.Count];string ɜ=ɛ();int ɝ=0,ɞ=0;for(int ȍ=0;ȍ<ɕ.Count;ȍ++){int ɟ
=ɕ[ȍ],ɠ=0;while(true){bool ɡ=false;for(int ș=0;ș<ȍ&&!ɡ;ș++){int ɢ=ɕ[ș];if(ɚ[ɢ]!=ɠ)continue;foreach(int Ǟ in ɒ[ɟ]){foreach
(int ɣ in ɒ[ɢ])if((ū[Ǟ]-ū[ɣ]).LengthSquared()<ə){ɡ=true;break;}if(ɡ)break;}}if(!ɡ)break;ɠ++;}ɚ[ɟ]=ɠ;if(ɠ>ɞ)ɞ=ɠ;foreach(
int Ǟ in ɒ[ɟ])if(Ū[Ǟ]==ɜ)ɝ=ɠ;}ï=ɝ;ð=ɞ+1;}void ȅ(){if(!ǧ()){W="Launch cancelled - not docked";Ǧ(St.Idle);return;}var ɤ=ŗ.
OtherConnector;if(ɤ==null){W="Can't launch: dock connector not readable";return;}MatrixD ɦ=ɥ(ɤ);ů=ɦ;var ȿ=Č.GetShipVelocities();Ī=ȿ.
LinearVelocity;ī=ȿ.AngularVelocity;Ĭ=Č.CenterOfMass;Ó=µ;MatrixD Ɂ=MatrixD.Transpose(ɦ);ĭ=Vector3D.TransformNormal(Č.WorldMatrix.
Forward,Ɂ);Į=Vector3D.TransformNormal(Č.WorldMatrix.Up,Ɂ);ÿ=ȑ(ǳ(ɤ.CustomData,"Connect"));ɧ();foreach(var ȷ in Ř)if(!ȷ.Closed)ȷ.
Enabled=true;ɨ();for(int Ǟ=0;Ǟ<6;Ǟ++)if(Ų[Ǟ]<=0){ȃ("No thrust toward "+(Base6Directions.Direction)Ǟ+" - can't launch safely");
return;}var Ț=Č as IMyRemoteControl;if(Ț!=null)Ț.SetAutoPilotEnabled(false);Č.DampenersOverride=false;ɩ();ŗ.Disconnect();W=
"Launching";Ǧ(St.LaunchOut);}void Ȑ(string ƪ){if(ȁ()&&ű!=St.Abort){W="Already homing";return;}Ŏ=true;if(ǧ()){Ǧ(St.Docked);W=
"Already docked";return;}if(Ō){W="Can't home: still attached to the homebase";return;}if(ǰ()){ɪ("No homebase yet (Homedest=auto)");
return;}if(Ș()&&Ű==""){ɪ("Reserve: no dock assigned");return;}if(Œ){W="Can't home - NONFUNCTIONAL: "+(ē.Count>0?ē[0]:"");ɉ(Š);
return;}Ǣ(false);if(ā!=""){W="Can't home: "+ā.Split('\n')[0];ɉ(Š);return;}if(ǧ()){Ǧ(St.Docked);W="Already docked";return;}
foreach(var ȷ in Ř)if(!ȷ.Closed)ȷ.Enabled=true;ɨ();for(int Ǟ=0;Ǟ<6;Ǟ++)if(Ų[Ǟ]<=0){ȃ("No thrust toward "+(Base6Directions.
Direction)Ǟ+" - can't dock safely");return;}var Ț=Č as IMyRemoteControl;if(Ț!=null)Ț.SetAutoPilotEnabled(false);Č.
DampenersOverride=false;ɫ();ñ=0;Ù=µ;W=ƪ;ɬ=false;Ɣ=true;Ɠ=false;ƚ=-1;ƞ=0;ƀ.Clear();ĉ="";Ǧ(St.Transit);ɉ(Ş);}void ȋ(string ƪ){Ɣ=false;bool
ɭ=ǧ();Ɋ(ɭ?(bool?)null:true);W=ƪ;Ǧ(ɭ?St.Docked:St.Idle);}void ȃ(string ƪ){Ɣ=false;Ɋ(true);W="FAILED: "+ƪ;Ǧ(St.Idle);ɉ(Š);}
void ȉ(string ƪ){Ɣ=false;W="ABORT: "+ƪ+" - holding at staging point";Ǧ(St.Abort);ɉ(Š);}void ɮ(string ƪ){ñ++;if(ñ>Q){ȉ(
"Docking failed ("+ƪ+")");return;}W=ƪ+" - retry "+ñ+"/"+Q;Ú=0;Ǧ(St.Stage);}string ɛ()=>Ș()&&Ű!=""?ȑ(Ű):ȑ(ý);void ɯ(string Ƅ){if(ȑ(Ƅ)==ȑ(Ű)
)return;Ű=Ƅ;ţ=false;}bool ɰ()=>Ţ&&ĝ.LengthSquared()<0.01&&Ğ.LengthSquared()<1e-6;void ɲ(){Ɋ(ɰ());Ľ=false;ľ=false;ɱ();ɧ();
W="Docked";ƙ=-1;Ɠ=false;ƚ=-1;Ǧ(St.Docked);ɉ(ş);}void Ɋ(bool?ɳ){var ȧ=Č as IMyRemoteControl;if(ȧ!=null&&!ȧ.Closed&&ű==St.
Parking)ȧ.SetAutoPilotEnabled(false);foreach(var ȷ in Ř)if(!ȷ.Closed)ȷ.ThrustOverridePercentage=0f;foreach(var ɴ in Ś){if(ɴ.
Closed)continue;ɴ.SetValueFloat("Pitch",0f);ɴ.SetValueFloat("Yaw",0f);ɴ.SetValueFloat("Roll",0f);ɴ.GyroOverride=false;}if(ɳ.
HasValue&&Č!=null&&!Č.Closed)Č.DampenersOverride=ɳ.Value;}double ɷ(Vector3D ɵ,double ɴ){double ǁ=0;foreach(var ɶ in Ř)if(!ɶ.
Closed&&ɶ.IsFunctional)ǁ+=ɶ.MaxEffectiveThrust*Math.Max(0,Vector3D.Dot(ɶ.WorldMatrix.Backward,ɵ));return ǁ/(Math.Max(1,Č.
CalculateShipMass().PhysicalMass)*ɴ);}Vector3D ɽ(){var ɸ=new Vector3D(9,9,9);if(Č==null||Č.Closed||ŗ==null||ŗ.Closed)return ɸ;Vector3D ɹ=
Č.GetNaturalGravity()+Č.GetArtificialGravity();if(ɹ.LengthSquared()<=0.25)return ɸ;double ɴ=ɹ.Length();MatrixD Ȼ=Č.
WorldMatrix;Vector3D Ȱ=ŗ.WorldMatrix.Forward;double ɺ=Math.Min(Math.Min(ɷ(Ȼ.Forward,ɴ),ɷ(Ȼ.Backward,ɴ)),Math.Min(ɷ(Ȼ.Left,ɴ),ɷ(Ȼ.
Right,ɴ)));double ɵ=ɷ(-Ȱ,ɴ),ɻ=ɷ(Ȱ,ɴ);double ɼ=Math.Abs(Vector3D.Dot(Ȱ,Ȼ.Up))<0.5?ɷ(Ȼ.Up,ɴ):ɺ;if(Vector3D.Dot(Ȱ,Ȼ.Up)>0.5)ɵ=
Math.Min(ɵ,ɺ);if(Vector3D.Dot(Ȱ,Ȼ.Up)<-0.5)ɻ=Math.Min(ɻ,ɺ);return new Vector3D(ɵ,ɼ,ɻ);}void ɫ(){if(!Ĺ)return;foreach(var ș
in Ŝ)if(!ș.Closed&&ș.Enabled)ș.Enabled=false;}void Ǧ(St ɠ){ű=ɠ;Ø=0;ɾ();}void ɾ(){bool ɿ=ű==St.PreDock||ű==St.Align||ű==St.
Creep||Ȃ();bool ʀ=ű==St.Parking||ű==St.Transit||ű==St.Stage||ű==St.Abort||ű==St.LaunchWait;if(Ŕ&&ɿ)Runtime.UpdateFrequency=
UpdateFrequency.Update1;else if(Ċ||(Ŕ&&ʀ))Runtime.UpdateFrequency=UpdateFrequency.Update10;else Runtime.UpdateFrequency=UpdateFrequency
.Update100;}static void ɉ(IMyTimerBlock ȷ){if(ȷ!=null&&!ȷ.Closed)ȷ.Trigger();}void Ȅ(){bool ɭ=ǧ();if(µ<å&&(ű==St.Idle||ű
==St.Docked))Ɋ(null);if(ɭ&&!Ŀ&&ŗ.OtherConnector!=null&&ǳ(ŗ.OtherConnector.CustomData,"Connect")!=""){Ŀ=true;Save();}if(ɭ)Ŋ
=true;if(ɭ&&ű!=St.Docked){Ǧ(St.Docked);Ľ=false;ľ=false;ɱ();}else if(!ɭ&&ű==St.Docked){ɩ();if(Č!=null&&!Č.Closed&&!Č.
DampenersOverride){Č.DampenersOverride=true;W="Undocked by hand - dampeners ON";}else W="Undocked";Ɣ=false;Ǧ(St.Idle);}if(ɭ){ɫ();var ȵ=ŗ
!=null?ŗ.OtherConnector:null;string ʁ=ȵ!=null?ǳ(ȵ.CustomData,"Connect"):"";bool ʂ=ʁ==""||ȑ(ʁ)==ɛ();if(ʂ){ɧ();return;}if(Ő
&&!Ș()&&Ţ&&ţ&&î!=2&&!Ō&&!Œ&&í!=(int)MyShipConnectorStatus.Connected&&ű==St.Docked&&µ-Û>8){ŏ=true;W="Relocating "+ʁ+" -> "+
ý;ȅ();}return;}if(ű!=St.Idle)return;if(Ë>0&&Ţ&&µ-Î<5&&!(ļ&&Ș())){double ʃ=Vector3D.Distance(Me.GetPosition(),ũ.
Translation);if(ʃ<Ë*0.8)ľ=false;else if(ʃ>Ë&&!ľ){ľ=true;Ȑ("Leash: "+(ʃ/1000).ToString("0.0")+" km from home");return;}}if((ŋ||!Ŀ)&&
!Ŋ&&Ţ&&ţ&&î!=2&&!Ș()&&!Ō&&!Œ&&µ-æ>5){bool ʄ=false;foreach(var ƃ in Ÿ)if(!ƃ.Closed&&ƃ.IsUnderControl)ʄ=true;if(!ʄ){Ŋ=true;
Ȑ("Auto HOME: joined "+ü);return;}}if(Ľ)return;if(Ń&&Ā=="EMPTY"){Ľ=true;Ȑ("Auto HOME: out of ammo");return;}if(Æ>0&&ś.
Count>0){double ʅ=0,ʆ=0;foreach(var ș in ś)if(!ș.Closed){ʅ+=ș.CurrentStoredPower;ʆ+=ș.MaxStoredPower;}if(ʆ>0&&ʅ/ʆ*100<Æ){Ľ=
true;Ȑ("Auto HOME: battery low");return;}}if(Å>0&&ŝ.Count>0){int ʇ=0;foreach(var ș in ŝ)if(!ș.Closed&&ș.IsFunctional)ʇ++;
double ǃ=100.0*(ŝ.Count-ʇ)/ŝ.Count;if(ǃ>=Å){Ľ=true;Ȑ("Auto HOME: damage "+ǃ.ToString("0")+"%");}}}void ɩ(){foreach(var ș in ś)
if(!ș.Closed&&ș.ChargeMode==ChargeMode.Recharge)ș.ChargeMode=ChargeMode.Auto;Ņ=false;}void ǿ(){if(µ-á<2)return;á=µ;if(!ǧ()
||!Ł){if(Ņ)ɩ();return;}if(ű!=St.Docked)return;double ʅ=0,ʆ=0,ʈ=0;foreach(var ș in ś)if(!ș.Closed){ʅ+=ș.CurrentStoredPower;
ʆ+=ș.MaxStoredPower;ʈ+=ș.CurrentInput;}if(ʆ<=0)return;bool ʉ=ʅ/ʆ>=0.995;if(!Ņ){if(ʈ>0&&!ʉ){foreach(var ș in ś)if(!ș.
Closed&&ș.ChargeMode==ChargeMode.Auto)ș.ChargeMode=ChargeMode.Recharge;Ņ=true;}}else if(ʈ<=0||ʉ)ɩ();}void ǽ(){foreach(var Ǫ in
ǆ){if(Ǫ.ǃ||Ǫ.ƻ!=0||Ǫ.Ʃ!="Docked")continue;if(Ǫ.ƿ>Ǫ.ƾ&&µ-Ǫ.ƴ<120)continue;if(µ-Ǫ.ƶ<20)continue;Ǫ.ƶ=µ;ȓ("LAUNCH",Ǫ.Ƨ);}}
void ɧ(){if(!ǧ()||Č==null)return;var ɤ=ŗ.OtherConnector;if(ɤ==null)return;string ʊ=ȑ(ǳ(ɤ.CustomData,"Connect"));if(ʊ==""||ʊ
!=ɛ())return;MatrixD Ɂ=MatrixD.Transpose(ɥ(ɤ));ĥ=Vector3D.TransformNormal(Č.WorldMatrix.Forward,Ɂ);Ħ=Vector3D.
TransformNormal(Č.WorldMatrix.Up,Ɂ);þ=ʊ;Ŧ=ŗ.EntityId;Ů=true;if(ţ&&Ţ&&µ-Î<5){ħ=Ģ;Ĩ=ģ;ĩ=Ĥ;ĺ=true;}}void ʌ(){if(!Ů||!ĺ||þ!=ɛ()||!ţ)return;
bool ʋ=Vector3D.Distance(Ģ,ħ)>1.0||Vector3D.Dot(Vector3D.Normalize(ģ),Vector3D.Normalize(Ĩ))<0.996||Vector3D.Dot(Vector3D.
Normalize(Ĥ),Vector3D.Normalize(ĩ))<0.996;if(!ʋ)return;Ů=false;ĺ=false;W="Dock "+ý+
" moved - orientation will be re-learned on next dock";}bool ʍ(){if(Ů&&Ŧ!=0&&ŗ!=null&&!ŗ.Closed&&ŗ.EntityId!=Ŧ){Ů=false;ĺ=false;W=
"Docking connector changed - old docked orientation forgotten";}return Ů&&þ==ɛ();}bool ʖ(out MatrixD ʎ,out Vector3D ʏ,out Vector3D Ƚ,out Vector3D ʐ){ʎ=MatrixD.Identity;ʏ=Vector3D.
Zero;Ƚ=Vector3D.Zero;ʐ=Vector3D.Zero;if(!Ţ||!ţ)return false;double ƌ=Math.Max(0,Math.Min(µ-Î,2.0));ʐ=µ-Î<2?Ġ:Vector3D.Zero;Ƚ
=Ğ;Vector3D ȼ=ĝ+ʐ*ƌ;Vector3D Ⱦ=ğ+ĝ*ƌ+ʐ*(0.5*ƌ*ƌ);Vector3D ǀ=ũ.Translation+ĝ*ƌ+ʐ*(0.5*ƌ*ƌ),Ȱ=ũ.Forward,ɔ=ũ.Up;double ʑ=Ğ.
Length(),ɶ=ʑ*ƌ;if(ɶ>1e-6){Vector3D ț=Ğ/ʑ;ǀ=Ⱦ+ʒ(ũ.Translation-ğ,ț,ɶ);Ȱ=ʒ(Ȱ,ț,ɶ);ɔ=ʒ(ɔ,ț,ɶ);}MatrixD Ȼ=MatrixD.CreateWorld(ǀ,Ȱ,ɔ
);Vector3D ʓ=Ȼ.Translation+Vector3D.TransformNormal(Ģ,Ȼ);Vector3D ʔ=Vector3D.Normalize(Vector3D.TransformNormal(ģ,Ȼ));
Vector3D ʕ=Vector3D.Normalize(Vector3D.TransformNormal(Ĥ,Ȼ));ʎ=MatrixD.CreateWorld(ʓ,ʔ,ʕ);ʏ=ȼ+Vector3D.Cross(Ƚ,ʓ-Ⱦ);return true;
}void ʗ(out MatrixD ʎ,out Vector3D ʏ,out Vector3D Ƚ){double ƌ=µ-Ó;Ƚ=ī;Vector3D Ⱦ=Ĭ+Ī*ƌ;Vector3D ʓ=ů.Translation+Ī*ƌ,Ȱ=ů.
Forward,ɔ=ů.Up;double ʑ=ī.Length(),ɶ=ʑ*ƌ;if(ɶ>1e-6){Vector3D ț=ī/ʑ;ʓ=Ⱦ+ʒ(ů.Translation-Ĭ,ț,ɶ);Ȱ=ʒ(Ȱ,ț,ɶ);ɔ=ʒ(ɔ,ț,ɶ);}ʎ=MatrixD.
CreateWorld(ʓ,Ȱ,ɔ);ʏ=Ī+Vector3D.Cross(ī,ʓ-Ⱦ);}void Ȇ(double ǭ){if(Č==null||Č.Closed||ŗ==null||ŗ.Closed){ȃ(
"Lost Remote Control or connector");return;}if(ŗ.Status==MyShipConnectorStatus.Connected){ŗ.Disconnect();return;}ɨ();Vector3D ʘ=Č.GetShipVelocities().
LinearVelocity;MatrixD ʎ=MatrixD.Identity;Vector3D ʏ=Vector3D.Zero,Ƚ=Vector3D.Zero,ʐ=Vector3D.Zero;bool ʙ=ÿ!=""&&ÿ==ɛ()&&µ-Î<2&&ʖ(out
ʎ,out ʏ,out Ƚ,out ʐ);if(!ʙ){ʗ(out ʎ,out ʏ,out Ƚ);ʐ=Vector3D.Zero;}Vector3D ʚ=ʎ.Translation,ʛ=ʎ.Forward;double ɘ=Č.
CubeGrid.WorldVolume.Radius;double ʜ=Math.Max(É,4*ɘ);Vector3D ʝ=ŗ.GetPosition();double ʞ=Vector3D.Dot(ʝ-ʚ,ʛ);Vector3D Ƭ=ʚ+ʛ*ʜ;ß=
ʞ;Þ=ʟ(Č.WorldMatrix.Forward,Vector3D.TransformNormal(ĭ,ʎ),Č.WorldMatrix.Up,Vector3D.TransformNormal(Į,ʎ),true,Ƚ);if(ű==St
.LaunchOut){double ʠ=Math.Max(2,ɘ);ʡ(Ƭ,ʏ,ʞ<ʠ?1.0:Ê,ʝ,ʘ,ʐ);if(ʞ>=ʜ-1)Ǧ(St.LaunchHold);else if(Ø>60)ȃ("Launch timed out");}
else{ʡ(Ƭ,ʏ,2,ʝ,ʘ,ʐ);double ʢ=(ʘ-ʏ).Length();if((ʢ<1&&Ø>0.5)||Ø>3){bool ʣ=Ň||š!=null;Ɋ(ʣ?(bool?)false:true);Ǧ(St.Idle);if(Ļ){
Ļ=false;ɯ("");Ɋ(true);W="Left the charger - heading to parking";return;}if(!Ŏ)Ű="";if(ŏ){ŏ=false;Ȑ("Relocating to "+ý);
return;}W="Launched"+(ʙ?"":" (dead reckoning)");ɋ();}}}void Ȉ(double ǭ){if(Č==null||Č.Closed||ŗ==null||ŗ.Closed){ȃ(
"Lost Remote Control or connector");return;}if(ŗ.Status==MyShipConnectorStatus.Connected){ɲ();return;}ɫ();ɨ();Vector3D ʘ=Č.GetShipVelocities().
LinearVelocity;MatrixD ʎ;Vector3D ʤ,Ƚ,ʐ;if(!ʖ(out ʎ,out ʤ,out Ƚ,out ʐ)){if(µ-Ù>10){ȃ(!Ţ?"No signal from homebase '"+ü+"'":"Dock '"+ý+
"' not found on homebase");Ɣ=true;return;}ʥ(-ʘ*N);ʦ(Vector3D.Zero);ª="Waiting for homebase signal...";return;}double ƌ=µ-Î;if(ƌ>30){ȃ(
"Homebase signal lost");Ɣ=true;return;}Vector3D ʚ=ʎ.Translation,ʛ=ʎ.Forward;Ƥ=ʚ;ƕ=true;Vector3D ʧ=ġ+ĝ*Math.Min(ƌ,2);double ɘ=Č.CubeGrid.
WorldVolume.Radius;double ʨ=Ï+ɘ+5;double ʩ=Math.Max(3,1.2*ɘ);double ʪ=Math.Max(Ð,ʩ+10);Vector3D ʫ=ʚ+ʛ*ʪ;Vector3D ʬ=ʚ+ʛ*ʩ;Vector3D ʝ
=ŗ.GetPosition();double ʭ=(ʘ-ʤ).Length();Vector3D ʮ=ʝ-ʚ;à=(ʮ-ʛ*Vector3D.Dot(ʮ,ʛ)).Length();ß=ʮ.Length();ŭ.Clear();Ę.Clear
();ŭ.Add(ʧ);Ę.Add(ʨ);for(int Ǟ=0;Ǟ<Ŭ.Count;Ǟ++){ŭ.Add(Ŭ[Ǟ]);Ę.Add(ė[Ǟ]+ɘ+20);}Vector3D ʰ=ű==St.Transit?ʯ(ʝ,ʚ,ʛ,ʫ,ʪ,ŭ,Ę):ʫ
;if(ű==St.Transit)ʱ(ʝ,ʘ,ʰ,ʚ);string ʳ=ű+"|"+ʲ+"|"+W;if(ʳ!=ĉ){ĉ=ʳ;double ɶ=Vector3D.Dot(ʝ-ʚ,ʛ);ʴ(ű+(ʲ!=""?": "+ʲ:"")+
"  h="+ɶ.ToString("0")+" side="+à.ToString("0")+(ű==St.Transit?" plane="+ê.ToString("0"):"")+" rocks="+Ŭ.Count+(ʍ()?"":
" (orient: connector->dock)"));if(W!=""&&!W.StartsWith("Recall")&&!W.StartsWith("Manual"))ʴ("   "+W);}if(ű!=St.Transit)ʲ="";Vector3D ʵ=ʰ-ʝ;bool ʶ=ű
==St.Transit&&Vector3D.Distance(ʝ,ʫ)>Ç&&ʵ.LengthSquared()>100;if(ʶ)ʟ(Č.WorldMatrix.Forward,Vector3D.Normalize(ʵ),Vector3D.
Zero,Vector3D.Zero,false,Ƚ);else Þ=ʷ(ʎ,Ƚ);if(ƌ>2){ʥ((ʤ-ʘ)*N);ª="Homebase signal weak - holding";return;}if(î==2){ʥ((ʤ-ʘ)*N);
ʦ(Ƚ);ª="Dock "+ý+": facing unknown at homebase - holding. Set DHC Face= on that connector";ʲ="";return;}if(í==(int)
MyShipConnectorStatus.Connected&&ű!=St.Transit){ʡ(ʫ,ʤ,10,ʝ,ʘ,ʐ);ª="Dock occupied - waiting at staging point";return;}if(ű!=St.Creep){float ʸ=
0;foreach(var ȷ in Ř)if(!ȷ.Closed&&ȷ.ThrustOverridePercentage>ʸ)ʸ=ȷ.ThrustOverridePercentage;if(ʸ>=0.9f&&ʭ<0.3)Ú+=ǭ;else
Ú=0;if(Ú>3){Ú=0;if(ű==St.Transit){ȃ("Blocked - full thrust but not moving (touching something?)");Ɣ=true;return;}if(ű==St
.Abort){ȃ("Blocked while backing out to staging");return;}ɮ("Blocked - full thrust but not moving");return;}}switch(ű){
case St.Transit:if(µ<ë){ʡ(ʝ,Vector3D.Zero,0,ʝ,ʘ,Vector3D.Zero);ª="Rock ahead - braking";}else ʡ(ʰ,ʤ,Ã,ʝ,ʘ,ʐ);if(Vector3D.
Distance(ʝ,ʫ)<5&&ʭ<5)Ǧ(St.Stage);break;case St.Stage:ʡ(ʫ,ʤ,5,ʝ,ʘ,ʐ);if(Vector3D.Distance(ʝ,ʫ)<3&&Þ<MathHelper.ToRadians(3)&&ʹ(Ƚ)
<0.05&&ʭ<1){string ʻ=ʺ(ʝ,ʚ);if(ʻ!=""){ȉ(ʻ);break;}if(ʼ(ʝ,ʬ)){Ø-=ǭ;ª="Drone in the drop column - waiting";break;}Vector3D
ɹ=Č.GetNaturalGravity()+Č.GetArtificialGravity();double ʽ=ɹ.LengthSquared()>0.25?ɷ(-Vector3D.Normalize(ɹ),ɹ.Length()):9;
if(ʽ<1.2){ȃ("Dock "+ý+": not enough thrust to hold this pose in gravity ("+ʽ.ToString("0.0")+"x weight)");break;}Ǧ(St.
PreDock);}else if(Ø>45)ȉ("Could not turn to docking orientation");break;case St.PreDock:ʡ(ʬ,ʤ,10,ʝ,ʘ,ʐ);if(Vector3D.Distance(ʝ,
ʬ)<0.5&&ʭ<0.5)Ǧ(St.Align);else if(Ø>60)ɮ("Could not reach pre-dock point");break;case St.Align:ʡ(ʬ,ʤ,2,ʝ,ʘ,ʐ);if(Þ<
MathHelper.ToRadians(2)&&ʹ(Ƚ)<0.05){Ü=double.MaxValue;Ý=0;ò=0;Ǧ(St.Creep);}else if(Ø>30)ɮ("Could not align");break;case St.Creep:
if(Þ>MathHelper.ToRadians(5)){Ǧ(St.Align);break;}if(à>È&&ŗ.Status!=MyShipConnectorStatus.Connectable){ɮ("Drifted "+à.
ToString("0.00")+" m off the lane");break;}if(ŗ.Status==MyShipConnectorStatus.Connectable){ʡ(ʝ,ʤ,0,ʝ,ʘ,ʐ);if(++ò>=P)ŗ.Connect();
}else{ò=0;ʡ(ʚ,ʤ,Ä,ʝ,ʘ,ʐ);}double ɂ=Vector3D.Distance(ʝ,ʚ);if(ɂ<Ü-0.05){Ü=ɂ;Ý=0;}else Ý+=ǭ;if(Ý>5)ɮ(
"No progress on final approach");break;case St.Abort:ʡ(ʫ,ʤ,10,ʝ,ʘ,ʐ);break;}}double ʹ(Vector3D ʾ)=>(Č.GetShipVelocities().AngularVelocity-ʾ).Length();
double ʷ(MatrixD ʎ,Vector3D Ƚ){if(ʍ())return ʟ(Č.WorldMatrix.Forward,Vector3D.TransformNormal(ĥ,ʎ),Č.WorldMatrix.Up,Vector3D.
TransformNormal(Ħ,ʎ),true,Ƚ);return ʟ(ŗ.WorldMatrix.Forward,-ʎ.Forward,Vector3D.Zero,Vector3D.Zero,false,Ƚ);}bool ɬ=false;string ʲ="";
Vector3D ʯ(Vector3D ʝ,Vector3D ʚ,Vector3D Ȱ,Vector3D ʫ,double ʪ,List<Vector3D>ʿ,List<double>ˀ){Vector3D ʢ=ʝ-ʚ;double ˁ=Vector3D.
Dot(ʢ,Ȱ);Vector3D ˆ=ʢ-Ȱ*ˁ;double ˇ=ˆ.Length();Vector3D ˈ=ˇ>0.01?ˆ/ˇ:Vector3D.Zero;double ˉ=ʪ;var ˊ=new bool[ʿ.Count];for(
int Ǟ=0;Ǟ<ʿ.Count;Ǟ++)if((ʫ-ʿ[Ǟ]).LengthSquared()<ˀ[Ǟ]*ˀ[Ǟ]){ˊ[Ǟ]=true;ˉ=Math.Max(ˉ,Vector3D.Dot(ʿ[Ǟ]-ʚ,Ȱ)+ˀ[Ǟ]+5);}ê=ˉ;if(
ˁ>0&&ˇ<ˁ*0.45&&ˁ>=ˉ-15){ʲ="On axis - closing to staging";ɬ=true;return ʫ;}if(ˁ>0&&ˇ<ˁ*0.45&&ˁ<=ˉ+5){ʲ=
"On axis - closing to staging";ɬ=true;return ʫ;}if(ɬ&&ˁ<ˉ-15)ɬ=false;if(!ɬ&&ˁ>=ˉ-5)ɬ=true;Vector3D ˋ;if(ɬ){ˋ=ˇ>5?ʚ+Ȱ*Math.Max(ˉ,Math.Min(ˁ,ˉ+50)):ʫ;ʲ=
ˇ>5?"Lining up in front of dock":"On axis - closing to staging";}else{double ˌ=ˉ-ˁ;double ˍ=ˇ<=ʪ?ˇ:Math.Max(ʪ,ˇ-ˌ);ˋ=ʚ+Ȱ*
ˉ+ˈ*ˍ;ʲ="Moving out in front of dock";}for(int Ǟ=0;Ǟ<ʿ.Count;Ǟ++){Vector3D ȯ=ʝ-ʿ[Ǟ];double ˎ=ȯ.Length();if(ˎ>=ˀ[Ǟ]||ˎ<1)
continue;if(ˊ[Ǟ]&&ˁ>0&&!ɬ){ʲ="Climbing out in front of dock";return ʝ+Ȱ*Math.Max(10,ˉ-ˁ);}if(!ˊ[Ǟ]||ˁ<=0){ʲ=Ǟ==0?
"Getting clear of homebase":"Getting clear of asteroid";return ʿ[Ǟ]+ȯ/ˎ*(ˀ[Ǟ]+10);}}return ˏ(ʝ,ˋ,ʿ,ˀ,ɬ?ˊ:null);}Vector3D ˏ(Vector3D ʓ,Vector3D ɠ,
List<Vector3D>ʿ,List<double>ˀ,bool[]ː){Vector3D ˑ=ɠ-ʓ;double ˠ=ˑ.LengthSquared();int ˡ=-1;double ˢ=2;for(int Ǟ=0;Ǟ<ʿ.Count;Ǟ
++){if(ː!=null&&ː[Ǟ])continue;double ȷ=ˠ>0?MathHelper.Clamp(Vector3D.Dot(ʿ[Ǟ]-ʓ,ˑ)/ˠ,0.0,1.0):0;if((ʓ+ˑ*ȷ-ʿ[Ǟ]).
LengthSquared()<ˀ[Ǟ]*ˀ[Ǟ]&&ȷ<ˢ){ˢ=ȷ;ˡ=Ǟ;}}if(ˡ<0)return ɠ;if(ˡ>0)ʲ="Routing around asteroid";Vector3D ƃ=ʿ[ˡ];double ʨ=ˀ[ˡ];Vector3D ȯ
=ʓ-ƃ;double ˎ=ȯ.Length();Vector3D ˣ=ȯ/ˎ,ˤ=Vector3D.Normalize(ɠ-ƃ);Vector3D ˬ=ˤ-ˣ*Vector3D.Dot(ˤ,ˣ);if(ˬ.LengthSquared()<
1e-6)ˬ=Vector3D.CalculatePerpendicularVector(ˣ);ˬ.Normalize();return ƃ+(ˣ*Math.Cos(0.5)+ˬ*Math.Sin(0.5))*(ʨ*1.15);}string ʺ(
Vector3D ʝ,Vector3D ƨ){double ʃ=Vector3D.Distance(ʝ,ƨ);foreach(var ˮ in ž){if(ˮ.Closed||!ˮ.IsFunctional||!ˮ.CanScan(ƨ))continue;
var Ͱ=ˮ.Raycast(ƨ);if(Ͱ.IsEmpty()||!Ͱ.HitPosition.HasValue)return"";double ͱ=Vector3D.Distance(ʝ,Ͱ.HitPosition.Value);if(Ͱ.
Type==MyDetectedEntityType.Asteroid&&ͱ<ʃ-3)return"Lane blocked: rock "+ͱ.ToString("0")+" m along the way to the dock";return
"";}return"";}void ʴ(string ȷ){ƀ.Add("+"+(µ-Ù).ToString("0")+"s "+ȷ);if(ƀ.Count>10)ƀ.RemoveAt(0);}void ʱ(Vector3D ʝ,
Vector3D ʘ,Vector3D ˋ,Vector3D ƨ){if(ž.Count==0)return;õ=(õ+1)%3;double Ƅ=ʘ.Length();double Ͳ=Ƅ*Ƅ/(2*Math.Max(ã,0.1));Vector3D ͳ
;double ʹ;if(õ==0){if(Ƅ<2)return;ͳ=ʘ/Ƅ;ʹ=MathHelper.Clamp(Ͳ*1.5+100,150,3000);}else{Vector3D Ͷ=(õ==1?ˋ:ƨ)-ʝ;double ͷ=Ͷ.
Length();if(ͷ<20)return;ͳ=Ͷ/ͷ;ʹ=Math.Min(ͷ,3000);}Vector3D ͺ=ʝ+ͳ*ʹ;foreach(var ˮ in ž){if(ˮ.Closed||!ˮ.IsFunctional||!ˮ.
CanScan(ͺ))continue;var Ͱ=ˮ.Raycast(ͺ);if(Ͱ.IsEmpty()||Ͱ.Type!=MyDetectedEntityType.Asteroid)return;if(!ſ.Contains(Ͱ.EntityId))
{var ͻ=Ͱ.BoundingBox;ſ.Add(Ͱ.EntityId);Ŭ.Add(ͻ.Center);ė.Add(ͻ.HalfExtents.Length());if(ſ.Count>8){ſ.RemoveAt(0);Ŭ.
RemoveAt(0);ė.RemoveAt(0);}W="Asteroid spotted ("+(ͻ.HalfExtents.Length()/1000).ToString("0.0")+" km) - routing around it";}if(õ
==0&&Ͱ.HitPosition.HasValue&&Vector3D.Distance(ʝ,Ͱ.HitPosition.Value)<Ͳ+40)ë=µ+1;return;}}void ʡ(Vector3D Ƭ,Vector3D ͼ,
double ͽ,Vector3D ʝ,Vector3D ʘ,Vector3D Ά){Έ(ref Ƭ,ref ͽ,ʝ,ʘ,ͼ);Vector3D Ͷ=Ƭ-ʝ;double ɂ=Ͷ.Length();double ɠ=0;if(ɂ>0.02)ɠ=Math
.Min(ͽ,Math.Min(Math.Sqrt(2*ã*ɂ)*0.8,2*ɂ));Vector3D Ή=ͼ+(ɂ>0.02?Ͷ/ɂ*ɠ:Vector3D.Zero);ʥ((Ή-ʘ)*N+Ά);}void ʥ(Vector3D ȍ){
Vector3D Ί=(ȍ-Č.GetNaturalGravity())*â;MatrixD ʑ=Č.WorldMatrix;for(int Ǟ=0;Ǟ<6;Ǟ++){double Ό=Vector3D.Dot(Ί,ʑ.GetDirectionVector
((Base6Directions.Direction)Ǟ));float Ύ=(Ό>0&&Ų[Ǟ]>0)?(float)Math.Min(1.0,Ό/Ų[Ǟ]):0f;foreach(var ȷ in ř[Ǟ])if(!ȷ.Closed)ȷ
.ThrustOverridePercentage=Ύ;}}void ɨ(){â=Č.CalculateShipMass().PhysicalMass;if(â<=0)â=1;double Ώ=double.MaxValue;for(int
Ǟ=0;Ǟ<6;Ǟ++){double ɠ=0;foreach(var ȷ in ř[Ǟ])if(!ȷ.Closed&&ȷ.IsFunctional)ɠ+=ȷ.MaxEffectiveThrust;Ų[Ǟ]=ɠ;Ώ=Math.Min(Ώ,ɠ/
â);}ã=Math.Max(0.05,Ώ*M);}double ʟ(Vector3D ΐ,Vector3D Α,Vector3D Β,Vector3D Γ,bool Δ,Vector3D ʾ){double Ε=MathHelper.
Clamp(Vector3D.Dot(ΐ,Α),-1.0,1.0);double Ζ=Math.Acos(Ε),Η=0;Vector3D Θ=Vector3D.Cross(ΐ,Α);double Ι=Θ.Length();Vector3D ʑ=
Vector3D.Zero;if(Ι>1e-6)ʑ=Θ/Ι*Math.Min(Ζ*K,L);else if(Ε<0)ʑ=Vector3D.CalculatePerpendicularVector(ΐ)*L;if(Δ){Vector3D ȍ=Β-Α*
Vector3D.Dot(Β,Α);Vector3D ș=Γ-Α*Vector3D.Dot(Γ,Α);if(ȍ.LengthSquared()>1e-6&&ș.LengthSquared()>1e-6){ȍ.Normalize();ș.Normalize(
);double Κ=Math.Atan2(Vector3D.Dot(Vector3D.Cross(ȍ,ș),Α),Vector3D.Dot(ȍ,ș));Η=Math.Abs(Κ);if(Ζ<0.5)ʑ+=Α*MathHelper.Clamp
(Κ*K,-L,L);}}ʦ(ʑ+ʾ);return Math.Max(Ζ,Η);}void ʦ(Vector3D ʑ){foreach(var ɴ in Ś){if(ɴ.Closed)continue;Vector3D Λ=Vector3D
.TransformNormal(ʑ,MatrixD.Transpose(ɴ.WorldMatrix));ɴ.SetValueFloat("Pitch",(float)(Λ.X*S.X*O));ɴ.SetValueFloat("Yaw",(
float)(Λ.Y*S.Y*O));ɴ.SetValueFloat("Roll",(float)(Λ.Z*S.Z*O));ɴ.GyroOverride=true;}}static Vector3D ʒ(Vector3D Ƅ,Vector3D ț,
double ɶ){double ƃ=Math.Cos(ɶ),ɠ=Math.Sin(ɶ);return Ƅ*ƃ+Vector3D.Cross(ț,Ƅ)*ɠ+ț*Vector3D.Dot(ț,Ƅ)*(1-ƃ);}void Ǯ(){while(ŕ.
HasPendingMessage){var Μ=ŕ.AcceptMessage();if(!Ŕ||Μ.Source==IGC.Me)continue;if(!(Μ.Data is MyTuple<MyTuple<string,string,MatrixD,Vector3D
,Vector3D,Vector3D>,Vector3D,double,ImmutableArray<MyTuple<string,Vector3D,Vector3D,Vector3D,int,MyTuple<double,string>>>
,MyTuple<double,double>>))continue;var ɂ=(MyTuple<MyTuple<string,string,MatrixD,Vector3D,Vector3D,Vector3D>,Vector3D,
double,ImmutableArray<MyTuple<string,Vector3D,Vector3D,Vector3D,int,MyTuple<double,string>>>,MyTuple<double,double>>)Μ.Data;
var ˁ=ɂ.Item1;if(ǰ()){if(ˁ.Item2==T){double Ν=Vector3D.Distance(Me.GetPosition(),ˁ.Item3.Translation);if(Ĉ!=""&&ȑ(Ĉ)==ȑ(ˁ.
Item1)&&Ũ!=Μ.Source)ő=true;if(Ν<è){è=Ν;Ĉ=ˁ.Item1;Ũ=Μ.Source;}}continue;}if(ȑ(ˁ.Item1)!=ȑ(ü))continue;if(ˁ.Item2!=T){Ť=true;
continue;}Ť=false;if(Ţ&&ť!=0&&Μ.Source!=ť&&µ-Î<5){é=µ;continue;}double Ξ=µ-Î;if(Ţ&&Ξ>0.05&&Ξ<2){Vector3D ȍ=(ˁ.Item4-ĝ)/Ξ;if(ȍ.
LengthSquared()>2500)ȍ=Vector3D.Normalize(ȍ)*50;Ġ=Ġ*0.5+ȍ*0.5;}else if(Ξ>=2)Ġ=Vector3D.Zero;ť=Μ.Source;ũ=ˁ.Item3;ĝ=ˁ.Item4;Ğ=ˁ.Item5;
ğ=ˁ.Item6;ġ=ɂ.Item2;Ï=ɂ.Item3;if(!Ţ)æ=µ;Î=µ;Ţ=true;Ñ=ɂ.Item5.Item1;Ò=ɂ.Item5.Item2;ţ=false;Ū.Clear();ū.Clear();Ē.Clear();
string Ο=ɛ();foreach(var ț in ɂ.Item4){if((ț.Item5&15)==(int)MyShipConnectorStatus.Connected){Ū.Add(ț.Item1);ū.Add(ț.Item2);Ē.
Add(ț.Item6.Item2);}if(ț.Item1==Ο){Ģ=ț.Item2;ģ=ț.Item3;Ĥ=ț.Item4;í=ț.Item5&15;î=ț.Item5>>4;Ð=ț.Item6.Item1;ţ=true;}}ʌ();}
while(Ŗ.HasPendingMessage){var Μ=Ŗ.AcceptMessage();if(Ŕ&&Μ.Source!=IGC.Me)Π(Μ);}while(IGC.UnicastListener.HasPendingMessage){
var Μ=IGC.UnicastListener.AcceptMessage();if(!Ŕ)continue;if(Μ.Tag==B)Π(Μ);else if(Μ.Tag==I&&Μ.Data is int){if(Μ.Source==ť)Ɩ
=(int)Μ.Data;}else if(Μ.Tag==G&&Μ.Data is MyTuple<string,string,string,Vector3D>){var Ƅ=(MyTuple<string,string,string,
Vector3D>)Μ.Data;if(ȑ(Ƅ.Item1)==ȑ(ü)&&Ƅ.Item2==T&&Μ.Source==ť)Ρ(Ƅ.Item3,Ƅ.Item4);}else if(Μ.Tag==E&&Μ.Data is MyTuple<string,
string,string,string,string>){var ȍ=(MyTuple<string,string,string,string,string>)Μ.Data;if(ȑ(ȍ.Item1)!=ȑ(ü)||ȍ.Item2!=T)
continue;if(ť!=0&&Μ.Source!=ť)continue;Σ(ȍ.Item3,ȍ.Item4,ȍ.Item5);}}while(Ə.HasPendingMessage){var Μ=Ə.AcceptMessage();if(Ŕ&&Μ.
Source!=IGC.Me)Τ(Μ.Data);}while(ų.HasPendingMessage){var Μ=ų.AcceptMessage();if(Ċ&&Μ.Source!=IGC.Me)Υ(Μ);}}void ǟ(){Ů=false;if
(string.IsNullOrEmpty(Storage))return;var Φ=Storage.Split('\n');foreach(var Χ in Φ){var ʓ=Χ.Split('|');if(ʓ[0]=="A"&&ʓ.
Length>=4){long.TryParse(ʓ[1],out ǉ);float.TryParse(ʓ[2],out Ǚ);float.TryParse(ʓ[3],out ǚ);continue;}if((ʓ[0]=="DH2"||ʓ[0]==
"DH3")&&ʓ.Length>=4){Vector3D Ȱ,ɔ;if(!Ψ(ʓ[2],out Ȱ)||!Ψ(ʓ[3],out ɔ))continue;þ=ʓ[1];ĥ=Ȱ;Ħ=ɔ;Ů=true;ĺ=false;Vector3D Ω,Ϊ,Ϋ;Ŧ=0
;if(ʓ[0]=="DH3"&&ʓ.Length>=9)long.TryParse(ʓ[8],out Ŧ);if(Ŧ==0){Ů=false;continue;}if(ʓ[0]=="DH3"&&ʓ.Length>=8&&ʓ[4]=="1"
&&Ψ(ʓ[5],out Ω)&&Ψ(ʓ[6],out Ϊ)&&Ψ(ʓ[7],out Ϋ)){ħ=Ω;Ĩ=Ϊ;ĩ=Ϋ;ĺ=true;}}else if(ʓ[0]=="S"&&ʓ.Length>=4){long.TryParse(ʓ[1],out
ŧ);ō=ʓ[2]=="1";Ą=ʓ[3];Ŀ=ʓ.Length>=5&&ʓ[4]=="1";ŷ=ʓ.Length>=6&&ʓ[5]=="1";}else if(ʓ[0]=="O"&&ʓ.Length>=2)long.TryParse(ʓ[1
],out ǈ);else if(ʓ[0]=="R"&&ʓ.Length>=6){var Ǫ=new ǅ();if(!long.TryParse(ʓ[1],out Ǫ.Ƃ))continue;Ǫ.Ƨ=ʓ[2];Ǫ.ƨ=ʓ[3];Ǫ.ǂ=ʓ[4
]=="1";Ǫ.ǃ=ʓ[5]=="1";if(ʓ.Length>=7)Ǫ.Ű=ʓ[6];if(ʓ.Length>=8)int.TryParse(ʓ[7],out Ǫ.Ɖ);if(ʓ.Length>=9)Ǫ.Ʀ=ʓ[8];Ɨ=Math.Max
(Ɨ,Ǫ.Ɖ);Ǫ.Ƌ=0;Ǫ.Ʊ=ǆ.Count;Ǫ.ƻ=0;Ǫ.Ʃ="(not heard since reload)";ǆ.Add(Ǫ);}}}void Ǡ(bool ά){string έ=Ǵ(Me.CustomData);
string ή=ü,ί=ý;bool ΰ=Ċ,α=Ŕ;ø=ǳ(έ,"Homebase");ü=ǳ(έ,"Homedest");ý=ǳ(έ,"Connect");T=ǳ(έ,"Key");Ã=β(έ,"Speed",60,5,100);Ä=β(έ,
"Creep",0.5,0.1,3);Ç=β(έ,"AlignDist",100,0,5000);È=β(έ,"Lateral",0.5,0.1,5);É=β(έ,"LaunchClear",30,5,500);Ê=β(έ,"LaunchSpeed",
10,1,50);Ì=β(έ,"LaunchGap",3,0,60);Í=β(έ,"LaunchSpacing",30,0,1000);ķ=ǳ(έ,"LaunchGap")!="";ĸ=ǳ(έ,"LaunchSpacing")!="";Ë=β(
έ,"Leash",0,0,100000);Å=β(έ,"AutoHome Damage",0,0,95);Æ=β(έ,"AutoHome Battery",0,0,95);Ĺ=γ(έ,"DisableAI",true);Ň=γ(έ,
"LaunchAI",false);Ɛ=γ(έ,"Peers",true);ƛ=β(έ,"Ring",500,50,10000);ŉ=γ(έ,"Combat",true);ň=γ(έ,"Rename",true);Ŵ=γ(έ,"AI Setup",true);
Ő=γ(έ,"Relocate",true);ŋ=γ(έ,"AutoHome Join",false);ä=β(έ,"AI Speed",30,5,1000);ŀ=γ(έ,"FirstDock",true);Ł=γ(έ,"Charge",
true);ł=γ(έ,"AmmoGate",true);Ń=γ(έ,"AutoHome Ammo",true);ń=γ(έ,"AI Override",false);ŵ=γ(έ,"AI Precision",false);Ŷ=γ(έ,
"AI Avoid",true);ó=(int)β(έ,"AI Scan",5,1,120);ą=ǳ(έ,"AI Pattern");Ć=ǳ(έ,"AI Priority");Ă=ǳ(έ,"Name");string δ=ǳ(έ,"BlockPattern")
;ă=δ.Contains("<drone>")&&δ.Contains("<block>")?δ:"<drone> - <block>";string ˣ=ǳ(έ,"DockPattern");Ǔ=ˣ!=""?ˣ:"Dock-##";
string ε=ǳ(έ,"NamePattern");ǒ=ε!=""?ε:"Drone-##";ǋ=β(έ,"Lease",600,30,86400);Ǎ=β(έ,"ChargeLeave",50,5,100);ǎ=β(έ,"ChargeMin",
25,0,95);Ǐ=β(έ,"ChargeGap",20,0,90);ǐ=β(έ,"ChargeStay",60,0,3600);Ǖ=ǳ(έ,"Park");Ǒ=β(έ,"ParkSpacing",40,10,500);ǔ=ζ(Me.
CustomData);Ċ=ø!="";Ŕ=ü!="";string η=έ.Replace("\r","");if(!ά&&η!=U)W="Config updated";if(ȑ(ή)!=ȑ(ü)||ȑ(ί)!=ȑ(ý)){Ţ=false;ţ=false;
ť=0;Ġ=Vector3D.Zero;Û=µ;if(ȑ(ή)!=ȑ(ü)&&!ά){ŧ=0;ſ.Clear();Ŭ.Clear();ė.Clear();}}U=η;if(ά||ΰ!=Ċ||α!=Ŕ)ɾ();}void Ǣ(bool θ){ā
="";if(!Ŕ)return;var Ȣ=new List<IMyShipController>();GridTerminalSystem.GetBlocksOfType(Ȣ,ș=>ș.IsSameConstructAs(Me)&&ș.
IsFunctional);Č=null;foreach(var ƃ in Ȣ)if(ƃ is IMyRemoteControl&&ƃ.CustomName.Contains("[DHC]")){Č=ƃ;break;}if(Č==null)foreach(var
ƃ in Ȣ)if(ƃ is IMyRemoteControl){Č=ƃ;break;}if(Č==null&&Ȣ.Count>0)Č=Ȣ[0];if(Č==null)ā+="No Remote Control or cockpit\n";Ÿ
=Ȣ;var ȣ=new List<IMyShipConnector>();GridTerminalSystem.GetBlocksOfType(ȣ,ș=>ș.IsSameConstructAs(Me)&&ǳ(ș.CustomData,
"Connect")=="");ŗ=null;foreach(var ƃ in ȣ)if(ƃ.CustomName.Contains("[DHC]")){ŗ=ƃ;break;}if(ŗ==null&&ȣ.Count==1)ŗ=ȣ[0];if(ŗ==null)
ā+=ȣ.Count==0?"No connector\n":"Several connectors - add [DHC] to the docking one\n";GridTerminalSystem.GetBlocksOfType(Ř
,ș=>ș.IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(Ś,ș=>ș.IsSameConstructAs(Me));GridTerminalSystem.
GetBlocksOfType(ś,ș=>ș.IsSameConstructAs(Me));for(int Ǟ=0;Ǟ<6;Ǟ++)ř[Ǟ].Clear();if(Č!=null)foreach(var ȷ in Ř)ř[(int)Č.WorldMatrix.
GetClosestDirection(ȷ.WorldMatrix.Backward)].Add(ȷ);if(Ř.Count==0)ā+="No thrusters\n";if(Ś.Count==0)ā+="No gyros\n";if(ý=="")ā+=
"Set 'DHC Connect=<dock>' (or auto) in this PB's Custom Data\n";var ι=new List<IMyFunctionalBlock>();GridTerminalSystem.GetBlocksOfType(ι,ș=>ș.IsSameConstructAs(Me)&&κ(ș));Ŝ=ι;var λ=
new List<IMyTimerBlock>();GridTerminalSystem.GetBlocksOfType(λ,ș=>ș.IsSameConstructAs(Me)&&ș.CustomName.Contains("[DHC]"));
Ş=ş=Š=š=null;foreach(var ȷ in λ){string ȟ=ȷ.CustomName.ToLower();if(ȟ.Contains("homing"))Ş=ȷ;else if(ȟ.Contains("docked")
)ş=ȷ;else if(ȟ.Contains("failed"))Š=ȷ;else if(ȟ.Contains("launched"))š=ȷ;}GridTerminalSystem.GetBlocksOfType(ź,ș=>ș.
IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(Ż,ș=>ș.IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(ż,ș=>ș.
IsSameConstructAs(Me));GridTerminalSystem.GetBlocksOfType(Ž,ș=>ș.IsSameConstructAs(Me));ž.Clear();if(Č!=null){var μ=new List<
IMyCameraBlock>();GridTerminalSystem.GetBlocksOfType(μ,ș=>ș.IsSameConstructAs(Me));foreach(var ƃ in μ){ƃ.EnableRaycast=true;ž.Add(ƃ);}
}ν();if(θ)ɱ();}void ν(){Ź.Clear();Ź.Add(Me.GetSurface(0));var ξ=new List<IMyTerminalBlock>();GridTerminalSystem.
GetBlocksOfType(ξ,ș=>ș.IsSameConstructAs(Me)&&ș is IMyTextSurfaceProvider&&ș!=Me&&ș.CustomName.Contains("[DHC"));foreach(var ș in ξ){
var ο=(IMyTextSurfaceProvider)ș;string ȟ=ș.CustomName;if(ș is IMyTextPanel&&ȟ.Contains("[DHC]")){Ź.Add((IMyTextSurface)ș);
continue;}int Ǟ=0;while((Ǟ=ȟ.IndexOf("[DHC:",Ǟ))>=0){int π=ȟ.IndexOf(']',Ǟ);int ρ;if(π>Ǟ&&int.TryParse(ȟ.Substring(Ǟ+4,π-Ǟ-4),
out ρ)&&ρ>=1&&ρ<=ο.SurfaceCount)Ź.Add(ο.GetSurface(ρ-1));Ǟ+=4;}}}void ɱ()=>GridTerminalSystem.GetBlocksOfType(ŝ,ș=>ș.
IsSameConstructAs(Me));static bool κ(IMyTerminalBlock ș){string ȷ=ș.BlockDefinition.TypeIdString;return ȷ.Contains("FlightMovement")||ȷ.
Contains("OffensiveCombat")||ȷ.Contains("DefensiveCombat")||ȷ.Contains("BasicMission")||ȷ.Contains("PathRecorder");}static
string[]ȴ={"Forward","Backward","Left","Right","Up","Down"};void ǥ(){ē.Clear();Ĕ.Clear();ĕ.Clear();if(!Ŕ){ô=0;Œ=false;return;}
bool ς=false,ɤ=false;if(Č==null||Č.Closed){ē.Add("MISSING: Remote Control");ς=true;}else if(!Č.IsFunctional){ē.Add(
"DAMAGED: "+Č.CustomName);ς=true;}else ĕ.Add("Control");if(ŗ==null||ŗ.Closed){ē.Add(ā.Contains("Several connectors")?
"MISSING: tag the docking connector [DHC]":"MISSING: Connector");ς=true;}else if(!ŗ.IsFunctional){ē.Add("DAMAGED: "+ŗ.CustomName);ς=true;}else ĕ.Add("Connector");
int ɴ=0;foreach(var σ in Ś)if(!σ.Closed&&σ.IsFunctional)ɴ++;if(ɴ==0){ē.Add(Ś.Count==0?"MISSING: Gyroscope":
"DAMAGED: all gyroscopes");ς=true;}else ĕ.Add("Gyros "+ɴ);double â=Č!=null&&!Č.Closed?Math.Max(1,Č.CalculateShipMass().PhysicalMass):1;if(Č!=null
&&!Č.Closed){var τ=new List<string>();double υ=double.MaxValue;for(int Ǟ=0;Ǟ<6;Ǟ++){double ȷ=0;foreach(var ɶ in ř[Ǟ])if(!ɶ
.Closed&&ɶ.IsFunctional)ȷ+=ɶ.MaxThrust;if(ȷ<=0)τ.Add(ȴ[Ǟ]);υ=Math.Min(υ,ȷ/â);}if(τ.Count>0){ē.Add(
"MISSING thrust toward: "+string.Join(", ",τ));ς=true;}else{ĕ.Add("Thrust 6/6");if(υ<2)Ĕ.Add("Weak thrust in one direction ("+υ.ToString("0.0")+
" m/s2) - slow docking");}Vector3D φ=Č.GetNaturalGravity();double χ=φ.Length();if(χ>0.5){double ψ=ɷ(-φ/χ,χ);if(ψ<1.0){ē.Add(
"Can't hover: lift "+ψ.ToString("0.00")+"x weight");ς=true;}else if(ψ<1.5)Ĕ.Add("Lift only "+ψ.ToString("0.0")+
"x weight - may not hover loaded");}}bool ω=false;foreach(var ϊ in Ż){if(ϊ.Closed||!ϊ.IsFunctional)continue;var ϋ=ϊ as IMyBatteryBlock;if(ϋ!=null?ϋ.
CurrentStoredPower>0:ϊ.MaxOutput>0)ω=true;}if(!ω){ē.Add("MISSING: Power (battery / reactor / engine)");ς=true;}else ĕ.Add("Power");bool ό=
false;foreach(var ȍ in ź)if(!ȍ.Closed&&ȍ.IsFunctional&&ȍ.Enabled&&ȍ.EnableBroadcasting)ό=true;if(!ό){ē.Add(ź.Count==0?
"MISSING: Antenna":"Antenna off, damaged or not broadcasting");ɤ=true;}else ĕ.Add("Antenna");if(ŉ){bool ύ=false,ȵ=false,ώ=false;foreach(
var ș in Ŝ){if(ș.Closed||!ș.IsFunctional)continue;string ȷ=ș.BlockDefinition.TypeIdString;if(ȷ.Contains("FlightMovement"))ύ
=true;if(ȷ.Contains("OffensiveCombat"))ȵ=true;if(ș.GetProperty("ActivateBehavior")!=null||ș.GetActionWithName(
"ActivateBehavior_On")!=null)ώ=true;}if(!ύ){ē.Add("MISSING: AI Flight (Move) block");ɤ=true;}else ĕ.Add("AI Flight");if(!ȵ){ē.Add(
"MISSING: AI Offensive (Combat) block");ɤ=true;}else ĕ.Add("AI Offensive");if(!Ň&&š==null)Ĕ.Add("No [DHC] Launched timer - AI won't turn on after launch");
foreach(var ș in Ŝ){var Ϗ=ș as IMyFlightMovementBlock;if(Ϗ==null||Ϗ.Closed)continue;double ο=Ŵ?ä:Ϗ.SpeedLimit;if(ο<15)Ĕ.Add(
"AI Flight speed limit "+ο.ToString("0")+" m/s - drone will be slow in combat");}if(Ŵ)ĕ.Add("AI setup "+ä.ToString("0")+"m/s scan "+ó+"s");if(Ň
&&(ύ||ȵ)&&!ώ)Ĕ.Add("Script can't switch AI behavior on here - keep a [DHC] Launched timer");int ʑ=0;foreach(var ϐ in ż)if(
!ϐ.Closed&&ϐ.IsFunctional)ʑ++;if(ʑ==0)Ĕ.Add("No weapons - AI Offensive has nothing to fire");else ĕ.Add("Weapons "+ʑ);}if
(ý==""){ē.Add("Not set: DHC Connect (dock name or auto)");ɤ=true;}int ϑ=0;foreach(var ƃ in ž)if(!ƃ.Closed&&ƃ.IsFunctional
)ϑ++;if(ϑ==0)Ĕ.Add("No camera - can't see asteroids on the way home");else ĕ.Add("Cameras "+ϑ);if(Ō)Ĕ.Add("Attached ("+ϒ+
") - waiting for release");if(ǰ())Ĕ.Add("Looking for a homebase (Homedest=auto)");else if(Ť)Ĕ.Add("KEY MISMATCH with homebase '"+ü+"'");else if(µ
-é<10)Ĕ.Add("Two homebases named '"+ü+"' with the same key - ignoring the second. Rename one.");else if(!Ţ||µ-Î>10)Ĕ.Add(
"No signal from homebase '"+ü+"'");else if(!Ș()&&!ţ)Ĕ.Add("Dock '"+ý+"' not found on homebase");else if(!Ș()&&î==2)Ĕ.Add("Dock '"+ý+
"' facing UNKNOWN - won't approach it (set DHC Face=)");else if(!Ș()&&î==1)Ĕ.Add("Dock '"+ý+"' facing is a guess (unconfirmed)");if(Ș())Ĕ.Add(ȑ(ý)=="auto"?
"Waiting for the homebase to assign a dock":"Reserve - no dock assigned");if(!ǧ())foreach(var ș in ś)if(!ș.Closed&&ș.ChargeMode==ChargeMode.Recharge){Ĕ.Add(
"Battery on Recharge: "+ș.CustomName);break;}var ϓ=new List<string>();foreach(var Ț in Ž)if(!Ț.Closed&&Ț.IsFunctional)ϓ.Add(Ț.Channel.ToString(
));if(ϓ.Count>0)ĕ.Add("Relays ch "+string.Join("/",ϓ));bool ϔ=false;Ā="";if(ł){var ϕ=new List<IMyProgrammableBlock>();
GridTerminalSystem.GetBlocksOfType(ϕ,ș=>ș!=Me&&ș.IsSameConstructAs(Me));foreach(var ϖ in ϕ){string ȍ=ǳ(ϖ.CustomData,"AmmoStatus").Trim().
ToUpper();if(ȍ!=""){Ā=ȍ.Split(' ')[0];break;}}if(Ā=="EMPTY"){ē.Add("OUT OF AMMO - reload first");ϔ=true;}else if(Ā=="LOW")Ĕ.Add
("Ammo low");}if(ŀ&&!Ŀ){ē.Add("NEVER DOCKED - dock once at a DHC dock first");ϔ=true;}if(!ς&&!ɤ){ô=0;ō=true;}else if(!ō)ô
=1;else ô=ς?3:2;if(Ō&&ô==0)ô=1;if(ϔ&&ô==0)ô=1;Œ=ς;}string ǵ(){string ȷ=ǳ(Ǵ(Me.CustomData),"Connector Type");if(ȷ!="")
return ȷ;if(Č==null||ŗ==null||Č.Closed||ŗ.Closed)return"";var ɂ=Č.WorldMatrix.GetClosestDirection(ŗ.WorldMatrix.Forward);
return ɂ==Base6Directions.Direction.Down?"Up":ɂ==Base6Directions.Direction.Up?"Down":"Side";}bool ǰ()=>ȑ(ü)=="auto";bool Ș(){
string ƃ=ȑ(ý);return ƃ=="auto"||ƃ=="reserve";}bool ϗ()=>Ă!=""||Ș()||ŷ;string ϒ="";bool ǣ(){ϒ="";if(!γ(Ǵ(Me.CustomData),
"IgnoreMerge",false)){var Ϙ=new List<IMyShipMergeBlock>();GridTerminalSystem.GetBlocksOfType(Ϙ,ș=>ș.IsSameConstructAs(Me));foreach(
var Ȼ in Ϙ)if(!Ȼ.Closed&&Ȼ.IsConnected){ϒ="merge block '"+Ȼ.CustomName+"' is locked";return true;}}var ϙ=new List<
IMyProgrammableBlock>();GridTerminalSystem.GetBlocksOfType(ϙ,ș=>ș!=Me&&ș.IsSameConstructAs(Me));foreach(var Ϛ in ϙ)if(ǳ(Ǵ(Ϛ.CustomData),
"Homebase")!=""){ϒ="joined to homebase PB '"+Ϛ.CustomName+"'";return true;}return false;}void Ȁ(){ç=µ;if(!Ŕ||ǰ()||Ō)return;double
ʅ=0,ʆ=0;foreach(var ș in ś)if(!ș.Closed){ʅ+=ș.CurrentStoredPower;ʆ+=ș.MaxStoredPower;}string Ƨ=ϗ()?Ă:Me.CubeGrid.
CustomName;string Ʃ=!Ș()?ű.ToString():!Ŏ?"Out":ű==St.Idle?"Reserve":ű.ToString();if(ű==St.Idle&&!Ŏ)Ʃ="Out";else if((ű==St.Abort||ű
==St.Idle)&&!ǧ()&&Ŏ&&!Ș()&&Ɣ&&!Ÿ.Exists(ƃ=>!ƃ.Closed&&ƃ.IsUnderControl))Ʃ="Holding";string ƪ=ē.Count==0?"":ē.Count==1?ē[0]
:ē[0]+" (+"+(ē.Count-1)+")";IGC.SendBroadcastMessage(C,new MyTuple<MyTuple<string,string,long,string,string,bool>,MyTuple
<int,string,string,string>,MyTuple<Vector3D,double,long,Vector3D>>(new MyTuple<string,string,long,string,string,bool>(ü,T
,Me.EntityId,Ƨ,ý,ϗ()),new MyTuple<int,string,string,string>(ô,Ʃ,ƪ,ǵ()),new MyTuple<Vector3D,double,long,Vector3D>(Me.
GetPosition(),ʆ>0?ʅ/ʆ:-1,ŧ,ɽ())));}void Π(MyIGCMessage Μ){if(!(Μ.Data is MyTuple<string,string,string,string,long>))return;var ƃ=(
MyTuple<string,string,string,string,long>)Μ.Data;if(ȑ(ƃ.Item1)!=ȑ(ü)||ƃ.Item2!=T)return;if(ť==0||Μ.Source!=ť)return;if(ƃ.Item5
<=ŧ)return;string ȷ=ƃ.Item3;bool ɜ=ȷ=="all"||(Ă!=""&&ȷ==ȑ(Ă))||ȷ==ȑ(ý)||ȷ==ȑ(Me.CubeGrid.CustomName);if(!ɜ)return;ŧ=ƃ.
Item5;if(ƃ.Item4=="LAUNCH")ȏ();else if(ƃ.Item4=="HOME"){if(ű==St.Docked)Ŏ=true;else Ȑ("Recall from homebase");}Ȁ();}void Σ(
string Ƨ,string ƨ,string ϛ){if(Ō)return;string Ϝ=Ă,ϝ=ý;int ϟ=Ϟ(ϛ);string Ϡ=ƨ==""?"reserve":ƨ;bool ϡ=ȑ(Ƨ)!=ȑ(Ϝ),Ϣ=ȑ(Ϡ)!=ȑ(ϝ);if
(ϡ)Ǳ("Name",Ƨ);if(Ϣ)Ǳ("Connect",Ϡ);if(!ϡ&&!Ϣ&&ϟ==0)return;Ǡ(false);W="";if(ϟ>0)W=ϟ+" default setting(s) from homebase. ";
if(ϡ){ǲ(Ą!=""?Ą:Ϝ,Ă);W+="Named "+Ă+". ";}if(Ϣ){Ļ=false;if(!Ș()){Ű="";ļ=false;if(ű==St.Parking){Ɋ(true);Ǧ(St.Idle);}}W+=Ș()
?"Reserve (no usable pad)":"Dock "+ý;if(ȁ()){if(Ș())ɪ("Dock taken away - reserve");else{Ù=µ;ɬ=false;ñ=0;Ǧ(St.Transit);}}
else if(ű==St.Idle&&!ǧ()&&Ŏ&&!Ș())Ȑ("Promoted to dock "+ý);}int ϣ=ϛ.LastIndexOf("\n!");if(ϣ>=0&&ϣ+2<ϛ.Length)W=ϛ.Substring(ϣ
+2);Ǣ(false);ǥ();Ȁ();}void ϥ(){if(!Ĺ)return;foreach(var ș in Ŝ){if(ș.Closed)continue;bool Ϥ=ș.BlockDefinition.
TypeIdString.Contains("OffensiveCombat");if(ș.Enabled==Ϥ)continue;ș.Enabled=Ϥ;if(!Ϥ)continue;if(ș.GetProperty("ActivateBehavior")!=
null)ș.SetValueBool("ActivateBehavior",true);else{var ȍ=ș.GetActionWithName("ActivateBehavior_On");if(ȍ!=null)ȍ.Apply(ș);}}}
void Ρ(string ƨ,Vector3D Ϧ){if(!Ș()||Ō||!Ŏ||Ȃ()||ű==St.LaunchWait)return;var ȵ=ǧ()?ŗ.OtherConnector:null;string ʁ=ȵ!=null?ǳ(
ȵ.CustomData,"Connect"):"";if(ƨ!=""){ļ=false;Ļ=false;bool ϧ=ȑ(ƨ)!=ȑ(Ű);if(ϧ){if(ȁ()||ű==St.Parking){Ɋ(true);Ǧ(St.Idle);}ɯ
(ƨ);}if(ű==St.Idle&&!ǧ()&&(ϧ||µ-Õ>30)){Õ=µ;Ȑ("Charging at "+ƨ);}return;}ļ=true;į=Ϧ;if(ǧ()){if(ű==St.Docked&&ȑ(ʁ).
StartsWith("charging")){Ű=ʁ;Ļ=true;W="Giving up "+ʁ;ȅ();}return;}if(Ű!=""){if(ȁ()){Ɋ(true);Ǧ(St.Idle);}ɯ("");}if(ű==St.Idle){ϥ();
if(Vector3D.Distance(Me.GetPosition(),Ϧ)>40&&µ-Ö>10)Ϩ();}else if(ű==St.Parking&&Vector3D.Distance(İ,Ϧ)>25)Ϩ();}void Ϩ(){Ö=
µ;var Ț=Č as IMyRemoteControl;if(Ț==null||Ț.Closed||Œ){W="Can't fly to parking - holding here";return;}foreach(var ƃ in Ÿ
)if(!ƃ.Closed&&ƃ.IsUnderControl)return;Ɋ(true);foreach(var ȷ in Ř)if(!ȷ.Closed)ȷ.Enabled=true;İ=į;Ț.ClearWaypoints();Ț.
AddWaypoint(İ,"DHC Park");Ț.FlightMode=FlightMode.OneWay;Ț.SetCollisionAvoidance(true);Ț.SetDockingMode(false);Ț.SpeedLimit=(float)
Ã;Ț.SetAutoPilotEnabled(true);W="Flying to parking";Ǧ(St.Parking);}void ȇ(){var Ț=Č as IMyRemoteControl;if(Ț==null||Ț.
Closed||ŗ==null||ŗ.Closed){ȃ("Lost Remote Control or connector");return;}if(ǧ()){Ɋ(null);Ǧ(St.Docked);return;}ϥ();double ɂ=
Vector3D.Distance(Ț.GetPosition(),İ);ß=ɂ;if(ɂ<10||Ø>900||(Ø>2&&!Ț.IsAutoPilotEnabled)){Ɋ(true);Ǧ(St.Idle);W=ɂ<40?
"Parked - waiting for a charger":"Parking flight stopped - will retry";}}void ɪ(string ƪ){if(ǰ())ɫ();else ϥ();Ɋ(true);Ŏ=true;W=ƪ+" - holding position";Ǧ
(St.Idle);}int Ϟ(string ϛ){if(string.IsNullOrEmpty(ϛ))return 0;int ȟ=0;foreach(var ϩ in ϛ.Split('\n')){int Ϫ=ϩ.IndexOf(
'=');if(Ϫ<0)continue;string ț=ϩ.Substring(0,Ϫ).Trim();if(ț.Length<4||!ț.ToLower().StartsWith("dhc"))continue;ț=ț.Substring(
3).Trim();string ϫ=ȑ(ț);if(ϫ=="homebase"||ϫ=="homedest"||ϫ=="connect"||ϫ=="name"||ϫ=="key")continue;if(ǳ(Ǵ(Me.CustomData)
,ț)!="")continue;Ǳ(ț,ϩ.Substring(Ϫ+1).Trim());ȟ++;}return ȟ;}void Ǳ(string ɓ,string Ϭ){string Ο=("dhc"+ɓ).Replace(" ","")
.ToLower();var Φ=new List<string>(Me.CustomData.Replace("\r","").Split('\n'));int ϭ=Φ.Count;for(int Ǟ=0;Ǟ<Φ.Count;Ǟ++)if(
Φ[Ǟ].Trim().ToLower().StartsWith("[drone defaults")){ϭ=Ǟ;break;}string Χ="DHC "+ɓ+"="+Ϭ;for(int Ǟ=0;Ǟ<ϭ;Ǟ++){int Ϫ=Φ[Ǟ].
IndexOf('=');if(Ϫ<0)continue;if(Φ[Ǟ].Substring(0,Ϫ).Replace(" ","").ToLower()==Ο){Φ[Ǟ]=Χ;Me.CustomData=string.Join("\n",Φ);
return;}}if(Φ.Count==1&&Φ[0].Trim()=="")Φ[0]=Χ;else Φ.Insert(ϭ,Χ);Me.CustomData=string.Join("\n",Φ);}void ǲ(string Ϝ,string Ϯ)
{if(!ň||Ϯ==""||Ō)return;if(Me.CubeGrid.CustomName!=Ϯ)Me.CubeGrid.CustomName=Ϯ;int ț=ă.IndexOf("<block>");string ϯ=ă.
Substring(0,ț),ϰ=ă.Substring(ț+7);string Ȝ=ϯ.Replace("<drone>",Ϯ),ȝ=ϰ.Replace("<drone>",Ϯ);bool ϱ=Ϝ!=""&&Ϝ!=Ϯ;string ϲ=ϱ?ϯ.
Replace("<drone>",Ϝ):"",ϳ=ϱ?ϰ.Replace("<drone>",Ϝ):"";var Ȟ=new List<IMyTerminalBlock>();GridTerminalSystem.GetBlocksOfType(Ȟ,ș
=>ș.IsSameConstructAs(Me));foreach(var ș in Ȟ){string ȟ=ș.CustomName;string ȡ=Ƞ(ȟ,Ȝ,ȝ);if(ȡ==null&&ϱ)ȡ=Ƞ(ȟ,ϲ,ϳ);if(ȡ==null
)ȡ=ȟ;string Ο=Ȝ+ȡ+ȝ;if(ȟ!=Ο)ș.CustomName=Ο;}Ą=Ϯ;}static string Ƞ(string ȟ,string Ȝ,string ȝ){if(Ȝ.Length+ȝ.Length==0||ȟ.
Length<Ȝ.Length+ȝ.Length)return null;if(ȟ.StartsWith(Ȝ)&&ȟ.EndsWith(ȝ))return ȟ.Substring(Ȝ.Length,ȟ.Length-Ȝ.Length-ȝ.Length)
;return null;}void ϻ(){if(!Ŵ){ć="";return;}var ϴ=new List<string>();foreach(var ș in Ŝ){if(ș.Closed||!ș.IsFunctional)
continue;var ύ=ș as IMyFlightMovementBlock;if(ύ!=null){if(Math.Abs(ύ.SpeedLimit-ä)>0.5)ύ.SpeedLimit=(float)ä;if(ύ.PrecisionMode
!=ŵ)ύ.PrecisionMode=ŵ;if(ύ.CollisionAvoidance!=Ŷ)ύ.CollisionAvoidance=Ŷ;continue;}var ȵ=ș as IMyOffensiveCombatBlock;if(ȵ
==null)continue;if(ȵ.GetProperty("OffensiveCombatIntercept_OverrideCollisionAvoidance")!=null)ȵ.SetValueBool(
"OffensiveCombatIntercept_OverrideCollisionAvoidance",ń);if(ȵ.UpdateTargetInterval!=ó)ȵ.UpdateTargetInterval=ó;string ϵ=ȑ(Ć);if(ϵ=="closest")ȵ.TargetPriority=
OffensiveCombatTargetPriority.Closest;else if(ϵ=="largest")ȵ.TargetPriority=OffensiveCombatTargetPriority.Largest;else if(ϵ=="smallest")ȵ.
TargetPriority=OffensiveCombatTargetPriority.Smallest;else if(ϵ!="")ϴ.Add("AI Priority '"+Ć+"'? use Closest/Largest/Smallest");if(ą!=
""){var Ϸ=new List<long>();ȵ.GetAttackPatternIds(Ϸ);var ϸ=new List<string>();long Ϲ=-1;foreach(var Ƃ in Ϸ){
IMyAttackPatternComponent Ϻ;if(!ȵ.TryGetSelectedAttackPattern(Ƃ,out Ϻ))continue;string ȟ=Ϻ.AttackPatternName.ToString();ϸ.Add(ȟ);if(Ϲ<0&&ȑ(ȟ).
Contains(ȑ(ą)))Ϲ=Ƃ;}if(Ϲ>=0){if(ȵ.SelectedAttackPattern!=Ϲ)ȵ.SelectedAttackPattern=Ϲ;}else ϴ.Add("AI Pattern '"+ą+
"' not found. Have: "+string.Join(", ",ϸ));}}ć="AI set: "+ä.ToString("0")+" m/s, scan "+ó+"s"+(ą!=""?", "+ą:"")+(Ć!=""?", "+Ć:"")+(ϴ.Count>0?
"\n  WARN: "+string.Join("\n  WARN: ",ϴ):"");W=ć.Split('\n')[0];}void ɋ(){ϻ();if(Ň)foreach(var ș in Ŝ){if(ș.Closed)continue;string ȷ
=ș.BlockDefinition.TypeIdString;if(!(ȷ.Contains("FlightMovement")||ȷ.Contains("OffensiveCombat")||ȷ.Contains(
"DefensiveCombat")))continue;ș.Enabled=true;if(ș.GetProperty("ActivateBehavior")!=null)ș.SetValueBool("ActivateBehavior",true);else{var ȍ
=ș.GetActionWithName("ActivateBehavior_On");if(ȍ!=null)ȍ.Apply(ș);}}ɉ(š);}void Ǿ(){ǖ="";double ϼ=β(ǔ,"Leash",0,0,100000);
GridTerminalSystem.GetBlocksOfType(ǘ,ȍ=>ȍ.IsSameConstructAs(Me)&&ȍ.IsFunctional&&ȍ.Enabled&&ȍ.EnableBroadcasting);IMyRadioAntenna Ͻ=null,ˡ
=null;foreach(var ȍ in ǘ){if(ȍ.EntityId==ǉ)Ͻ=ȍ;if(ˡ==null||ȍ.Radius>ˡ.Radius)ˡ=ȍ;}if(ǉ!=0&&Ͻ==null){ǉ=0;Ǜ=false;Save();}
if(Ͻ!=null&&Math.Abs(Ͻ.Radius-ǚ)>1){Ȓ("Antenna set by hand to "+Ͼ(Ͻ.Radius)+" - kept as its normal range");ǉ=0;Ǜ=true;Ͻ=
null;Save();}float Ͽ=Ͻ!=null?Ǚ:(ˡ!=null?ˡ.Radius:0);double Ѐ=Math.Min(ǝ,Ͽ*0.8),Ё=Ѐ*Ѐ;Vector3D ʁ=Me.GetPosition();bool Ђ=
false;foreach(var Ț in ǆ)if(!Ț.ǃ&&Ț.Ƌ>0&&Ț.Ʃ!="Docked"&&Vector3D.DistanceSquared(Ț.ǀ,ʁ)>Ё)if(!Ђ)Ǜ=false;if(Ͻ!=null){if(!Ђ||ϼ
<=0){Ͻ.Radius=Ǚ;Ȓ("Antenna back to "+Ͼ(Ǚ)+(Ђ?" (leash off)":" - drones home"));ǉ=0;Save();return;}ǖ="Antenna: "+Ͼ(Ͻ.Radius
)+" for leash "+Ͼ(ϼ)+" (normal "+Ͼ(Ǚ)+")"+(Ͻ.Radius<ϼ?" - CAPPED, below the leash":"");return;}if(ˡ==null||ϼ<=0)return;if
(ˡ.Radius>=ϼ){ǖ="Antenna: "+Ͼ(ˡ.Radius)+" covers leash "+Ͼ(ϼ);return;}if(!Ђ||Ǜ){ǖ="Antenna: "+Ͼ(ˡ.Radius)+" (raised to "+
Ͼ(ϼ*(1+ǜ))+" while drones are out)";return;}Ǚ=ˡ.Radius;ˡ.Radius=(float)(ϼ*(1+ǜ));ǚ=ˡ.Radius;ǉ=ˡ.EntityId;Ȓ("Antenna "+Ͼ(Ǚ
)+" -> "+Ͼ(ǚ)+" for leash "+Ͼ(ϼ)+(ǚ<ϼ?" (block maximum)":""));Save();}static string Ͼ(double Ȼ)=>Ȼ>=1000?(Ȼ/1000).
ToString("0.#")+" km":Ȼ.ToString("0")+" m";void Υ(MyIGCMessage Μ){if(!(Μ.Data is MyTuple<MyTuple<string,string,long,string,
string,bool>,MyTuple<int,string,string,string>,MyTuple<Vector3D,double,long,Vector3D>>))return;var ɂ=(MyTuple<MyTuple<string,
string,long,string,string,bool>,MyTuple<int,string,string,string>,MyTuple<Vector3D,double,long,Vector3D>>)Μ.Data;var ˁ=ɂ.Item1
;if(ȑ(ˁ.Item1)!=ȑ(ø)||ˁ.Item2!=T)return;ǅ Ǫ=null;foreach(var Ț in ǆ)if(Ț.Ƃ==ˁ.Item3){Ǫ=Ț;break;}bool Ѓ=Ǫ==null;if(Ѓ){Ǫ=
new ǅ();Ǫ.Ƃ=ˁ.Item3;Ǫ.Ʊ=µ;ǆ.Add(Ǫ);}bool Є=Ǫ.ǃ,Ѕ=Ǫ.ƽ==0,І=!Ǫ.ǂ;int Ї=Ǫ.ƻ;Ǫ.ƽ=Μ.Source;Ǫ.Ƌ=µ;Ǫ.ǃ=false;Ǫ.ǂ=ˁ.Item6;Ǫ.ƻ=Math.
Max(0,Math.Min(3,ɂ.Item2.Item1));Ǫ.Ʃ=ɂ.Item2.Item2;Ǫ.ƪ=ɂ.Item2.Item3;Ǫ.ƭ=ɂ.Item2.Item4;Ǫ.ǀ=ɂ.Item3.Item1;Ǫ.Ʋ=ɂ.Item3.Item2;
Ǫ.ƾ=ɂ.Item3.Item3;Ǫ.ǁ=ɂ.Item3.Item4;if(Ǫ.ƾ>ǈ)ǈ=Ǫ.ƾ;string Ј=ˁ.Item4,Љ=ˁ.Item5;if(!Ǫ.ǂ){Ǫ.Ƨ=Ј;Ǫ.ƨ=Њ(Љ)?"":Љ;}else if(Ѓ||Є
||Ѕ||І){if(Ѓ||Є||Ǫ.Ƨ=="")Ǫ.Ƨ=Ј!=""&&!Ћ(Ј,Ǫ)?Ј:Ќ(Ǫ);else if(Ћ(Ǫ.Ƨ,Ǫ))Ǫ.Ƨ=Ќ(Ǫ);string Ο=Ѓ||Є?Љ:(Ǫ.ƨ!=""?Ǫ.ƨ:Љ);Ǫ.ƨ=!Њ(Ο)&&Ѝ(
Ο)>=0&&!Ў(Ο,Ǫ)?ď[Ѝ(Ο)]:"";ǆ.RemoveAll(Ț=>Ț!=Ǫ&&Ț.ǃ&&ȑ(Ț.Ƨ)==ȑ(Ǫ.Ƨ));if(Ǫ.ƨ==""&&Ǫ.Ʀ=="")Ǫ.ƨ=Џ(Ǫ)??"";if(Ǫ.ƨ==""&&Ǫ.Ʀ==""
&&Ǫ.ƻ<=1)Ǫ.ƨ=А(Ǫ)??"";}else if(!Њ(Љ)&&ȑ(Љ)!=ȑ(Ǫ.ƨ)&&µ-Ǫ.Ƴ>8){string ƪ=ȗ(Ǫ,Љ);if(ƪ!=""){Ȓ(Ǫ.Ƨ+": can't move to "+Љ+" ("+ƪ+
") - kept "+(Ǫ.ƨ==""?"reserve":Ǫ.ƨ));Ǫ.Ʈ="Can't move to "+Љ+": "+ƪ;Ǫ.Ƴ=-99;}}if(Ǫ.Ɖ==0&&Ǫ.Ʃ=="Docked"&&Б(Ǫ)){Ǫ.Ɖ=++Ɨ;Save();}IGC.
SendUnicastMessage(Ǫ.ƽ,I,Ǫ.Ɖ>0?Ǫ.Ɖ:100000+ǆ.IndexOf(Ǫ));if(Ѓ)Ȓ(Ǫ.Ƨ+" joined"+(Ǫ.ǂ?(Ǫ.ƨ!=""?" -> "+Ǫ.ƨ:" (reserve)"):" (hand-set "+Љ+")"));
else if(Є)Ȓ(Ǫ.Ƨ+" is back");else if(Ї!=Ǫ.ƻ&&!Ѕ)Ȓ(Ǫ.Ƨ+": "+Ɓ[Ǫ.ƻ]+(Ǫ.ƪ!=""?" - "+Ǫ.ƪ:""));if(Ǫ.ǂ&&(Ј!=Ǫ.Ƨ||ȑ(Љ)!=ȑ(Ǫ.ƨ==""?
"reserve":Ǫ.ƨ)))В(Ǫ);}static bool Г(string ɠ){string ȟ=ȑ(ɠ);return ȟ=="all"||ȟ=="any";}void Ȥ(List<IMyShipConnector>ȣ){var Д=new
List<IMyShipConnector>();var Е=new HashSet<string>();foreach(var ƃ in ȣ){string Λ=ǳ(ƃ.CustomData,"Connect");if(Λ=="")
continue;if(Г(Λ))Д.Add(ƃ);else Е.Add(ȑ(Λ));}var Ж=new List<IMyShipConnector>();var З=new HashSet<string>();int И=0;foreach(var ƃ
in ȣ){string Λ=ȑ(ǳ(ƃ.CustomData,"Connect"));if(Λ!="charging"&&!Λ.StartsWith("charging_"))continue;И++;if(Λ=="charging"||!З
.Add(Λ))Ж.Add(ƃ);}if(И>1)Д.AddRange(Ж);if(Д.Count==0)return;Д.Sort((ȍ,ș)=>{if(ȍ.Position.X!=ș.Position.X)return ȍ.
Position.X-ș.Position.X;if(ȍ.Position.Y!=ș.Position.Y)return ȍ.Position.Y-ș.Position.Y;return ȍ.Position.Z-ș.Position.Z;});int ȟ
=1,Й=1;foreach(var ƃ in Д){bool ϓ=ȑ(ǳ(ƃ.CustomData,"Connect")).StartsWith("charging");string К;do{К=ϓ?"Charging_"+Й++:Л(Ǔ
,ȟ++);}while(Е.Contains(ȑ(К)));Е.Add(ȑ(К));ȸ(ƃ,"Connect",К);Ȓ(ƃ.CustomName+": DHC Connect -> "+К);}}bool ȳ(
IMyShipConnector ƃ,Vector3D ȍ){var ɴ=ƃ.CubeGrid;double М=Math.Abs(Vector3D.Dot(ɴ.GridIntegerToWorld(ƃ.Max)-ɴ.GridIntegerToWorld(ƃ.Min),ȍ
));return ɴ.CubeExists(ɴ.WorldToGridInteger(ƃ.GetPosition()+ȍ*(М/2+ɴ.GridSize)));}void Ȫ(IMyTerminalBlock ș,string ɓ){
string Ο=("dhc"+ɓ).ToLower();var Н=new List<string>();foreach(var Λ in ș.CustomData.Replace("\r","").Split('\n')){int Ϫ=Λ.
IndexOf('=');if(Ϫ<0||Λ.Substring(0,Ϫ).Replace(" ","").ToLower()!=Ο)Н.Add(Λ);}ș.CustomData=string.Join("\n",Н);}void ȸ(
IMyTerminalBlock ș,string ɓ,string Ϭ){string Ο=("dhc"+ɓ).Replace(" ","").ToLower();var Φ=new List<string>(ș.CustomData.Replace("\r","").
Split('\n'));string Χ="DHC "+ɓ+"="+Ϭ;for(int Ǟ=0;Ǟ<Φ.Count;Ǟ++){int Ϫ=Φ[Ǟ].IndexOf('=');if(Ϫ>=0&&Φ[Ǟ].Substring(0,Ϫ).Replace(
" ","").ToLower()==Ο){Φ[Ǟ]=Χ;ș.CustomData=string.Join("\n",Φ);return;}}if(Φ.Count==1&&Φ[0].Trim()=="")Φ[0]=Χ;else Φ.Add(Χ);
ș.CustomData=string.Join("\n",Φ);}static int Ȩ(string ɠ){string ȟ=ȑ(ɠ);for(int Ǟ=0;Ǟ<6;Ǟ++)if(ȟ==ȴ[Ǟ].ToLower())return Ǟ;
return-1;}static Vector3D Ʉ(Vector3D Ƀ,MatrixD ș){Vector3D ɔ=Math.Abs(Vector3D.Dot(Ƀ,ș.Up))<0.5?ș.Up:ș.Forward;return Vector3D
.Normalize(ɔ-Ƀ*Vector3D.Dot(ɔ,Ƀ));}MatrixD ɥ(IMyShipConnector ɤ){Vector3D Ȱ=-ŗ.WorldMatrix.Forward;return MatrixD.
CreateWorld(ɤ.GetPosition(),Ȱ,Ʉ(Ȱ,ɤ.WorldMatrix));}static bool Њ(string ɂ){string ȟ=ȑ(ɂ);return ȟ==""||ȟ=="auto"||ȟ=="reserve";}int
Ѝ(string Ȧ){string ț=ȑ(Ȧ);int Ǟ=Ď.IndexOf(ț),О,ɖ,Ͱ=-1,П=0;if(Ǟ>=0)return Ǟ;ț=ț.Replace("_","").Replace("-","");bool Р=int
.TryParse(ț,out О);for(Ǟ=0;Ǟ<Ď.Count;Ǟ++){string ɂ=Ď[Ǟ].Replace("_","").Replace("-","");if(ɂ==ț)return Ǟ;int ȷ=ɂ.Length;
while(ȷ>0&&char.IsDigit(ɂ[ȷ-1]))ȷ--;if(Р&&int.TryParse(ɂ.Substring(ȷ),out ɖ)&&ɖ==О){Ͱ=Ǟ;П++;}}return П==1?Ͱ:-1;}bool Ћ(string
Ƨ,ǅ С){foreach(var Ț in ǆ)if(Ț!=С&&!Ț.ǃ&&ȑ(Ț.Ƨ)==ȑ(Ƨ))return true;return false;}bool Ў(string ƨ,ǅ С){foreach(var Ț in ǆ)
if(Ț!=С&&!Ț.ǃ&&Ț.ƻ!=3&&(ȑ(Ț.ƨ)==ȑ(ƨ)&&Ț.ƨ!=""||ȑ(Ț.Ʀ)==ȑ(ƨ)&&Ț.Ʀ!=""))return true;return false;}string Ќ(ǅ С){for(int ȟ=1;
ȟ<1000;ȟ++){string К=Т(ȟ);if(!Ћ(К,С)){ǆ.RemoveAll(Ț=>Ț!=С&&Ț.ǃ&&ȑ(Ț.Ƨ)==ȑ(К));return К;}}return"Drone-"+С.Ƃ;}string Т(int
ȟ)=>Л(ǒ,ȟ);static string Л(string ʓ,int ȟ){int ȍ=ʓ.IndexOf('#');if(ȍ<0)return ʓ+ȟ;int ș=ȍ;while(ș<ʓ.Length&&ʓ[ș]=='#')ș++
;return ʓ.Substring(0,ȍ)+ȟ.ToString().PadLeft(ș-ȍ,'0')+ʓ.Substring(ș);}void В(ǅ Ǫ){if(Ǫ.ƽ==0||µ-Ǫ.Ƴ<2)return;Ǫ.Ƴ=µ;IGC.
SendUnicastMessage(Ǫ.ƽ,E,new MyTuple<string,string,string,string,string>(ø,T,Ǫ.Ƨ,Ǫ.ƨ,ǔ+"\n!"+Ǫ.Ʈ));Ǫ.Ʈ="";}void ǹ(){foreach(var Ǫ in ǆ){if
(Ǫ.ǃ)continue;if(µ-Ǫ.Ƌ>ǋ){Ǫ.ǃ=true;Ȓ(Ǫ.Ƨ+" LOST (silent "+(ǋ/60).ToString("0.#")+" min)"+(Ǫ.ƨ!=""?" - "+Ǫ.ƨ+" released":
""));if(Ǫ.ǂ){Ǫ.ƨ="";Ǫ.Ʀ="";}continue;}if(Ǫ.ǂ&&Ǫ.ƻ==3&&Ǫ.ƨ!=""){Ȓ(Ǫ.Ƨ+" nonfunctional - "+Ǫ.ƨ+" released");Ǫ.ƨ="";Ǫ.Ƴ=-99;В
(Ǫ);}}foreach(var Ǫ in ǆ)Ǫ.Ǆ=!Ǫ.ǃ&&Ǫ.ƨ!=""&&Ў(Ǫ.ƨ,Ǫ);var У=ǆ.FindAll(Ț=>!Ț.ǃ&&Ț.ǂ&&Ț.ƨ==""&&Ț.Ʀ==""&&(Ț.ƻ<=1||Џ(Ț)!=null)
&&Ț.ƽ!=0);У.Sort((ɖ,ɗ)=>ɖ.Ʋ!=ɗ.Ʋ?ɗ.Ʋ.CompareTo(ɖ.Ʋ):ɖ.Ʊ.CompareTo(ɗ.Ʊ));foreach(var Ǫ in У){string ɂ=Џ(Ǫ)??А(Ǫ);if(ɂ==null
)continue;Ǫ.ƨ=ɂ;Ǫ.Ƴ=-99;Ȓ(Ǫ.Ƨ+" assigned "+ɂ);В(Ǫ);}}void Ǻ(){foreach(var Ǫ in ǆ){if(Ǫ.ǃ||!Ǫ.ǂ)continue;if(Ǫ.Ʀ!=""){int ț
=Ď.IndexOf(ȑ(Ǫ.Ʀ));if(ț<0||!č[ț].IsWorking||Ǫ.ƻ==3)continue;Ǫ.ƨ=ď[ț];Ǫ.Ʀ="";Ǫ.Ű="";Ǫ.Ƴ=-99;Ȓ(Ǫ.ƨ+" works again - "+Ǫ.Ƨ+
" takes it back");В(Ǫ);continue;}if(Ǫ.ƨ=="")continue;int Ǟ=Ď.IndexOf(ȑ(Ǫ.ƨ));if(Ǟ>=0&&(č[Ǟ].IsWorking||č[Ǟ].Status==
MyShipConnectorStatus.Connected)){Ǫ.Ư=-1;continue;}if(Ǫ.Ư<0){Ǫ.Ư=µ;continue;}if(µ-Ǫ.Ư<10)continue;Ǫ.Ʀ=Ǫ.ƨ;Ǫ.ƨ="";Ǫ.Ư=-1;Ǫ.Ƴ=-99;Ȓ(Ǫ.Ʀ+
" broken or missing - "+Ǫ.Ƨ+" waits at parking");В(Ǫ);}var ɇ=Me.CubeGrid.WorldVolume;foreach(var Ǫ in ǆ){if(Ǫ.ǃ||Ǫ.ƨ==""||Ǫ.Ʃ!="Holding"||µ-Ǫ.Ƌ
>15||µ-Ǫ.ư<60||Ǫ.ƻ>=2)continue;int Ǟ=Ď.IndexOf(ȑ(Ǫ.ƨ));if(Ǟ<0||!č[Ǟ].IsWorking||č[Ǟ].Status==MyShipConnectorStatus.
Connected)continue;if(Vector3D.Distance(Ǫ.ǀ,ɇ.Center)-ɇ.Radius>ƛ)continue;Vector3D Ф=č[Ǟ].GetPosition();double Х=Ė[Ǟ]+20;if(ǆ.
Exists(Ț=>Ț!=Ǫ&&!Ț.ǃ&&µ-Ț.Ƌ<15&&Ț.Ʃ!="Docked"&&Ț.Ʃ!="Holding"&&Ț.Ʃ!="Abort"&&Vector3D.Distance(Ț.ǀ,Ф)<Х))continue;Ǫ.ư=µ;Ȓ(Ǫ.ƨ+
" empty - calling "+Ǫ.Ƨ+" in");ȓ("HOME",Ǫ.Ƨ);break;}}void ǻ(){var Ж=new List<int>();for(int Ǟ=0;Ǟ<č.Count;Ǟ++)if(!č[Ǟ].Closed&&č[Ǟ].
IsWorking&&Ď[Ǟ].StartsWith("charging")&&Ě[Ǟ]!=2)Ж.Add(Ǟ);var Ц=new List<ǅ>();foreach(var Ǫ in ǆ){bool Ч=!Ǫ.ǃ&&Ǫ.ǂ&&Ǫ.ƨ==""&&Ǫ.ƻ<3
&&Ǫ.Ʃ!="Out";if(!Ч){Ǫ.Ű="";Ǫ.Ƽ=-1;Ǫ.Ʒ=-1;}else if(Ǫ.ƽ!=0&&µ-Ǫ.Ƌ<15)Ц.Add(Ǫ);}if(ņ||(Ж.Count==0&&Ǖ==""))return;bool Ш=false
;foreach(var Ǫ in Ц){var Ϛ=GridTerminalSystem.GetBlockWithId(Ǫ.Ƃ)as IMyProgrammableBlock;int Ϥ=-1;if(Ϛ!=null)foreach(int
Ǟ in Ж)if(č[Ǟ].Status==MyShipConnectorStatus.Connected&&č[Ǟ].OtherConnector!=null&&č[Ǟ].OtherConnector.CubeGrid==Ϛ.
CubeGrid){Ϥ=Ǟ;break;}if(µ-Ǫ.ƹ<30){if(Ϥ>=0)Ш=true;continue;}if(Ϥ>=0){if(Ǫ.Ʒ<0||ȑ(Ǫ.Ű)!=Ď[Ϥ]){Ǫ.Ű=ď[Ϥ];Ǫ.Ʒ=µ;}Ǫ.Ƹ=µ;}else{Ǫ.Ʒ=-1;
if(Ǫ.Ű!=""&&(!Ж.Exists(Ǟ=>Ď[Ǟ]==ȑ(Ǫ.Ű))||µ-Ǫ.Ƹ>300))Ǫ.Ű="";}}bool Щ=false;foreach(int Ǟ in Ж){if(č[Ǟ].Status==
MyShipConnectorStatus.Connected||Ц.Exists(Ț=>ȑ(Ț.Ű)==Ď[Ǟ]))continue;Щ=true;var ʑ=Ъ(Ц,Ǟ);if(ʑ==null)continue;ʑ.Ű=ď[Ǟ];ʑ.Ƹ=µ;ʑ.ƺ=-99;Ȓ(ʑ.Ƨ+
" -> "+ʑ.Ű+" (charge "+Ы(ʑ)+"%)");}if(!Щ&&!Ш)foreach(int Ǟ in Ж){var Ϥ=Ц.Find(Ț=>ȑ(Ț.Ű)==Ď[Ǟ]&&Ț.Ʒ>=0);var ʑ=Ъ(Ц,Ǟ);if(Ϥ==null
||ʑ==null||µ-Ϥ.Ʒ<ǐ)continue;if(Ц.Exists(Ț=>Ț.Ʒ>=0&&Ț.Ʋ>Ϥ.Ʋ&&µ-Ț.Ʒ>=ǐ))continue;if((Ы(Ϥ)<Ǎ&&Ы(ʑ)>=ǎ)||Ы(Ϥ)-Ы(ʑ)<Ǐ)continue;
Ȓ(Ϥ.Ƨ+" leaves "+Ϥ.Ű+" ("+Ы(Ϥ)+"%) for "+ʑ.Ƨ+" ("+Ы(ʑ)+"%)");Ϥ.Ű="";Ϥ.Ʒ=-1;Ϥ.ƹ=µ;Ϥ.ƺ=-99;break;}foreach(var Ǫ in Ц)if(Ǫ.Ű
!="")Ǫ.Ƽ=-1;foreach(var Ǫ in Ц){if(Ǫ.Ű==""&&Ǫ.Ƽ<0){int ȟ=0;while(ǆ.Exists(Ț=>Ț!=Ǫ&&Ț.Ƽ==ȟ))ȟ++;Ǫ.Ƽ=ȟ;}if(µ-Ǫ.ƺ<4)continue;
Ǫ.ƺ=µ;IGC.SendUnicastMessage(Ǫ.ƽ,G,new MyTuple<string,string,string,Vector3D>(ø,T,Ǫ.Ű,Ь(Math.Max(0,Ǫ.Ƽ))));}}static int Ы
(ǅ Ǫ)=>Ǫ.Ʋ<0?100:(int)(Ǫ.Ʋ*100);ǅ Ъ(List<ǅ>Ц,int ƨ){string Ⱥ=ȹ(ƨ);ǅ ˡ=null;foreach(var Ț in Ц){if(Ț.Ű!=""||µ-Ț.ƹ<30||(Ț.Ʀ
!=""&&Ы(Ț)>=ǎ))continue;double ǁ=Ⱥ=="Up"?Ț.ǁ.X:Ⱥ=="Down"?Ț.ǁ.Z:Ț.ǁ.Y;if(ǁ<1.2)continue;if(ˡ==null||Ы(Ț)<Ы(ˡ))ˡ=Ț;}return ˡ
;}Vector3D Ь(int Ƽ){MatrixD Ȼ=Me.WorldMatrix;Vector3D ɵ=Ĵ?ě:Ȼ.Up;Vector3D Э=Math.Abs(Vector3D.Dot(Ȼ.Forward,ɵ))<0.7?Ȼ.
Forward:Ȼ.Up;Э=Vector3D.Normalize(Э-ɵ*Vector3D.Dot(Э,ɵ));Vector3D Ю=Vector3D.Cross(Э,ɵ);Vector3D ʓ=Ȼ.Translation;var ɴ=Ǖ.Split(
':');double ɖ,ɗ,Я;if(ɴ.Length>=5&&ȑ(ɴ[0])=="gps"&&double.TryParse(ɴ[2],out ɖ)&&double.TryParse(ɴ[3],out ɗ)&&double.TryParse
(ɴ[4],out Я))ʓ=new Vector3D(ɖ,ɗ,Я);else{bool а=false;foreach(var б in Ǖ.Split(',')){var ʑ=б.Trim().Split(new[]{' '},
StringSplitOptions.RemoveEmptyEntries);double ɂ;if(ʑ.Length<2||!double.TryParse(ʑ[1],out ɂ))continue;string ț=ʑ[0].ToLower();Vector3D Ƅ=ț
=="up"?ɵ:ț=="down"?-ɵ:ț=="forward"?Э:ț=="back"?-Э:ț=="right"?Ю:ț=="left"?-Ю:Vector3D.Zero;ʓ+=Ƅ*ɂ;а|=Ƅ!=Vector3D.Zero;}if(!
а)ʓ+=ɵ*200;}int в=Ƽ%5;double ɼ=(в+1)/2*(в%2==1?1:-1);return ʓ+Ю*(ɼ*Ǒ)+Э*(Ƽ/5*Ǒ);}string ȹ(int Ǟ){if(Ě[Ǟ]==2)return"";
string ȯ=ǳ(č[Ǟ].CustomData,"PadClass");if(ȯ!="")return ȑ(ȯ)=="up"?"Up":ȑ(ȯ)=="down"?"Down":ȑ(ȯ)=="side"?"Side":ȯ;Vector3D Ȱ=č[
Ǟ].WorldMatrix.GetDirectionVector((Base6Directions.Direction)ę[Ǟ]);double ɂ=Vector3D.Dot(Ȱ,ě);return ɂ>0.7?"Up":ɂ<-0.7?
"Down":"Side";}static bool г(string ƭ,string Ⱥ){string ȷ=ȑ(ƭ);return ȷ==""||ȷ=="any"||ȷ==ȑ(Ⱥ);}string А(ǅ Ǫ){var ρ=new List<
int>();for(int Ǟ=0;Ǟ<č.Count;Ǟ++)ρ.Add(Ǟ);ρ.Sort((ȍ,ș)=>ȥ(Ď[ȍ],Ď[ș]));for(int д=0;д<(Ĵ?2:1);д++)foreach(int Ǟ in ρ){if(č[Ǟ]
.Closed||!č[Ǟ].IsWorking)continue;if(Ď[Ǟ].StartsWith("charging"))continue;if(Ě[Ǟ]==2)continue;string Ⱥ=ȹ(Ǟ);if(д==0&&!г(Ǫ
.ƭ,Ⱥ))continue;if(д==1&&Ⱥ!="Up"&&Ⱥ!="Side"&&Ⱥ!="Down")continue;double ǁ=Ⱥ=="Up"?Ǫ.ǁ.X:Ⱥ=="Down"?Ǫ.ǁ.Z:Ǫ.ǁ.Y;if(ǁ<1.2)
continue;if(Ў(ď[Ǟ],null))continue;if(č[Ǟ].Status==MyShipConnectorStatus.Connected)continue;return ď[Ǟ];}return null;}void ȓ(
string ƫ,string Ƭ){string ȷ=Ƭ==""?"all":ȑ(Ƭ);ǈ++;int ȟ=0;foreach(var Ǫ in ǆ){if(Ǫ.ǃ||!(ȷ=="all"||ȑ(Ǫ.Ƨ)==ȷ||(Ǫ.ƨ!=""&&ȑ(Ǫ.ƨ)==
ȷ)))continue;Ǫ.ƫ=ƫ;Ǫ.ƿ=ǈ;Ǫ.ƴ=µ;Ǫ.Ƭ=ȷ;Ǫ.Ƶ=-99;ȟ++;}IGC.SendBroadcastMessage(B,new MyTuple<string,string,string,string,long
>(ø,T,ȷ,ƫ,ǈ));Ǽ();W=(ƫ=="LAUNCH"?"ATTACK ":"RECALL ")+ȷ+" sent to "+ȟ+" drone(s)";Ȓ(W);}void Ǽ(){foreach(var Ǫ in ǆ){if(Ǫ
.ǃ||Ǫ.ƽ==0||Ǫ.ƿ==0||Ǫ.ƾ>=Ǫ.ƿ)continue;if(µ-Ǫ.ƴ>120||µ-Ǫ.Ƶ<4)continue;Ǫ.Ƶ=µ;IGC.SendUnicastMessage(Ǫ.ƽ,B,new MyTuple<
string,string,string,string,long>(ø,T,Ǫ.Ƭ,Ǫ.ƫ,Ǫ.ƿ));}}string Џ(ǅ Ǫ){var Ϛ=GridTerminalSystem.GetBlockWithId(Ǫ.Ƃ)as
IMyProgrammableBlock;if(Ϛ==null)return null;for(int Ǟ=0;Ǟ<č.Count;Ǟ++){var ȵ=č[Ǟ].OtherConnector;if(č[Ǟ].Status!=MyShipConnectorStatus.
Connected||ȵ==null||ȵ.CubeGrid!=Ϛ.CubeGrid)continue;if(Ў(ď[Ǟ],Ǫ)||Ď[Ǟ].StartsWith("charging"))return null;return ď[Ǟ];}return
null;}bool Б(ǅ Ǫ){var Ϛ=GridTerminalSystem.GetBlockWithId(Ǫ.Ƃ)as IMyProgrammableBlock;if(Ϛ==null)return false;foreach(var ɂ
in č)if(ɂ.Status==MyShipConnectorStatus.Connected&&ɂ.OtherConnector!=null&&ɂ.OtherConnector.CubeGrid==Ϛ.CubeGrid)return
true;return false;}string ȗ(ǅ Ǫ,string ƨ){int е=Ѝ(ƨ);if(е<0)return"no such dock";if(Ў(ď[е],Ǫ))return"taken";if(Ě[е]==2)
return"facing unknown";if(Ď[е].StartsWith("charging"))return"charging dock";if(Ǫ.ƻ==3)return"drone nonfunctional";Ȓ(Ǫ.Ƨ+
" moved "+(Ǫ.ƨ==""?"reserve":Ǫ.ƨ)+" -> "+ď[е]);Ǫ.ƨ=ď[е];Ǫ.Ƴ=-99;В(Ǫ);return"";}ǅ ȕ(string ɓ){string ț=ȑ(ɓ);foreach(var Ț in ǆ)if(
ȑ(Ț.Ƨ)==ț)return Ț;foreach(var Ț in ǆ)if(Ț.ƨ!=""&&ȑ(Ț.ƨ)==ț)return Ț;return null;}void Ȓ(string Ȼ){Ǉ.Add(DateTime.Now.
ToString("HH:mm")+" "+Ȼ);if(Ǉ.Count>60)Ǉ.RemoveAt(0);}void Ǥ()=>GridTerminalSystem.GetBlocksOfType(Ǘ,ș=>ș.IsSameConstructAs(Me)
&&ș is IMyTextSurfaceProvider&&ǳ(ș.CustomData,"Display")!="");void с(){bool ж=µ-À>=3;if(ж)À=µ;foreach(var ș in Ǘ){if(ș.
Closed)continue;string з=ȑ(ǳ(ș.CustomData,"Display"));int и=(int)β(ș.CustomData,"Screen",1,1,10);IMyTextSurface й;if(ș is
IMyTextPanel)й=(IMyTextSurface)ș;else{var ο=(IMyTextSurfaceProvider)ș;if(и>ο.SurfaceCount)continue;й=ο.GetSurface(и-1);}й.
ContentType=VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;й.Font="Monospace";List<string>Φ;int к=0;if(з.StartsWith("roster"))
{Φ=л();к=2;з="ROSTER";}else if(з.StartsWith("diag")||з.StartsWith("docks")){Φ=м();з="DIAG";}else if(з.StartsWith("log")){
Φ=new List<string>(Ǉ);Φ.Reverse();з="LOG";}else{Φ=new List<string>{"Unknown DHC Display="+ǳ(ș.CustomData,"Display"),
"Use Roster, Diag or Log"};з="?";}int о=ǳ(ș.CustomData,"Lines")!=""?(int)β(ș.CustomData,"Lines",15,3,200):н(й);int п=Math.Max(1,о-1-к),р=Math.Max
(0,Φ.Count-к);long ɓ=ș.EntityId*10+и;int Ф;ĳ.TryGetValue(ɓ,out Ф);if(р<=п)Ф=0;else if(ж)Ф=Ф>=р-п?0:Math.Min(Ф+Math.Max(1,
п/3),р-п);ĳ[ɓ]=Ф;var Ǩ=new StringBuilder();Ǩ.AppendLine(ø+" - "+з+(р>п?"  "+(Ф+1)+"-"+Math.Min(р,Ф+п)+"/"+р:""));for(int
Ǟ=0;Ǟ<к&&Ǟ<Φ.Count;Ǟ++)Ǩ.AppendLine(Φ[Ǟ]);for(int Ǟ=к+Ф;Ǟ<Math.Min(Φ.Count,к+Ф+п);Ǟ++)Ǩ.AppendLine(Φ[Ǟ]);й.WriteText(Ǩ.
ToString());}}static int н(IMyTextSurface ɠ){var т=ɠ.MeasureStringInPixels(new StringBuilder("Xg"),ɠ.Font,ɠ.FontSize);if(т.Y<1)
return 15;float ˁ=ɠ.SurfaceSize.Y*(1-ɠ.TextPadding/50f);return Math.Max(3,(int)(ˁ/т.Y));}List<string>м(){var у=new List<string
>();var ф=new List<string>();foreach(var ʑ in ù.Split('\n'))if(ʑ.Trim()!="")ф.Add(ʑ.Replace("WARNING: ",""));if(!Ĵ)ф.Add(
"Up is assumed ("+û+") - DHC PadClass=Up on a standard connector facing up, or DHC BaseUp=");if(ú.StartsWith("Estimated"))ф.Add(
"Moving base without Remote Control - docking less precise");foreach(var Ț in ǆ){if(Ț.ǃ){ф.Add(Ț.Ƨ+": LOST");continue;}if(Ț.ƻ!=0)ф.Add(Ț.Ƨ+": "+Ɓ[Ț.ƻ]+(Ț.ƪ!=""?" - "+Ț.ƪ:""));if(Ț
.Ǆ)ф.Add(Ț.Ƨ+": dock conflict on "+Ț.ƨ);if(Ț.ƨ!=""&&Ѝ(Ț.ƨ)<0)ф.Add(Ț.Ƨ+": asks for dock '"+Ț.ƨ+"' - no dock by that name"
);if(Ћ(Ț.Ƨ,Ț))ф.Add(Ț.Ƨ+": two drones use this name - give one a different DHC Name=");if(Ț.ƿ>Ț.ƾ&&µ-Ț.ƴ<120)ф.Add(Ț.Ƨ+
": hasn't confirmed "+(Ț.ƫ=="LAUNCH"?"ATTACK":"RECALL")+" yet");}у.Add(ф.Count==0?"No issues":"ISSUES ("+ф.Count+")");foreach(var Ǟ in ф)у.
Add(" ! "+Ǟ);у.Add("");у.Add("Up: "+û+"   Velocity: "+ú);var ц=х();for(int Ǟ=1;Ǟ<ц.Count;Ǟ++)у.Add(ц[Ǟ]);foreach(var ч in ı
)у.Add("Pad type "+ч.Key+": face "+ȴ[ч.Value]+" (from "+Ĳ[ч.Key]+")");var ϛ=ǔ.Split(new[]{'\n'},StringSplitOptions.
RemoveEmptyEntries);у.Add("Drone defaults: "+ϛ.Length+" line(s)");foreach(var ɂ in ϛ)у.Add("   "+ɂ);у.Add("Script: "+Runtime.LastRunTimeMs
.ToString("0.00")+" ms  "+Runtime.CurrentInstructionCount+"/"+Runtime.MaxInstructionCount+" instr");у.Add("Recent:");for(
int Ǟ=Ǉ.Count-1;Ǟ>=0&&Ǟ>=Ǉ.Count-5;Ǟ--)у.Add("   "+Ǉ[Ǟ]);return у;}List<string>л(){var ш=new List<ǅ>(ǆ);ш.Sort((ȍ,ș)=>{int
щ=ȍ.ǃ?2:ȍ.ƨ==""?1:0,ъ=ș.ǃ?2:ș.ƨ==""?1:0;if(щ!=ъ)return щ-ъ;return щ==0?ȥ(ȑ(ȍ.ƨ),ȑ(ș.ƨ)):ȥ(ȑ(ȍ.Ƨ),ȑ(ș.Ƨ));});var у=new
List<string>();int ы=0,Ц=0,ǃ=0;foreach(var Ǫ in ш){if(Ǫ.ǃ)ǃ++;else if(Ǫ.ƨ=="")Ц++;else ы++;}у.Add("Docked crew "+ы+
"  Reserve "+Ц+"  Lost "+ǃ);у.Add("NAME       DOCK     STATUS          STATE      BATT");Vector3D ʁ=Me.GetPosition();foreach(var Ǫ
in ш){string ь=Ǫ.ǃ?Ɓ[4]:Ɓ[Ǫ.ƻ];if(Ǫ.Ǆ)ь="DOCK CONFLICT";string ϋ=Ǫ.Ʋ<0?"  -":(Ǫ.Ʋ*100).ToString("0").PadLeft(3)+"%";у.Add(
э(Ǫ.Ƨ,10)+" "+э(Ǫ.ƨ!=""?Ǫ.ƨ:Ǫ.ǃ?"-":Ǫ.Ű!=""?"charge":"reserve",8)+" "+э(ь,15)+" "+э(Ǫ.ǃ?"":Ǫ.Ʃ,10)+" "+ϋ);double ю=µ-Ǫ.Ƌ;
if(Ǫ.Ű!="")у.Add("   "+(Ǫ.Ʒ>=0?"on ":"going to ")+Ǫ.Ű);if(!Ǫ.ǃ&&Ǫ.ƪ!=""&&Ǫ.ƻ!=0)у.Add("   "+Ǫ.ƪ);if(!Ǫ.ǃ&&ю>15)у.Add(
"   last heard "+я(ю)+" ago");if((Ǫ.ǃ||Ǫ.ƻ==3)&&Ǫ.ǀ!=Vector3D.Zero){у.Add("   "+(Vector3D.Distance(ʁ,Ǫ.ǀ)/1000).ToString("0.0")+
" km  GPS:"+Ǫ.Ƨ+":"+Ǫ.ǀ.X.ToString("0")+":"+Ǫ.ǀ.Y.ToString("0")+":"+Ǫ.ǀ.Z.ToString("0")+":");}}if(ǆ.Count==0)у.Add(
"(no drones heard yet)");return у;}string ѐ(int Ǟ)=>Ě[Ǟ]==2?"?":ȹ(Ǟ)+(Ě[Ǟ]==1?"?":"");List<string>х(){var у=new List<string>();var ρ=new List<
int>();for(int Ǟ=0;Ǟ<č.Count;Ǟ++)ρ.Add(Ǟ);ρ.Sort((ȍ,ș)=>ȥ(Ď[ȍ],Ď[ș]));у.Add("Up: "+û);foreach(int Ǟ in ρ){if(č[Ǟ].Closed)
continue;string ё=Ď[Ǟ].StartsWith("charging")?"(charging)":"free";foreach(var Ț in ǆ)if(!Ț.ǃ&&ȑ(Ț.ƨ!=""?Ț.ƨ:Ț.Ű)==Ď[Ǟ]){ё=Ț.Ƨ+(Ț
.ƻ==3?"!":"");break;}у.Add(ď[Ǟ]+"  "+ё+"  "+č[Ǟ].Status);у.Add("   faces "+(Ě[Ǟ]==2?"?":ȴ[ę[Ǟ]])+" ("+đ[Ǟ]+")"+(ȹ(Ǟ)!=""?
"  "+ȹ(Ǟ)+"-pad":"")+"  "+(č[Ǟ].Min==č[Ǟ].Max?"connector":"pad block")+"  approach "+Ė[Ǟ].ToString("0")+" m"+(Đ[Ǟ]!=""?
"  group "+Đ[Ǟ]:""));}return у;}static string э(string ɠ,int ȟ){ɠ=ɠ??"";return ɠ.Length>=ȟ?ɠ.Substring(0,ȟ):ɠ.PadRight(ȟ);}static
string я(double ɠ)=>ɠ<120?ɠ.ToString("0")+" s":ɠ<7200?(ɠ/60).ToString("0")+" min":(ɠ/3600).ToString("0.0")+" h";static string
Ǵ(string έ){if(έ==null)return"";int Ǟ=έ.ToLower().IndexOf("[drone defaults");return Ǟ<0?έ:έ.Substring(0,Ǟ);}static string
ζ(string έ){if(έ==null)return"";int Ǟ=έ.ToLower().IndexOf("[drone defaults");if(Ǟ<0)return"";int ђ=έ.IndexOf('\n',Ǟ);if(ђ
<0)return"";string ѓ=έ.Substring(ђ+1);var Ǩ=new StringBuilder();foreach(var Λ in ѓ.Replace("\r","").Split('\n')){if(Λ.
TrimStart().StartsWith("["))break;if(Λ.Trim()!="")Ǩ.Append(Λ.Trim()).Append('\n');}return Ǩ.ToString();}void Ȍ(){if(Runtime.
UpdateFrequency==UpdateFrequency.Update1&&++ì<10){Echo(ö);return;}ì=0;var Ǩ=new StringBuilder();Ǩ.AppendLine("DHC Home v3.35");if(!Ċ&&!
Ŕ){Ǩ.AppendLine("No role set. Add to this PB's Custom Data:");Ǩ.AppendLine(" Homebase:  DHC Homebase=<name>");Ǩ.
AppendLine("            + DHC Connect=<dock> on each dock connector");Ǩ.AppendLine(" Drone:     DHC Homedest=<homebase name>");Ǩ.
AppendLine("            DHC Connect=<dock>");}if(Ċ){Ǩ.AppendLine("== HOMEBASE: "+ø+" ==");if(ņ)Ǩ.AppendLine(
"ATTACK LATCH ON - launching drones as they become ready (RECALL clears)");Ǩ.AppendLine("Key: "+(T==""?"none":"set")+"   Velocity: "+ú);Ǩ.AppendLine("Docks: "+č.Count+"   Up: "+û+(Ĵ?"":
" - DHC PadClass=Up on a standard connector facing up"));for(int Ǟ=0;Ǟ<č.Count;Ǟ++)if(!č[Ǟ].Closed){string ё="";foreach(var Ț in ǆ)if(!Ț.ǃ&&Ț.ƨ!=""&&ȑ(Ț.ƨ)==Ď[Ǟ]){ё=" | "+Ț.Ƨ
;break;}Ǩ.AppendLine(э(ď[Ǟ],8)+" | "+э(č[Ǟ].Status.ToString(),11)+" | "+э(ѐ(Ǟ),5)+" | "+э(č[Ǟ].Min==č[Ǟ].Max?"Connector":
"Pad",9)+" | "+Ė[Ǟ].ToString("0")+" m"+(Đ[Ǟ]!=""?" | group "+Đ[Ǟ]:"")+ё);}int ы=0,Ц=0,ǃ=0,є=0;foreach(var Ț in ǆ){if(Ț.ǃ)ǃ++;
else{if(Ț.ƨ=="")Ц++;else ы++;if(Ț.ƻ!=0)є++;}}Ǩ.AppendLine("Roster: "+ы+" docked crew, "+Ц+" reserve, "+ǃ+" lost"+(є>0?", "+є
+" not ready/damaged":""));if(ǖ!="")Ǩ.AppendLine(ǖ);Ǩ.AppendLine("Status screens: "+Ǘ.Count+(Ǘ.Count==0?
" (DHC Display=Roster / Diag on an LCD)":""));if(ù!="")Ǩ.Append(ù);}if(Ŕ){Ǩ.AppendLine("== DRONE "+(Ă!=""?Ă+" ":"")+"-> "+ü+" / "+(ý==""?"(no dock set)":ý)+
" ==");Ǩ.AppendLine("PREFLIGHT: "+Ɓ[ô]);foreach(var Ȼ in ē)Ǩ.AppendLine("  "+Ȼ);foreach(var Ȼ in Ĕ)Ǩ.AppendLine("  WARN: "+Ȼ)
;if(ô!=0&&ĕ.Count>0)Ǩ.AppendLine("  OK: "+string.Join("  ",ĕ));Ǩ.AppendLine("State: "+(Ș()&&ű==St.Idle?"Reserve (idle)":ű
.ToString())+(Ș()&&Ű!=""?" - charger "+Ű:""));double ƌ=µ-Î;Ǩ.AppendLine("Homebase: "+(Ť?"KEY MISMATCH":Ţ?"signal "+ƌ.
ToString("0.0")+"s ago":"no signal")+(Ţ&&!ţ&&!Ș()?"   DOCK NOT FOUND":""));if(!Ș())Ǩ.AppendLine("Docked orientation: "+(ʍ()?
"learned":"NOT learned - dock here once"));if(ű==St.LaunchWait)Ǩ.AppendLine("Launch slot "+(ï+1)+" of "+ð+" - releasing in "+Math
.Max(0,Ô-µ).ToString("0.0")+" s");if(ȁ()||Ȃ()){if(ß>=0)Ǩ.AppendLine((Ȃ()?"Out from dock: ":"Distance to dock: ")+ß.
ToString("0.0")+" m");if(ȁ())Ǩ.AppendLine("Off-lane: "+à.ToString("0.00")+" m");if(ʲ!="")Ǩ.AppendLine("Route: "+ʲ);Ǩ.AppendLine(
"Angle error: "+MathHelper.ToDegrees(Þ).ToString("0.0")+" deg");if(ȁ())Ǩ.AppendLine("Retries: "+ñ+"/"+Q);}if(ô==0){Ǩ.AppendLine(
"Thrusters: "+Ř.Count+"  Gyros: "+Ś.Count+"  AI blocks: "+Ŝ.Count);Ǩ.AppendLine("Connector: "+(ŗ==null?"-":ŗ.CustomName+" ("+ŗ.Status
+")"));}if(Ë>0)Ǩ.AppendLine("Leash: "+(Ë/1000).ToString("0.0")+" km");if(Ŭ.Count>0)Ǩ.AppendLine("Asteroids known: "+Ŭ.
Count);if(ƀ.Count>0&&(ű==St.Abort||W.StartsWith("FAILED")||W.StartsWith("ABORT")||(ȁ()&&ñ>0))){Ǩ.AppendLine(
"Trace (last flight home):");foreach(var ȷ in ƀ)Ǩ.AppendLine(" "+ȷ);}}if(ª!="")Ǩ.AppendLine(ª);if(W!="")Ǩ.AppendLine("Last: "+W);string ɠ=Ǩ.
ToString();ö=ɠ;Echo(ɠ);if(Ŕ&&Ź.Count>0)foreach(var й in Ź){й.ContentType=VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;й.
WriteText(ɠ);}else{var й=Me.GetSurface(0);й.ContentType=VRage.Game.GUI.TextPanel.ContentType.TEXT_AND_IMAGE;й.WriteText(ɠ);}if(Ċ
&&µ-ǌ>=1){ǌ=µ;с();}}void ї(out Vector3D ƃ,out Vector3D ƅ,out Vector3D Ɔ,out Vector3D Ƈ){var ɴ=Č.CubeGrid;MatrixD Ȼ=ɴ.
WorldMatrix;Vector3I ѕ=ɴ.Min,і=ɴ.Max;ƃ=(ɴ.GridIntegerToWorld(ѕ)+ɴ.GridIntegerToWorld(і))*0.5;ƅ=Ȼ.Right*((і.X-ѕ.X+1)*ɴ.GridSize/2);Ɔ
=Ȼ.Up*((і.Y-ѕ.Y+1)*ɴ.GridSize/2);Ƈ=Ȼ.Backward*((і.Z-ѕ.Z+1)*ɴ.GridSize/2);}double ј(){bool Х=Ţ&&Vector3D.Distance(Č.
GetPosition(),ġ)-Ï<ƛ;if(!Х)ƙ=-1;else if(ƙ<0)ƙ=µ;return ƙ<0?0:µ-ƙ;}void Ȋ(){if(!Ɛ||Č==null||Č.Closed||Ō||ǧ()||µ-Ɵ<0.5)return;Ɵ=µ;
Vector3D ƃ,ƅ,Ɔ,Ƈ;ї(out ƃ,out ƅ,out Ɔ,out Ƈ);bool Ɗ=ű==St.PreDock||ű==St.Align||ű==St.Creep;IGC.SendBroadcastMessage(H,new
MyTuple<MyTuple<long,string,int,bool,double>,MyTuple<Vector3D,Vector3D,Vector3D>,MyTuple<Vector3D,Vector3D,Vector3D>>(new
MyTuple<long,string,int,bool,double>(Me.EntityId,T,Ɩ,Ɗ,ј()),new MyTuple<Vector3D,Vector3D,Vector3D>(ƃ,Č.GetShipVelocities().
LinearVelocity,ƣ),new MyTuple<Vector3D,Vector3D,Vector3D>(ƅ,Ɔ,Ƈ)));}void Τ(object љ){if(!(љ is MyTuple<MyTuple<long,string,int,bool,
double>,MyTuple<Vector3D,Vector3D,Vector3D>,MyTuple<Vector3D,Vector3D,Vector3D>>))return;var ɂ=(MyTuple<MyTuple<long,string,
int,bool,double>,MyTuple<Vector3D,Vector3D,Vector3D>,MyTuple<Vector3D,Vector3D,Vector3D>>)љ;if(ɂ.Item1.Item2!=T)return;ƍ ʓ=
null;foreach(var њ in Ǝ)if(њ.Ƃ==ɂ.Item1.Item1){ʓ=њ;break;}if(ʓ==null){ʓ=new ƍ();ʓ.Ƃ=ɂ.Item1.Item1;Ǝ.Add(ʓ);}ʓ.Ɖ=ɂ.Item1.
Item3;ʓ.Ɗ=ɂ.Item1.Item4;ʓ.ƌ=ɂ.Item1.Item5;ʓ.ƃ=ɂ.Item2.Item1;ʓ.Ƅ=ɂ.Item2.Item2;ʓ.ƈ=ɂ.Item2.Item3;ʓ.ƅ=ɂ.Item3.Item1;ʓ.Ɔ=ɂ.Item3
.Item2;ʓ.Ƈ=ɂ.Item3.Item3;ʓ.Ƌ=µ;}void ћ(out Vector3D ɔ,out Vector3D Ȱ,out Vector3D Ț){Vector3D ɴ=Č.GetNaturalGravity()+Č.
GetArtificialGravity();ɔ=ɴ.LengthSquared()>0.25?-Vector3D.Normalize(ɴ):ũ.Up;Ȱ=ũ.Forward-ɔ*Vector3D.Dot(ũ.Forward,ɔ);if(Ȱ.LengthSquared()<0.1
)Ȱ=ũ.Right-ɔ*Vector3D.Dot(ũ.Right,ɔ);Ȱ=Vector3D.Normalize(Ȱ);Ț=Vector3D.Cross(Ȱ,ɔ);}static double ќ(Vector3D ƅ,Vector3D Ɔ
,Vector3D Ƈ,Vector3D ȟ)=>Math.Abs(Vector3D.Dot(ƅ,ȟ))+Math.Abs(Vector3D.Dot(Ɔ,ȟ))+Math.Abs(Vector3D.Dot(Ƈ,ȟ));static bool
Ѡ(Vector3D у,Vector3D ƈ,Vector3D ˁ){double ѝ=0,ў=1;if(!џ(у.X,ƈ.X,ˁ.X,ref ѝ,ref ў)||!џ(у.Y,ƈ.Y,ˁ.Y,ref ѝ,ref ў)||!џ(у.Z,ƈ.
Z,ˁ.Z,ref ѝ,ref ў))return false;if(Math.Abs(у.X)<ˁ.X&&Math.Abs(у.Y)<ˁ.Y&&Math.Abs(у.Z)<ˁ.Z)return Vector3D.Dot(ƈ,у)<0;
return true;}static bool џ(double у,double ɂ,double ˁ,ref double ѝ,ref double ў){if(Math.Abs(ɂ)<1e-9)return Math.Abs(у)<ˁ;
double ȍ=(-ˁ-у)/ɂ,ș=(ˁ-у)/ɂ;ѝ=Math.Max(ѝ,Math.Min(ȍ,ș));ў=Math.Min(ў,Math.Max(ȍ,ș));return ѝ<=ў;}static Vector3D ѡ(Vector3D Ƅ,
Vector3D Ț,Vector3D ɔ,Vector3D Ȱ)=>new Vector3D(Vector3D.Dot(Ƅ,Ț),Vector3D.Dot(Ƅ,ɔ),Vector3D.Dot(Ƅ,Ȱ));bool ʼ(Vector3D ʝ,
Vector3D Ͷ){if(!Ɛ)return false;Vector3D ɔ,Ȱ,Ț,ƃ,ƅ,Ɔ,Ƈ;ћ(out ɔ,out Ȱ,out Ț);ї(out ƃ,out ƅ,out Ɔ,out Ƈ);Vector3D Ѣ=new Vector3D(ќ(
ƅ,Ɔ,Ƈ,Ț),ќ(ƅ,Ɔ,Ƈ,ɔ),ќ(ƅ,Ɔ,Ƈ,Ȱ));foreach(var ʓ in Ǝ){if(µ-ʓ.Ƌ>3)continue;Vector3D ˁ=Ѣ+new Vector3D(ќ(ʓ.ƅ,ʓ.Ɔ,ʓ.Ƈ,Ț),ќ(ʓ.ƅ,
ʓ.Ɔ,ʓ.Ƈ,ɔ),ќ(ʓ.ƅ,ʓ.Ɔ,ʓ.Ƈ,Ȱ));if(Ѡ(ѡ(ƃ-ʓ.ƃ-ʓ.Ƅ*(µ-ʓ.Ƌ),Ț,ɔ,Ȱ),ѡ(Ͷ-ʝ,Ț,ɔ,Ȱ),ˁ))return true;}return false;}void Έ(ref
Vector3D Ƭ,ref double ͽ,Vector3D ʝ,Vector3D ʘ,Vector3D ͼ){for(int Ǟ=Ǝ.Count-1;Ǟ>=0;Ǟ--)if(µ-Ǝ[Ǟ].Ƌ>3)Ǝ.RemoveAt(Ǟ);Vector3D ѣ=Ţ?
ũ.Translation:Vector3D.Zero;if(µ-Ơ>=1){Ơ=µ;if(ƥ.Count==0||Vector3D.Distance(ƥ[ƥ.Count-1],ʝ-ѣ)>2)ƥ.Add(ʝ-ѣ);if(ƥ.Count>15)
ƥ.RemoveAt(0);}Vector3D Ͷ=Ƭ-ʝ;double ɂ=Ͷ.Length();if(!Ɛ||ͽ<=0||ɂ<0.3){Ƙ=0;return;}if(Ǝ.Count==0&&µ>=ƚ){Ƙ=0;return;}
Vector3D ɔ,Ȱ,Ț,ƃ,ƅ,Ɔ,Ƈ;ћ(out ɔ,out Ȱ,out Ț);ї(out ƃ,out ƅ,out Ɔ,out Ƈ);Vector3D Ѣ=new Vector3D(ќ(ƅ,Ɔ,Ƈ,Ț)+J,ќ(ƅ,Ɔ,Ƈ,ɔ)+J,ќ(ƅ,Ɔ,Ƈ
,Ȱ));Ѣ.Z+=J;if(µ<ƚ){Ƭ=Ƣ+ѣ;ͽ=Math.Min(ͽ,5);foreach(var ʓ in Ǝ){Vector3D Ѥ=Ѣ+new Vector3D(ќ(ʓ.ƅ,ʓ.Ɔ,ʓ.Ƈ,Ț),ќ(ʓ.ƅ,ʓ.Ɔ,ʓ.Ƈ,ɔ)
,ќ(ʓ.ƅ,ʓ.Ɔ,ʓ.Ƈ,Ȱ));if(Ѡ(ѡ(ƃ-ʓ.ƃ-ʓ.Ƅ*(µ-ʓ.Ƌ),Ț,ɔ,Ȱ),ѡ(Ƭ-ʝ,Ț,ɔ,Ȱ),Ѥ)){Ƭ=ʝ;ͽ=0;break;}}ƣ=ͽ<=0?Vector3D.Zero:Ƭ-ʝ;ª=
"Backed off - trying again in "+(ƚ-µ).ToString("0")+" s";Ø-=ơ;Ý=0;Ú=0;Ƒ=true;return;}double ɠ=Math.Max((ʘ-ͼ).Length(),Math.Min(ͽ,Math.Sqrt(2*ã*ɂ)*0.8))
;double ѥ=Math.Min(ɂ,ɠ*ɠ/(2*ã)+4);ƣ=Ͷ/ɂ*ѥ;Vector3D ƈ=ѡ(ƣ,Ț,ɔ,Ȱ);double Ѧ=ɠ/ã+1;bool Ɗ=ű==St.PreDock||ű==St.Align||ű==St.
Creep;ƍ ѧ=null,Ѩ=null;Vector3D ʢ=Vector3D.Zero,ˁ=Vector3D.Zero;foreach(var ʓ in Ǝ){Vector3D ȯ=ʓ.ƃ+ʓ.Ƅ*(µ-ʓ.Ƌ);Vector3D у=ѡ(ƃ-
ȯ,Ț,ɔ,Ȱ);Vector3D Ѥ=Ѣ+new Vector3D(ќ(ʓ.ƅ,ʓ.Ɔ,ʓ.Ƈ,Ț),ќ(ʓ.ƅ,ʓ.Ɔ,ʓ.Ƈ,ɔ),ќ(ʓ.ƅ,ʓ.Ɔ,ʓ.Ƈ,Ȱ));bool Ͻ=Ѡ(у,ƈ-ѡ(ʓ.Ƅ-ͼ,Ț,ɔ,Ȱ)*Ѧ,Ѥ);
if(ʓ.Ƃ==Ƙ&&(Ͻ||(Math.Abs(у.X)<Ѥ.X&&Math.Abs(у.Z)<Ѥ.Z))){Ѩ=ʓ;ʢ=у;ˁ=Ѥ;}if(!Ͻ)continue;ѧ=ʓ;bool ѩ=Ѡ(-у,ѡ(ʓ.ƈ-(ʘ-ͼ)*Ѧ,Ț,ɔ,Ȱ),Ѥ
);if(Ѩ==null&&!Ɗ&&(ѩ||ʓ.Ɗ||ƞ>15)){Ѩ=ʓ;ʢ=у;ˁ=Ѥ;Ƙ=ʓ.Ƃ;Ɲ=0;bool Ѫ=Ɩ<ʓ.Ɖ||(Ɩ==ʓ.Ɖ&&Me.EntityId<ʓ.Ƃ);bool ɵ=ʓ.Ɗ||Ѫ;double ѫ=ˁ.
Y+0.5;double ʀ=ʓ.Ɗ?Vector3D.Dot(ȯ-ѣ,ɔ):Vector3D.Dot((ƃ+ȯ)*0.5-ѣ,ɔ);double ʮ=ʓ.Ɗ?ѫ:ѫ/2;Ɯ=ʀ+(ɵ?ʮ:-ʮ)+Vector3D.Dot(ʝ-ƃ,ɔ);}}
ƍ Ѭ=Ѩ??ѧ;if(Ѭ!=null&&!Ɗ&&!Ɠ&&ƞ>20){double ƌ=ј();bool ѭ=!(Ɩ<Ѭ.Ɖ||(Ɩ==Ѭ.Ɖ&&Me.EntityId<Ѭ.Ƃ));if(ƌ<Ѭ.ƌ-1||(ƌ<Ѭ.ƌ+1&&ѭ)){
double Ѯ=3*Math.Max(Ѣ.X,Math.Max(Ѣ.Y,Ѣ.Z));Ƣ=ʝ-Ͷ/ɂ*Ѯ-ѣ;for(int Ǟ=ƥ.Count-1;Ǟ>=0;Ǟ--)if(Vector3D.Distance(ƥ[Ǟ]+ѣ,ʝ)>=Ѯ){Ƣ=ƥ[Ǟ]+
ѣ-ʝ;Ƣ=ʝ+Vector3D.Normalize(Ƣ)*Ѯ-ѣ;break;}ƚ=µ+65;Ɠ=true;ƞ=0;Ƙ=0;Ƭ=ʝ;ͽ=0;ƣ=Vector3D.Zero;ѯ();return;}}if(Ѩ!=null){Ɲ+=ơ;
double Ѱ=Vector3D.Dot(ʝ-ѣ,ɔ);Vector3D ˋ=Ƭ+ɔ*(Ɯ-Vector3D.Dot(Ƭ-ѣ,ɔ));bool ѱ=Math.Abs(ʢ.Y)>=ˁ.Y;if(!ѱ&&Ɲ>3){double Ѳ=Vector3D.
Dot(Ѩ.ƃ+Ѩ.Ƅ*(µ-Ѩ.Ƌ)-ѣ,ɔ)+Vector3D.Dot(ʝ-ƃ,ɔ);Ɯ=Ѳ+(Ɯ>=Ѳ?1:-1)*(ˁ.Y+0.5);}bool ѳ=Ɯ<Ѱ&&ƕ&&Ɯ<Vector3D.Dot(Ƥ-ѣ,ɔ)+Ѣ.Y+2;if(!ѱ&&(
ѳ||Ɲ>8)){Vector3D Ѵ=ʝ-Ͷ/ɂ*(ˁ.X+ˁ.Z);Vector3D ȯ=Ѩ.ƃ+Ѩ.Ƅ*(µ-Ѩ.Ƌ);for(int Ǟ=ƥ.Count-1;Ǟ>=0;Ǟ--){Ѵ=ƥ[Ǟ]+ѣ;if(!Ѡ(ѡ(Ѵ+(ƃ-ʝ)-ȯ,Ț
,ɔ,Ȱ),ѡ(Ѩ.ƈ,Ț,ɔ,Ȱ),ˁ)&&Vector3D.Distance(Ѵ,ʝ)>3)break;}Ƭ=Ѵ;ª="Drone in the way - backing up";}else if(!ѱ){Ƭ=ʝ+ɔ*(Ɯ-Ѱ);ª=
"Drone ahead - moving "+(Ɯ>Ѱ?"up":"down");}else{Ƭ=ˋ;ª="Passing a drone";}ͽ=Math.Min(ͽ,10);ѯ();Vector3D ε=Ƭ-ʝ;foreach(var ʓ in Ǝ){if(ʓ==Ѩ)
continue;Vector3D Ѥ=Ѣ+new Vector3D(ќ(ʓ.ƅ,ʓ.Ɔ,ʓ.Ƈ,Ț),ќ(ʓ.ƅ,ʓ.Ɔ,ʓ.Ƈ,ɔ),ќ(ʓ.ƅ,ʓ.Ɔ,ʓ.Ƈ,Ȱ));if(Ѡ(ѡ(ƃ-ʓ.ƃ-ʓ.Ƅ*(µ-ʓ.Ƌ),Ț,ɔ,Ȱ),ѡ(ε,Ț,ɔ,Ȱ
),Ѥ)){Ƭ=ʝ;ͽ=0;break;}}double ђ=(Ƭ-ʝ).Length();ƣ=ͽ<=0||ђ<0.01?Vector3D.Zero:(Ƭ-ʝ)*(Math.Min(ђ,ѥ)/ђ);return;}Ƙ=0;if(ѧ==null
)return;Ƭ=ʝ;ͽ=0;ƣ=Vector3D.Zero;ª="Drone ahead - waiting";ѯ();}void ѯ(){Ƒ=true;Ø-=ơ;Ý=0;Ú=0;ƞ+=ơ;if(ƞ<(Ɠ?20:100))return;ƞ
=0;Ƙ=0;ƒ=true;}static string ǳ(string љ,string Ƨ){if(string.IsNullOrEmpty(љ))return"";string Ο=("dhc"+Ƨ).Replace(" ","").
ToLower();foreach(var ϩ in љ.Split('\n')){int Ϫ=ϩ.IndexOf('=');if(Ϫ<0)continue;if(ϩ.Substring(0,Ϫ).Replace(" ","").ToLower()==Ο
)return ϩ.Substring(Ϫ+1).Trim();}return"";}static double β(string љ,string Ƨ,double ѵ,double Ѷ,double ʆ){double Ƅ;if(!
double.TryParse(ǳ(љ,Ƨ),out Ƅ))return ѵ;return Math.Max(Ѷ,Math.Min(ʆ,Ƅ));}static bool γ(string љ,string Ƨ,bool ѵ){string Ƅ=ǳ(љ,
Ƨ).ToLower();if(Ƅ=="")return ѵ;return Ƅ=="true"||Ƅ=="yes"||Ƅ=="1"||Ƅ=="on";}static string ȑ(string ɠ)=>(ɠ??"").Replace(
" ","").ToLower().Trim();static int ȥ(string ȍ,string ș){int Ǟ=0,ɣ=0;while(Ǟ<ȍ.Length&&ɣ<ș.Length){if(char.IsDigit(ȍ[Ǟ])&&
char.IsDigit(ș[ɣ])){int ѷ=Ǟ,Ѹ=ɣ;while(Ǟ<ȍ.Length&&char.IsDigit(ȍ[Ǟ]))Ǟ++;while(ɣ<ș.Length&&char.IsDigit(ș[ɣ]))ɣ++;string ѹ=ȍ
.Substring(ѷ,Ǟ-ѷ).TrimStart('0'),Ѻ=ș.Substring(Ѹ,ɣ-Ѹ).TrimStart('0');if(ѹ.Length!=Ѻ.Length)return ѹ.Length-Ѻ.Length;int ƃ
=string.CompareOrdinal(ѹ,Ѻ);if(ƃ!=0)return ƃ;}else{if(ȍ[Ǟ]!=ș[ɣ])return ȍ[Ǟ]-ș[ɣ];Ǟ++;ɣ++;}}return(ȍ.Length-Ǟ)-(ș.Length-
ɣ);}static string ǩ(Vector3D Ƅ)=>Ƅ.X.ToString("R")+","+Ƅ.Y.ToString("R")+","+Ƅ.Z.ToString("R");static bool Ψ(string ɠ,out
Vector3D Ƅ){Ƅ=Vector3D.Zero;var ʓ=ɠ.Split(',');double ɖ,ɗ,Я;if(ʓ.Length!=3||!double.TryParse(ʓ[0],out ɖ)||!double.TryParse(ʓ[1],
out ɗ)||!double.TryParse(ʓ[2],out Я))return false;Ƅ=new Vector3D(ɖ,ɗ,Я);return true;}
