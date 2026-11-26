using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class WaterHeadTrackingValidation
    {
        [MenuItem("Aquarius/Validate Closer Water Head")]
        public static void Run()
        {
            var previous=SceneManager.GetActiveScene();
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,Application.isBatchMode?NewSceneMode.Single:NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
            try
            {
                float fastOld,fastNew,fastTail,slowOld,slowNew,slowTail;
                Compare(new Vector3(5000,3,5000),8,1,out fastOld,out fastNew,out fastTail);
                Compare(new Vector3(5100,3,5000),1,0,out slowOld,out slowNew,out slowTail);
                Require(fastNew<fastOld*0.65f,"Fast head must track substantially closer: "+fastOld+" -> "+fastNew);
                Require(slowNew<slowOld*0.75f,"Gentle head guidance must also improve: "+slowOld+" -> "+slowNew);
                Require(fastTail<0.001f&&slowTail<0.001f,"Trailing 65% must preserve previous positions and drag.");
                Vector3 origin=new Vector3(5200,3,5000);var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=origin+Vector3.forward*4;wall.transform.localScale=new Vector3(10,10,0.25f);Physics.SyncTransforms();
                var w=Create(origin,18);for(int i=0;i<180;i++){w.SetTarget(origin+Vector3.forward*8*(i+1)/90f,1);w.SimulateStep(1f/90);}
                foreach(var drop in w.Droplets)Require(drop.position.z<origin.z+3.91f,"Stronger head response must still respect wall collision.");
                string pass="PASS: fast mean head error="+fastOld.ToString("F3")+" -> "+fastNew.ToString("F3")+" m; gentle error="+slowOld.ToString("F3")+" -> "+slowNew.ToString("F3")+" m; tail deviation="+Mathf.Max(fastTail,slowTail).ToString("F6")+" m; bounded head motion, exact freeze snapshots, gravity after release and wall collision preserved.";
                File.WriteAllText("WaterHeadTrackingValidation.txt",pass);Debug.Log(pass);
            }
            catch(Exception e){File.WriteAllText("WaterHeadTrackingValidation.txt","FAIL: "+e);Debug.LogException(e);}
            finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);if(SceneManager.sceneCount>1)EditorSceneManager.CloseScene(scene,true);}
        }
        static void Compare(Vector3 origin,float speed,float swipe,out float oldError,out float newError,out float tailError)
        {
            var baseline=Create(origin,0);var improved=Create(origin,18);oldError=newError=tailError=0;int samples=0;
            for(int i=0;i<180;i++)
            {
                var target=origin+Vector3.forward*speed*(i+1)/90f;baseline.SetTarget(target,swipe);improved.SetTarget(target,swipe);baseline.SimulateStep(1f/90);improved.SimulateStep(1f/90);
                if(i>60){Vector3 a=Vector3.zero,b=Vector3.zero;for(int j=0;j<5;j++){a+=baseline.Droplets[j].position;b+=improved.Droplets[j].position;}oldError+=Vector3.Distance(a/5,target);newError+=Vector3.Distance(b/5,target);samples++;}
                for(int j=60;j<baseline.Droplets.Count;j++)tailError=Mathf.Max(tailError,Vector3.Distance(baseline.Droplets[j].position,improved.Droplets[j].position));
            }
            oldError/=samples;newError/=samples;
            var snapshot=new Vector3[improved.Droplets.Count];for(int i=0;i<snapshot.Length;i++)snapshot[i]=improved.Droplets[i].position;
            Require(improved.FreezeHeld(),"Improved water must still freeze.");var ice=improved.FrozenStructures[0];for(int i=0;i<snapshot.Length;i++)Require(ice.Snapshot[i].position==snapshot[i],"Freeze must capture actual water positions.");
            ice.DisableCollision();Physics.SyncTransforms(); // Keep the release test clear of the comparison fixture ice.
            Vector3 before=baseline.Droplets[0].position;baseline.headResponsiveness=18;baseline.SetTarget(origin+Vector3.forward*50,1);baseline.SimulateStep(1f/90);Require(Vector3.Distance(before,baseline.Droplets[0].position)<0.45f,"Cursor jumps must not teleport the head.");
            baseline.Release();for(int i=0;i<30;i++)baseline.SimulateStep(1f/90);Require(!baseline.IsHeld&&baseline.Droplets[0].velocity.y<0,"Release must restore gravity without a head tether.");
            UnityEngine.Object.DestroyImmediate(baseline.gameObject);UnityEngine.Object.DestroyImmediate(improved.gameObject);
        }
        static WaterStream Create(Vector3 origin,float response)
        {
            var w=new GameObject("Head tracking fixture").AddComponent<WaterStream>();w.Initialize();w.headResponsiveness=response;w.wobbleAmplitude=0;w.magneticGathering=false;w.BeginSource(origin);for(int i=0;i<180;i++)w.SimulateStep(1f/90);return w;
        }
        public static void RunAll(){Run();WaterBasinReturnValidation.RunAll();}
        static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    }
}
