using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class WaterPuddleValidation
    {
        [MenuItem("Aquarius/Validate Persistent Ground Water")]
        public static void Run()
        {
            var previous=SceneManager.GetActiveScene();
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,Application.isBatchMode?NewSceneMode.Single:NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            try
            {
                var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(2000,-0.5f,2000);floor.transform.localScale=new Vector3(20,1,20);Physics.SyncTransforms();
                var water=new GameObject("Puddle water").AddComponent<WaterStream>();water.Initialize();water.wobbleAmplitude=0;
                var drops=(List<WaterStream.Droplet>)water.Droplets;
                for(int i=0;i<24;i++)drops.Add(new WaterStream.Droplet{position=new Vector3(2000+i*0.02f,2,2000)});
                Step(water,240);
                Require(drops.Count==24&&drops[0].grounded,"Released water must settle and remain on ground.");
                Step(water,600);Require(drops.Count==24,"Settled puddles must persist.");
                var player=new GameObject("Walking over puddle").AddComponent<CharacterController>();player.height=1.8f;player.radius=0.3f;player.center=Vector3.up*0.9f;player.transform.position=new Vector3(1999,0.05f,2000);Physics.SyncTransforms();
                for(int i=0;i<180;i++)player.Move(new Vector3(0.02f,-0.05f,0));
                Require(player.transform.position.x>2002&&player.transform.position.y>-0.2f,"Player must cross puddles supported by ordinary ground.");
                Require(water.BeginPickup(0),"Ground water must be reusable.");water.SetTarget(new Vector3(2000,3,2000),0);Step(water,180);
                Require(water.FreezeHeld()&&water.FrozenCount==1,"Recovered water must still freeze.");
                Require(water.Melt(water.FrozenStructures[0]),"Ice must melt back into water.");Step(water,360);
                Require(drops.Count==24&&drops[0].grounded,"Melted water must settle without disappearing.");
                water.GetComponent<WaterDropletRenderer>().Show(water);Require(water.GetComponent<ParticleSystemRenderer>().enabled ? water.GetComponent<ParticleSystem>().particleCount==24 : water.GetComponent<WaterMetaballSurface>().VertexCount>0,"Puddles must remain rendered through the active path.");
                var standingPlayer=new GameObject("Safe ground reset check");standingPlayer.SetActive(false);
                var motor=standingPlayer.AddComponent<FirstPersonMotor>();standingPlayer.transform.position=new Vector3(0,0.2f,5);
                var course=new GameObject("Course reset check").AddComponent<PillarCourse>();course.player=motor;
                course.CheckProgress();
                Require(!course.enableRiverReset && course.Falls==0 && standingPlayer.transform.position==new Vector3(0,0.2f,5),"Ground below the former river threshold must not respawn the player.");
                string pass="PASS: safe grass below old river threshold does not reset player; released water settles and persists, character crosses puddle on ordinary ground, pickup and freezing work, melted water settles and remains rendered.";File.WriteAllText("WaterPuddleValidation.txt",pass);Debug.Log(pass);
            }
            catch(Exception e){File.WriteAllText("WaterPuddleValidation.txt","FAIL: "+e);Debug.LogException(e);}
            finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);if(SceneManager.sceneCount>1)EditorSceneManager.CloseScene(scene,true);}
        }
        public static void RunAll(){Run();WaterSourceLimitValidation.Run();}
        static void Step(WaterStream water,int count){for(int i=0;i<count;i++)water.SimulateStep(1f/90);}
        static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    }
}
