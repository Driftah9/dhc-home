using System; using System.Reflection; using System.Collections.Generic; using VRageMath;
static class S { 
 static void Run(string label, Vector3D rockC, double rockR, Vector3D voxC, double voxR, Vector3D baseC, double baseR, Vector3D start, bool rockKnownAtStart){
  var p=(Program)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(Program));
  var m=typeof(Program).GetMethod("TransitTarget",BindingFlags.NonPublic|BindingFlags.Instance);
  typeof(Program).GetField("onPlane",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(p,false);
  Vector3D dock=new Vector3D(0,0,0), f=new Vector3D(0,1,0); Vector3D staging=dock+f*50;
  var sc=new List<Vector3D>{ baseC }; var sr=new List<double>{ baseR+15 };
  if(rockKnownAtStart){ sc.Add(voxC); sr.Add(voxR+20); }
  Vector3D cp=start; double minClear=1e9; bool done=false; int steps; var trace=new List<string>(); string lastRoute="";
  for(steps=0;steps<6000;steps++){
    // camera: if straight line to dock passes through rock and rock not known -> spot it
    if(sc.Count==1){ var seg=dock-cp; double t=Math.Max(0,Math.Min(1,Vector3D.Dot(rockC-cp,seg)/seg.LengthSquared())); if((cp+seg*t-rockC).Length()<rockR){ sc.Add(voxC); sr.Add(voxR+20); trace.Add("  spotted at "+Fmt(cp)); } }
    var tgt=(Vector3D)m.Invoke(p,new object[]{cp,dock,f,staging,50.0,sc,sr});
    string route=(string)typeof(Program).GetField("route",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(p);
    if(route!=lastRoute){ trace.Add("  "+Fmt(cp)+"  "+route); lastRoute=route; }
    var d=tgt-cp; double l=d.Length(); if(l>0.01) cp=cp+d*(Math.Min(l,5)/l);
    double clr=(cp-rockC).Length()-rockR; minClear=Math.Min(minClear,clr);
    if((cp-staging).Length()<5){done=true;break;}
  }
  Console.WriteLine(label+": reached="+done+" closest-to-rock="+minClear.ToString("0")+" m");
  foreach(var s in trace) Console.WriteLine(s);
 }
 static string Fmt(Vector3D v){ return "("+v.X.ToString("0")+","+v.Y.ToString("0")+","+v.Z.ToString("0")+")"; }
 static void Main(){
  // rock 300 m radius below the pad; voxel box bigger and centred on the rock
  Run("A base small, rock known late", new Vector3D(0,-300,0),300, new Vector3D(0,-300,0),520, new Vector3D(0,-5,0),30, new Vector3D(50,-700,0), false);
  Run("B base wide (platforms spread)", new Vector3D(0,-300,0),300, new Vector3D(0,-300,0),520, new Vector3D(80,-20,0),150, new Vector3D(50,-700,0), false);
  Run("C voxel box centre offset up", new Vector3D(0,-300,0),300, new Vector3D(0,-150,0),520, new Vector3D(0,-5,0),30, new Vector3D(50,-700,0), false);
  Run("D start beside, below pad", new Vector3D(0,-300,0),300, new Vector3D(0,-300,0),520, new Vector3D(0,-5,0),30, new Vector3D(400,-250,0), false);
 }}
