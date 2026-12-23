using System; using System.Reflection; using System.Collections.Generic; using System.Runtime.Remoting.Proxies; using System.Runtime.Remoting.Messaging; using VRageMath; using Sandbox.ModAPI.Ingame;
class Fake : RealProxy { public Dictionary<string,object> v = new Dictionary<string,object>(); public Func<string,object[],object> call;
  public Fake(Type t) : base(t) {}
  public override IMessage Invoke(IMessage m) { var c=(IMethodCallMessage)m; var mi=(MethodInfo)c.MethodBase; object r=null; string n=mi.Name;
    if(n.StartsWith("get_")) v.TryGetValue(n.Substring(4), out r); else if(n.StartsWith("set_")) v[n.Substring(4)]=c.Args[0]; else if(call!=null) r=call(n,c.Args);
    if(r==null && mi.ReturnType!=typeof(void) && mi.ReturnType.IsValueType) r=Activator.CreateInstance(mi.ReturnType);
    return new ReturnMessage(r,null,0,c.LogicalCallContext,c); } }
static class T3 {
  const BindingFlags B=BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance; static int fails=0;
  static object Get(object o,string f){ return o.GetType().GetField(f,B).GetValue(o); }
  static void Set(object o,string f,object v){ o.GetType().GetField(f,B).SetValue(o,v); }
  static object Call(object o,string m,params object[] a){ return typeof(Program).GetMethod(m,B).Invoke(o,a); }
  static Vector3D V(double x,double y,double z){ return new Vector3D(x,y,z); }
  class D { public object p; public Vector3D pos, vel, goal; public object msg; public bool final, yielded; public string st="Transit"; public double floorY=double.NaN; }
  static D Make(long id,int rank,Vector3D pos,Vector3D goal){ return Make(id,rank,pos,goal,double.NaN); }
  static D Make(long id,int rank,Vector3D pos,Vector3D goal,double floorY){
    var d=new D{pos=pos,goal=goal}; d.p=System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(Program));
    var grid=new Fake(typeof(VRage.Game.ModAPI.Ingame.IMyCubeGrid)); var lo=new Vector3I(); var hi=new Vector3I(); hi.X=hi.Y=hi.Z=1;
    grid.v["Min"]=lo; grid.v["Max"]=hi; grid.v["GridSize"]=2.5f; var wm=new MatrixD(); wm.Right=V(1,0,0); wm.Up=V(0,1,0); wm.Backward=V(0,0,1); grid.v["WorldMatrix"]=wm;
    grid.call=(n,a)=> n=="GridIntegerToWorld" ? (object)(d.pos+V((((Vector3I)a[0]).X-0.5)*2.5,(((Vector3I)a[0]).Y-0.5)*2.5,(((Vector3I)a[0]).Z-0.5)*2.5)) : null;
    var rc=new Fake(typeof(IMyShipController)); rc.v["CubeGrid"]=grid.GetTransparentProxy();
    rc.call=(n,a)=>{ if(n=="GetShipVelocities"){ object s=new MyShipVelocities(); var f=typeof(MyShipVelocities).GetField("LinearVelocity"); if(f!=null) f.SetValue(s,d.vel); return s; } return null; };
    var me=new Fake(typeof(IMyProgrammableBlock)); me.v["EntityId"]=id;
    var igc=new Fake(typeof(IMyIntergridCommunicationSystem)); igc.call=(n,a)=>{ if(n=="SendBroadcastMessage") d.msg=a[1]; return null; };
    typeof(Sandbox.ModAPI.Ingame.MyGridProgram).GetField("Me").SetValue(d.p,me.GetTransparentProxy());
    typeof(Sandbox.ModAPI.Ingame.MyGridProgram).GetField("IGC").SetValue(d.p,igc.GetTransparentProxy());
    var cr=new MatrixD(); cr.Up=V(0,1,0); cr.Forward=V(0,0,-1); cr.Right=V(1,0,0);
    var peers=Activator.CreateInstance(typeof(Program).GetField("peers",B).FieldType);
    var crumbs=new List<Vector3D>();
    foreach(var kv in new Dictionary<string,object>{{"rc",rc.GetTransparentProxy()},{"peers",peers},{"crumbs",crumbs},{"cRef",cr},{"cfgPeers",true},{"myRank",rank},{"brakeAcc",5.0},{"cfgKey",""},{"warn",""},{"lastPeerSend",-99.0},{"lastCrumb",-99.0},{"backUntil",-1.0},{"arrivedAt",-1.0},{"cfgRing",500.0},{"peerDt",0.1},{"visit",""}}) Set(d.p,kv.Key,kv.Value);
    d.floorY=floorY;
    return d; }
  static bool Hit(D a,D b){ var o=a.pos-b.pos; return Math.Abs(o.X)<5 && Math.Abs(o.Y)<5 && Math.Abs(o.Z)<5; }
  static void Sim(string name,double secs,bool expectArrive,params D[] ds){
    bool hit=false; double t=0; Type stT=typeof(Program).GetNestedType("St",BindingFlags.NonPublic);
    for(;t<secs;t+=0.1){
      foreach(var d in ds){ Set(d.p,"clock",t); Set(d.p,"myPath",Vector3D.Zero); Set(d.p,"hasFloor",!double.IsNaN(d.floorY)); if(!double.IsNaN(d.floorY)) Set(d.p,"floorPt",V(0,d.floorY,0)); Set(d.p,"state",Enum.Parse(stT,d.final?"Creep":d.st)); }
      var next=new List<Vector3D>();
      foreach(var d in ds){
        var a=new object[]{d.goal,d.final?2.0:10.0,d.pos,d.vel,Vector3D.Zero}; Call(d.p,"PeerSteer",a);
        var tg=(Vector3D)a[0]; var vm=(double)a[1]; var to=tg-d.pos; var dist=to.Length();
        var want= dist>0.02 ? to/dist*Math.Min(vm,Math.Min(Math.Sqrt(2*5*dist)*0.8,2*dist)) : Vector3D.Zero;
        var dv=want-d.vel; if(dv.Length()>0.5) dv=dv/dv.Length()*0.5; next.Add(d.vel+dv);
        Call(d.p,"SendPeer"); }
      for(int i=0;i<ds.Length;i++){ ds[i].vel=next[i]; ds[i].pos=ds[i].pos+next[i]*0.1; }
      foreach(var d in ds) foreach(var e in ds) if(d!=e && e.msg!=null) Call(d.p,"HandlePeer",e.msg);
      for(int i=0;i<ds.Length;i++) for(int j=i+1;j<ds.Length;j++) hit|=Hit(ds[i],ds[j]);
      bool done=true; foreach(var d in ds) done&=(d.pos-d.goal).Length()<1; if(done) break; }
    bool arr=true; string where=""; foreach(var d in ds){ arr&=(d.pos-d.goal).Length()<1; where+=" ("+d.pos.X.ToString("0")+","+d.pos.Y.ToString("0")+","+d.pos.Z.ToString("0")+")"; }
    bool ok=!hit && (arr||!expectArrive); if(!ok) fails++;
    Console.WriteLine((ok?"PASS ":"FAIL ")+name+": collided="+hit+" arrived="+arr+" t="+t.ToString("0")+"s"+where); }
  static int Main(){
    Sim("alone",40,true, Make(1,1,V(0,0,0),V(80,0,0)));
    Sim("head-on",60,true, Make(1,1,V(0,0,0),V(80,0,0)), Make(2,2,V(80,0,0),V(0,0,0)));
    Sim("head-on no rank",60,true, Make(1,int.MaxValue,V(0,0,0),V(80,0,0)), Make(2,int.MaxValue,V(80,0,0),V(0,0,0)));
    Sim("crossing",60,true, Make(1,1,V(-40,0,0),V(40,0,0)), Make(2,2,V(0,0,-40),V(0,0,40)));
    Sim("follower behind a slow leader",90,true, Make(1,2,V(0,0,0),V(100,0,0)), Make(2,1,V(15,0,0),V(60,-30,0)));
    Sim("parked drone in the path",90,true, Make(1,1,V(0,0,0),V(80,0,0)), Make(2,2,V(40,0,0),V(40,0,0)));
    var f=Make(1,2,V(40,40,0),V(40,-10,0)); f.final=true;
    Sim("final drop has right of way",90,true, f, Make(2,1,V(0,0,0),V(80,0,0)));
    Sim("adjacent columns",60,true, Make(1,1,V(0,40,0),V(0,0,0)), Make(2,2,V(10,40,0),V(10,0,0)));
    Sim("goal occupied: never hit",40,false, Make(1,1,V(0,0,0),V(40,0,0)), Make(2,2,V(40,0,0),V(40,0,0)));
    Sim("head-on 40 m below dock level",60,true, Make(1,1,V(0,0,0),V(80,0,0),40), Make(2,2,V(80,0,0),V(0,0,0),40));
    Sim("crossing 40 m below dock level",60,true, Make(1,1,V(-40,0,0),V(40,0,0),40), Make(2,2,V(0,0,-40),V(0,0,40),40));
    Sim("head-on just above the pads",60,true, Make(1,1,V(0,5,0),V(80,5,0),0), Make(2,2,V(80,5,0),V(0,5,0),0));
    { var a=Make(1,3,V(0,0,0),V(40,0,0)); var b=Make(2,2,V(40,0,0),V(40,0,0));
      var backs=new List<double>(); Type stT=typeof(Program).GetNestedType("St",BindingFlags.NonPublic); double bu=-1; bool gave=false; double minX=999;
      for(double t2=0;t2<200 && !gave;t2+=0.1){ Set(a.p,"clock",t2); Set(b.p,"clock",t2); Set(a.p,"state",Enum.Parse(stT,"Transit")); Set(b.p,"state",Enum.Parse(stT,"Abort"));
        Call(b.p,"SendPeer"); Call(a.p,"HandlePeer",b.msg);
        var args=new object[]{a.goal,10.0,a.pos,a.vel,Vector3D.Zero}; Call(a.p,"PeerSteer",args);
        var tg=(Vector3D)args[0]; var to=tg-a.pos; var dist=to.Length(); var vm=(double)args[1];
        a.vel= dist>0.02 ? to/dist*Math.Min(vm,2*dist) : Vector3D.Zero; a.pos=a.pos+a.vel*0.1;
        var u=(double)Get(a.p,"backUntil"); if(u!=bu){ bu=u; backs.Add(t2); }
        gave=(bool)Get(a.p,"gaveUp"); }
      bool ok=backs.Count==1 && gave; if(!ok) fails++; Console.WriteLine((ok?"PASS ":"FAIL ")+"standoff: backs off once, then gives up (backoffs="+backs.Count+" gaveUp="+gave+")"); }
    return fails; } }
