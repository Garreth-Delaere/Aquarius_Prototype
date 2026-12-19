using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor {
 public static class CoreMechanics08A {
 public const string O="Builds/CoreMechanics08A";
 public static void Apply(){Directory.CreateDirectory(O);var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var tuning=s.bending.water.GetComponent<WaterDropletRenderer>().impactTuning;
 tuning.minimumIncomingSpeed=1;tuning.damageMomentumThreshold=48;tuning.launchMomentumThreshold=160;tuning.accumulationDecayRate=12;tuning.incomingRearmTime=.08f;tuning.incomingRedirectAngle=55;tuning.fullResponseQuantity=24;tuning.initialRecoilStrength=.12f;tuning.environmentalImpactMultiplier=2;EditorUtility.SetDirty(tuning);AssetDatabase.SaveAssets();
 var ids=new System.Collections.Generic.List<string>();foreach(var p in UnityEngine.Object.FindObjectsByType<WaterResponsiveProp>(FindObjectsSortMode.None)){var body=p.GetComponent<Rigidbody>();p.impactTuning=tuning;p.impactResistance=body.mass<1?.6f:body.mass<3?1:1.5f;p.maximumSpeed=body.mass<1?13:body.mass<3?11:9;p.launchLift=body.mass<1?2.5f:body.mass<3?1.7f:1.8f;EditorUtility.SetDirty(p);ids.Add(unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(p).targetObjectId).ToString());}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);File.WriteAllLines(O+"/changed.txt",ids);File.WriteAllText(O+"/tuning-path.txt",AssetDatabase.GetAssetPath(tuning));CoreMechanics08AValidation.Run();}
 public static void Final(){CoreMechanics08AValidation.Run();CoreMechanics08APlaySmoke.Start();}
 }
}
