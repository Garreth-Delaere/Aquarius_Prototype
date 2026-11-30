using System;using System.IO;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 public static class Narrative01Evidence
 {
  public static void Capture(Camera camera,string file)
  {
   var target=new RenderTexture(1280,800,24);target.Create();
   try{var request=new RenderPipeline.StandardRequest{destination=target};for(int i=0;i<3;i++)RenderPipeline.SubmitRenderRequest(camera,request);RenderTexture.active=target;var image=new Texture2D(1280,800,TextureFormat.RGB24,false);try{image.ReadPixels(new Rect(0,0,1280,800),0,0);image.Apply();File.WriteAllBytes(file,image.EncodeToPNG());}finally{UnityEngine.Object.DestroyImmediate(image);RenderTexture.active=null;}}
   finally{target.Release();UnityEngine.Object.DestroyImmediate(target);}
  }
  static void View(CavernRescueOnboarding story,Vector3 at,Vector3 target,string name)
  {
   var camera=new GameObject("Temporary rescue evidence camera").AddComponent<Camera>();camera.fieldOfView=58;camera.aspect=1.6f;camera.farClipPlane=100;camera.transform.position=story.tutorial.tutorialSpace.TransformPoint(at);camera.transform.LookAt(story.tutorial.tutorialSpace.TransformPoint(target));
   try{Capture(camera,Narrative01Builder.Output+"/"+name+".png");}finally{UnityEngine.Object.DestroyImmediate(camera.gameObject);}
  }
  public static void Run()
  {
   Directory.CreateDirectory(Narrative01Builder.Output);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();story.Initialize();story.SkipOpening();
   View(story,new Vector3(0,2.1f,-28),new Vector3(0,1,-17.5f),"basic-chamber");
   View(story,new Vector3(3,3.8f,-15),new Vector3(-2.3f,2.1f,-10.5f),"advanced-chamber");
   View(story,new Vector3(-1.4f,3.4f,-12.1f),new Vector3(-3.75f,2.67f,-10.4f),"weakened-spirit");
   View(story,new Vector3(1.5f,3.8f,-11.2f),new Vector3(-1.7f,2.7f,-9.75f),"spirit-pool-trickle");
   // Recovered portrait is an explicitly arranged visual fixture, not proof of the carrying action.
   story.spirit.SetPositionAndRotation(story.pondRestPoint.position,Quaternion.identity);var method=typeof(CavernRescueOnboarding).GetMethod("SetSpiritAppearance",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);method.Invoke(story,new object[]{1f});
   View(story,new Vector3(-.4f,2.7f,-11.5f),new Vector3(-1.55f,1.925f,-9.75f),"partially-rejuvenated-spirit");
   File.WriteAllText(Narrative01Builder.Output+"/evidence.txt","Saved-scene chamber and spirit render captures. Recovered portrait is an arranged visual-state fixture; native-playmode.txt separately validates actual carrying and rejuvenation. Not human playtest evidence.\n");
  }
 }
}
