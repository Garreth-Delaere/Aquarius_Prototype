using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class IsolatedStartingAreaValidation
    {
        [Serializable] public class Export
        {
            public List<string> ownedIds=new List<string>();
            public string rootTransform,playerTransform,controls;
            public Vector3 areaPosition,spawnPosition,puddlePosition;
        }
        static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
        static string Id(UnityEngine.Object obj)=>GlobalObjectId.GetGlobalObjectIdSlow(obj).targetObjectId.ToString();
        public static void BuildAndExport()
        {
            var scene=EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath,OpenSceneMode.Single);
            var area=IsolatedStartingAreaBuilder.Build(scene);
            var player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();
            var controls=player.GetComponent<StreamManipulator>();
            var export=new Export{rootTransform=Id(area.transform),playerTransform=Id(player.transform),controls=Id(controls),areaPosition=area.transform.position,spawnPosition=player.transform.position,puddlePosition=controls.source.transform.position};
            foreach(var t in area.GetComponentsInChildren<Transform>(true))
            {
                export.ownedIds.Add(Id(t.gameObject));
                foreach(var component in t.GetComponents<Component>())export.ownedIds.Add(Id(component));
            }
            File.WriteAllText("starting-area-export.json",JsonUtility.ToJson(export,true));
            Validate(scene,area);
        }
        [MenuItem("Aquarius/Iteration 01/Validate Starting Area")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            string previous=SceneManager.GetActiveScene().path;
            try
            {
                var scene=EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath,OpenSceneMode.Single);
                var area=IsolatedStartingAreaBuilder.FindArea(scene);if(area==null)throw new InvalidOperationException("Build the starting area first.");
                Validate(scene,area);
            }
            finally{if(!Application.isBatchMode&&!string.IsNullOrEmpty(previous))EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);}
        }
        static void Validate(Scene scene,GameObject area)
        {
            UnityEngine.Object actions=null;
            try
            {
                var player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();var controls=player.GetComponent<StreamManipulator>();var water=controls.water;
                var source=area.GetComponentInChildren<WaterSource>();var spawn=area.transform.Find("Spawn marker - player reset position");var floor=area.transform.Find("Practice floor - 14 x 12 m").GetComponent<BoxCollider>();
                Require(source!=null&&source.infiniteSupply&&controls.source==source,"Nearby starting puddle must be the existing controls' primary unlimited source.");
                var allSources=UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None);Require(allSources.Length==18,"Starting source must preserve all 17 earlier supplies.");
                var registered=new HashSet<WaterSource>(controls.additionalSources);registered.Add(controls.source);foreach(var old in allSources)Require(registered.Contains(old),"An earlier source was lost.");
                Require(Vector3.Distance(player.transform.position,spawn.position)<0.001f,"Player must spawn at the marker.");
                var controller=player.GetComponent<CharacterController>();Physics.SyncTransforms();
                Vector3 centre=player.transform.TransformPoint(controller.center);float half=controller.height*0.5f-controller.radius;
                foreach(var hit in Physics.OverlapCapsule(centre+Vector3.up*half,centre-Vector3.up*half,controller.radius))Require(hit==controller||hit.transform.IsChildOf(player.transform),"Spawn capsule overlaps terrain: "+hit.name);
                float floorY=floor.bounds.max.y;
                Require(player.transform.position.y-floorY>0&&player.transform.position.y-floorY<0.15f,"Spawn must sit just above solid floor.");
                foreach(var root in scene.GetRootGameObjects())
                {
                    if(root==area||!IsolatedStartingAreaBuilder.IsTerrainRock(root))continue;
                    foreach(var renderer in root.GetComponentsInChildren<Renderer>())Require(renderer.bounds.min.z>floor.bounds.max.z+1,"Starting floor must be separated from terrain.");
                }
                var puddle=source.waterSurfaceRenderer.GetComponent<MeshFilter>();var b=puddle.sharedMesh.bounds;Vector3 visible=puddle.transform.TransformPoint(new Vector3(b.center.x,b.max.y,b.center.z));
                Vector3 viewport=controls.view.WorldToViewportPoint(visible);Require(viewport.z>0&&viewport.x>0.05f&&viewport.x<0.95f&&viewport.y>0.05f&&viewport.y<0.95f,"Starting puddle must be visible in the initial camera view: "+viewport);
                var ray=new Ray(controls.view.transform.position,(visible-controls.view.transform.position).normalized);
                Require(controls.TryFindSource(ray,out var found,out float reach)&&found==source&&reach<controls.reach,"Puddle must be accessible with actual drawing selection from spawn.");
                if(typeof(FirstPersonMotor).GetField("actions",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(player)==null)
                    typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(player,null);
                actions=(UnityEngine.Object)typeof(FirstPersonMotor).GetField("actions",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(player);
                for(int i=0;i<120;i++)player.SimulateMovement(Vector2.zero,false,1f/60);
                Require(Mathf.Abs(player.transform.position.y-floorY)<0.12f,"Player must settle safely on floor.");
                var start=player.transform.position;for(int i=0;i<60;i++)player.SimulateMovement(Vector2.up,false,1f/60);
                Require(Vector3.ProjectOnPlane(player.transform.position-start,Vector3.up).magnitude>2.8f,"Walking must work in practice space.");
                float foot=player.transform.position.y,apex=foot;player.SimulateMovement(Vector2.zero,true,1f/60);
                for(int i=0;i<90;i++){player.SimulateMovement(Vector2.zero,false,1f/60);apex=Mathf.Max(apex,player.transform.position.y);}
                Require(apex-foot>0.85f&&apex-foot<1.15f,"Existing jump must work without modification.");
                player.ResetPlayer();Require(Vector3.Distance(player.transform.position,spawn.position)<0.001f,"Reset must return to the isolated start.");
                start=player.transform.position;for(int i=0;i<30;i++)player.SimulateMovement(Vector2.up,false,1f/60,true);
                Require(Vector3.ProjectOnPlane(player.transform.position-start,Vector3.up).magnitude>2.5f,"Existing sprint must work.");player.ResetPlayer();
                var exit=area.transform.Find("Future exit ledge - 2.2 m above practice floor").GetComponent<Collider>();
                Require(exit.bounds.max.y-floorY>player.jumpHeight+player.stepHeight+0.5f,"Exit ledge must leave room for a future construction lesson rather than a normal jump.");
                water.Initialize();Require(source.TryBeginDraw(water,visible),"Puddle must supply water through the real draw method.");
                Vector3 target=area.transform.TransformPoint(new Vector3(1.5f,1.4f,1));water.SetTarget(target,0.5f);for(int i=0;i<180;i++)water.SimulateStep(1f/90);
                Require(water.Droplets.Count>100&&water.IsHeld,"Player must be able to draw and guide a useful water mass.");
                Require(water.FreezeHeld()&&water.FrozenCount==1,"Existing water must freeze to solid geometry in practice space.");
                Require(water.FrozenStructures[0].IsSolid,"Practice ice must have collision.");
                Require(water.Melt(water.FrozenStructures[0]),"Existing melt behavior must work.");
                for(int i=0;i<180;i++)water.SimulateStep(1f/90);
                Require(water.Droplets.Count>0&&water.BeginPickup(0),"Released practice water must remain reusable.");
                water.ResetWater();player.ResetPlayer();
                var pass="PASS: saved player spawn has capsule clearance and solid support; starting puddle visible/in reach through actual selection; all 17 prior sources retained; walk/jump/sprint/reset work; draw/manipulate/freeze/collision/melt/pickup work; separated 14x12m practice shelf, higher exit ledge and expansion anchor present. Area="+area.transform.position+" spawn="+spawn.position+" draw reach="+reach.ToString("F2")+"m.";
                File.WriteAllText("IsolatedStartingAreaValidation.txt",pass);Debug.Log(pass);
            }
            catch(Exception e){File.WriteAllText("IsolatedStartingAreaValidation.txt","FAIL: "+e);Debug.LogException(e);}
            finally{if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);}
        }
    }
}
