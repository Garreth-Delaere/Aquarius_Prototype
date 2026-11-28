using System;using System.IO;using System.Collections.Generic;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 public static class IceLifecycle01Builder
 {
  public const string Output="Builds/IceLifecycle01Preview";
  public static void Build(){var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);if(GameObject.Find("Ice Lifecycle 01 - Applied")!=null)return;
   var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.gradualIceMelting=true;water.frozenWaterLifetime=30;water.iceMeltingDuration=10;water.tutorialFrozenWaterLifetime=60;water.tutorialIceMeltingDuration=20;water.iceMeltStages=16;water.maximumIceColliderUpdatesPerFrame=2;water.reclaimAutomaticallyExpiredIce=false;
   var surface=water.GetComponent<WaterIceSurface>();surface.minimumPlatformWidth=1.6f;surface.maximumPlatformWidth=2.4f;surface.sideFlare=.18f;
   var fx=UnityEngine.Object.FindFirstObjectByType<PlayerFallPresentation>();string before="Shake "+fx.shakeStartSpeed+" / "+fx.shakeFullSpeed+" m/s, amplitude "+fx.shakeAmplitude+" m. Lines "+fx.speedLinesStartSpeed+" / "+fx.speedLinesFullSpeed+" m/s, opacity "+fx.maximumLineOpacity+", count "+fx.lineCount+", length "+fx.maximumLineLength+", thickness "+fx.maximumLineThickness;
   fx.shakeStartSpeed=7.5f;fx.shakeFullSpeed=22;fx.shakeAmplitude=.038f;fx.speedLinesStartSpeed=6.8f;fx.speedLinesFullSpeed=22;fx.maximumLineOpacity=.78f;fx.lineCount=56;fx.maximumLineLength=.32f;fx.maximumLineThickness=4;
   UnityEngine.Object.FindFirstObjectByType<PlayerFallDamage>().enableFallDamage=false;
   new GameObject("Ice Lifecycle 01 - Applied");EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Directory.CreateDirectory(Output);File.WriteAllText(Output+"/settings-before.txt",before);
  }
  public static void Capture(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Output);ShaderUtil.allowAsyncCompilation=false;
   var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();water.tutorialLifetimeSpace=null;
   var points=(List<WaterStream.Droplet>)water.Droplets;water.BeginSource(new Vector3(1900,4,1900));for(int i=0;i<180;i++)water.SimulateStep(1f/90);
   for(int i=0;i<points.Count;i++){var d=points[i];d.position=new Vector3(1900+(i%5-2)*.07f,4,1900+(i/5)*.16f);d.velocity=Vector3.zero;points[i]=d;}
   if(!water.FreezeHeld())throw new Exception(water.FreezeMessage);var ice=water.FrozenStructures[0];ice.CheckAnchoring();
   var go=new GameObject("Temporary ice lifecycle camera");var camera=go.AddComponent<Camera>();camera.fieldOfView=55;camera.aspect=1.6f;camera.nearClipPlane=.05f;camera.farClipPlane=100;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.08f,.12f,.16f);
   camera.transform.position=new Vector3(1904,6,1896);camera.transform.LookAt(new Vector3(1900,4,1902.5f));var rt=new RenderTexture(1440,900,24);rt.Create();
   try{Shot(camera,rt,"01-stable-wide");ice.AdvanceLifetime(25);Shot(camera,rt,"02-half-melted");ice.AdvanceLifetime(3.2f);Shot(camera,rt,"03-late-melt");ice.AdvanceLifetime(2);Shot(camera,rt,"04-expired");}
   finally{rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);water.ResetWater();}
  }
  static void Shot(Camera camera,RenderTexture rt,string name){var request=new RenderPipeline.StandardRequest{destination=rt};if(!RenderPipeline.SupportsRenderRequest(camera,request))throw new Exception("Render unsupported");RenderPipeline.SubmitRenderRequest(camera,request);RenderPipeline.SubmitRenderRequest(camera,request);RenderTexture.active=rt;var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);try{image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();foreach(var p in image.GetPixels32())if(p.r>200&&p.b>200&&p.g<50)throw new Exception("Shader error");File.WriteAllBytes(Output+"/"+name+".png",image.EncodeToPNG());}finally{RenderTexture.active=null;UnityEngine.Object.DestroyImmediate(image);}}
 }
}
