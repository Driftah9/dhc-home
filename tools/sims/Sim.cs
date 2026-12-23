using System; using System.Reflection; using System.Collections.Generic; using VRageMath;
static class S { static void Main(){
  var p=(Program)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(Program));
  var m=typeof(Program).GetMethod("TransitTarget",BindingFlags.NonPublic|BindingFlags.Instance);
  // rock: sphere radius 500 centred 500 m below the pad. voxel map bounding sphere: R 900.
  Vector3D rockC=new Vector3D(0,-500,0); double rockR=500;
  Vector3D dock=new Vector3D(0,0,0), f=new Vector3D(0,1,0);
  double approach=50; Vector3D staging=dock+f*approach;
  foreach (var start in new[]{ new Vector3D(560,-300,0), new Vector3D(0,-1100,40), new Vector3D(-150,20,0), new Vector3D(3000,200,500)}) {
   var sc=new List<Vector3D>{ new Vector3D(0,-10,0), rockC }; var sr=new List<double>{ 60+15, 900+20 };
   typeof(Program).GetField("onPlane",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(p,false);
   Vector3D cp=start; double minClear=1e9; int steps=0; bool done=false; double maxH=-1e9;
   for(steps=0;steps<4000;steps++){
     var tgt=(Vector3D)m.Invoke(p,new object[]{cp,dock,f,staging,approach,sc,sr});
     var d=tgt-cp; double l=d.Length(); double stepLen=Math.Min(l,10);
     if(l>0.01) cp=cp+d*(stepLen/l);
     minClear=Math.Min(minClear,(cp-rockC).Length()-rockR); maxH=Math.Max(maxH,cp.Y);
     if((cp-staging).Length()<5){done=true;break;}
   }
   Console.WriteLine("start "+start.X+","+start.Y+","+start.Z+" -> reached staging: "+done+" steps "+steps+"  closest to rock surface: "+minClear.ToString("0")+" m  max height "+maxH.ToString("0"));
  }
}}
