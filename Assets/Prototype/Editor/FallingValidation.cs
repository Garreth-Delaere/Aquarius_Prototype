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
    public static class FallingValidation
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static FirstPersonMotor player;static PlayerFallDamage damage;static PlayerFallPresentation display;static CharacterController body;
        static Vector3 fixture=new Vector3(1800,0,1800);static float lastSpeed,peakLines;
        static void Need(bool value,string reason){if(!value)throw new InvalidOperationException(reason);}
        static void Place(Vector3 at)
        {
            player.ResetPlayer();body.enabled=false;player.transform.SetPositionAndRotation(at,Quaternion.identity);body.enabled=true;
            Physics.SyncTransforms();body.Move(Vector3.up*.001f);
        }
        static float Drop(Vector3 at,float dt,bool fatal=false)
        {
            Place(at);int damages=damage.DamageCount,landings=damage.LandingCount,resets=player.ResetVersion;peakLines=0;
            for(int i=0;i<Mathf.CeilToInt(5/dt);i++)
            {
                player.SimulateMovement(Vector2.zero,false,dt);display.Simulate(dt,true);peakLines=Mathf.Max(peakLines,display.SpeedLineStrength);
                if(damage.LandingCount>landings || player.ResetVersion!=resets)break;
            }
            Need(damage.LandingCount>landings,"No native landing detected: "+at);
            lastSpeed=damage.LastImpactSpeed;float amount=damage.DamageCount>damages?damage.LastDamage:0;
            if(fatal)Need(player.ResetVersion==resets+1&&damage.Health==damage.maximumHealth,"Fatal landing did not respawn/refill");
            else Need(player.ResetVersion==resets,"Nonfatal fall reset player");
            int after=damage.DamageCount;for(int i=0;i<Mathf.CeilToInt(1/dt);i++){player.SimulateMovement(Vector2.zero,false,dt);display.Simulate(dt,true);}
            Need(damage.DamageCount==after,"Repeated damage from one landing");Need(display.SpeedLineStrength<.002f,"Speed lines did not settle on landing");
            return amount;
        }
        [MenuItem("Aquarius/Falling 01/Validate Landing Safety")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || (!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))return;
            var previous=EditorSceneManager.GetSceneManagerSetup();var report=new StringBuilder();InputActionAsset actions=null;var temporary=new List<GameObject>();
            SafeWaterLanding safe=null;float initialDepth=0;bool originalDamageSetting=false;
            Directory.CreateDirectory(FallingIterationBuilder.Output);
            try
            {
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
                player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();body=player.GetComponent<CharacterController>();damage=player.GetComponent<PlayerFallDamage>();display=player.GetComponent<PlayerFallPresentation>();
                Need(damage!=null&&display!=null,"Landing components missing");
                originalDamageSetting=damage.enableFallDamage;damage.enableFallDamage=true; // Explicit banked damage tests only.
                typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(player,null);actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Private).GetValue(player);damage.Initialize();display.Initialize();
                var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Temporary landing validation floor";floor.transform.position=fixture+Vector3.down*.1f;floor.transform.localScale=new Vector3(80,.2f,80);temporary.Add(floor);Physics.SyncTransforms();
                foreach(float dt in new[]{1f/30,1f/60,1f/144})
                {
                    Need(Drop(fixture+Vector3.up*2,dt)==0,"Reasonable 2 m drop damages");
                    float mild=Drop(fixture+Vector3.up*5,dt),severe=Drop(fixture+Vector3.up*10,dt);
                    Need(mild>0&&severe>mild&&severe<100,"Severity does not increase safely");
                    Need(Mathf.Abs(lastSpeed-Mathf.Sqrt(2*player.gravity*10))<1,"Pre-impact speed lost to grounding probe");
                    Need(peakLines>.15f,"Falling speed lines did not respond");
                    Need(Drop(fixture+Vector3.up*20,dt,true)==100,"Fatal damage wrong");
                }
                report.AppendLine("PASS: actual native capsule drops at 30/60/144 Hz: 2 m safe, 5 m damaging, 10 m more severe, 20 m fatal; impact speed retained across near-ground probe; one damage event per landing; fatal reset refills health; lines rise during falling and fade on landing.");
                Place(fixture+Vector3.up*.03f);for(int i=0;i<10;i++)player.SimulateMovement(Vector2.zero,false,1f/60);
                int initial=damage.DamageCount;player.SimulateMovement(Vector2.up,true,1f/60);for(int i=0;i<180;i++)player.SimulateMovement(Vector2.up,false,1f/60);
                Need(damage.DamageCount==initial,"Ordinary jump damages");
                damage.enableFallDamage=false;Need(Drop(fixture+Vector3.up*10,1f/60)==0,"Damage toggle ignored");damage.enableFallDamage=true;
                Place(fixture+Vector3.up*10);for(int i=0;i<20;i++)player.SimulateMovement(Vector2.zero,false,1f/60);player.ResetPlayer();initial=damage.DamageCount;
                for(int i=0;i<90;i++)player.SimulateMovement(Vector2.zero,false,1f/60);Need(damage.DamageCount==initial&&damage.Health==100,"Reset retained fall state");
                // Existing ice-support recovery cancels its earlier downward impulse rather than causing delayed damage.
                Place(fixture+Vector3.up*5);for(int i=0;i<20;i++)player.SimulateMovement(Vector2.zero,false,1f/60);player.OnNewIceSupport();
                typeof(FirstPersonMotor).GetField("verticalVelocity",Private).SetValue(player,-2f);
                body.enabled=false;player.transform.position=fixture+Vector3.up*.03f;body.enabled=true;Physics.SyncTransforms();
                initial=damage.DamageCount;for(int i=0;i<90;i++)player.SimulateMovement(Vector2.zero,false,1f/60);Need(damage.DamageCount==initial,"Underfoot support retained old fall damage");
                report.AppendLine("PASS: ordinary jump, damage-off toggle, manual reset and existing underfoot-ice support do not cause stale or repeated fall damage.");

                safe=UnityEngine.Object.FindFirstObjectByType<SafeWaterLanding>();Need(safe!=null,"Safe pond not designated");initialDepth=safe.effectiveDepth;
                foreach(float dt in new[]{1f/30,1f/60,1f/144})
                {
                    Need(Drop(new Vector3(0,14,-24),dt)==0&&damage.LastLandingProtected,"Pond centre did not protect");
                    Need(Drop(new Vector3(10.7f,8,-24),dt)==0&&damage.LastLandingProtected,"Inside pond edge did not protect");
                    Need(Drop(new Vector3(11.4f,8,-24),dt)>0&&!damage.LastLandingProtected,"Outside pond edge incorrectly protects");
                }
                safe.effectiveDepth=.3f;Need(Drop(new Vector3(0,8,-24),1f/60)>0,"Shallow designated water protected");safe.effectiveDepth=initialDepth;
                safe.enabled=false;Need(Drop(new Vector3(0,8,-24),1f/60)>0,"Disabled safe water protected");safe.enabled=true;
                var oldScale=safe.source.waterSurfaceRenderer.transform.localScale;
                try{safe.source.waterSurfaceRenderer.transform.localScale=new Vector3(oldScale.x*1.3f,oldScale.y,oldScale.z*1.3f);Need(Drop(new Vector3(12,8,-24),1f/60)==0,"Scaled source footprint not respected");}
                finally{safe.source.waterSurfaceRenderer.transform.localScale=oldScale;}
                Drop(fixture+Vector3.up*5,1f/60);float injuredHealth=damage.Health;int beforeWater=damage.DamageCount;
                body.enabled=false;player.transform.position=new Vector3(0,8,-24);body.enabled=true;damage.CancelFall();
                typeof(FirstPersonMotor).GetField("verticalVelocity",Private).SetValue(player,0f);Physics.SyncTransforms();
                for(int i=0;i<240;i++)player.SimulateMovement(Vector2.zero,false,1f/60);
                Need(damage.Health==injuredHealth&&damage.DamageCount==beforeWater,"Safe landing unexpectedly healed or damaged player");
                report.AppendLine("PASS: designated pond protects centre/inside edge at 30/60/144 Hz; outside edge, shallow effective depth and disabled protection do not; visible source scaling updates footprint; safe water does not heal existing injury.");
                var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();player.ResetPlayer();
                var drops=new List<WaterStream.Droplet>();for(int z=0;z<7;z++)for(int x=0;x<7;x++)drops.Add(new WaterStream.Droplet{position=new Vector3((x-3)*.12f,1,-24+(z-3)*.12f),shapeId=901});
                var iceObject=new GameObject("Temporary ice above safe pond");temporary.Add(iceObject);var ice=iceObject.AddComponent<FrozenWaterStructure>();
                Need(ice.Build(water,drops,water.GetComponent<WaterIceSurface>(),out string why),"Ice test failed: "+why);Physics.SyncTransforms();
                Need(Drop(new Vector3(0,10,-24),1f/60)>0&&!damage.LastLandingProtected,"Ice above pond incorrectly inherits water protection");
                UnityEngine.Object.DestroyImmediate(iceObject);temporary.Remove(iceObject);
                var rock=GameObject.CreatePrimitive(PrimitiveType.Cube);rock.name="Temporary rock over pond";rock.transform.position=new Vector3(0,.8f,-24);rock.transform.localScale=new Vector3(2,1.6f,2);temporary.Add(rock);Physics.SyncTransforms();
                Need(Drop(new Vector3(0,10,-24),1f/60)>0&&!damage.LastLandingProtected,"Rock above pond incorrectly protected");
                UnityEngine.Object.DestroyImmediate(rock);temporary.Remove(rock);
                var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=fixture+new Vector3(1.1f,5,0);wall.transform.localScale=new Vector3(.3f,10,5);temporary.Add(wall);Physics.SyncTransforms();
                Place(fixture+Vector3.up*8);initial=damage.DamageCount;
                for(int i=0;i<80 && player.transform.position.y>1;i++){player.SimulateMovement(Vector2.right,false,1f/60);if(player.transform.position.y>1)Need(damage.DamageCount==initial,"Side collision caused landing damage");}
                report.AppendLine("PASS: actual generated ice and rock over the pond are solid impacts; vertical wall contact during falling does not count as a landing.");
                player.ResetPlayer();
                var catchDrops=new List<WaterStream.Droplet>();for(int i=0;i<30;i++)catchDrops.Add(new WaterStream.Droplet{position=fixture+new Vector3(0,2,5+i*.09f),shapeId=902});
                var catchObject=new GameObject("Temporary expiring catch ice");temporary.Add(catchObject);var catchIce=catchObject.AddComponent<FrozenWaterStructure>();
                Need(catchIce.Build(water,catchDrops,water.GetComponent<WaterIceSurface>(),out why),"Catch ice failed: "+why);Physics.SyncTransforms();
                Place(fixture+new Vector3(0,1.4f,catchIce.Surface.Collision.bounds.min.z-fixture.z-.36f));
                var ledge=player.GetComponent<PlayerLedgeClimb>();Need(ledge.TryBegin(Vector2.up,0,.3f),"Generated ice catch not accepted");
                typeof(FirstPersonMotor).GetField("verticalVelocity",Private).SetValue(player,-25f);initial=damage.DamageCount;
                catchObject.SetActive(false);player.SimulateMovement(Vector2.left,false,1f/60);
                Need(!ledge.IsClimbing&&ledge.LastEndReason==PlayerLedgeClimb.EndReason.SupportLost,"Expired support did not cancel");
                for(int i=0;i<150;i++)player.SimulateMovement(Vector2.left,false,1f/60);
                Need(damage.DamageCount==initial&&player.transform.position.x<fixture.x-1,"Interrupted climb retained damage or blocked retreat");
                report.AppendLine("PASS: generated ice support disappearing during a catch cancels climbing, discards pre-catch fall speed and permits retreat without stale damage.");
                // Damage is optional per scene. All old sandbox data remains unchanged.
                report.AppendLine("MANUAL: actual focused UI speed lines/damage text, camera comfort, novice traversal risk and same-machine live FPS remain human playtest checks. Pond depth is authored effective depth; shallow greybox geometry/swimming are unchanged.");
            }
            catch(Exception error){report.AppendLine("FAIL: "+error);Debug.LogException(error);}
            finally
            {
                if(safe!=null){safe.effectiveDepth=initialDepth;safe.enabled=true;}if(damage!=null)damage.enableFallDamage=originalDamageSetting;
                foreach(var go in temporary)if(go!=null)UnityEngine.Object.DestroyImmediate(go);
                if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);
                File.WriteAllText(FallingIterationBuilder.Output+"/validation.txt",report.ToString());Debug.Log(report.ToString());
                if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);
            }
        }
    }
}
