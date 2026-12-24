using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class CoreMechanics10C {
 public const string O="Builds/CoreMechanics10C";
 [MenuItem("Aquarius/Core10C/Select water momentum")]
 public static void Select(){CoreMechanics10B.Select();var b=Object.FindFirstObjectByType<StreamManipulator>();if(b==null)return;var m=b.GetComponent<WaterMomentum>();if(m==null)m=Undo.AddComponent<WaterMomentum>(b.gameObject);Undo.RecordObject(m,"Enable physical water momentum");m.bending=b;m.movement=b.GetComponent<DirectedWaterMovement>();m.enabled=true;EditorUtility.SetDirty(m);if(!Application.isPlaying)EditorSceneManager.MarkSceneDirty(b.gameObject.scene);Selection.activeGameObject=b.gameObject;}
 public static void CompleteValidation(){ReturnToBasicsPhaseA3.Validate();}
 }
 [CustomEditor(typeof(WaterMomentum))] public sealed class WaterMomentumInspector:UnityEditor.Editor {
 public override void OnInspectorGUI(){DrawDefaultInspector();var m=(WaterMomentum)target;EditorGUILayout.Space();EditorGUILayout.LabelField("Live physical data — read only",EditorStyles.boldLabel);using(new EditorGUI.DisabledScope(true)){EditorGUILayout.Slider("Offensive intensity",m.CurrentOffensiveIntensity,0,1);EditorGUILayout.Slider("Available intensity",m.AvailableOffensiveIntensity,0,1);EditorGUILayout.Slider("Physical intensity",m.PhysicalIntensity,0,1);EditorGUILayout.FloatField("Moving water quantity",m.MovingQuantity);EditorGUILayout.Slider("Coherence",m.Coherence,0,1);EditorGUILayout.Vector3Field("Body velocity",m.BodyVelocity);EditorGUILayout.Vector3Field("Recent acceleration",m.RecentAcceleration);}}
 public override bool RequiresConstantRepaint()=>Application.isPlaying;
 }
}
