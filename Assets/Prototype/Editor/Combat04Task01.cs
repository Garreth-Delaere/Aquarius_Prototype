using System;using System.Linq;using System.IO;using System.Collections.Generic;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class Combat04Task01
 {
  public const string Output="Builds/Combat04Task01",Folder="Assets/Prototype/Combat04Task01",RootName="Combat04 Task01 - cavern joins and aligned lake";
  public static void Inspect(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var f=s.tutorial.tutorialSpace;var safe=s.player.GetComponent<PlayerFallDamage>().safeWaterLandings[0];var lake=safe.source;var mf=lake.waterSurfaceRenderer.GetComponent<MeshFilter>();string report="Frame="+f.position+"\nLake source="+lake.name+" pos="+lake.transform.position+" renderer="+lake.waterSurfaceRenderer.bounds+" mesh="+AssetDatabase.GetAssetPath(mf.sharedMesh)+" vertices="+mf.sharedMesh.vertexCount+" mesh picking="+lake.useSurfaceMeshPicking+" bed="+safe.bedCollider.name+"\n";
   foreach(var src in UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None)){var p=f.InverseTransformPoint(src.transform.position);if(p.z<62&&p.z> -12)report+="Pool "+src.name+" local="+p+"\n";}
   foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))if(t.name.ToLowerInvariant().Contains("crystal")){var p=f.InverseTransformPoint(t.position);if(p.z<62&&p.z> -12)report+="Crystal "+t.name+" local="+p+"\n";}
   foreach(var col in UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None)){var p=f.InverseTransformPoint(col.bounds.center);if(p.z>0&&p.z<60&&p.y> -5&&p.y<25&&col.bounds.size.magnitude<80)report+="Geometry "+col.name+" local="+p+" size="+col.bounds.size+"\n";}
   File.WriteAllText(Output+"/inspection.txt",report);
  }
  public static void CaptureCandidates(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Output+"/before");var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();typeof(CavernRescueOnboarding).GetProperty("PowersShared").SetValue(s,true);UnityEngine.Object.FindFirstObjectByType<CaveCrystalGuidance>().Evaluate(2);var f=s.tutorial.tutorialSpace;var c=new GameObject("Temporary screenshot-matching camera").AddComponent<Camera>();c.fieldOfView=65;c.farClipPlane=350;
   var stations=new[]{new Vector3(23.5f,.84f,16),new Vector3(25,5.67f,38),new Vector3(11,.06f,2.5f),new Vector3(6,10.67f,49.5f),new Vector3(15,2.71f,27),new Vector3(20,7.4f,46),new Vector3(24,.34f,2.5f),new Vector3(15,2.65f,23.6f),new Vector3(15,2.65f,21.8f)};
   for(int i=7;i<stations.Length;i++)for(int j=0;j<8;j++){var forward=Quaternion.Euler(0,j*45,0)*Vector3.forward;c.transform.position=f.TransformPoint(stations[i]+Vector3.up*1.65f-forward);c.transform.rotation=f.rotation*Quaternion.LookRotation(forward)*Quaternion.Euler(7,0,0);Narrative01Evidence.Capture(c,Output+"/before/station-"+i+"-"+j+".png");}
   c.transform.position=f.TransformPoint(new Vector3(7,12.95f,55));c.transform.LookAt(new Vector3(7,0,-29));Narrative01Evidence.Capture(c,Output+"/before/lake.png");UnityEngine.Object.DestroyImmediate(c.gameObject);
  }
  static string Id(UnityEngine.Object o)=>GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString();
  public static void ApplyAndValidate(){Apply();Validate();}
  public static void Apply(){
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Output);
   if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","Combat04Task01");
   var ids=new List<string>();var walls=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name=="Join preserved ascent to new chamber rock side").ToArray();
   if(walls.Length!=2)throw new Exception("Expected two corridor side walls");
   foreach(var t in walls){var scale=t.localScale;scale.z=6.67f;scale.y=4.8f;t.localScale=scale;ids.Add(Id(t));}
   var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var safe=s.player.GetComponent<PlayerFallDamage>().safeWaterLandings[0];var lake=safe.source;
   lake.transform.position=new Vector3(7,.05f,-26);ids.Add(Id(lake.transform));
   // Reuse the same bed collider so safe-landing references remain valid. Preserve topology,
   // submeshes, UVs and all distant terrain; blend only low shore vertices around the moved pond.
   var bed=(MeshCollider)safe.bedCollider;var mf=bed.GetComponent<MeshFilter>();var mesh=UnityEngine.Object.Instantiate(mf.sharedMesh);mesh.name="Aligned lake shallow bed - original valley topology";
   var v=mesh.vertices;var normals=mesh.normals;int count=0;
   for(int i=0;i<v.Length;i++){var world=bed.transform.TransformPoint(v[i]);float r=new Vector2((world.x-7)/16,(world.z+26)/14).magnitude;
    float weight=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.17f,1.45f,r));weight*=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(1,2,world.y));
    if(weight<=0)continue;world.y=Mathf.Lerp(world.y,0,weight);v[i]=bed.transform.InverseTransformPoint(world);if(normals.Length==v.Length)normals[i]=Vector3.Slerp(normals[i],bed.transform.InverseTransformDirection(Vector3.up),weight);count++;}
   mesh.vertices=v;if(normals.Length==v.Length)mesh.normals=normals;mesh.RecalculateBounds();if(AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"/AlignedLakeBed.asset")!=null)AssetDatabase.DeleteAsset(Folder+"/AlignedLakeBed.asset");AssetDatabase.CreateAsset(mesh,Folder+"/AlignedLakeBed.asset");mf.sharedMesh=mesh;bed.sharedMesh=mesh;ids.Add(Id(mf));ids.Add(Id(bed));
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
   File.WriteAllText(Output+"/changed.txt",string.Join("\n",ids));File.WriteAllText(Output+"/authoring.txt","Two existing corridor walls: length 1.88m to 6.67m, height 3.7m to 4.8m for sloped floor/roof overlap. Lake (0,.05,-24) to (7,.05,-26). Low bed vertices blended: "+count+". Runtime components unchanged.\n");
  }
  public static void CaptureAfter(){
   // Same fixed views as the baseline, independent of player or random animation timing.
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Output+"/after");var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();typeof(CavernRescueOnboarding).GetProperty("PowersShared").SetValue(s,true);UnityEngine.Object.FindFirstObjectByType<CaveCrystalGuidance>().Evaluate(2);var f=s.tutorial.tutorialSpace;
   var c=new GameObject("Temporary after camera").AddComponent<Camera>();c.fieldOfView=65;c.farClipPlane=350;
   var stations=new[]{new Vector3(15,2.65f,23.6f),new Vector3(15,2.65f,21.8f)};
   for(int i=0;i<stations.Length;i++)foreach(int j in new[]{2,3,5,6}){var forward=Quaternion.Euler(0,j*45,0)*Vector3.forward;c.transform.position=f.TransformPoint(stations[i]+Vector3.up*1.65f-forward);c.transform.rotation=f.rotation*Quaternion.LookRotation(forward)*Quaternion.Euler(7,0,0);Narrative01Evidence.Capture(c,Output+"/after/station-"+(i+7)+"-"+j+".png");}
   c.transform.position=f.TransformPoint(new Vector3(7,12.95f,55));c.transform.LookAt(new Vector3(7,0,-29));Narrative01Evidence.Capture(c,Output+"/after/lake.png");UnityEngine.Object.DestroyImmediate(c.gameObject);
  }
  static void Check(bool yes,string message){File.AppendAllText(Output+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new Exception(message);}
  public static void ValidateAndCapture(){Validate();CaptureAfter();}
  public static void Validate(){
   Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Focused scripted collision and native player-motor checks; not human freehand playtesting.\n");
   Joins();Landings();
   typeof(Combat01Validation).GetMethod("Exit",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,null);Check(true,"existing four-lane exit/full-capsule regression");
  }
  static void Joins(){
   var s=Frozone03Validation.SetupChamber();var m=s.player;var f=s.tutorial.tutorialSpace;var walls=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name=="Join preserved ascent to new chamber rock side").ToArray();
   foreach(var wall in walls){var col=wall.GetComponent<Collider>();Check(col!=null&&col.enabled&&wall.GetComponent<Renderer>()!=null,"wall has visible geometry and active collision");
    foreach(float z in new[]{17.8f,18.5f,20.2f,21.8f,22.7f})foreach(float above in new[]{.25f,1.5f,3.2f}){float floor=Mathf.Lerp(3.6f,2.65f,Mathf.InverseLerp(17.4f,23,z));var mid=f.TransformPoint(new Vector3(15,floor+above,z));var delta=f.right*(f.InverseTransformPoint(wall.position).x<15?-1:1);Check(col.Raycast(new Ray(mid,delta),out var hit,3),"corridor inner wall sealed z="+z+" height="+above);Check(col.Raycast(new Ray(hit.point+delta*1.2f,-delta),out _,2),"outer face sealed z="+z+" height="+above);}}
   foreach(bool reverse in new[]{false,true}){m.ResetPlayer();var start=reverse?new Vector3(15,2.7f,25):new Vector3(15,3.65f,17.1f);Frozone03Validation.Pose(m,f,start);m.transform.rotation=f.rotation*Quaternion.Euler(0,reverse?180:0,0);bool jumped=false;for(int i=0;i<300;i++){bool jump=reverse&&!jumped&&f.InverseTransformPoint(m.transform.position).z<20; jumped|=jump;m.SimulateMovement(Vector2.up,jump,1f/60);float z=f.InverseTransformPoint(m.transform.position).z;if(reverse?z<17.5f:z>24.5f)break;}var end=f.InverseTransformPoint(m.transform.position);Check((reverse?end.z<18.1f:end.z>23.2f)&&end.y>2.5f,"native passage walking "+(reverse?"towards ascent":"towards chamber")+" end="+end);}
   foreach(float x in new[]{13.35f,16.65f})foreach(float z in new[]{18.4f,21.8f}){m.ResetPlayer();float floor=Mathf.Lerp(3.6f,2.65f,Mathf.InverseLerp(17.4f,23,z));Frozone03Validation.Pose(m,f,new Vector3(15,floor+.1f,z));m.transform.rotation=f.rotation*Quaternion.Euler(0,x<15?-90:90,0);for(int i=0;i<75;i++)m.SimulateMovement(Vector2.up,i==5,1f/60);var end=f.InverseTransformPoint(m.transform.position);Check(end.x>13.7f&&end.x<16.3f,"jump/walk cannot escape former side gap "+x+","+z+" end="+end);}
  }
  static void Landings(){
   foreach(float dt in new[]{1f/30,1f/60,1f/144})foreach(float x in new[]{3.5f,7,10})foreach(bool jump in new[]{false,true}){
    var s=Frozone03Validation.SetupChamber();var m=s.player;var f=s.tutorial.tutorialSpace;var fall=m.GetComponent<PlayerFallDamage>();typeof(CavernRescueOnboarding).GetProperty("PowersShared").SetValue(s,true);var hp=m.GetComponent<CombatSurvival>();hp.Initialize();var encounter=hp.encounter;encounter.Initialize();int reset=m.ResetVersion,land=fall.LandingCount;bool pressed=false;Frozone03Validation.Pose(m,f,new Vector3(x,10.38f,43.5f));
    for(int i=0;i<Mathf.CeilToInt(9/dt);i++){var at=f.InverseTransformPoint(m.transform.position);bool press=jump&&!pressed&&at.z>55.1f;pressed|=press;m.transform.rotation=f.rotation;m.SimulateMovement(Vector2.up,press,dt,jump);if(fall.LandingCount>land&&fall.LastImpactSpeed>11)break;}
    Check(fall.LastLandingProtected&&fall.LastContactCollider==fall.safeWaterLandings[0].bedCollider&&m.ResetVersion==reset,"native exit "+(jump?"sprint jump":"walk off")+" lane="+x+" Hz="+1/dt+" feet="+fall.LastContactPoint+" impact="+fall.LastImpactSpeed);
    encounter.Simulate(dt);encounter.Simulate(2.1f);Check(encounter.Stage==WitheredEncounter.EncounterStage.Peaceful&&!encounter.Running,"native lake arrival starts peaceful encounter");var source=fall.safeWaterLandings[0].source;var a=UnityEngine.Object.FindFirstObjectByType<ValleyAtmosphere>();Check(a.lake==source&&a.Contains(fall.LastContactPoint),"relocated lake sanctuary recognizes actual landing");Check(source.TryBeginDraw(s.bending.water,fall.LastContactPoint),"relocated lake remains drawable");s.bending.water.ResetWater();
    for(int i=0;i<Mathf.CeilToInt(12/dt)&&m.transform.position.z< -8;i++)m.SimulateMovement(Vector2.up,false,dt);Check(m.transform.position.z> -9&&m.ResetVersion==reset,"walkable shore after landing at="+m.transform.position);encounter.Simulate(dt);Check(encounter.Stage==WitheredEncounter.EncounterStage.Dusk,"walking clear of shifted sanctuary begins dusk");
   }
  }

  public static void Diagnose(){Directory.CreateDirectory(Output);File.WriteAllText(Output+"/diagnosis.txt","");foreach(bool original in new[]{true,false}){var s=Frozone03Validation.SetupChamber();var m=s.player;var f=s.tutorial.tutorialSpace;if(original)foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name=="Join preserved ascent to new chamber rock side"))t.localScale=new Vector3(.5f,3.7f,1.88f);Physics.SyncTransforms();Frozone03Validation.Pose(m,f,new Vector3(15,2.7f,25));m.transform.rotation=f.rotation*Quaternion.Euler(0,180,0);for(int i=0;i<300;i++)m.SimulateMovement(Vector2.up,false,1f/60);File.AppendAllText(Output+"/diagnosis.txt","original="+original+" end="+f.InverseTransformPoint(m.transform.position)+" ground="+m.GroundCollider+" normal="+m.LastGroundNormal+" climbing="+m.IsClimbing+"\n");foreach(float height in new[]{.2f,.9f,1.6f})foreach(var hit in Physics.SphereCastAll(m.transform.position+Vector3.up*height,.25f,-f.forward,1,~0,QueryTriggerInteraction.Ignore))File.AppendAllText(Output+"/diagnosis.txt","height="+height+" "+hit.collider.name+" at="+f.InverseTransformPoint(hit.point)+" normal="+hit.normal+"\n");}}

 }
}
