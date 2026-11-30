using System;using System.Diagnostics;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class Narrative01Performance
 {
  public static void Run()
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();story.Initialize();story.SkipOpening();
   var timer=Stopwatch.StartNew();for(int i=0;i<4000;i++)story.Advance(1f/90,false);timer.Stop();double idle=timer.Elapsed.TotalMilliseconds/4000;
   var body=story.player.GetComponent<CharacterController>();body.enabled=false;story.player.transform.position=story.spiritHome.position+new Vector3(.2f,-.2f,-.5f);body.enabled=true;story.bending.view.transform.LookAt(story.spirit.position);Physics.SyncTransforms();story.Advance(.02f,true);
   if(!story.TryInteract())throw new Exception("Carry benchmark setup failed");timer.Restart();for(int i=0;i<4000;i++)story.Advance(1f/90,true);timer.Stop();double carry=timer.Elapsed.TotalMilliseconds/4000;
   var root=GameObject.Find(Narrative01Builder.Root);int tris=root.GetComponentsInChildren<MeshFilter>().Sum(f=>f.sharedMesh.triangles.Length/3);int lights=root.GetComponentsInChildren<Light>().Length;int colliders=root.GetComponentsInChildren<Collider>().Length;var ps=root.GetComponentInChildren<ParticleSystem>();
   var files=Directory.GetFiles(Narrative01Builder.Folder,"*.wav");long bytes=files.Sum(f=>new FileInfo(f).Length);
   File.WriteAllText(Narrative01Builder.Output+"/performance.txt",$"Editor same-process mean Narrative.Advance CPU: idle={idle:F4}ms, carried={carry:F4}ms, 4000 calls each. Idle unfocused; carried active with one nonalloc sphere cast. Not frame times, GPU, audio DSP or live FPS.\nNew rendered triangles={tris}; static mesh colliders={colliders}; point lights={lights} (shadowless range5); one trickle max={ps.main.maxParticles}, rate={ps.emission.rateOverTime.constant}; no gameplay fluid particles used for trickle.\nFour mono 16kHz PCM placeholders total {bytes} bytes on disk; two narrative AudioSources (one 3D cry/recovery voice plus one quiet ambience loop); no companion AI/navigation, skeletal animation, inventory or new water simulation. Small transient prompt strings/IMGUI remain; no zero-allocation claim. Scene/renderer/light actual FPS requires human target-machine testing.\n");
  }
 }
}
