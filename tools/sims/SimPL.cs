using System; using System.Reflection; using System.Collections.Generic; using System.Text; using VRageMath;
static class SPL { 
 static void Set(object o,string f,object v){ typeof(Program).GetField(f,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(o,v); }
 static object Get(object o,string f){ return typeof(Program).GetField(f,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(o); }
 static void Main(string[] a){
  var p=(Program)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(Program));
  var crumb=new List<Vector3D>(); var hitP=new List<Vector3D>(); var hitK=new List<int>(); var hitC=new List<int>();
  Vector3D up=new Vector3D(0,1,0);
  // corridor centre polyline (floor y=0), width W, height H
  double W=double.Parse(a[0]), H=double.Parse(a[1]), off=double.Parse(a[2]);
  var pts=new List<Vector3D>();
  for(int i=3;i<a.Length;i+=2) pts.Add(new Vector3D(double.Parse(a[i]),0,double.Parse(a[i+1])));
  double step=2, fly=3; var rnd=new Random(1);
  for(int s=0;s+1<pts.Count;s++){
    var A=pts[s]; var Bp=pts[s+1]; var d=Bp-A; double len=d.Length(); var f=d/len; var right=Vector3D.Cross(f,up); var left=-right;
    for(double t=(s==0?0:step); t<=len+0.01; t+=step){
      double o=off+Math.Sin(t*0.3)*0.4+(rnd.NextDouble()-0.5)*0.3;
      var c=A+f*t+left*o+up*fly; int idx=crumb.Count; crumb.Add(c);
      double dl=W/2-o, dr=W/2+o, du=H-fly, dd=fly;
      Action<double,Vector3D,int> hit=(dist,side,k)=>{ if(t+dist>len-0.5) return; hitP.Add(c+f*dist+side*dist); hitK.Add(k); hitC.Add(idx); };
      hit(dl,left,1); hit(dr,right,2); hit(du,up,3); hit(dd,-up,4);
    }
  }
  Set(p,"crumb",crumb); Set(p,"hitP",hitP); Set(p,"hitK",hitK); Set(p,"hitC",hitC);
  Set(p,"upL",up); Set(p,"cStep",step); Set(p,"cTol",1.0); Set(p,"dSize",6.0);
  Set(p,"res",new StringBuilder()); Set(p,"log",new StringBuilder()); Set(p,"tail",new List<string>());
  Set(p,"why","test"); Set(p,"gravTxt","none"); Set(p,"floorSrc","test"); Set(p,"startDock","Dock_1");
  var bt=typeof(Program).GetNestedType("Base",BindingFlags.NonPublic); var b=Activator.CreateInstance(bt);
  bt.GetField("name").SetValue(b,"testbase"); bt.GetField("m").SetValue(b,MatrixD.Identity);
  Set(p,"B",b); Set(p,"fallbackFrame",true);
  var e=(IEnumerator<bool>)typeof(Program).GetMethod("Clean",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(p,null);
  int ticks=0; while(e.MoveNext()){ ticks++; if(e.Current) break; }
  Console.WriteLine("ticks "+ticks+"  crumbs "+crumb.Count+" hits "+hitP.Count);
  Console.WriteLine(Get(p,"res").ToString());
 }}
