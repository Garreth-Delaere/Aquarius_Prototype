using System;using System.IO;using System.Linq;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class Onboarding03Validation
 {
  [MenuItem("Aquarius/Onboarding03/Validate Refinements")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var setup=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}}
  public static void Run()
  {
   Directory.CreateDirectory(Onboarding03Builder.Output);var r=new StringBuilder();try{NarrativeStageDValidation.Narrative();r.AppendLine("PASS: shortened dialogue, silent acceptance/skip, powers/reset, practical lessons at30/60/144Hz; completion explicitly occurs BEFORE optional reacquisition.");NarrativeStageDValidation.Parkour();StageDApplicationValidation.Run();StageDWorldValidation.Run();r.AppendLine("PASS: existing parkour, nine corrected slopes, two water crossings/ascent/exit, recoveries, outdoor boundaries and reset.");
    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();if(s.fountainGoal.position.y<16.5f||s.fountainGoal.position.y>17.5f||!s.fountainGoal.name.Contains("Split Spire"))throw new Exception("Second-highest individual spire marker incorrect");r.AppendLine("PASS: provisional fountain on Short Split Spire (16.5m top), below Tall Spire22.5, above Stone Gate16; existing Broken Mesa reward remains separate.");
    var water=UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None);foreach(var source in water.OrderBy(p=>Vector3.Distance(p.transform.position,s.fountainGoal.position)).Take(3))r.AppendLine("Nearby existing water: "+source.name+" "+source.transform.position);
    var terrain=GameObject.Find("Valley floor and continuous cliff rim - 116 x 116 m mesh").GetComponent<Collider>();float previous=float.PositiveInfinity;foreach(float z in new[]{-24f,-10f,0f,8f}){if(!terrain.Raycast(new Ray(new Vector3(0,8,z),Vector3.down),out var hit,20))throw new Exception("Missing descending exploration floor");if(hit.point.y>previous+.1f)throw new Exception("Walk-out rises instead of descending");previous=hit.point.y;r.AppendLine("Descent floor z="+z+" y="+hit.point.y);}
    var safe=UnityEngine.Object.FindObjectsByType<SafeWaterLanding>(FindObjectsSortMode.None).First(p=>p.source!=null&&p.source.name.StartsWith("Landing pond"));if(!safe.Protects(terrain,new Vector3(0,2.02f,-24),1.2f))throw new Exception("Raised pond lost safe landing protection");if(s.player.GetComponent<PlayerFallDamage>().enableFallDamage||s.player.enableIceSliding)throw new Exception("Fall damage or sliding enabled");
    var filters=UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None);r.AppendLine("COST: active triangles="+filters.Where(f=>f.sharedMesh!=null).Sum(f=>(long)f.sharedMesh.triangles.Length/3)+", colliders="+UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Length+", lights="+UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Length+". Counts, not live FPS.");
    Core03Validation.RunAll();PrimaryGameplayValidation.RunAll();PortableWater01Validation.Run();IceLifecycle02Validation.Run();Sensory02Validation.Run();Narrative01Validation.Run();Landmark01Validation.Run();ClimbSafetyValidation.RunComparableCases();r.AppendLine("PASS: core input/gradual freezing, crouch/jump/depth, portable quantities, melting, sensory feedback, rescue, Broken Mesa and comparable climb safety. Historical strict Rock15 and obsolete extended freezing fixture remain separately documented baseline failures.");
    File.WriteAllText(Onboarding03Builder.Output+"/validation.txt",r.ToString());
   }catch(Exception e){File.WriteAllText(Onboarding03Builder.Output+"/validation.txt",r+"FAIL: "+e);throw;}
  }
 }
}
