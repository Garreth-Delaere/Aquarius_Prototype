using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class CoreMechanics10A {
  public const string O="Builds/CoreMechanics10A";
  public static void Select(){UnifiedWaterControls.Select();var b=Object.FindFirstObjectByType<StreamManipulator>();if(b==null)return;Undo.RecordObject(b,"Restore bottom-right neutral water position");b.useHeldWaterOffset=true;var p=b.GetComponent<WaterAimReticle>();if(p==null)p=Undo.AddComponent<WaterAimReticle>(b.gameObject);Undo.RecordObject(p,"Wire projected aim sphere");p.bending=b;p.look=b.GetComponent<FirstPersonLook>();p.enabled=true;if(p.material==null)p.material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/ProjectedAimSphere.mat");EditorUtility.SetDirty(p);EditorUtility.SetDirty(b);if(!Application.isPlaying)EditorSceneManager.MarkSceneDirty(b.gameObject.scene);Selection.activeGameObject=b.gameObject;}
 }
}
