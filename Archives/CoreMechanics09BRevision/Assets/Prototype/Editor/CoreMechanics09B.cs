using System;using System.IO;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor {
 public static class CoreMechanics09B {
 public const string O="Builds/CoreMechanics09B";
 [MenuItem("Aquarius/Core09B/Enable or select horizontal bending")]
 public static void Select(){CoreMechanics09A.Select();var b=UnityEngine.Object.FindFirstObjectByType<StreamManipulator>();if(b==null)return;var c=b.GetComponent<HorizontalWaterControl>();if(c==null)c=Undo.AddComponent<HorizontalWaterControl>(b.gameObject);Undo.RecordObject(c,"Enable horizontal water controls");c.bending=b;c.enabled=true;EditorUtility.SetDirty(c);if(!Application.isPlaying)EditorSceneManager.MarkSceneDirty(b.gameObject.scene);Selection.activeGameObject=b.gameObject;EditorGUIUtility.PingObject(c);Debug.Log("09B enabled: mouse Y pushes/pulls; scroll raises/lowers; target tracking has camera priority.",c);}
 public static void CompleteValidation(){CoreMechanics09BValidation.Run();CoreMechanics09BValidation.Evidence();CoreMechanics09BPlaySmoke.Start();}
 public static void Apply(){Directory.CreateDirectory(O);CoreMechanics09AValidation.Run();File.Copy(CoreMechanics09A.O+"/validation.txt",O+"/baseline-validation.txt",true);var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Select();var c=UnityEngine.Object.FindFirstObjectByType<HorizontalWaterControl>();File.WriteAllText(O+"/changed.txt",unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(c.gameObject).targetObjectId).ToString());EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);CoreMechanics09BValidation.Run();}
 }
}
