using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Aquarius.Prototype.Editor
{
    public static class ProgressiveImpact01Validation
    {
        public static void Run()
        {
            var report=new StringBuilder();InputActionAsset actions=null;
            try
            {
                foreach(float dt in new[]{1f/30,1f/60,1f/144})
                {
                    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();
                    typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(player,null);
                    actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(player);
                    var body=player.GetComponent<CharacterController>();var fx=player.GetComponent<PlayerFallPresentation>();var bob=player.GetComponent<FirstPersonHeadBob>();var landing=player.GetComponent<PlayerFallDamage>();
                    fx.Initialize();bob.Initialize();var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(3100,-.1f,3100);floor.transform.localScale=new Vector3(100,.2f,100);
                    player.ResetPlayer();body.enabled=false;player.transform.position=new Vector3(3100,20,3100);body.enabled=true;Physics.SyncTransforms();fx.ResetEffects();
                    int events=landing.LandingCount,resets=player.ResetVersion;float health=landing.Health;float first=0,firstCamera=0,rebound=0,age=0,z=0;bool hit=false;
                    for(int i=0;i<Mathf.CeilToInt(5/dt);i++)
                    {
                        Quaternion rotation=bob.cameraTransform.localRotation;player.SimulateMovement(hit?Vector2.up:Vector2.zero,false,dt);fx.Simulate(dt,true);bob.Simulate(dt,true);
                        if(!hit&&landing.LandingCount>events){hit=true;first=fx.ImpactOffset;firstCamera=bob.CombinedOffset.y;z=player.transform.position.z;}
                        if(hit){age+=dt;rebound=Mathf.Min(rebound,fx.ImpactOffset);}
                        if(Quaternion.Angle(rotation,bob.cameraTransform.localRotation)>.001f||bob.CombinedOffset.magnitude>bob.maximumCameraOffset+.001f)throw new Exception("Impact changes aim or escapes camera cap");
                        if(hit&&age>1)break;
                    }
                    if(!hit||first<.31f||firstCamera>-.30f||rebound>-.005f)throw new Exception($"Missing sharp contact/downward jolt/damped rebound: {first}/{firstCamera}/{rebound}");
                    if(landing.LandingCount!=events+1||player.transform.position.z<z+1||player.ResetVersion!=resets||landing.Health!=health||landing.enableFallDamage)throw new Exception("Impact repeats, punishes, or delays movement");
                    if(Mathf.Abs(fx.ImpactOffset)>.001f)throw new Exception("Impact did not recover");
                    report.AppendLine($"PASS: {Mathf.RoundToInt(1/dt)} Hz severe landing: first contact impact {first:F3} m / applied Y {firstCamera:F3} m, small damped rebound {rebound:F3} m; one event, immediate walking, no aim/capsule/health/reset change, recovered within duration.");
                    UnityEngine.Object.DestroyImmediate(actions);actions=null;
                }
                report.AppendLine("Safe pond softness, normal/buffered jump protection, effect toggles, held-water attenuation and varied landing surfaces covered by existing falling/jump regressions. Perceived severity/comfort remains human validation.");
            }
            catch(Exception e){report.AppendLine("FAIL: "+e);Debug.LogException(e);}
            finally{if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);File.WriteAllText(ProgressiveFreeze01Builder.Output+"/impact-validation.txt",report.ToString());Debug.Log(report.ToString());}
        }
    }
}
