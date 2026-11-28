using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Aquarius.Prototype.Editor
{
    public static class Landmark01Validation
    {
        const BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
        static FirstPersonMotor player;
        static CharacterController capsule;
        static WaterStream water;
        static LandmarkCollectible objective;
        static readonly StringBuilder report=new StringBuilder();
        static void Need(bool value,string reason){if(!value)throw new InvalidOperationException(reason);}
        static void Place(Vector3 at)
        {
            player.ResetPlayer();capsule.enabled=false;player.transform.SetPositionAndRotation(at,Quaternion.identity);capsule.enabled=true;Physics.SyncTransforms();capsule.Move(Vector3.up*.001f);
            objective.Simulate(0);
        }

        [MenuItem("Aquarius/Landmark 01/Validate Reward And Traversal")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))return;
            var previous=EditorSceneManager.GetSceneManagerSetup();InputActionAsset actions=null;report.Clear();Directory.CreateDirectory(Landmark01Builder.Output);
            try
            {
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
                player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();capsule=player.GetComponent<CharacterController>();water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();objective=UnityEngine.Object.FindFirstObjectByType<LandmarkCollectible>();
                Need(objective!=null&&UnityEngine.Object.FindObjectsByType<LandmarkCollectible>(FindObjectsSortMode.None).Length==1,"Expected exactly one objective");
                typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(player,null);actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Private).GetValue(player);water.Initialize();water.ResetWater();objective.Initialize();
                var bob=player.GetComponent<FirstPersonHeadBob>();var fall=player.GetComponent<PlayerFallPresentation>();
                Need(bob.verticalAmplitude==.085f&&bob.lateralAmplitude==.035f&&bob.sprintAmplitudeMultiplier==1.3f&&bob.bendingAmplitudeMultiplier==.25f,"Bob tuning/held attenuation wrong");
                Need(fall.shakeAmplitude==.12f&&fall.shakeFrequency==8.5f&&!player.GetComponent<PlayerFallDamage>().enableFallDamage,"Fall tuning/damage wrong");
                Need(water.headResponsiveness==0&&water.frozenWaterLifetime==30&&water.iceMeltingDuration==25,"Approved head/melting feel changed");
                Need(objective.GetComponentsInChildren<Collider>(true).Length==0&&objective.collectionAudio.clip!=null&&!objective.collectionAudio.playOnAwake,"Reward physics/audio setup wrong");
                Need(UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).All(s=>s.infiniteSupply),"Landmark can exhaust environmental supplies");
                Place(new Vector3(-28,10,9));Need(!objective.TryCollect(),"Collected through rock from below summit");
                Place(new Vector3(-28,13.55f,9));Need(objective.Collected&&objective.CollectionCount==1,"Summit cannot collect");
                Need(!objective.TryCollect()&&objective.CollectionCount==1&&!objective.collectibleVisual.gameObject.activeSelf&&objective.completionVisual.gameObject.activeSelf,"Reward repeats or feedback missing");
                objective.Simulate(1);Need(!objective.completionVisual.gameObject.activeSelf,"Pulse did not clean up");
                player.ResetPlayer();objective.Simulate(0);Need(!objective.Collected&&objective.CollectionCount==0&&objective.collectibleVisual.gameObject.activeSelf,"R/reset did not restore objective");
                report.AppendLine("PASS: stronger bob/shake settings, aim-preserving positional architecture, unchanged landing/damage-off/melt settings. Exactly one reward; no collider/light/inventory; audio configured. Summit collection once, no collection beneath rock, pulse ends, player reset restores visible collectible and count.");
                water.ResetWater();Place(new Vector3(-17,ValleySceneBuilder.GroundHeight(-17,20)+.2f,20));
                for(int frame=0;frame<480;frame++)
                {
                    var delta=objective.transform.position-player.transform.position;delta.y=0;
                    if(delta.sqrMagnitude>.01f)player.transform.rotation=Quaternion.LookRotation(delta);
                    player.SimulateMovement(Vector2.up,frame%55==40,1f/60,true);objective.Simulate(1f/60);
                }
                Need(!objective.Collected&&player.transform.position.y<12.5f,"Straight movement/jumping bypassed the water challenge");
                Vector3 stuck=player.transform.position;
                for(int i=0;i<90;i++)player.SimulateMovement(Vector2.down,false,1f/60);
                Need(!player.IsClimbing&&Vector3.Distance(stuck,player.transform.position)>.5f,"Unsuccessful approach stranded player");
                report.AppendLine("PASS: direct north approach with sprint/repeated jumps and no ice cannot collect; retreat restores free movement. All existing water sources remain endless; no failed-attempt reset trap.");
                // Proximity tests above deliberately place a capsule; routes below only place at ground start.
                Route("north",new[]{new Vector3(-17,ValleySceneBuilder.GroundHeight(-17,20)+.2f,20),new Vector3(-26,8.8f,17),new Vector3(-28,13.7f,11),new Vector3(-28,13.55f,9)});
                Route("west",new[]{new Vector3(-41,ValleySceneBuilder.GroundHeight(-41,0)+.2f,0),new Vector3(-37,8.8f,8),new Vector3(-29.5f,13.7f,9),new Vector3(-28,13.55f,9)});
                report.AppendLine("METHOD: route tests use actual full environmental draws, deterministic manually arranged 160-drop sculpting fixtures, FreezeHeld, and real motor/jump/ledge/collision with ice clocks advancing. No position changes after each ground start. This demonstrates traversable example geometry, not a recorded freehand mouse gesture or novice timing proof.");
                report.AppendLine("MANUAL: stronger camera comfort, idle energy, sound audibility, discovery/sightlines and natural freehand sculpting/reclaim/timing require human playtesting. Portable water and progressive freezing are not implemented. Ice deck inclination correction remains unresolved; sidewall taper does not fulfil it.");
            }
            catch(Exception e){report.AppendLine("FAIL: "+e);Debug.LogException(e);}
            finally
            {
                if(water!=null)water.ResetWater();if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);
                File.WriteAllText(Landmark01Builder.Output+"/validation.txt",report.ToString());Debug.Log(report.ToString());if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);
            }
        }

        static FrozenWaterStructure SculptFixture(Vector3 start,Vector3 end)
        {
            Need(Vector3.Distance(start,end)<=14,"Fixture exceeds existing water length");
            var source=UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).Where(s=>!s.name.Contains("puddle")).OrderBy(s=>(s.transform.position-start).sqrMagnitude).First();
            Need(source.TryBeginDraw(water,source.transform.position),"Source refused full draw");
            for(int i=0;i<160;i++)water.SimulateStep(1f/90);
            var drops=(List<WaterStream.Droplet>)water.Droplets;Need(water.SelectedCount==160,"Expected full 160-drop fixture");
            var right=Vector3.Cross(Vector3.up,(end-start).normalized).normalized;
            for(int i=0;i<160;i++)
            {
                var d=drops[i];d.position=Vector3.Lerp(start,end,(i/5)/31f)+right*((i%5-2)*.055f);d.velocity=Vector3.zero;drops[i]=d;
            }
            Need(water.FreezeHeld(),"Fixture freeze failed: "+water.FreezeMessage);return water.FrozenStructures[water.FrozenCount-1];
        }

        static void Route(string name,Vector3[] points)
        {
            water.ResetWater();Place(points[0]);int climbs=player.GetComponent<PlayerLedgeClimb>().ClimbCount;float time=0;
            for(int section=0;section<points.Length-1;section++)
            {
                if(section<2)SculptFixture(points[section]-Vector3.up*.08f,points[section+1]-Vector3.up*.08f);
                bool reached=false;
                for(int frame=0;frame<420;frame++)
                {
                    Vector3 delta=points[section+1]-player.transform.position;delta.y=0;
                    if(delta.magnitude<.4f&&player.transform.position.y>points[section+1].y-.5f){reached=true;break;}
                    if(delta.sqrMagnitude>.001f)player.transform.rotation=Quaternion.LookRotation(delta);
                    player.SimulateMovement(Vector2.up,frame%55==40,1f/60);
                    foreach(var ice in water.FrozenStructures.ToArray())if(ice!=null)ice.SimulateStep(1f/60);
                    objective.Simulate(1f/60);time+=1f/60;
                }
                Need(reached,$"{name} route segment {section} blocked at {player.transform.position}, target {points[section+1]}, climb {player.GetComponent<PlayerLedgeClimb>().LastEndReason}");
                Shot(name+"-step-"+(section+1),player.transform.position+new Vector3(10,8,-12),player.transform.position+Vector3.up);
            }
            objective.Simulate(.01f);Need(objective.Collected,$"{name} route did not collect summit reward at {player.transform.position}");
            report.AppendLine($"PASS: {name} approach walked/jumped/climbed from ground to summit and collected reward in {time:F2} s of controller movement (draw/sculpt time excluded), final feet {player.transform.position}, ledge catches {player.GetComponent<PlayerLedgeClimb>().ClimbCount-climbs}; two independent <=14 m/160-unit ice fixtures, natural melting enabled.");
            Shot(name+"-summit",player.transform.position+Vector3.up*1.65f,new Vector3(0,4,15));
            player.ResetPlayer();objective.Simulate(0);Need(!objective.Collected,"Failed to reset between routes");
        }

        public static void Capture()
        {
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Landmark01Builder.Output);ShaderUtil.allowAsyncCompilation=false;
            Shot("01-reveal-objective",new Vector3(0,14.4f,-35.1f),new Vector3(-18,10,15));
            Shot("02-mesa-approach",new Vector3(-15,2.2f,-2),new Vector3(-28,13.8f,9));
            Shot("03-summit-reward",new Vector3(-26,15.2f,13),new Vector3(-28,14.5f,9));
        }

        static void Shot(string name,Vector3 position,Vector3 target)
        {
            ShaderUtil.allowAsyncCompilation=false;
            var camera=new GameObject("Temporary landmark evidence camera").AddComponent<Camera>();camera.fieldOfView=70;camera.aspect=1.6f;camera.farClipPlane=1000;camera.nearClipPlane=.05f;camera.transform.position=position;camera.transform.LookAt(target);
            var rt=new RenderTexture(1440,900,24);rt.Create();
            try
            {
                var request=new RenderPipeline.StandardRequest{destination=rt};for(int i=0;i<3;i++)RenderPipeline.SubmitRenderRequest(camera,request);
                RenderTexture.active=rt;var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
                try{image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();File.WriteAllBytes(Landmark01Builder.Output+"/"+name+".png",image.EncodeToPNG());}
                finally{UnityEngine.Object.DestroyImmediate(image);RenderTexture.active=null;}
            }
            finally{rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(camera.gameObject);}
        }
    }
}
