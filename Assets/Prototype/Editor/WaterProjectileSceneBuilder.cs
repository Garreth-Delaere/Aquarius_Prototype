using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Collections.Generic;
namespace Aquarius.Prototype.Editor
{
    public static class WaterProjectileSceneBuilder
    {
        public const string RootName = "Iteration 04 - Optional water ball practice";
        [Serializable] public class Patch { public List<string> ids = new List<string>();public string root; }
        static string Id(UnityEngine.Object o)=>GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString();
        public static void BuildAndExport()
        {
            var scene=EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
            var tutorial=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();
            foreach(var existing in scene.GetRootGameObjects())if(existing.name==RootName)throw new InvalidOperationException("Practice group already exists; do not overwrite user edits.");
            var water=tutorial.bending.water;
            var launcher=water.GetComponent<WaterProjectileSystem>();if(launcher==null)launcher=water.gameObject.AddComponent<WaterProjectileSystem>();launcher.Bind(water);
            var root=new GameObject(RootName);root.transform.position=tutorial.tutorialSpace.position;
            Vector3 station=tutorial.tutorialSpace.TransformPoint(new Vector3(0,4.4f,10));
            Physics.SyncTransforms();
            Vector3 position=default;bool found=false;
            foreach(var local in new[]{new Vector3(-6,4,9.5f),new Vector3(-6,4,12),new Vector3(-8,4,11),new Vector3(-5,4,14)})
            {
                var candidate=tutorial.tutorialSpace.TransformPoint(local);
                if(Physics.CheckSphere(candidate,.9f,~0,QueryTriggerInteraction.Ignore)||Physics.Linecast(station,candidate,~0,QueryTriggerInteraction.Ignore))continue;
                position=candidate;found=true;break;
            }
            if(!found)throw new InvalidOperationException("No clear optional target position; preserve existing layout.");
            var board=GameObject.CreatePrimitive(PrimitiveType.Cube);board.name="Optional water practice target";board.transform.SetParent(root.transform,false);
            board.transform.SetPositionAndRotation(position,Quaternion.LookRotation(position-station));board.transform.localScale=new Vector3(1.2f,1.2f,.3f);
            board.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/CourseRock.mat");
            var face=GameObject.CreatePrimitive(PrimitiveType.Cube);face.name="Water target face - flashes green";face.transform.SetParent(board.transform,false);face.transform.localPosition=new Vector3(0,0,-.55f);face.transform.localScale=new Vector3(.72f,.72f,.1f);UnityEngine.Object.DestroyImmediate(face.GetComponent<Collider>());
            face.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/CourseWater.mat");
            var target=board.AddComponent<WaterPracticeTarget>();target.face=face.GetComponent<Renderer>();target.projectiles=launcher;tutorial.projectilePracticeTarget=target;
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            var patch=new Patch{root=Id(root.transform)};
            foreach(var t in root.GetComponentsInChildren<Transform>(true)){patch.ids.Add(Id(t.gameObject));foreach(var c in t.GetComponents<Component>())patch.ids.Add(Id(c));}
            foreach(var o in new UnityEngine.Object[]{water.gameObject,launcher,tutorial})patch.ids.Add(Id(o));
            File.WriteAllText("projectile04-patch.json",JsonUtility.ToJson(patch,true));
            Debug.Log("Optional target placed at "+position+"; existing room/exit geometry unchanged.");
        }
        [MenuItem("Aquarius/Iteration 04/Open Water Ball Practice")]
        public static void Open()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
            foreach(var root in scene.GetRootGameObjects())if(root.name==RootName){Selection.activeGameObject=root;if(SceneView.lastActiveSceneView!=null)SceneView.lastActiveSceneView.FrameSelected();return;}
            Debug.LogWarning("Saved practice target not found. No automatic layout changes were made.");
        }
    }
}
