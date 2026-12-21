using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class WaterResearch01A
    {
        public const string O="Builds/WaterResearch01A";
        [MenuItem("Aquarius/Water Research01A/Select live comparison")]
        public static void Select(){var c=UnityEngine.Object.FindFirstObjectByType<WaterResearchComparison>();if(c!=null){Selection.activeGameObject=c.gameObject;EditorGUIUtility.PingObject(c);}}
        static void SetMode(WaterResearchComparison.Variant variant){var c=UnityEngine.Object.FindFirstObjectByType<WaterResearchComparison>();if(c==null)return;Undo.RecordObject(c,"Switch water research variant");c.variant=variant;EditorUtility.SetDirty(c);Selection.activeGameObject=c.gameObject;}
        [MenuItem("Aquarius/Water Research01A/Reference - current ribbon")]public static void Current()=>SetMode(WaterResearchComparison.Variant.CurrentRibbonReference);
        [MenuItem("Aquarius/Water Research01A/Reference - original droplets")]public static void Original()=>SetMode(WaterResearchComparison.Variant.OriginalDropletReference);
        [MenuItem("Aquarius/Water Research01A/A - droplets")]public static void A()=>SetMode(WaterResearchComparison.Variant.A_Droplets);
        [MenuItem("Aquarius/Water Research01A/B - continuous")]public static void B()=>SetMode(WaterResearchComparison.Variant.B_Continuous);
        [MenuItem("Aquarius/Water Research01A/C - hybrid")]public static void C()=>SetMode(WaterResearchComparison.Variant.C_Hybrid);
        public static void Apply(){
            Directory.CreateDirectory(O);var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var w=s.bending.water;
            var c=w.gameObject.AddComponent<WaterResearchComparison>();c.feedback=s.player.GetComponent<WaterGameFeel>();
            File.WriteAllText(O+"/changed.txt",unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(w.gameObject).targetObjectId).ToString());
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);InspectWillow();WaterResearch01AValidation.Run();
        }
        public static void InspectWillow(){
            const string folder="Assets/WaterResearchWillowInspection";Directory.CreateDirectory(folder);
            File.Copy("../WaterResearch01A/supplied/WillowTree.fbx",folder+"/WillowTree.fbx",true);AssetDatabase.ImportAsset(folder+"/WillowTree.fbx",ImportAssetOptions.ForceSynchronousImport);
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(folder+"/WillowTree.fbx");
            var meshes=asset.GetComponentsInChildren<MeshFilter>(true).Select(x=>x.sharedMesh).Where(x=>x!=null).Distinct().ToArray();
            var materials=asset.GetComponentsInChildren<Renderer>(true).SelectMany(x=>x.sharedMaterials).Where(x=>x!=null).Distinct().ToArray();
            long triangles=0;foreach(var m in meshes)for(int i=0;i<m.subMeshCount;i++)triangles+=(long)m.GetIndexCount(i)/3;
            File.WriteAllText(O+"/willow-inspection.txt","Isolated import only; no valley integration or tree change. Original model preserved under .checkpoints/WaterResearch01A/supplied/.\nMeshes="+meshes.Length+" vertices="+meshes.Sum(m=>m.vertexCount)+" triangles="+triangles+" renderers="+asset.GetComponentsInChildren<Renderer>(true).Length+"\n"+string.Join("\n",meshes.Select(m=>m.name+" UV0="+m.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0)+" submeshes="+m.subMeshCount))+"\nMaterials: "+string.Join(", ",materials.Select(m=>m.name+" shader="+m.shader.name+" texture="+(m.mainTexture!=null?m.mainTexture.name:"unresolved/none"))));
        }
    }
    [CustomEditor(typeof(WaterResearchComparison))]
    public sealed class WaterResearchComparisonInspector:UnityEditor.Editor
    {
        public override void OnInspectorGUI(){
            DrawDefaultInspector();EditorGUILayout.HelpBox("Development comparison: switch Variant live while holding the same water. A/B/C share dynamics and gameplay accounting. Original Droplet Reference restores the old droplet drawing with current approved08B physics. Current Ribbon Reference is the complete08B reference. No winner selected.",MessageType.Info);
        }
    }
}
