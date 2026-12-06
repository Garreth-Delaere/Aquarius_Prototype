using System;using System.IO;using System.Reflection;using System.Collections.Generic;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class Frozone02Validation
 {
  public const string Output="Builds/Frozone02";
  static void Require(bool ok,string s){File.AppendAllText(Output+"/validation.txt",(ok?"PASS ":"FAIL ")+s+"\n");if(!ok)throw new Exception(s);}
  [MenuItem("Aquarius/Frozone02/Validate continuity (save first)")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var previous=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(previous);}}
  public static void Run()
  {
   Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Actual motor, scripted input and arranged supply; no human usability claim.\n");
   File.WriteAllText(Output+"/cases.csv","case,Hz,positionX,positionY,positionZ,peakSpeed,units,structures,commits,waiting\n");
   foreach(int mode in new[]{0,1,2,3,4,5,6,7})Case(mode,1f/60);
   Case(2,1f/30);Case(3,1f/144);Safety();Dialogue();
  }
  public static CavernRescueOnboarding Setup()
  {
   var s=Frozone01Validation.Setup(0,true,1f/60);var m=s.player;var b=s.bending;var w=b.water;w.ResetWater();
   var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Frozone02 arranged starting ledge";floor.transform.position=new Vector3(5000,29.45f,4999);floor.transform.localScale=new Vector3(5,1,3);Physics.SyncTransforms();
   var p=b.portableWater;p.requireGourdPickup=false;p.gateWithTutorial=false;p.Initialize();w.AddControlledWater(800,new Vector3(5000,32,5002));
   // Large arranged held supply isolates continuous-geometry stress from acquisition; no saved capacity changes.
   return s;
  }
  public static void Case(int mode,float dt)
  {
   var s=Setup();var m=s.player;var b=s.bending;var w=b.water;float duration=mode==4?14:mode==5?6:mode==7?4:3;
   if(mode==4)w.GetComponent<WaterIceSurface>().maximumRingsPerRun=128; // Force bounded mesh continuation independently of the cheaper water cost.
   int initial=w.SelectedCount+b.portableWater.StoredQuantity;var old=new Dictionary<FrozenWaterStructure,Vector3[]>();float peak=0;int waiting=0,version=b.GuidedCommitVersion;
   for(int i=0;i<Mathf.CeilToInt(duration/dt);i++)
   {
    float t=i*dt;float yaw=mode==2?t*18:mode==3?-t*18:mode==4?t*28:mode==5?Mathf.Sin(t*1.1f)*22:mode==6?(t<1?0:30):mode==7?t*18:0;
    float pitch=mode==1?12:mode==7?10:mode==5?-8: -10;
    m.transform.rotation=Quaternion.Euler(0,yaw,0);b.view.transform.localRotation=Quaternion.Euler(pitch,0,0);
    bool held=!(mode==3&&t>1&&t<1.3f);
    if(held)b.TickGuidedConstruction(dt);else b.StopGuided();
    m.SimulateMovement(Vector2.up,false,dt);peak=Mathf.Max(peak,m.HorizontalSpeed);if(w.GuidedReuseWaiting)waiting++;
    foreach(var ice in w.FrozenStructures)
    {
     var vertices=ice.Surface.Collision.sharedMesh.vertices;
     if(old.TryGetValue(ice,out var previous)){RequirePrefix(previous,vertices);}
     old[ice]=vertices;
    }
   }
   int units=w.SelectedCount+b.portableWater.StoredQuantity;float minBank=0,maxBank=0;
   FrozenWaterStructure previousStructure=null;
   foreach(var ice in w.FrozenStructures)
   {
    units+=ice.Snapshot.Count;Inspect(ice.Surface);var v=ice.Surface.Collision.sharedMesh.vertices;
    for(int i=0;i<v.Length;i+=8){var side=v[i+4]-v[i+5];float bank=Mathf.Atan2(side.y,Vector3.ProjectOnPlane(side,Vector3.up).magnitude)*Mathf.Rad2Deg;minBank=Mathf.Min(minBank,bank);maxBank=Mathf.Max(maxBank,bank);}
    if(previousStructure!=null)
    {
     var oldVertices=previousStructure.Surface.Collision.sharedMesh.vertices;for(int j=0;j<8;j++)
      if(Vector3.Distance(previousStructure.Surface.Collision.transform.TransformPoint(oldVertices[oldVertices.Length-8+j]),ice.Surface.Collision.transform.TransformPoint(v[j]))>.005f)throw new Exception("Structure split seam mismatch");
    }
    previousStructure=ice;
   }
   File.AppendAllText(Output+"/validation.txt",$"case{mode}: bank range {minBank:F2}..{maxBank:F2} degrees\n");
   if(mode==2)Require(minBank< -1,"right turn banks inward");if(mode==3)Require(maxBank>1,"left turn banks inward");if(mode==5)Require(minBank< -1&&maxBank>1,"S curve changes banking direction");
   var at=m.transform.position;File.AppendAllText(Output+"/cases.csv",FormattableString.Invariant($"{mode},{1/dt:F0},{at.x:F3},{at.y:F3},{at.z:F3},{peak:F3},{units},{w.FrozenCount},{b.GuidedCommitVersion-version},{waiting}\n"));
   Require(units==initial,"water accounting case "+mode);Require(b.GuidedCommitVersion>version+2,"construction advances case "+mode);
   Require(at.y>(mode==1||mode==7?20:29),"actual motor retains support case "+mode+" at "+at);
   Require(m.HasGroundProbe||m.GetComponent<CharacterController>().isGrounded,"ground support at end case "+mode);
   if(mode==4)Require(w.FrozenCount>1,"circular ascent crosses bounded structure split");
   // Read-only geometry checks never move player or committed vertices.
  }
  static void RequirePrefix(Vector3[] old,Vector3[] current){if(current.Length<old.Length)throw new Exception("Growing prefix shrank");for(int i=0;i<old.Length;i++)if(old[i]!=current[i])throw new Exception("Established collision vertex moved");}
  static void Inspect(WaterIceSurface surface)
  {
   var mesh=surface.Collision.sharedMesh;var v=mesh.vertices;var t=mesh.triangles;var renderer=surface.GetComponentInChildren<MeshFilter>();
   Require(surface.UsesGuidedLoft&&v.Length%8==0,"coherent guided rings");
   int rings=v.Length/8;
   for(int i=1;i<rings;i++)
   {
    Vector3 a=(v[(i-1)*8+4]+v[(i-1)*8+5])*.5f,b=(v[i*8+4]+v[i*8+5])*.5f;
    Vector3 f=(b-a).normalized;
    if(Vector3.Dot(v[i*8+4]-v[(i-1)*8+4],f)<-.03f||Vector3.Dot(v[i*8+5]-v[(i-1)*8+5],f)<-.03f)throw new Exception("Folded walking quad");
   }
   var visual=renderer.sharedMesh.vertices;for(int i=0;i<v.Length;i++)if(i%8==4||i%8==5)if((visual[i]-v[i]).sqrMagnitude>.000001f)throw new Exception("Decorative noise displaced deck");
   Require(renderer.sharedMesh!=mesh,"decorative underside separated from collision");
   // Every edge has two incident triangles: welded deck, no uncapped seam or overlapping separate chunks.
   var edges=new Dictionary<ulong,int>();
   foreach(int k in new[]{0})for(int i=0;i<t.Length;i+=3)for(int j=0;j<3;j++){uint a=(uint)t[i+j],b=(uint)t[i+(j+1)%3];ulong key=((ulong)Math.Min(a,b)<<32)|Math.Max(a,b);edges.TryGetValue(key,out int n);edges[key]=n+1;}
   foreach(var e in edges)if(e.Value!=2)throw new Exception("Open/nonmanifold seam");
   Require(true,"closed collision surface; immutable prefix and smooth deck inspected");
  }
  public static void Safety()
  {
   foreach(float pitch in new[]{-80f,80f})
   {
    var s=Setup();var b=s.bending;var w=b.water;int initial=w.SelectedCount+b.portableWater.StoredQuantity;
    b.view.transform.localRotation=Quaternion.Euler(pitch,0,0);for(int i=0;i<8;i++)b.TickGuidedConstruction(1f/60);
    int units=w.SelectedCount+b.portableWater.StoredQuantity;
    foreach(var ice in w.FrozenStructures)
    {
     units+=ice.Snapshot.Count;foreach(var v in ice.Surface.Collision.sharedMesh.vertices)
      if(float.IsNaN(v.x)||float.IsNaN(v.y)||float.IsNaN(v.z)||Mathf.Abs(v.y-30)>6)throw new Exception("Unbounded near-vertical geometry");
    }
    Require(units==initial,"near-vertical aiming preserves quantities or rejects safely "+pitch);
    Require(Mathf.Abs(Mathf.DeltaAngle(b.view.transform.eulerAngles.x,pitch))<.01f,"camera not constrained "+pitch);
   }
   var story=Setup();var input=story.bending;var water=input.water;water.ResetWater();water.AddControlledWater(320,new Vector3(8000,30,0));
   Require(water.TryGuidedSection(new Vector3(8000,30,0),new Vector3(8000,30,20),320,null,out _),"full chunk setup for distant resume");
   water.EndGuidedConstruction();water.AddControlledWater(24,input.view.transform.position);input.view.transform.localRotation=Quaternion.identity;
   for(int i=0;i<8;i++)input.TickGuidedConstruction(1f/60);
   foreach(var ice in water.FrozenStructures)if(ice.Snapshot.Count<320)Require(ice.Surface.Collision.bounds.size.magnitude<8,"distant restart does not connect through old capped chunk");
  }
  static void Set(object obj,string name,object value){obj.GetType().GetProperty(name).SetValue(obj,value);}
  public static void Dialogue()
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(m,null);s.cameraOwner.Initialize();s.Initialize();Refinement03Validation.RescueBeside(s,1f/60);s.SkipCurrentConversation();
   for(int i=0;i<Mathf.CeilToInt(s.powerSharing.Duration*60)+1;i++)s.Advance(1f/60);
   Require(s.CurrentSubtitle=="Water Spirit: Follow me.","Follow me immediately after completed transfer");
   var e=s.education;e.Initialize();e.ResetLessons();Set(s.bending,"MeltCount",1);Set(s.bending.water,"ManualMeltRecoveredTotal",12);e.Evaluate(1f/60);
   Require(s.CurrentSubtitle=="Water Spirit: The ice will also melt slowly over time.","first manual melt delivers spirit reminder");
   var r=s.tutorial.traversal;r.Evaluate(1f/60);Set(s,"OrdinaryWaterIntroduced",true);s.companion.BeginGuidance();
   var c=m.GetComponent<CharacterController>();void Place(Vector3 at){c.enabled=false;m.transform.position=r.space.TransformPoint(at);c.enabled=true;Physics.SyncTransforms();}
   Place(new Vector3(13,.1f,2));r.Evaluate(1f/60);Require(!r.InvitedIndependentCrossing,"invitation absent before first crossing");
   Place(new Vector3(24,.4f,2));r.Evaluate(1f/60);Require(r.CurrentHint=="Water Spirit: I'll wait for you on the other side."&&s.companion.LeadDestination==r.companionPoints[2],"landing triggers invitation and immediate next departure");
   var before=s.spirit.position;for(int i=0;i<60;i++)s.Advance(1f/60);Require(Vector3.Distance(before,s.spirit.position)>.3f,"spirit moves while invitation is visible");
   m.ResetPlayer();s.Advance(1f/60);r.Evaluate(1f/60);Require(!r.InvitedIndependentCrossing,"dialogue progression reset");
  }
 }
}
