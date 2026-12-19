using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class Combat05B {
 public const string O="Builds/Combat05B";
 public static void Apply(){Directory.CreateDirectory(O);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;var ids=new List<string>();
 foreach(var g in e.population){g.slowLiquidDamage=24;g.strongLiquidDamage=60;g.minimumDamageSpeed=2.2f;g.strongWaterSpeed=6;g.redirectAttackAngle=55;g.impactRearmTime=.08f;g.liquidDamageInterval=.12f;g.velocityTransfer=1.4f;g.maximumWaterKnockback=14;g.knockbackDeceleration=5.5f;g.enableFreezingDamage=false;g.enableTacticalFreezing=true;g.freezeDuration=6;g.thawGraceDuration=3;g.hardImpactSpeed=4;Track(g,ids);}
 var feel=s.player.GetComponent<WaterGameFeel>();feel.hardHitstopDuration=.028f;feel.hardFeedbackInterval=.1f;feel.hardCameraImpulse=.09f;Track(feel,ids);
 var renderer=s.bending.water.GetComponent<WaterDropletRenderer>();renderer.visualSizeMultiplier=1.55f;renderer.smallBodyScale=.85f;renderer.gatheredBodyScale=1.15f;renderer.maximumVisualStretch=.95f;renderer.velocityVisualStretch=.12f;renderer.contactSpread=.22f;Track(renderer,ids);
 e.soundscape.lowImpactBlend=.8f;Track(e.soundscape,ids);e.combatAdviceDuration=8;Track(e,ids);
 EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());File.WriteAllLines(O+"/changed.txt",ids);
 Combat05BValidation.Run();
 }
 public static void EvidenceAndPlay(){Capture();Combat05BPlaySmoke.Start();}
 public static void ValidateAndCapture(){Combat05BValidation.Run();Capture();}
 public static void Capture(){
 var s=Terrain03C.Setup();var at=new Vector3(18,0,6);if(Physics.Raycast(at+Vector3.up*100,Vector3.down,out var hit,200,~0,QueryTriggerInteraction.Ignore))at.y=hit.point.y;
 var e=s.player.GetComponent<CombatSurvival>().encounter;var g=e.population.First(x=>x.meleeVariant==FireGhoul.MeleeVariant.Standard);g.gameObject.SetActive(true);g.Initialize();g.ResetEnemy();var cc=g.GetComponent<CharacterController>();cc.enabled=false;g.transform.SetPositionAndRotation(at,Quaternion.Euler(0,180,0));cc.enabled=true;
 var cam=new GameObject("Temporary combat05B evidence camera").AddComponent<Camera>();cam.fieldOfView=65;cam.farClipPlane=350;cam.transform.position=at+new Vector3(2,2,-5);cam.transform.LookAt(at+Vector3.up);g.appearance.view=cam;
 var w=s.bending.water;w.Initialize();w.ResetWater();w.AddControlledWater(160,at+Vector3.up);var drops=(List<WaterStream.Droplet>)w.Droplets;
 for(int j=0;j<drops.Count;j++){float t=j/(float)(drops.Count-1);var d=drops[j];d.position=at+new Vector3(2.2f*Mathf.Sin(t*Mathf.PI),1+Mathf.Sin(t*Mathf.PI)*.4f,-3.5f*t);d.velocity=new Vector3(-5,0,3);drops[j]=d;}
 var renderer=w.GetComponent<WaterDropletRenderer>();float size=renderer.visualSizeMultiplier,small=renderer.smallBodyScale,big=renderer.gatheredBodyScale,stretch=renderer.maximumVisualStretch,velocityStretch=renderer.velocityVisualStretch;
 renderer.visualSizeMultiplier=1.3f;renderer.smallBodyScale=renderer.gatheredBodyScale=1;renderer.maximumVisualStretch=1.5f;renderer.velocityVisualStretch=.18f;renderer.Show(w);Narrative01Evidence.Capture(cam,O+"/water-before.png");
 renderer.visualSizeMultiplier=size;renderer.smallBodyScale=small;renderer.gatheredBodyScale=big;renderer.maximumVisualStretch=stretch;renderer.velocityVisualStretch=velocityStretch;renderer.Show(w);Narrative01Evidence.Capture(cam,O+"/water-after.png");
 w.ResetWater();ProgressiveFreeze01Validation.Arrange(w,at+new Vector3(0,.95f,-.2f),at+new Vector3(0,.95f,.2f));s.bending.ProcessPrimaryClick();for(int j=0;j<600&&w.IsHeld;j++)s.bending.ProcessGameplayInput(true,false,false,Vector2.zero,0,1f/60,s.bending.CompleteFreezeActive);
 g.appearance.Animate(1f/60);Narrative01Evidence.Capture(cam,O+"/tactical-freeze.png");File.WriteAllText(O+"/evidence.txt","Native scene renders with arranged water positions and an actual progressive freeze. Not human freehand. Enemy frozen="+g.IsFrozen+" health="+g.RemainingHealth+". Temporary evidence scene was not saved.");UnityEngine.Object.DestroyImmediate(cam.gameObject);
 }
 static void Track(UnityEngine.Object o,List<string> ids){EditorUtility.SetDirty(o);ids.Add(unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId).ToString());}
 }
}
