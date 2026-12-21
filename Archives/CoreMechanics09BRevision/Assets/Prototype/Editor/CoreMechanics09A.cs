using System;using System.IO;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor {
 public static class CoreMechanics09A {
 public const string O="Builds/CoreMechanics09A";
 [MenuItem("Aquarius/Core09A/Select target-directed bending")]
 public static void Select(){
 var player=UnityEngine.Object.FindFirstObjectByType<StreamManipulator>();if(player==null){Debug.LogWarning("Open Valley01 first; no waterbending player was found.");return;}
 var c=player.GetComponent<TargetDirectedBending>();if(c==null)c=Undo.AddComponent<TargetDirectedBending>(player.gameObject);Undo.RecordObject(c,"Enable target-directed bending");c.bending=player;c.look=player.GetComponent<FirstPersonLook>();c.enabled=true;EditorUtility.SetDirty(c);
 var storage=player.portableWater;if(storage!=null){Undo.RecordObject(storage,"Bank portable water storage");storage.bankedForNow=true;EditorUtility.SetDirty(storage);var story=player.GetComponent<CavernRescueOnboarding>();if(story!=null&&story.gourdPickup!=null){Undo.RecordObject(story.gourdPickup.gameObject,"Bank gourd pickup");story.gourdPickup.gameObject.SetActive(false);}}
 if(!Application.isPlaying)EditorSceneManager.MarkSceneDirty(player.gameObject.scene);Selection.activeGameObject=c.gameObject;EditorGUIUtility.PingObject(c);Debug.Log("Target-directed bending is enabled: RMB toggles water, LMB selects a Withered, F freezes/melts, E interacts/shoves; gourd is banked.",c);
 }
 public static void CompleteValidation(){CoreMechanics09AValidation.Run();CoreMechanics09APlaySmoke.Start();}
 public static void Apply(){
 Directory.CreateDirectory(O);CoreMechanics08BValidation.Run();File.Copy(CoreMechanics08B.O+"/validation.txt",O+"/baseline-validation.txt",true);
 var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var c=s.player.gameObject.AddComponent<TargetDirectedBending>();c.bending=s.bending;c.look=s.look;
 var research=s.bending.water.GetComponent<WaterResearchComparison>();research.variant=WaterResearchComparison.Variant.B_Continuous;
 File.WriteAllLines(O+"/changed.txt",new[]{unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(s.player.gameObject).targetObjectId).ToString(),unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(research).targetObjectId).ToString()});
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);CoreMechanics09AValidation.Run();}
 }
}
