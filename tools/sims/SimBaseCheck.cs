using System; using System.Reflection; using System.Collections; using System.Collections.Generic; using System.Runtime.Remoting.Proxies; using System.Runtime.Remoting.Messaging; using VRageMath; using Sandbox.ModAPI.Ingame;
class Fake : RealProxy { public Dictionary<string,object> v = new Dictionary<string,object>(); public Func<string,object[],object> call;
  public Fake(Type t) : base(t) {}
  public override IMessage Invoke(IMessage m) { var c=(IMethodCallMessage)m; var mi=(MethodInfo)c.MethodBase; object r=null; string n=mi.Name;
    if(n.StartsWith("get_")) v.TryGetValue(n.Substring(4), out r); else if(n.StartsWith("set_")) v[n.Substring(4)]=c.Args[0]; else if(call!=null) r=call(n,c.Args);
    if(r==null && mi.ReturnType!=typeof(void) && mi.ReturnType.IsValueType) r=Activator.CreateInstance(mi.ReturnType);
    return new ReturnMessage(r,null,0,c.LogicalCallContext,c); } }
static class T4 {
  const BindingFlags B=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance; static int fails=0;
  static object p;
  static void Set(object o,string f,object v){ o.GetType().GetField(f,B).SetValue(o,v); }
  static object Get(object o,string f){ return o.GetType().GetField(f,B).GetValue(o); }
  static void Check(string w,bool ok){ Console.WriteLine((ok?"PASS ":"FAIL ")+w); if(!ok) fails++; }
  static int Main(){
    p=System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(Program));
    var calls=new List<object>();
    var gts=new Fake(typeof(IMyGridTerminalSystem)); gts.call=(n,a)=>null;
    var igc=new Fake(typeof(IMyIntergridCommunicationSystem)); igc.call=(n,a)=>{ if(n=="SendBroadcastMessage") calls.Add(a[1]); return n=="SendUnicastMessage"?(object)true:null; };
    var grid=new Fake(typeof(VRage.Game.ModAPI.Ingame.IMyCubeGrid)); var sp=new BoundingSphereD(); sp.Radius=50; grid.v["WorldVolume"]=sp;
    var me=new Fake(typeof(IMyProgrammableBlock)); me.v["CubeGrid"]=grid.GetTransparentProxy(); me.v["CustomData"]="";
    foreach(var kv in new Dictionary<string,object>{{"GridTerminalSystem",gts.GetTransparentProxy()},{"IGC",igc.GetTransparentProxy()},{"Me",me.GetTransparentProxy()}})
      typeof(Sandbox.ModAPI.Ingame.MyGridProgram).GetField(kv.Key).SetValue(p,kv.Value);
    var RE=typeof(Program).GetNestedType("RE",B); var roster=(IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(RE));
    var con=new Fake(typeof(IMyShipConnector)); con.v["IsWorking"]=true; con.v["Status"]=MyShipConnectorStatus.Unconnected;
    var docks=new List<IMyShipConnector>{(IMyShipConnector)con.GetTransparentProxy()}; var names=new List<string>{"dock_5"}; var labels=new List<string>{"Dock_5"};
    foreach(var kv in new Dictionary<string,object>{{"roster",roster},{"docks",docks},{"dockNames",names},{"dockLabels",labels},{"dockApproach",new List<double>{50}},{"logLines",new List<string>()},{"cfgRing",500.0},{"hostName","H"},{"cfgKey",""},{"defaultsText",""}}) Set(p,kv.Key,kv.Value);
    var e=Activator.CreateInstance(RE,true); Set(e,"id",1L); Set(e,"addr",100L); Set(e,"name","D1"); Set(e,"dock","Dock_5"); Set(e,"managed",true); Set(e,"level",1); Set(e,"st","Holding"); var pos=new Vector3D(100,0,0); Set(e,"pos",pos); roster.Add(e);
    Action<double> At=t=>{ Set(p,"clock",t); Set(e,"heard",t); typeof(Program).GetMethod("CheckDocks",B).Invoke(p,null); };
    At(100); Check("holding near base, dock empty -> called", calls.Count==1);
    At(130); Check("not again inside 60 s", calls.Count==1);
    At(161); Check("again after 60 s", calls.Count==2);
    Set(e,"st","Transit"); At(230); Check("heading home -> left alone", calls.Count==2);
    Set(e,"st","Out"); At(300); Check("out fighting -> left alone", calls.Count==2);
    Set(e,"st","Holding"); Set(e,"pos",new Vector3D(900,0,0)); At(370); Check("beyond the ring -> left alone", calls.Count==2);
    Set(e,"pos",pos);
    var o=Activator.CreateInstance(RE,true); Set(o,"id",2L); Set(o,"name","D2"); Set(o,"st","Transit"); Set(o,"pos",new Vector3D(10,0,0)); Set(o,"heard",440.0); roster.Add(o);
    At(440); Check("another drone flying by the dock -> wait", calls.Count==2);
    roster.Remove(o);
    con.v["IsWorking"]=false; At(500); Check("short power cut keeps the dock", (string)Get(e,"dock")=="Dock_5");
    At(511); Check("broken 10 s -> parked, claim kept", (string)Get(e,"dock")=="" && (string)Get(e,"claim")=="Dock_5");
    var taken=(bool)typeof(Program).GetMethod("DockTaken",B).Invoke(p,new object[]{"Dock_5",null}); Check("claimed dock not given away", taken);
    con.v["IsWorking"]=true; At(520); Check("repaired -> owner takes it back", (string)Get(e,"dock")=="Dock_5" && (string)Get(e,"claim")=="");
    names.Clear(); labels.Clear(); docks.Clear(); At(530); At(545); Check("destroyed -> claim", (string)Get(e,"claim")=="Dock_5");
    var c2=new Fake(typeof(IMyShipConnector)); c2.v["IsWorking"]=true; docks.Add((IMyShipConnector)c2.GetTransparentProxy()); names.Add("dock_5"); labels.Add("Dock_5");
    At(550); Check("rebuilt under the same name -> back", (string)Get(e,"dock")=="Dock_5");
    return fails; } }
