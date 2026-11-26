using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class WaterMagnetValidation
    {
        [MenuItem("Aquarius/Validate Magnetic Water Gathering")]
        public static void Run()
        {
            var previous=SceneManager.GetActiveScene();
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,Application.isBatchMode?NewSceneMode.Single:NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
            try
            {
                Vector3 origin=new Vector3(2000,0,2000);
                var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=origin-Vector3.up*0.5f;floor.transform.localScale=new Vector3(80,1,80);Physics.SyncTransforms();
                var water=new GameObject("Magnet water").AddComponent<WaterStream>();water.Initialize();water.wobbleAmplitude=0;water.magnetRadius=3f; // Fixed test fixture; preserve user tuning in the real scene.
                var drops=(List<WaterStream.Droplet>)water.Droplets;
                Add(drops,origin+Vector3.up*0.047f,1);Add(drops,origin+new Vector3(2.4f,0.047f,0),2);
                Require(water.BeginPickup(0)&&water.SelectedCount==24,"Initial pickup must leave the farther puddle unselected.");
                Vector3 before=drops[24].position;water.SimulateStep(1f/90);
                Require(water.SelectedCount==48&&drops.Count==48,"Magnet must recruit nearby loose water without creating droplets.");
                Require(Vector3.Distance(before,drops[24].position)<0.15f,"Gathering must not teleport recruited water.");
                water.SetTarget(origin+Vector3.up*2,0);Step(water,180);
                Require(Vector3.Distance(drops[24].position,water.SmoothedTarget)<0.8f,"Recruited droplets must flow toward held mass.");
                water.Release();Step(water,180);Require(water.SelectedCount==0&&drops.Count==48&&drops[24].grounded,"Release must stop gathering and let water settle.");

                water.ResetWater();Add(drops,origin+Vector3.up*0.047f,1);Add(drops,origin+new Vector3(1.2f,0.047f,0),2);
                var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=origin+new Vector3(0.65f,2,0);wall.transform.localScale=new Vector3(0.15f,4,5);Physics.SyncTransforms();
                Require(water.BeginPickup(0)&&water.SelectedCount==24,"Initial pickup must not capture water through a wall.");
                Step(water,30);Require(water.SelectedCount==24,"Magnet must not recruit through walls.");
                UnityEngine.Object.DestroyImmediate(wall);Physics.SyncTransforms();Step(water,12);Require(water.SelectedCount==48,"Removing obstruction must allow gathering.");
                Add(drops,origin+new Vector3(20,0.047f,0),3);Step(water,90);Require(water.SelectedCount==48&&drops.Count==72,"Distant puddles must stay independent.");
                Require(water.FreezeHeld()&&water.FrozenStructures[0].Snapshot.Count==48&&drops.Count==24,"Collected indices must freeze correctly and preserve distant water.");
                Require(water.Melt(water.FrozenStructures[0])&&drops.Count==72,"Melting must preserve the full collected water count.");

                water.ResetWater();water.magneticGathering=false;Add(drops,origin+Vector3.up*0.047f,1);Add(drops,origin+new Vector3(2.4f,0.047f,0),2);
                water.BeginPickup(0);Step(water,30);Require(water.SelectedCount==24,"Toggle off must retain original local-only pickup.");
                string pass="PASS: nearby grounded droplets recruited without teleport or new water, smooth convergence, release and settling, initial/magnetic wall blocking, removal of obstruction, distant-water isolation, collected freeze/melt counts and indices, gathering toggle.";
                File.WriteAllText("WaterMagnetValidation.txt",pass);Debug.Log(pass);
            }
            catch(Exception e){File.WriteAllText("WaterMagnetValidation.txt","FAIL: "+e);Debug.LogException(e);}
            finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);if(SceneManager.sceneCount>1)EditorSceneManager.CloseScene(scene,true);}
        }
        public static void RunAll(){Run();WaterSourceLimitValidation.Run();}
        static void Add(List<WaterStream.Droplet> drops,Vector3 p,int shape){for(int i=0;i<24;i++)drops.Add(new WaterStream.Droplet{position=p+Vector3.forward*i*0.005f,grounded=true,shapeId=shape});}
        static void Step(WaterStream water,int count){for(int i=0;i<count;i++)water.SimulateStep(1f/90);}
        static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    }
}
