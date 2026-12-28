using System; using System.Collections.Generic;
namespace VRageMath {
 public struct Vector3D { public static Vector3D UnitX{get{return new Vector3D();}} public static Vector3D UnitY{get{return new Vector3D();}} public static Vector3D UnitZ{get{return new Vector3D();}}
  public double X,Y,Z; public Vector3D(double x,double y,double z){X=x;Y=y;Z=z;}
  public static Vector3D Zero; 
  public double Length(){return 0;} public double LengthSquared(){return 0;} public double Normalize(){return 0;}
  public static Vector3D operator+(Vector3D a,Vector3D b){return a;} public static Vector3D operator-(Vector3D a,Vector3D b){return a;}
  public static Vector3D operator-(Vector3D a){return a;} public static Vector3D operator*(Vector3D a,double b){return a;}
  public static Vector3D operator*(double b,Vector3D a){return a;} public static Vector3D operator/(Vector3D a,double b){return a;}
  public static bool operator==(Vector3D a,Vector3D b){return true;} public static bool operator!=(Vector3D a,Vector3D b){return false;}
  public override bool Equals(object o){return false;} public override int GetHashCode(){return 0;}
  public static double Distance(Vector3D a,Vector3D b){return 0;} public static double DistanceSquared(Vector3D a,Vector3D b){return 0;} public static double Dot(Vector3D a,Vector3D b){return 0;}
  public static Vector3D Cross(Vector3D a,Vector3D b){return a;} public static Vector3D Normalize(Vector3D a){return a;}
  public static Vector3D TransformNormal(Vector3D a,MatrixD m){return a;} public static Vector3D CalculatePerpendicularVector(Vector3D a){return a;}
 }
 public struct MatrixD { public Vector3D Forward,Backward,Up,Down,Left,Right,Translation; public static MatrixD Identity;
  public static MatrixD CreateWorld(Vector3D p,Vector3D f,Vector3D u){return Identity;} public static MatrixD Transpose(MatrixD m){return m;}
  public Vector3D GetDirectionVector(Base6Directions.Direction d){return Forward;} public Base6Directions.Direction GetClosestDirection(Vector3D v){return 0;} }
 public static class Base6Directions { public enum Direction { Forward, Backward, Left, Right, Up, Down } }
 public struct BoundingSphereD { public Vector3D Center; public double Radius; }
 public struct Vector2 { public float X,Y; }
 public struct Vector3I { public int X,Y,Z; public Vector3I(int x,int y,int z){X=x;Y=y;Z=z;} public static bool operator==(Vector3I a,Vector3I b){return true;} public static bool operator!=(Vector3I a,Vector3I b){return false;} public override bool Equals(object o){return false;} public override int GetHashCode(){return 0;} }
 public struct BoundingBoxD { public Vector3D Center, HalfExtents, Extents, Size; }
 public static class MathHelper { public static double Clamp(double v,double a,double b){return v;} public static double ToRadians(double d){return d;} public static double ToDegrees(double d){return d;} }
}
namespace VRage.Game.GUI.TextPanel { public enum ContentType { NONE, TEXT_AND_IMAGE, SCRIPT } }
namespace VRage { public struct MyTuple<T1,T2>{public T1 Item1;public T2 Item2;public MyTuple(T1 a,T2 b){Item1=a;Item2=b;}}
 public struct MyTuple<T1,T2,T3>{public T1 Item1;public T2 Item2;public T3 Item3;public MyTuple(T1 a,T2 b,T3 c){Item1=a;Item2=b;Item3=c;}}
 public struct MyTuple<T1,T2,T3,T4>{public T1 Item1;public T2 Item2;public T3 Item3;public T4 Item4;public MyTuple(T1 a,T2 b,T3 c,T4 d){Item1=a;Item2=b;Item3=c;Item4=d;}}
 public struct MyTuple<T1,T2,T3,T4,T5>{public T1 Item1;public T2 Item2;public T3 Item3;public T4 Item4;public T5 Item5;public MyTuple(T1 a,T2 b,T3 c,T4 d,T5 e){Item1=a;Item2=b;Item3=c;Item4=d;Item5=e;}}
 public struct MyTuple<T1,T2,T3,T4,T5,T6>{public T1 Item1;public T2 Item2;public T3 Item3;public T4 Item4;public T5 Item5;public T6 Item6;public MyTuple(T1 a,T2 b,T3 c,T4 d,T5 e,T6 f){Item1=a;Item2=b;Item3=c;Item4=d;Item5=e;Item6=f;}}
}
namespace System.Collections.Immutable { public struct ImmutableArray<T> : IEnumerable<T> { public IEnumerator<T> GetEnumerator(){return null;} System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator(){return null;} }
 public static class Ext { public static ImmutableArray<T> ToImmutableArray<T>(this IEnumerable<T> e){return default(ImmutableArray<T>);} } }
namespace Sandbox.ModAPI.Interfaces { public interface ITerminalProperty {} public interface ITerminalAction { void Apply(Sandbox.ModAPI.Ingame.IMyTerminalBlock b); } }
namespace VRage.Game.ModAPI.Ingame { public enum OffensiveCombatTargetPriority { Closest, Largest, Smallest } public interface IMyCubeGrid { VRageMath.MatrixD WorldMatrix{get;} string CustomName{get;set;} VRageMath.BoundingSphereD WorldVolume{get;} bool IsStatic{get;} float GridSize{get;} VRageMath.Vector3D GridIntegerToWorld(VRageMath.Vector3I p); VRageMath.Vector3I WorldToGridInteger(VRageMath.Vector3D p); bool CubeExists(VRageMath.Vector3I p); VRageMath.Vector3I Min{get;} VRageMath.Vector3I Max{get;} } }
namespace Sandbox.ModAPI.Ingame {
 using VRageMath; using VRage.Game.ModAPI.Ingame; using Sandbox.ModAPI.Interfaces;
 [Flags] public enum UpdateFrequency { None=0, Update1=1, Update10=2, Update100=4, Once=8 }
 [Flags] public enum UpdateType { None=0 }
 public enum MyShipConnectorStatus { Unconnected, Connectable, Connected }
 public enum ChargeMode { Auto, Recharge, Discharge }
 public struct MyBlockDef { public string TypeIdString; public string SubtypeId; }
 public struct MyShipVelocities { public Vector3D LinearVelocity, AngularVelocity; }
 public struct MyShipMass { public float PhysicalMass; }
 public interface IMyEntity { long EntityId{get;} MatrixD WorldMatrix{get;} Vector3D GetPosition(); bool Closed{get;}
   bool HasInventory{get;} int InventoryCount{get;} IMyInventory GetInventory(); IMyInventory GetInventory(int i); }  // inventory members: confirmed pbapi IMyEntity 2026-12-13
 public interface IMyCubeBlock : IMyEntity { IMyCubeGrid CubeGrid{get;} bool IsFunctional{get;} bool IsWorking{get;} MyBlockDef BlockDefinition{get;} Vector3I Min{get;} Vector3I Max{get;} Vector3I Position{get;} string DefinitionDisplayNameText{get;} }
 public interface IMyTerminalBlock : IMyCubeBlock { string CustomName{get;set;} string CustomData{get;set;} string DetailedInfo{get;} bool IsSameConstructAs(IMyTerminalBlock o);
   ITerminalProperty GetProperty(string id); ITerminalAction GetActionWithName(string n); }
 public static class TermExt { public static void SetValueFloat(this IMyTerminalBlock b,string p,float v){} public static void SetValueBool(this IMyTerminalBlock b,string p,bool v){} }
 public interface IMyFunctionalBlock : IMyTerminalBlock { bool Enabled{get;set;} }
 public interface IMyTextSurface { VRage.Game.GUI.TextPanel.ContentType ContentType{get;set;} string Font{get;set;} float FontSize{get;set;} float TextPadding{get;set;} Vector2 SurfaceSize{get;} Vector2 MeasureStringInPixels(System.Text.StringBuilder t, string font, float scale); bool WriteText(string s, bool append=false); }
 public interface IMyTextSurfaceProvider { int SurfaceCount{get;} IMyTextSurface GetSurface(int i); }
 public interface IMyProgrammableBlock : IMyFunctionalBlock, IMyTextSurfaceProvider {}
 public interface IMyTextPanel : IMyFunctionalBlock, IMyTextSurface, IMyTextSurfaceProvider {}
 public interface IMyShipController : IMyTerminalBlock { MyShipVelocities GetShipVelocities(); Vector3D CenterOfMass{get;} MyShipMass CalculateShipMass(); Vector3D GetNaturalGravity(); Vector3D GetArtificialGravity(); bool DampenersOverride{get;set;} double GetShipSpeed(); bool IsUnderControl{get;} }
 public enum FlightMode { Patrol, Circle, OneWay } public interface IMyRemoteControl : IMyShipController { void SetAutoPilotEnabled(bool b); bool IsAutoPilotEnabled{get;} void ClearWaypoints(); void AddWaypoint(Vector3D c, string n); FlightMode FlightMode{get;set;} void SetCollisionAvoidance(bool b); void SetDockingMode(bool b); float SpeedLimit{get;set;} }
 public interface IMyShipConnector : IMyFunctionalBlock { MyShipConnectorStatus Status{get;} void Connect(); void Disconnect(); IMyShipConnector OtherConnector{get;} }
 public interface IMyThrust : IMyFunctionalBlock { float ThrustOverridePercentage{get;set;} float MaxEffectiveThrust{get;} float MaxThrust{get;} }
 public interface IMyGyro : IMyFunctionalBlock { bool GyroOverride{get;set;} }
 public interface IMyPowerProducer : IMyFunctionalBlock { float MaxOutput{get;} }
 public interface IMyBatteryBlock : IMyPowerProducer { float CurrentStoredPower{get;} float MaxStoredPower{get;} float CurrentInput{get;} ChargeMode ChargeMode{get;set;} }
 public interface IMyRadioAntenna : IMyFunctionalBlock { bool EnableBroadcasting{get;set;} float Radius{get;set;} }
 public interface IMyUserControllableGun : IMyFunctionalBlock { bool IsShooting{get;} }
 public interface IMyCargoContainer : IMyTerminalBlock {}
 public interface IMyTransponder : IMyFunctionalBlock { int Channel{get;set;} }
 public interface IMyShipMergeBlock : IMyFunctionalBlock { bool IsConnected{get;} }
 public enum MyDetectedEntityType { None, Unknown, SmallGrid, LargeGrid, CharacterHuman, CharacterOther, FloatingObject, Asteroid, Planet, Meteor, Missile }
 public struct MyDetectedEntityInfo { public long EntityId; public MyDetectedEntityType Type; public Vector3D? HitPosition; public BoundingBoxD BoundingBox; public bool IsEmpty(){return true;} }
 public interface IMyCameraBlock : IMyFunctionalBlock { bool EnableRaycast{get;set;} bool CanScan(Vector3D t); bool CanScan(double d); MyDetectedEntityInfo Raycast(Vector3D t); double AvailableScanRange{get;} float RaycastConeLimit{get;} }
 public interface IMyFlightMovementBlock : IMyFunctionalBlock { float SpeedLimit{get;set;} bool PrecisionMode{get;set;} bool CollisionAvoidance{get;set;} bool AlignToPGravity{get;set;} }
 public struct MyStringIdStub { public override string ToString(){return "";} }
 public interface IMyAttackPatternComponent { long AttackPatternId{get;} MyStringIdStub AttackPatternName{get;} bool IsSelected{get;} }
 public interface IMyOffensiveCombatBlock : IMyFunctionalBlock { int UpdateTargetInterval{get;set;} long SelectedAttackPattern{get;set;} VRage.Game.ModAPI.Ingame.OffensiveCombatTargetPriority TargetPriority{get;set;}
   T GetAttackPatternIds<T>(T ids) where T: System.Collections.Generic.ICollection<long>; bool TryGetSelectedAttackPattern(long id, out IMyAttackPatternComponent c); }
 public interface IMyTimerBlock : IMyFunctionalBlock { void Trigger(); }
 public interface IMyGridTerminalSystem { void GetBlocksOfType<T>(List<T> l, Func<T,bool> f=null) where T: class; IMyTerminalBlock GetBlockWithId(long id); }
 public struct MyIGCMessage { public object Data; public long Source; public string Tag; }
 public interface IMyBroadcastListener { bool HasPendingMessage{get;} MyIGCMessage AcceptMessage(); }
 public interface IMyUnicastListener { bool HasPendingMessage{get;} MyIGCMessage AcceptMessage(); }
 public interface IMyIntergridCommunicationSystem { long Me{get;} IMyBroadcastListener RegisterBroadcastListener(string t); IMyUnicastListener UnicastListener{get;}
   void SendBroadcastMessage<T>(string tag,T d); bool SendUnicastMessage<T>(long addr,string tag,T d); }
 public interface IMyGridProgramRuntimeInfo { TimeSpan TimeSinceLastRun{get;} UpdateFrequency UpdateFrequency{get;set;} double LastRunTimeMs{get;} int CurrentInstructionCount{get;} int MaxInstructionCount{get;} }
 public abstract class MyGridProgram { public IMyGridTerminalSystem GridTerminalSystem; public IMyProgrammableBlock Me; public IMyGridProgramRuntimeInfo Runtime;
   public IMyIntergridCommunicationSystem IGC; public string Storage; public void Echo(string s){} }
}

// ---- Inventory API (confirmed against malforge pbapi 2026-12-13) ----
namespace VRage { public struct MyFixedPoint { public static implicit operator MyFixedPoint(int v){return new MyFixedPoint();}
  public static explicit operator MyFixedPoint(double v){return new MyFixedPoint();} public static explicit operator double(MyFixedPoint v){return 0;}
  public static explicit operator float(MyFixedPoint v){return 0;} public static explicit operator int(MyFixedPoint v){return 0;} public int ToIntSafe(){return 0;} } }
namespace VRage.Game.ModAPI.Ingame {
 using System; using System.Collections.Generic; using VRage;
 public struct MyItemType { public string TypeId{get{return "";}} public string SubtypeId{get{return "";}}
   public static bool operator==(MyItemType a,MyItemType b){return true;} public static bool operator!=(MyItemType a,MyItemType b){return false;}
   public override bool Equals(object o){return false;} public override int GetHashCode(){return 0;} }
 public struct MyItemInfo { public bool IsAmmo,IsOre,IsIngot,IsComponent,IsTool,UsesFractions; public float Mass,Volume; public int MaxStackAmount; }
 public static class MyPhysicalInventoryItemExtensions_ModAPI { public static MyItemInfo GetItemInfo(this MyItemType t){return new MyItemInfo();} }
 public struct MyInventoryItem { public MyItemType Type; public MyFixedPoint Amount; public uint ItemId; }
 public interface IMyInventory { MyFixedPoint MaxVolume{get;} MyFixedPoint CurrentVolume{get;} MyFixedPoint CurrentMass{get;} float VolumeFillFactor{get;} int ItemCount{get;} bool IsFull{get;}
   void GetItems(List<MyInventoryItem> items, Func<MyInventoryItem,bool> filter=null); void GetAcceptedItems(List<MyItemType> types, Func<MyItemType,bool> filter=null);
   MyFixedPoint GetItemAmount(MyItemType t); bool CanItemsBeAdded(MyFixedPoint amount, MyItemType t); bool CanTransferItemTo(IMyInventory other, MyItemType t);
   bool IsConnectedTo(IMyInventory other); bool TransferItemTo(IMyInventory dst, MyInventoryItem item, MyFixedPoint? amount=null); }
}
