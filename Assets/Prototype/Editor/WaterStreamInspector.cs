using UnityEditor;
using UnityEngine;
namespace Aquarius.Prototype.Editor
{
    [CustomEditor(typeof(WaterStream))]
    public sealed class WaterStreamInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject,"m_Script","frozenWaterLifetime","iceMeltingDuration","tutorialFrozenWaterLifetime","tutorialIceMeltingDuration");
            EditorGUILayout.Space();EditorGUILayout.LabelField("Ice lifecycle durations (seconds)",EditorStyles.boldLabel);
            PhasePair("Outdoor", "frozenWaterLifetime", "iceMeltingDuration");
            PhasePair("Tutorial", "tutorialFrozenWaterLifetime", "tutorialIceMeltingDuration");
            EditorGUILayout.HelpBox("Stable ice keeps its original geometry. Melting contracts the same mesh/collider in bounded stages. These settings apply when a new structure freezes; total lifetime is stable + melting.",MessageType.Info);
            serializedObject.ApplyModifiedProperties();
        }
        void PhasePair(string label,string totalName,string meltName)
        {
            var total=serializedObject.FindProperty(totalName);var melt=serializedObject.FindProperty(meltName);
            float duration=Mathf.Min(total.floatValue,Mathf.Max(.1f,melt.floatValue));float stable=Mathf.Max(0,total.floatValue-duration);
            EditorGUILayout.LabelField(label+" ice - total "+total.floatValue.ToString("0.##")+" s");EditorGUI.BeginChangeCheck();
            stable=Mathf.Max(0,EditorGUILayout.FloatField(label+" Stable Duration",stable));duration=Mathf.Max(.1f,EditorGUILayout.FloatField(label+" Melting Duration",duration));
            if(EditorGUI.EndChangeCheck()){melt.floatValue=duration;total.floatValue=stable+duration;}
        }
    }
}
