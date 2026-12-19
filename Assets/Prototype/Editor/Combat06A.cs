using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
namespace Aquarius.Prototype.Editor {
 public static class Combat06A {
 public const string O="Builds/Combat06A",Folder="Assets/Prototype/Combat06A";
 public static void Before(){Directory.CreateDirectory(O);File.WriteAllText(O+"/before-descent.txt","");
 var s=Terrain04C.Arena();Terrain03C.Box("Temporary six-metre shelf",new Vector3(7000,35.5f,7000),new Vector3(6,1,6));Terrain03C.Pose(s,new Vector3(7009,30.03f,7000),new Vector3(7000,37,7000));for(int i=0;i<20;i++)s.player.SimulateMovement(Vector2.zero,false,1f/60);var g=Terrain03C.Actor(s,new Vector3(7000,36.03f,7000));for(int k=0;k<720;k++)g.Simulate(1f/60);File.AppendAllText(O+"/before-descent.txt","Six-metre shelf: enemy="+g.transform.position+" player="+s.player.transform.position+" waiting="+g.WaitingForReachableTarget+" active="+g.Active+" recoveries="+g.RecoveryAttempts+"\n");
 var real=Terrain03C.Setup();var e=real.player.GetComponent<CombatSurvival>().encounter;e.GetType().GetProperty("HasBegun").SetValue(e,true);e.GetType().GetProperty("Running").SetValue(e,true);e.GetType().GetProperty("Stage").SetValue(e,WitheredEncounter.EncounterStage.Pursuit);Terrain03C.Pose(real,new Vector3(18,31.43f,103),new Vector3(30,38,99.5f));for(int i=0;i<20;i++)real.player.SimulateMovement(Vector2.zero,false,1f/60);
 g=e.population.First(x=>x.meleeVariant==FireGhoul.MeleeVariant.Standard);g.gameObject.SetActive(true);g.PlaceWaiting(new Vector3(30,37.53f,99.5f),Quaternion.identity);g.activationArea=e.playableArea;g.GetType().GetProperty("Active").SetValue(g,true);for(int k=0;k<720;k++)g.Simulate(1f/60);File.AppendAllText(O+"/before-descent.txt","Authored western shoulder: enemy="+g.transform.position+" player="+real.player.transform.position+" waiting="+g.WaitingForReachableTarget+" active="+g.Active+" recoveries="+g.RecoveryAttempts+"\n");
 }
 public static void Apply(){
 Directory.CreateDirectory(O);UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;
 if(AssetDatabase.LoadAssetAtPath<WaterImpactTuning>(Folder+"/Water impact tuning.asset")!=null)throw new Exception("Already authored; preserve human edits.");
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","Combat06A");
 var tuning=ScriptableObject.CreateInstance<WaterImpactTuning>();AssetDatabase.CreateAsset(tuning,Folder+"/Water impact tuning.asset");var changed=new System.Collections.Generic.List<string>();
 void Track(UnityEngine.Object o){EditorUtility.SetDirty(o);changed.Add(unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId).ToString());}
 int seed=0;foreach(var g in e.population){if(g.meleeVariant!=FireGhoul.MeleeVariant.Standard)continue;g.impactTuning=tuning;var movement=g.GetComponent<WitheredLocomotion>();if(movement==null)movement=g.gameObject.AddComponent<WitheredLocomotion>();movement.enemy=g;movement.personalitySeed=++seed;g.locomotion=movement;Track(g);Track(g.gameObject);}
 var renderer=s.bending.water.GetComponent<WaterDropletRenderer>();renderer.impactTuning=tuning;Track(renderer);
 e.remains.fragmentRange=6;e.remains.fragmentArcHeight=1.7f;e.remains.fragmentFlightDuration=1.05f;e.remains.splinterCount=8;e.remains.lateralScatter=1.2f;Track(e.remains);
 e.soundscape.nearDistance=1.5f;e.soundscape.farDistance=42;e.soundscape.ambientInterval=.65f;Track(e.soundscape);
 UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());UnityEditor.SceneManagement.EditorSceneManager.SaveScene(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());AssetDatabase.SaveAssets();File.WriteAllLines(O+"/changed.txt",changed.Distinct());
 File.WriteAllText(O+"/authoring.txt","Standards configured="+seed+" base speed="+e.population.First(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard).speed+"; pursuit multiplier1.16. Existing health/damage/launch, region budgets, active/corpse/voice caps unchanged. No terrain assets changed.\n");
 }

 public static void Capture(){
 Directory.CreateDirectory(O+"/descent-frames");var s=Terrain03C.Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;e.GetType().GetProperty("HasBegun").SetValue(e,true);e.GetType().GetProperty("Running").SetValue(e,true);e.GetType().GetProperty("Stage").SetValue(e,WitheredEncounter.EncounterStage.Pursuit);
 Terrain03C.Pose(s,new Vector3(18,31.43f,103),new Vector3(26,35.5f,102));for(int i=0;i<20;i++)s.player.SimulateMovement(Vector2.zero,false,1f/60);
 var g=e.population.First(x=>x.meleeVariant==FireGhoul.MeleeVariant.Standard);g.gameObject.SetActive(true);g.PlaceWaiting(new Vector3(30,37.53f,99.5f),Quaternion.identity);g.activationArea=e.playableArea;g.GetType().GetProperty("Active").SetValue(g,true);e.atmosphere.Apply(1);
 var cam=new GameObject("Temporary scripted combat evidence camera").AddComponent<Camera>();cam.fieldOfView=65;cam.farClipPlane=400;cam.transform.position=new Vector3(19,40.5f,95);cam.transform.LookAt(g.transform.position+Vector3.up);
 for(int frame=0;frame<84;frame++){for(int k=0;k<5;k++){g.Simulate(1f/60);g.appearance.Animate(1f/60);}cam.transform.LookAt(g.transform.position+Vector3.up);Narrative01Evidence.Capture(cam,O+"/descent-frames/frame"+frame.ToString("D3")+".png");}UnityEngine.Object.DestroyImmediate(cam.gameObject);
 foreach(float speed in new[]{2.5f,6f,10f}){s=Terrain03C.Setup();e=s.player.GetComponent<CombatSurvival>().encounter;e.GetType().GetProperty("HasBegun").SetValue(e,true);e.GetType().GetProperty("Running").SetValue(e,true);e.GetType().GetProperty("Stage").SetValue(e,WitheredEncounter.EncounterStage.Pursuit);g=e.population.First(x=>x.meleeVariant==FireGhoul.MeleeVariant.Standard);g.gameObject.SetActive(true);var at=new Vector3(16,7.23f,12);g.PlaceWaiting(at,Quaternion.identity);g.activationArea=e.playableArea;g.GetType().GetProperty("Active").SetValue(g,true);e.atmosphere.Apply(1);Terrain04C.Motion(s,g,Vector3.right*speed,.035f);g.appearance.Animate(1f/60);
 cam=new GameObject("Temporary night impact evidence").AddComponent<Camera>();cam.fieldOfView=60;cam.transform.position=at+new Vector3(0,1.8f,-4);cam.transform.LookAt(at+Vector3.up);foreach(var ps in s.player.GetComponent<WaterGameFeel>().GetComponentsInChildren<ParticleSystem>())ps.Simulate(.025f,false,false);Narrative01Evidence.Capture(cam,O+"/impact-"+g.LastImpactTier+"-night.png");UnityEngine.Object.DestroyImmediate(cam.gameObject);}
 s=Terrain03C.Setup();e=s.player.GetComponent<CombatSurvival>().encounter;e.atmosphere.Apply(.65f);var w=s.bending.water;var origin=new Vector3(17,32.6f,101);w.ResetWater();w.AddControlledWater(160,origin);var drops=(System.Collections.Generic.List<WaterStream.Droplet>)w.Droplets;for(int n=0;n<drops.Count;n++){var d=drops[n];float t=n/(float)(drops.Count-1);d.position=origin+new Vector3(-Mathf.Sin(t*4)*1.3f,-t*.6f,-t*3)+new Vector3(Mathf.Sin(n*2.4f),Mathf.Cos(n*2.4f),0)*.09f;d.velocity=Vector3.right*10;drops[n]=d;}w.GetComponent<WaterDropletRenderer>().Show(w);
 cam=new GameObject("Temporary water mass evidence").AddComponent<Camera>();cam.fieldOfView=65;cam.transform.position=origin+new Vector3(3,.7f,-2.5f);cam.transform.LookAt(origin+new Vector3(-.2f,-.2f,-.7f));Narrative01Evidence.Capture(cam,O+"/leading-water-mass.png");UnityEngine.Object.DestroyImmediate(cam.gameObject);
 File.WriteAllText(O+"/evidence.txt","Native scene rendering and 60Hz enemy simulation sampled at12fps. Arranged observer camera tracking the actual western-shoulder descent; no human input. Water shape and hit velocities are arranged fixtures. These demonstrate the implementation, not human combat usability. Temporary evidence scene not saved.\n");
 }
 public static void Performance(){
 var s=Terrain03C.Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;e.GetType().GetProperty("HasBegun").SetValue(e,true);e.GetType().GetProperty("Running").SetValue(e,true);e.GetType().GetProperty("Stage").SetValue(e,WitheredEncounter.EncounterStage.Pursuit);Terrain03C.Pose(s,new Vector3(7,.05f,-26),Vector3.zero);e.journey.BeginJourney();Terrain03C.Pose(s,new Vector3(18,31.43f,103),new Vector3(30,38,103));
 for(int k=0;k<1800;k++){e.Simulate(1f/60);foreach(var g in e.population)if(g.gameObject.activeSelf&&g.Arriving)g.Simulate(1f/60);}
 var sw=System.Diagnostics.Stopwatch.StartNew();for(int k=0;k<300;k++){e.Simulate(1f/60);foreach(var g in e.population)if(g.gameObject.activeSelf&&!g.Defeated){g.Simulate(1f/60);g.appearance.Animate(1f/60);}e.soundscape.Simulate(1f/60);e.remains.Simulate(1f/60);}sw.Stop();
 File.WriteAllText(O+"/performance.txt","Native editor CPU: 300 arranged group-combat ticks="+sw.Elapsed.TotalMilliseconds+" ms ("+sw.Elapsed.TotalMilliseconds/300+" ms/tick); active="+e.ActiveCount+"/"+e.maximumActive+". Includes movement, bounded descent probes, presentation, scheduling and audio updates; no camera rendering. This is not a GPU/frame-rate benchmark. Maximum bodies16, voices8, flying corpses4, static corpses24, cosmetic water spray64; existing feedback particles256.\n");
 }
 public static void EvidenceAndPerformance(){Capture();Performance();}

 public static void PolishEvidence(){var tuning=AssetDatabase.LoadAssetAtPath<WaterImpactTuning>(Folder+"/Water impact tuning.asset");tuning.solidColor=new Color(1.7f,1.05f,.26f);tuning.powerfulColor=new Color(1.35f,.8f,2);EditorUtility.SetDirty(tuning);AssetDatabase.SaveAssets();Capture();}

 }
}
