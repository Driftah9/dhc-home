using System; using System.Reflection; using System.Collections.Generic; using VRageMath;
static class S3 { static void Main(){
  // the in-game case: home asteroid bubble contains staging, drone level above the plane, 4-6 m off the axis
  var p=(Program)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(Program));
  var m=typeof(Program).GetMethod("TransitTarget",BindingFlags.NonPublic|BindingFlags.Instance);
  typeof(Program).GetField("onPlane",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(p,true);
  Vector3D dock=Vector3D.Zero, f=new Vector3D(0,1,0), staging=f*50;
  var sc=new List<Vector3D>{ new Vector3D(0,-5,0), new Vector3D(30,-20,0) }; var sr=new List<double>{ 40, 105 };
  Vector3D cp=new Vector3D(5,110,0); int flips=0; string last="";
  for(int i=0;i<400;i++){ var t=(Vector3D)m.Invoke(p,new object[]{cp,dock,f,staging,50.0,sc,sr});
    string r=(string)typeof(Program).GetField("route",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(p);
    if(r!=last){flips++; last=r;} var d=t-cp; double l=d.Length(); if(l>0.01) cp=cp+d*(Math.Min(l,2)/l);
    if((cp-staging).Length()<5){ Console.WriteLine("above-plane case: reached staging in "+i+" steps, route changes: "+flips+" ("+r+")"); return; } }
  Console.WriteLine("above-plane case: NOT reached, route changes "+flips);
}}
