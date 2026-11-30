using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype.Editor
{
    public static class Falling02Validation
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static FirstPersonMotor player;static PlayerFallDamage landing;static PlayerFallPresentation effects;static FirstPersonHeadBob bob;static CharacterController capsule;
        static Vector3 eye;static readonly Vector3 origin=new Vector3(1900,0,1900);
        struct Sample {public float impact,shake,lines,speed;public bool protectedWater;}
        static void Need(bool value,string message){if(!value)throw new InvalidOperationException(message);}
        static void Place(Vector3 at,bool reset=true)
        {
            if(reset)player.ResetPlayer();else landing.CancelFall();
            capsule.enabled=false;player.transform.SetPositionAndRotation(at,Quaternion.identity);capsule.enabled=true;
            typeof(FirstPersonMotor).GetField("verticalVelocity",Private).SetValue(player,0f);Physics.SyncTransforms();capsule.Move(Vector3.up*.001f);
            effects.ResetEffects();bob.Simulate(1f/60,true);
        }
        static void Step(float dt,Vector2 input=default,bool jump=false,bool sprint=false)
        {
            var rotation=bob.cameraTransform.localRotation;
            player.SimulateMovement(input,jump,dt,sprint);effects.Simulate(dt,true);bob.Simulate(dt,true);
            Need(Quaternion.Angle(rotation,bob.cameraTransform.localRotation)<.001f,"Camera effects rotated aim");
            Need(bob.CombinedOffset.magnitude<=bob.maximumCameraOffset+.0001f,"Combined camera offset escaped cap");
        }
        static Sample Drop(Vector3 at,float dt,bool reset=true,FrozenWaterStructure movingIce=null)
        {
            Place(at,reset);int resets=player.ResetVersion,events=landing.LandingCount,damages=landing.DamageCount,deaths=landing.FatalCount;
            float health=landing.Health;var sample=new Sample();bool hit=false;float recovery=0;
            for(int i=0;i<Mathf.CeilToInt(6/dt);i++)
            {
                if(movingIce!=null){movingIce.SimulateHover(dt);Physics.SyncTransforms();}
                Step(dt);sample.shake=Mathf.Max(sample.shake,effects.ShakeStrength);sample.lines=Mathf.Max(sample.lines,effects.SpeedLineStrength);
                if(landing.LandingCount>events){hit=true;sample.speed=landing.LastImpactSpeed;sample.protectedWater=landing.LastLandingProtected;sample.impact=Mathf.Max(sample.impact,effects.ImpactOffset);recovery+=dt;}
                Need(player.ResetVersion==resets&&landing.Health==health&&landing.DamageCount==damages&&landing.FatalCount==deaths,"Falling still punishes or respawns");
                if(hit&&recovery>1.5f)break;
            }
            Need(hit,"Fixture did not land");Need(effects.ImpactOffset<.0001f&&effects.ShakeStrength<.001f&&effects.SpeedLineStrength<.001f,"Fall effects did not settle");
            Need(Vector3.Distance(bob.cameraTransform.localPosition,eye)<.0002f,"Camera did not return to neutral");return sample;
        }
        [MenuItem("Aquarius/Falling 02/Validate Refinement")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || (!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))return;
            var previous=EditorSceneManager.GetSceneManagerSetup();var report=new StringBuilder();InputActionAsset actions=null;var temporary=new List<GameObject>();
            Directory.CreateDirectory(Falling02Builder.Output);
            try
            {
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();landing=player.GetComponent<PlayerFallDamage>();effects=player.GetComponent<PlayerFallPresentation>();bob=player.GetComponent<FirstPersonHeadBob>();capsule=player.GetComponent<CharacterController>();
                Need(!landing.enableFallDamage,"Current scene damage remains enabled");typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(player,null);
                actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Private).GetValue(player);landing.Initialize();effects.Initialize();bob.Initialize();eye=bob.cameraTransform.localPosition;
                var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=origin+Vector3.down*.1f;floor.transform.localScale=new Vector3(100,.2f,100);temporary.Add(floor);Physics.SyncTransforms();
                float minPeak=999,maxPeak=0;
                foreach(float dt in new[]{1f/30,1f/60,1f/144})
                {
                    var ordinary=Drop(origin+Vector3.up*1,dt);Need(ordinary.impact==0&&ordinary.shake<.3f,"Small drop got harsh camera motion");
                    var moderate=Drop(origin+Vector3.up*5,dt);var severe=Drop(origin+Vector3.up*20,dt);
                    Need(moderate.impact>.025f&&severe.impact>moderate.impact,"Landing response does not scale visibly");
                    Need(severe.shake>.3f&&severe.lines>.4f,"Severe falling feedback too weak");
                    minPeak=Mathf.Min(minPeak,severe.impact);maxPeak=Mathf.Max(maxPeak,severe.impact);
                    for(int repeat=0;repeat<3;repeat++)Drop(origin+Vector3.up*20,dt,false);
                    var wet=Drop(new Vector3(0,20,-24),dt);Need(wet.protectedWater&&wet.impact<severe.impact*.4f&&wet.impact>.005f,"Safe pond feedback not softer");
                    var outside=Drop(new Vector3(11.4f,10,-24),dt);Need(!outside.protectedWater&&outside.impact>.04f,"Outside pond received safe feedback");
                }
                Need(maxPeak-minPeak<.012f,"Impact peaks vary too much with frame rate");
                report.AppendLine("PASS: 30/60/144 Hz native drops: small drops have only gentle early shake/no impact, moderate/severe impacts visibly scale, high-speed lines/shake respond; repeated severe falls preserve health and reset version. Safe pond softer, outside shoreline solid. Severe impact peak range="+minPeak.ToString("F4")+".."+maxPeak.ToString("F4")+" m; all effects return to baseline.");
                // Ordinary jumping and moving head bob remain independent of the new fall effects.
                Place(origin+Vector3.up*.03f);for(int i=0;i<10;i++)Step(1f/60);Step(1f/60,Vector2.up,true);
                for(int i=0;i<90;i++){Step(1f/60,Vector2.up);Need(effects.ImpactOffset==0&&effects.ShakeStrength==0,"Normal jump got falling shake/tick");}
                float walkPeak=0;Place(origin+Vector3.up*.03f);for(int i=0;i<90;i++){Step(1f/60,Vector2.up);walkPeak=Mathf.Max(walkPeak,bob.CurrentOffset.magnitude);}Need(walkPeak>.02f,"Walk bob not pronounced");
                float sprintPeak=0;Place(origin+Vector3.up*.03f);for(int i=0;i<90;i++){Step(1f/60,Vector2.up,false,true);sprintPeak=Mathf.Max(sprintPeak,bob.CurrentOffset.magnitude);}Need(sprintPeak>.015f&&bob.sprintingFrequency>bob.walkingFrequency,"Sprint rhythm missing");
                effects.enableFallingShake=false;var noShake=Drop(origin+Vector3.up*20,1f/60);Need(noShake.shake==0&&noShake.impact>.1f,"Shake toggle interferes with impact");effects.enableFallingShake=true;
                effects.enableLandingImpact=false;var noImpact=Drop(origin+Vector3.up*20,1f/60);Need(noImpact.impact==0&&noImpact.shake>.2f,"Impact toggle interferes with shake");effects.enableLandingImpact=true;
                effects.showSpeedLines=false;Need(Drop(origin+Vector3.up*20,1f/60).lines==0,"Speed-line toggle ignored");effects.showSpeedLines=true;
                report.AppendLine("PASS: normal jumps remain comfortable; stronger walking/sprint bob works; shake, impact and line toggles are independent; no aiming rotation or capsule changes.");
                var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();var controls=player.GetComponent<StreamManipulator>();
                Place(origin+Vector3.up*15);water.BeginSource(player.transform.position+new Vector3(0,1.5f,3));float heldMax=0;int version=player.ResetVersion;
                for(int i=0;i<240;i++)
                {
                    Step(1f/60);controls.ProcessBendingInput(true,false,false,new Vector2(80,0),0,1f/60);water.SimulateStep(1f/60);
                    heldMax=Mathf.Max(heldMax,bob.CombinedOffset.magnitude);Need(water.IsHeld&&player.ResetVersion==version,"Falling interrupted water control");
                }
                Need(heldMax<Mathf.Max(effects.maximumImpactOffset*effects.bendingImpactMultiplier,effects.shakeAmplitude*effects.bendingCameraMultiplier)+.03f&&water.SelectedCount==160,"Held-water motion attenuation/quantity failed");water.ResetWater();
                // Actual frozen meshes in both anchored and hovering conditions.
                foreach(bool anchored in new[]{true,false})
                {
                    player.ResetPlayer();var points=new List<WaterStream.Droplet>();for(int x=0;x<7;x++)for(int z=0;z<7;z++)points.Add(new WaterStream.Droplet{position=origin+new Vector3(10+(x-3)*.13f,2,(z-3)*.13f),shapeId=211});
                    var go=new GameObject("Temporary landing ice");temporary.Add(go);var ice=go.AddComponent<FrozenWaterStructure>();Need(ice.Build(water,points,water.GetComponent<WaterIceSurface>(),out string why),why);
                    GameObject support=null;
                    if(anchored){var b=ice.Surface.Collision.bounds;support=GameObject.CreatePrimitive(PrimitiveType.Cube);support.transform.position=new Vector3(b.center.x,b.min.y-.25f,b.center.z);support.transform.localScale=new Vector3(b.size.x+1,.5f,b.size.z+1);temporary.Add(support);}
                    Physics.SyncTransforms();ice.CheckAnchoring();Need(ice.IsAnchored==anchored,"Ice anchor fixture wrong");
                    Need(Drop(origin+new Vector3(10,13,0),1f/60,true,ice).impact>.04f,"Ice landing feedback missing");
                    UnityEngine.Object.DestroyImmediate(go);temporary.Remove(go);if(support!=null){UnityEngine.Object.DestroyImmediate(support);temporary.Remove(support);}
                }
                report.AppendLine("PASS: water stays held/full quantity through significant fall and landing with attenuated camera translation; actual anchored and hovering ice landings produce feedback without punishment.");
                var outdoorRock=GameObject.Find("Weathered outcrop 1").GetComponent<Collider>().bounds;
                Need(Drop(new Vector3(outdoorRock.center.x,outdoorRock.max.y+10,outdoorRock.center.z),1f/60).impact>.04f,"Irregular outdoor rock landing missing");
                Place(origin+Vector3.up*20);for(int i=0;i<45;i++)Step(1f/60);
                var pointsForCatch=new List<WaterStream.Droplet>();var foot=player.transform.position;
                for(int i=0;i<30;i++)pointsForCatch.Add(new WaterStream.Droplet{position=foot+new Vector3(0,.9f,.7f+i*.09f),shapeId=212});
                var catchObject=new GameObject("Temporary cancelled-climb ice");temporary.Add(catchObject);var catchIce=catchObject.AddComponent<FrozenWaterStructure>();
                Need(catchIce.Build(water,pointsForCatch,water.GetComponent<WaterIceSurface>(),out string catchWhy),catchWhy);Physics.SyncTransforms();
                var climb=player.GetComponent<PlayerLedgeClimb>();Need(climb.TryBegin(Vector2.up,-1,.3f),"Cancelled climb fixture not accepted");
                effects.Simulate(1f/60,true);bob.Simulate(1f/60,true);catchObject.SetActive(false);Step(1f/60,Vector2.left);
                Need(!climb.IsClimbing&&climb.LastEndReason==PlayerLedgeClimb.EndReason.SupportLost&&effects.ImpactOffset==0,"Cancelled climb retains impact/state");
                float retreat=player.transform.position.x;for(int i=0;i<10;i++)Step(1f/60,Vector2.left);Need(player.transform.position.x<retreat-.1f,"Cancelled climb blocks retreat");
                report.AppendLine("PASS: actual irregular outdoor rock landing responds; an ice catch interrupted during falling cancels safely, permits retreat and does not replay stale landing impact.");
                Place(origin+Vector3.up*20);for(int i=0;i<45;i++)Step(1f/60);Need(effects.ShakeStrength>.01f,"Reset fixture not falling");player.ResetPlayer();effects.Simulate(1f/60,true);bob.Simulate(1f/60,true);
                Need(effects.CameraOffset==Vector3.zero&&bob.CombinedOffset==Vector3.zero,"Reset left camera offset");
                Place(new Vector3(1000,-12,1000));version=player.ResetVersion;typeof(FirstPersonMotor).GetMethod("Update",Private).Invoke(player,null);Need(player.ResetVersion==version+1,"Out-of-bounds safeguard removed");
                report.AppendLine("PASS: reset during falling clears camera state; original below-world recovery remains active. Existing ledge safety/cave regressions run separately.");
                var source=Array.Find(UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None),s=>s.name=="Natural pool 1");
                Need(source!=null&&source.useSurfaceMeshPicking,"Corrected source mesh picking missing");
                var surface=source.waterSurfaceRenderer.transform;var mesh=surface.GetComponent<MeshFilter>().sharedMesh;var vertices=mesh.vertices;var triangles=mesh.triangles;
                var terrain=GameObject.Find("Valley floor and continuous cliff rim - 116 x 116 m mesh").GetComponent<Collider>();float minGap=999,maxGap=-999;
                for(int i=0;i<triangles.Length;i+=3)
                {
                    var point=surface.TransformPoint((vertices[triangles[i]]+vertices[triangles[i+1]]+vertices[triangles[i+2]])/3);
                    Need(terrain.Raycast(new Ray(point+Vector3.up,Vector3.down),out var hit,3),"No terrain under corrected pool");float gap=point.y-hit.point.y;minGap=Mathf.Min(minGap,gap);maxGap=Mathf.Max(maxGap,gap);
                    Need(source.TryPick(new Ray(point+Vector3.up,Vector3.down),2,out float distance)&&Mathf.Abs(distance-1)<.0001f,"Selection does not follow actual visible surface");
                    Need(source.ContainsReturnedWater(point+Vector3.up*.02f),"Cosmetic water return no longer follows fitted surface");
                }
                Need(minGap>=.0005f&&maxGap<.06f,"Puddle clearance still clips/floats significantly");
                var originalScale=source.transform.localScale;var originalRotation=source.transform.rotation;
                try
                {
                    source.transform.localScale=new Vector3(1.3f,.8f,1.1f);source.transform.rotation=Quaternion.Euler(8,17,0);
                    var point=surface.TransformPoint(vertices[0]);Need(source.TryPick(new Ray(point+Vector3.up,Vector3.down),2,out float distance)&&Mathf.Abs(distance-1)<.0001f,"Scaled/tilted fitted selection broken");
                }
                finally{source.transform.localScale=originalScale;source.transform.rotation=originalRotation;}
                report.AppendLine("PASS: corrected source visible-mesh selection matches every triangle centroid, including transformed-source test; measured centroid terrain clearance="+minGap.ToString("F4")+".."+maxGap.ToString("F4")+" m. Full registered-source acquisition covered by Valley validation.");
                report.AppendLine("MANUAL: actual focused camera/overlay comfort, intensified streak readability and perceived weight require human playtesting; no live FPS claim.");
            }
            catch(Exception error){report.AppendLine("FAIL: "+error);Debug.LogException(error);}
            finally
            {
                foreach(var go in temporary)if(go!=null)UnityEngine.Object.DestroyImmediate(go);if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);
                File.WriteAllText(Falling02Builder.Output+"/validation.txt",report.ToString());Debug.Log(report.ToString());
                if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);
            }
        }
    }
}
