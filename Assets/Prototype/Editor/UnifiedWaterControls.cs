using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class UnifiedWaterControls {
  public const string O="Builds/CoreMechanics09BRevision";
  [MenuItem("Aquarius/Waterbending/Select unified controller")]
  public static void Select(){var b=Object.FindFirstObjectByType<StreamManipulator>();if(b==null){Debug.LogWarning("Open a gameplay scene first.");return;}
   var c=b.GetComponent<DirectedWaterMovement>();if(c==null)c=Undo.AddComponent<DirectedWaterMovement>(b.gameObject);Undo.RecordObject(c,"Enable directed water movement");c.bending=b;c.enabled=true;
   if(b.portableWater!=null){Undo.RecordObject(b.portableWater,"Keep gourd banked");b.portableWater.bankedForNow=true;var story=b.GetComponent<CavernRescueOnboarding>();if(story!=null&&story.gourdPickup!=null){Undo.RecordObject(story.gourdPickup.gameObject,"Keep gourd pickup banked");story.gourdPickup.gameObject.SetActive(false);}}
   Selection.activeGameObject=b.gameObject;EditorUtility.SetDirty(c);if(!Application.isPlaying)EditorSceneManager.MarkSceneDirty(b.gameObject.scene);
  }
  public static void CompleteValidation(){CoreMechanics10B.CompleteValidation();}
 }
}
