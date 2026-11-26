using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Aquarius.Prototype.Editor
{
    public static class EnvironmentalOnboardingBuilder
    {
        public const string RootName = "Onboarding 02 - Movement and transition";
        [MenuItem("Aquarius/Iteration 02/Open Environmental Onboarding")]
        public static void Open()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
            var tutorial = Find(scene);
            if (tutorial == null) { Debug.LogError("The saved scene has no Iteration 02 layout. Restore it from the iteration checkpoint before rebuilding."); return; }
            Selection.activeGameObject = tutorial;
            if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
        }
        public static GameObject Find(Scene scene)
        { foreach (var root in scene.GetRootGameObjects()) if (root.name == RootName) return root; return null; }
        public static GameObject Build(Scene scene)
        {
            if (Find(scene) != null) return Find(scene);
            var area = IsolatedStartingAreaBuilder.FindArea(scene);
            if (area == null) throw new InvalidOperationException("Iteration 01 area is required.");
            var player = UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();
            var controls = player.GetComponent<StreamManipulator>();
            var rock = AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/CourseRock.mat");
            var grass = AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/M_Ground.mat");
            var deck = AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/CourseDeck.mat");
            var root = new GameObject(RootName); root.transform.position = area.transform.position;
            var room = new GameObject("Room 1 - Movement").transform; room.SetParent(root.transform, false);
            Box(room,"Movement room floor",new Vector3(0,-0.15f,-19.7f),new Vector3(8,0.3f,26.6f),grass);
            Box(room,"West movement wall",new Vector3(-4.25f,2.5f,-19.5f),new Vector3(0.5f,5f,27.5f),rock);
            Box(room,"East movement wall",new Vector3(4.25f,2.5f,-19.5f),new Vector3(0.5f,5f,27.5f),rock);
            Box(room,"Movement back wall",new Vector3(0,1.8f,-33.1f),new Vector3(9,3.6f,0.5f),rock);
            Box(room,"Jump barrier - 0.6 m",new Vector3(0,0.3f,-18.2f),new Vector3(8,0.6f,0.65f),deck);
            Box(room,"Climb ledge - 1.55 m",new Vector3(0,0.775f,-10.7f),new Vector3(8,1.55f,3.6f),deck);
            Box(room,"Room 2 entry step",new Vector3(0,0.375f,-8),new Vector3(3,0.75f,1.8f),deck);
            Box(room,"Door threshold",new Vector3(0,-0.15f,-6.5f),new Vector3(3,0.3f,1.4f),grass);
            // Open the previous shelter's back wall without deleting its authored object.
            area.transform.Find("Rock shelter boundaries/Back shelter wall").gameObject.SetActive(false);
            Box(root.transform,"Room 2 entrance west",new Vector3(-4.6f,2.4f,-6.2f),new Vector3(5.8f,4.8f,0.8f),rock);
            Box(root.transform,"Room 2 entrance east",new Vector3(4.6f,2.4f,-6.2f),new Vector3(5.8f,4.8f,0.8f),rock);
            var exit = area.transform.Find("Future exit ledge - 2.2 m above practice floor");
            exit.localPosition = new Vector3(0,1.4f,6.5f); exit.localScale = new Vector3(4,2.8f,1.4f);
            exit.name = "Waterbending exit ledge - 2.8 m";
            Box(root.transform,"Room 2 exit terrace - 2.8 m",new Vector3(0,2.65f,10),new Vector3(4,0.3f,5.8f),deck);
            var outside = new GameObject("Outside transition - walking descent").transform; outside.SetParent(root.transform,false);
            float top = area.transform.position.y + 2.8f;
            float bottom = 0.25f;
            float run = 30f;
            var ramp = Box(outside,"Descent ramp to original grass",new Vector3(-2-run*0.5f,(top+bottom)*0.5f-area.transform.position.y-0.15f,10),
                new Vector3(Mathf.Sqrt(run*run+(top-bottom)*(top-bottom)),0.3f,3.5f),deck);
            ramp.transform.localRotation = Quaternion.Euler(0,0,Mathf.Atan2(top-bottom,run)*Mathf.Rad2Deg);
            // The ramp descends toward negative X. Two simple side rails prevent accidental early falls.
            foreach (float z in new[]{8.2f,11.8f})
            {
                var rail = Box(outside,"Descent side rail",new Vector3(-2-run*0.5f,(top+bottom)*0.5f-area.transform.position.y+0.35f,z),
                    new Vector3(Mathf.Sqrt(run*run+(top-bottom)*(top-bottom)),0.7f,0.16f),rock);
                rail.transform.localRotation = ramp.transform.localRotation;
            }
            var spawn = area.transform.Find("Spawn marker - player reset position");
            spawn.position = area.transform.TransformPoint(new Vector3(0,0.08f,-29.5f)); spawn.rotation = area.transform.rotation;
            player.transform.SetPositionAndRotation(spawn.position,spawn.rotation);
            if (player.GetComponent<PlayerLedgeClimb>() == null) player.gameObject.AddComponent<PlayerLedgeClimb>();
            player.GetComponent<FirstPersonLook>().showControlsOverlay = false;
            controls.showLegacyFeedback = false; controls.useCloseDepthSafety = true;
            var onboarding = root.AddComponent<EnvironmentalOnboarding>();
            onboarding.player = player; onboarding.bending = controls; onboarding.tutorialSpace = area.transform;
            onboarding.puddle = controls.source; onboarding.outsideMinimumY = 2.7f;
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            return root;
        }
        static GameObject Box(Transform parent,string name,Vector3 position,Vector3 scale,Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; go.transform.SetParent(parent,false);
            go.transform.localPosition = position; go.transform.localScale = scale; go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }
    }
}
