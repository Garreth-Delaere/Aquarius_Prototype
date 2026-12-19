using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
 public static class Terrain03C
 {
  public const string Output="Builds/Terrain03C",Folder="Assets/Prototype/Terrain03C",RootName="Terrain 03C - living banks and valley guidance";
  public static readonly Vector2[] Proposed={new Vector2(14,-8),new Vector2(14,2),new Vector2(14,12),new Vector2(12,20),new Vector2(16,25),new Vector2(18,33),new Vector2(20,41),new Vector2(22,47),new Vector2(18,50),new Vector2(8,50),new Vector2(-6,54),new Vector2(-6,64),new Vector2(3,68),new Vector2(8,74),new Vector2(10,86),new Vector2(19,90),new Vector2(25,95),new Vector2(28,101),new Vector2(32,110),new Vector2(42,116)};
  public static void InspectAndDiagnose()
  {
   Directory.CreateDirectory(Output);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;
   var lines=new System.Collections.Generic.List<string>();
   foreach(var p in Proposed){var hits=Physics.RaycastAll(new Vector3(p.x,150,p.y),Vector3.down,300,~0,QueryTriggerInteraction.Ignore).Where(h=>h.collider.GetComponentInParent<FireGhoul>()==null&&h.collider.GetComponentInParent<FirstPersonMotor>()==null).OrderBy(h=>h.distance).ToArray();if(hits.Length>0)lines.Add("route "+p+" top="+hits[0].point+" slope="+Vector3.Angle(hits[0].normal,Vector3.up)+" collider="+hits[0].collider.name);}
   foreach(var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))lines.Add("LIGHT "+l.name+" "+l.transform.position+" range="+l.range+" intensity="+l.intensity+" shadows="+l.shadows);
   foreach(var r in e.atmosphere.nightGuidance.crystals)if(r!=null)lines.Add("CRYSTAL "+r.name+" "+r.transform.position+" mesh="+r.GetComponent<MeshFilter>()?.sharedMesh+" material="+r.sharedMaterial);
   foreach(var t in e.emergencePoints)lines.Add("EMERGENCE "+t.position);foreach(var t in e.entryLandings)lines.Add("LANDING "+t.position);
   File.WriteAllLines(Output+"/inspection.txt",lines);DiagnoseRetirement();DiagnoseCorner();
  }
  static void Set(object o,string name,object value)=>o.GetType().GetProperty(name).SetValue(o,value);
  public static CavernRescueOnboarding Setup()=>Terrain03BValidation.Setup();
  public static void Pose(CavernRescueOnboarding s,Vector3 p,Vector3 goal)
  {s.player.ExternalInputBlocked=false;SpiritFountain01Validation.Pose(s,p,goal);}
  public static GameObject Box(string name,Vector3 p,Vector3 scale)
  {var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.position=p;go.transform.localScale=scale;Physics.SyncTransforms();return go;}
  public static FireGhoul Actor(CavernRescueOnboarding s,Vector3 p,FireGhoul.MeleeVariant variant=FireGhoul.MeleeVariant.Standard)
  {
   var e=s.player.GetComponent<CombatSurvival>().encounter;Set(e,"HasBegun",true);Set(e,"Stage",WitheredEncounter.EncounterStage.Pursuit);Set(e,"Running",true);e.playableArea=new Bounds(new Vector3(7000,50,7000),Vector3.one*160);
   var g=e.population.First(x=>x.meleeVariant==variant);g.gameObject.SetActive(true);g.Initialize();g.ResetEnemy();var cc=g.GetComponent<CharacterController>();cc.enabled=false;g.transform.SetPositionAndRotation(p,Quaternion.identity);cc.enabled=true;g.activationArea=e.playableArea;Set(g,"Active",true);Physics.SyncTransforms();return g;
  }
  static void DiagnoseRetirement()
  {
   var s=Setup();Box("Temporary retirement reproduction floor",new Vector3(7000,29.5f,7000),new Vector3(70,1,70));Pose(s,new Vector3(7000,60,7000),new Vector3(7000,60,7010));var g=Actor(s,new Vector3(7000,30.03f,7000));
   for(int i=0;i<1440&&g.gameObject.activeSelf;i++)g.Simulate(1f/60);
   var before=g.transform.position;File.WriteAllText(Output+"/before-aggro.txt","Native collision with arranged targets; not human freehand.\nElevated player after24s: objectActive="+g.gameObject.activeSelf+" aggro="+g.Active+" defeated="+g.Defeated+" at="+before+"\n");
   Pose(s,new Vector3(7005,30.03f,7000),before);for(int i=0;i<300;i++)if(g.gameObject.activeSelf)g.Simulate(1f/60);
   File.AppendAllText(Output+"/before-aggro.txt","Player returned to reachable ground: objectActive="+g.gameObject.activeSelf+" aggro="+g.Active+" displacement="+Vector3.Distance(before,g.transform.position)+"\n");
  }
  static void DiagnoseCorner()
  {
   var s=Setup();var at=new Vector3(7000,30,7000);Box("Temporary U-pocket floor",at-Vector3.up*.5f,new Vector3(30,1,30));Box("Temporary U-pocket front",at+new Vector3(0,2,1.1f),new Vector3(2.4f,4,.3f));Box("Temporary U-pocket left",at+new Vector3(-1.05f,2,0),new Vector3(.3f,4,2.5f));Box("Temporary U-pocket right",at+new Vector3(1.05f,2,0),new Vector3(.3f,4,2.5f));Pose(s,at+Vector3.forward*5+Vector3.up*.03f,at);var g=Actor(s,at+Vector3.up*.03f);var before=g.transform.position;
   for(int i=0;i<600;i++)if(g.gameObject.activeSelf)g.Simulate(1f/60);
   File.AppendAllText(Output+"/before-aggro.txt","Open-backed U-pocket, reachable ground target after10s: active="+g.gameObject.activeSelf+" aggro="+g.Active+" displacement="+Vector3.Distance(before,g.transform.position)+" at="+g.transform.position+"\n");
  }
 }
}
