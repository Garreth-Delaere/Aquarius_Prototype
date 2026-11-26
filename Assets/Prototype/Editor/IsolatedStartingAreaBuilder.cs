using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aquarius.Prototype.Editor
{
    // Editor-only layout tool. Never rebuilds or replaces an existing starting area.
    public static class IsolatedStartingAreaBuilder
    {
        public const string ScenePath = "Assets/Scenes/PillarCourse.unity";
        public const string AreaName = "Onboarding 01 - Isolated starting area";
        [MenuItem("Aquarius/Iteration 01/Open Starting Area")]
        public static void Open()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            var area=FindArea(scene);
            if(area==null)area=Build(scene);
            Selection.activeGameObject=area;
            if(SceneView.lastActiveSceneView!=null)SceneView.lastActiveSceneView.FrameSelected();
        }
        public static bool IsTerrainRock(GameObject root) => root.name.StartsWith("Terrain extension - Rock ") || root.name.StartsWith("Rock Big") || root.name.StartsWith("Rock Loop");
        public static GameObject FindArea(Scene scene)
        {
            foreach(var root in scene.GetRootGameObjects())if(root.name==AreaName)return root;
            return null;
        }
        public static GameObject Build(Scene scene)
        {
            var existing=FindArea(scene);if(existing!=null)return existing;
            FirstPersonMotor player=null;WaterStream water=null;
            foreach(var root in scene.GetRootGameObjects())
            {
                if(player==null)player=root.GetComponentInChildren<FirstPersonMotor>();
                if(water==null)water=root.GetComponentInChildren<WaterStream>();
            }
            if(player==null||water==null)throw new InvalidOperationException("Starting area requires the existing player and water stream.");
            var controls=player.GetComponent<StreamManipulator>();if(controls==null)throw new InvalidOperationException("Missing existing bending controls.");
            var rock=Load("CourseRock");var grass=Load("M_Ground");var blue=Load("CourseWater");
            Bounds southernRock=default;bool found=false;
            foreach(var root in scene.GetRootGameObjects())
            {
                if(!IsTerrainRock(root))continue;
                foreach(var renderer in root.GetComponentsInChildren<Renderer>())
                    if(!found||renderer.bounds.min.z<southernRock.min.z){southernRock=renderer.bounds;found=true;}
            }
            if(!found)throw new InvalidOperationException("No terrain rock found for separated starting placement.");
            var area=new GameObject(AreaName);SceneManager.MoveGameObjectToScene(area,scene);
            float height=Mathf.Clamp(southernRock.max.y,6,12);
            area.transform.position=new Vector3(southernRock.center.x,height,southernRock.min.z-9);
            Box(area.transform,"Rock foundation",new Vector3(0,-height*0.5f-0.15f,0),new Vector3(14,height-0.3f,12),rock);
            Box(area.transform,"Practice floor - 14 x 12 m",new Vector3(0,-0.15f,0),new Vector3(14,0.3f,12),grass);
            var boundaries=new GameObject("Rock shelter boundaries").transform;boundaries.SetParent(area.transform,false);
            Box(boundaries,"West shelter wall",new Vector3(-7.2f,1.6f,0),new Vector3(0.8f,3.2f,12.8f),rock);
            Box(boundaries,"East shelter wall",new Vector3(7.2f,1.6f,0),new Vector3(0.8f,3.2f,12.8f),rock);
            Box(boundaries,"Back shelter wall",new Vector3(0,1.6f,-6.2f),new Vector3(14.8f,3.2f,0.8f),rock);
            Box(boundaries,"Front wall west",new Vector3(-4.7f,1.6f,6.2f),new Vector3(5.4f,3.2f,0.8f),rock);
            Box(boundaries,"Front wall east",new Vector3(4.7f,1.6f,6.2f),new Vector3(5.4f,3.2f,0.8f),rock);
            Box(area.transform,"Future exit ledge - 2.2 m above practice floor",new Vector3(0,1.1f,6.5f),new Vector3(4,2.2f,1.4f),rock);
            var supply=new GameObject("Starting puddle - endless water");supply.transform.SetParent(area.transform,false);supply.transform.localPosition=new Vector3(-2.5f,0.035f,0);
            var source=supply.AddComponent<WaterSource>();source.limitDraws=false;source.ellipticalSurface=true;source.surfaceSize=new Vector2(3,2);
            var surface=GameObject.CreatePrimitive(PrimitiveType.Cylinder);surface.name="Starting puddle surface";surface.transform.SetParent(supply.transform,false);surface.transform.localPosition=Vector3.down*0.02f;surface.transform.localScale=new Vector3(3,0.02f,2);UnityEngine.Object.DestroyImmediate(surface.GetComponent<Collider>());
            source.waterSurfaceRenderer=surface.GetComponent<Renderer>();source.waterSurfaceRenderer.sharedMaterial=blue;source.ResetDraws();
            var spawn=new GameObject("Spawn marker - player reset position").transform;spawn.SetParent(area.transform,false);spawn.localPosition=new Vector3(0,0.08f,-3.8f);
            Vector3 direction=supply.transform.position-spawn.position;direction.y=0;spawn.rotation=Quaternion.LookRotation(direction,Vector3.up);
            player.transform.SetPositionAndRotation(spawn.position,spawn.rotation);
            var supplies=new List<WaterSource>();
            if(controls.source!=null&&controls.source!=source)supplies.Add(controls.source);
            foreach(var old in controls.additionalSources)if(old!=null&&old!=source&&!supplies.Contains(old))supplies.Add(old);
            controls.source=source;controls.additionalSources=supplies.ToArray();
            var practice=new GameObject("Future onboarding expansion anchor").transform;practice.SetParent(area.transform,false);practice.localPosition=new Vector3(0,0,2);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            return area;
        }
        static Material Load(string name)
        {
            var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/"+name+".mat");
            if(material==null)throw new InvalidOperationException("Missing existing material "+name);
            return material;
        }
        static void Box(Transform parent,string name,Vector3 position,Vector3 scale,Material material)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=material;
        }
    }
}
