using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class WaterBasinReturnValidation
    {
        [MenuItem("Aquarius/Validate Basin Water Return")]
        public static void Run()
        {
            var previous=SceneManager.GetActiveScene();
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,Application.isBatchMode?NewSceneMode.Single:NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
            try
            {
                Vector3 origin=new Vector3(2000,0,2000);
                var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=origin-Vector3.up*0.5f;floor.transform.localScale=new Vector3(20,1,20);
                var source=new GameObject("Basin").AddComponent<WaterSource>();source.transform.position=origin+Vector3.up*0.04f;source.limitDraws=true;
                var surface=GameObject.CreatePrimitive(PrimitiveType.Cube);surface.name="Basin surface";surface.transform.SetParent(source.transform,false);surface.transform.localPosition=Vector3.down*0.01f;surface.transform.localScale=new Vector3(1.25f,0.02f,1.25f);UnityEngine.Object.DestroyImmediate(surface.GetComponent<Collider>());source.ResetDraws();Physics.SyncTransforms();
                var water=new GameObject("Water").AddComponent<WaterStream>();water.Initialize();water.magneticGathering=false;water.wobbleAmplitude=0;
                var drops=(List<WaterStream.Droplet>)water.Droplets;
                for(int i=0;i<2;i++){Require(source.TryBeginDraw(water,origin+Vector3.up),"Fixture must spend basin stock.");water.SimulateStep(1f/90);water.ResetWater();}
                Require(source.DrawsRemaining==0,"Fixture must be depleted.");
                Add(drops,origin+Vector3.up*0.047f,1);Step(water,10);
                Require(drops.Count==24&&drops[0].basinReturn>0&&drops[0].basinReturn<1,"Resting water must start a short return effect.");
                var visual=water.GetComponent<WaterDropletRenderer>();visual.useMetaballSurface=false;visual.Show(water);var particles=new ParticleSystem.Particle[64];water.GetComponent<ParticleSystem>().GetParticles(particles);
                Require(particles[0].startSize3D.x<water.dropletRadius*3.6f&&particles[0].position.y<drops[0].position.y,"Returning droplets must visibly shrink and sink.");visual.useMetaballSurface=true;
                Require(water.BeginPickup(0),"Water must be rescuable before return completes.");Step(water,120);
                Require(drops.Count==24&&drops[0].basinReturn==0,"Held water must stay protected.");water.Release();Step(water,120);
                Require(drops.Count==0&&source.DrawsRemaining==0,"Returned water must vanish without refilling source stock.");
                Add(drops,origin+new Vector3(4,0.047f,0),2);Step(water,120);Require(drops.Count==24,"Ordinary ground puddles must remain.");water.ResetWater();
                Add(drops,origin+Vector3.up*0.047f,3);Add(drops,origin+new Vector3(4,0.047f,0),4);
                Require(water.BeginPickup(24)&&water.SelectedCount==24,"Separate held fixture must be selected.");Step(water,120);
                Require(drops.Count==24&&water.SelectedCount==24,"Removing older returned water must preserve held selection indices.");
                water.SetTarget(origin+new Vector3(4,3,0),0);Step(water,120);Require(water.FreezeHeld(),"Remaining held mass must freeze after compaction.");Require(water.Melt(water.FrozenStructures[0]),"Remaining ice must melt.");Step(water,180);Require(drops.Count==24,"Water outside basin must remain reusable after melt.");
                water.ResetWater();source.acceptReturnedWater=false;Add(drops,origin+Vector3.up*0.047f,5);Step(water,120);Require(drops.Count==24,"Per-source return toggle must work.");
                string pass="PASS: resting basin water shrinks/sinks and disappears, rescue/held protection, no stock refill, ordinary ground persistence, held index remapping during return, subsequent freeze/melt, per-source return toggle.";File.WriteAllText("WaterBasinReturnValidation.txt",pass);Debug.Log(pass);
            }
            catch(Exception e){File.WriteAllText("WaterBasinReturnValidation.txt","FAIL: "+e);Debug.LogException(e);}
            finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);if(SceneManager.sceneCount>1)EditorSceneManager.CloseScene(scene,true);}
        }
        public static void RunAll(){Run();WaterMagnetValidation.Run();WaterSourceLimitValidation.Run();}
        static void Add(List<WaterStream.Droplet> drops,Vector3 p,int shape){for(int i=0;i<24;i++)drops.Add(new WaterStream.Droplet{position=p+Vector3.forward*i*0.005f,grounded=true,shapeId=shape});}
        static void Step(WaterStream water,int count){for(int i=0;i<count;i++)water.SimulateStep(1f/90);}
        static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    }
}
