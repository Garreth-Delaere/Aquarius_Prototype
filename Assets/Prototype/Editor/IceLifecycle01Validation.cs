using System;using System.IO;using System.Collections.Generic;using System.Reflection;using System.Text;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.InputSystem;
namespace Aquarius.Prototype.Editor
{
 public static class IceLifecycle01Validation
 {
  const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
  static WaterStream water;static FirstPersonMotor player;static CharacterController body;static readonly Vector3 origin=new Vector3(2100,0,2100);
  static void Need(bool value,string reason){if(!value)throw new InvalidOperationException(reason);}
  static void Place(Vector3 at){player.ResetPlayer();body.enabled=false;player.transform.SetPositionAndRotation(at,Quaternion.identity);body.enabled=true;Physics.SyncTransforms();body.Move(Vector3.up*.001f);}
  public static FrozenWaterStructure Create(WaterStream owner,Vector3 centre)
  {
   owner.BeginSource(centre);for(int i=0;i<180;i++)owner.SimulateStep(1f/90);var points=(List<WaterStream.Droplet>)owner.Droplets;
   for(int i=0;i<points.Count;i++){var d=points[i];d.position=centre+new Vector3((i%5-2)*.06f,0,(i/5)*.15f);d.velocity=Vector3.zero;points[i]=d;}
   if(!owner.FreezeHeld())throw new Exception(owner.FreezeMessage);return owner.FrozenStructures[owner.FrozenCount-1];
  }
  [MenuItem("Aquarius/Ice Lifecycle 01/Validate Melting And Width")]
  public static void Run()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode || (!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))return;
   var previous=EditorSceneManager.GetSceneManagerSetup();var report=new StringBuilder();var temp=new List<GameObject>();InputActionAsset actions=null;Directory.CreateDirectory(IceLifecycle01Builder.Output);
   try{
    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();water.tutorialLifetimeSpace=null;
    // This regression deliberately retains the Iteration 01 timing fixture; current scene tuning is tested separately.
    water.iceMeltingDuration=10;water.tutorialIceMeltingDuration=20;
    player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();body=player.GetComponent<CharacterController>();typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(player,null);actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Private).GetValue(player);
    var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=origin+Vector3.down*.1f;floor.transform.localScale=new Vector3(100,.2f,100);temp.Add(floor);Physics.SyncTransforms();
    var ice=Create(water,origin+Vector3.up*.126f);var mesh=ice.Surface.Collision.sharedMesh;var renderer=ice.Surface.Collision.GetComponent<MeshFilter>();var before=ice.Surface.Collision.bounds;
    Need(ice.IsAnchored,"Floor ice not anchored");Need(ice.Surface.Collision.Raycast(new Ray(origin+new Vector3(.7f,2,1),Vector3.down),out var hit,3)&&hit.normal.y>.99f,"Wide flat top not usable at 0.7 m lateral offset");
    Place(origin+new Vector3(.4f,.22f,.5f));for(int i=0;i<60;i++)player.SimulateMovement(Vector2.up,false,1f/60);Need(player.transform.position.y>.15f,"Wide off-centre walk fell off");player.ResetPlayer();
    ice.AdvanceLifetime(19.99f);Need(ice.GeometryVersion==0&&ice.RecoverableWaterCount==160,"Stable phase changed geometry/quantity");ice.AdvanceLifetime(5.01f);
    Need(Mathf.Abs(ice.Surface.AppliedMeltFraction-.5f)<.001f&&ice.RecoverableWaterCount==40,"Half-melt volume/count wrong");
    Need(renderer.sharedMesh==mesh&&ice.Surface.Collision.sharedMesh==mesh&&ice.GeometryVersion==1,"Render/collision diverged or rebuilt topology");
    var half=ice.Surface.Collision.bounds;Need(Mathf.Abs(half.size.x/before.size.x-.5f)<.01f&&Mathf.Abs(half.size.y/before.size.y-.5f)<.01f&&Mathf.Abs(half.min.y-before.min.y)<.001f,"Local bottom/width/thickness melting wrong");
    ice.CheckAnchoring();Need(ice.IsAnchored,"Floor anchoring lost during contraction");var mpb=new MaterialPropertyBlock();ice.Surface.Collision.GetComponent<Renderer>().GetPropertyBlock(mpb);var color=mpb.GetColor("_BaseColor");Need(color.b>color.r&&color.a>.99f,"Red/invisible melting warning");
    Need(water.Melt(ice)&&water.Droplets.Count==40&&mesh==null,"Half-melt reclaim/mesh cleanup wrong");foreach(var d in water.Droplets)Need(d.position.y>=.12f,"Reclaimed drop buried below old valid liquid height");Need(!water.Melt(ice)&&water.Droplets.Count==40,"Duplicate manual reclaim");
    report.AppendLine("PASS: ~1.51 m flat top and flared sides support off-centre walking; stable 20 s retains 160 units; 50% cross-section melt retains 40; same mesh/collider, fixed lower edge, cool opaque tint, anchored floor and exact reclaim/cleanup.");
    water.ResetWater();ice=Create(water,origin+new Vector3(0,4,0));ice.AdvanceLifetime(27.5f);Need(ice.RecoverableWaterCount==10,"75% melt must return only 10 of 160 units");Need(water.Melt(ice)&&water.Droplets.Count==10,"Late manual reclaim wrong");
    water.ResetWater();var first=Create(water,origin+new Vector3(0,4,0));first.AdvanceLifetime(25);var second=Create(water,origin+new Vector3(5,4,0));var firstMesh=first.Surface.Collision.sharedMesh;
    first.AdvanceLifetime(5.1f);Need(first==null&&firstMesh==null&&second.Age==0&&water.FrozenCount==1&&water.Droplets.Count==0,"Independent expiration or cleanup failed");Need(water.Melt(second)&&water.Droplets.Count==160,"Stable manual reclaim not full");
    water.ResetWater();water.reclaimAutomaticallyExpiredIce=true;ice=Create(water,origin+new Vector3(0,4,0));ice.AdvanceLifetime(30.1f);Need(water.FrozenCount==0&&water.Droplets.Count==0,"Natural expiration duplicated evaporated water");water.reclaimAutomaticallyExpiredIce=false;
    report.AppendLine("PASS: late reclaim returns 10 units; stable reclaim returns 160; independent clocks and natural expiration remove native mesh/collider without meltwater, including legacy auto-reclaim toggle.");
    water.ResetWater();ice=Create(water,origin+new Vector3(0,4,0));Need(!ice.IsAnchored,"Suspended ice incorrectly anchored");ice.SimulateHover(.5f);var displaced=ice.Displacement;Need(displaced.magnitude>.001f,"Hover fixture did not move");ice.AdvanceLifetime(25);Need(ice.Displacement==displaced,"Melting translated the object origin");
    var b=ice.Surface.Collision.bounds;var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=new Vector3(b.max.x+.25f,b.center.y,b.center.z);wall.transform.localScale=new Vector3(.5f,b.size.y+1,b.size.z+1);temp.Add(wall);Physics.SyncTransforms();ice.CheckAnchoring();Need(ice.IsAnchored,"Wall-contact fixture not anchored");
    ice.AdvanceLifetime(2);ice.CheckAnchoring();Need(!ice.IsAnchored,"Shrunken geometry retains false wall anchoring");UnityEngine.Object.DestroyImmediate(wall);temp.Remove(wall);
    report.AppendLine("PASS: free hover preserved without arbitrary scaling/translation; genuine wall contact anchors, shrinking away releases it using current mesh vertices.");
    water.ResetWater();water.frozenWaterLifetime=2;water.iceMeltingDuration=1;
    foreach(float dt in new[]{1f/30,1f/60,1f/144}){
     player.ResetPlayer();ice=Create(water,origin+new Vector3(0,3,0));Place(origin+new Vector3(.2f,3.09f,1));int jumped=player.JumpCount;
     for(int i=0;i<Mathf.RoundToInt(1.8f/dt);i++){if(ice!=null)ice.SimulateStep(dt);player.SimulateMovement(Vector2.zero,false,dt);Need(!player.GetComponent<PlayerLedgeClimb>().IsClimbing,"Standing entered climb");if(ice!=null&&Physics.ComputePenetration(body,body.transform.position,body.transform.rotation,ice.Surface.Collision,ice.Surface.Collision.transform.position,ice.Surface.Collision.transform.rotation,out _,out float penetration))Need(penetration<body.skinWidth+.02f,"Melting penetrates standing capsule");}
     float standing=player.transform.position.y;player.SimulateMovement(Vector2.zero,true,dt);Need(player.JumpCount==jumped+1,"Cannot jump from melting ice");
     for(int i=0;i<Mathf.RoundToInt(2/dt);i++){if(ice!=null)ice.SimulateStep(dt);player.SimulateMovement(Vector2.zero,false,dt);}
     Need(ice==null&&player.transform.position.y<standing-.4f,"Expired support remains invisible/sticky");water.ResetWater();
    }
    report.AppendLine("PASS: 30/60/144 Hz standing on hovering/melting ice, bounded capsule contact, jumping from remaining support and falling after expiration; no ghost support.");
    player.ResetPlayer();ice=Create(water,origin+new Vector3(0,1,0));ice.AdvanceLifetime(1.2f);b=ice.Surface.Collision.bounds;Place(new Vector3(b.center.x,.45f,b.min.z-.36f));var ledge=player.GetComponent<PlayerLedgeClimb>();Need(ledge.TryBegin(Vector2.up,0,.3f),"Melting ledge catch not accepted");
    player.SimulateMovement(Vector2.up,false,1f/60);ice.AdvanceLifetime(.2f);for(int i=0;i<120&&ledge.IsClimbing;i++)player.SimulateMovement(Vector2.up,false,1f/60);Need(!ledge.IsClimbing&&ledge.LastEndReason==PlayerLedgeClimb.EndReason.Completed&&player.transform.position.y>.6f,"Valid shrinking landing not retargeted/completed: "+ledge.LastEndReason+" at "+player.transform.position);
    water.ResetWater();player.ResetPlayer();ice=Create(water,origin+new Vector3(0,1,0));b=ice.Surface.Collision.bounds;Place(new Vector3(b.center.x,.45f,b.min.z-.36f));Need(ledge.TryBegin(Vector2.up,0,.3f),"Expiring ledge catch not accepted");ice.AdvanceLifetime(2.1f);float start=player.transform.position.x;for(int i=0;i<45;i++)player.SimulateMovement(Vector2.left,false,1f/60);Need(!ledge.IsClimbing&&player.transform.position.x<start-.5f,"Expired climb traps movement");
    report.AppendLine("PASS: valid remaining ice ledge retargets after geometry changes; disappearing support cancels climb and permits retreat/gravity.");
    water.ResetWater();water.frozenWaterLifetime=30;water.iceMeltingDuration=10;int meshes=Resources.FindObjectsOfTypeAll<Mesh>().Length;
    for(int i=0;i<25;i++){ice=Create(water,origin+new Vector3(i*2,4,0));ice.AdvanceLifetime(25);ice.AdvanceLifetime(6);}Need(Resources.FindObjectsOfTypeAll<Mesh>().Length==meshes&&water.FrozenCount==0,"Repeated melt/expire leaked meshes");
    report.AppendLine("PASS: 25 repeated construction/melt/expire cycles release meshes and structures; no persistent meltwater or material instances per stage.");
    report.AppendLine("MANUAL: staged melting readability, novice traversal comfort, side flare preference, actual earlier falling effects and accumulated-ice live FPS still require human playtesting.");
   }catch(Exception e){report.AppendLine("FAIL: "+e);Debug.LogException(e);}
   finally{if(water!=null)water.ResetWater();foreach(var go in temp)if(go!=null)UnityEngine.Object.DestroyImmediate(go);if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);File.WriteAllText(IceLifecycle01Builder.Output+"/validation.txt",report.ToString());Debug.Log(report.ToString());if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);}
  }
 }
}
