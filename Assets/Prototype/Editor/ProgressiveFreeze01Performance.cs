using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Diagnostics;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class ProgressiveFreeze01Performance
    {
        [MenuItem("Aquarius/Progressive Freeze 01/Compare Equal Water Cost")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var previous=EditorSceneManager.GetSceneManagerSetup();var report=new StringBuilder();WaterStream water=null;
            Directory.CreateDirectory(ProgressiveFreeze01Builder.Output);
            try
            {
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();
                int defaultCap=water.maximumPartialStructures;water.maximumPartialStructures=24;
                int baselineMeshes=Resources.FindObjectsOfTypeAll<Mesh>().Count(m=>m.name=="Frozen water surface");
                foreach(int masses in new[]{1,4})foreach(bool partial in new[]{false,true,true,false})
                {
                    water.ResetWater();var build=new Stopwatch();
                    for(int mass=0;mass<masses;mass++)
                    {
                        Wait(water);Vector3 tail=ProgressiveFreeze01Validation.Origin+Vector3.forward*(mass*6);
                        ProgressiveFreeze01Validation.Arrange(water,tail,tail+Vector3.forward*6);
                        if(partial)for(int i=0;i<3;i++)
                        {
                            if(i>0)Wait(water);build.Start();bool ok=water.FreezeTail();build.Stop();
                            if(!ok)throw new InvalidOperationException(water.PartialFreezeMessage);
                        }
                        build.Start();bool frozen=water.FreezeHeld();build.Stop();if(!frozen)throw new InvalidOperationException(water.FreezeMessage);
                    }
                    int pieces=water.FrozenCount,units=water.FrozenStructures.Sum(f=>f.Snapshot.Count);
                    int triangles=water.FrozenStructures.Sum(f=>f.Surface.Collision.sharedMesh.triangles.Length/3);
                    var anchors=new Stopwatch();
                    for(int pass=0;pass<3;pass++){anchors.Start();foreach(var ice in water.FrozenStructures)ice.CheckAnchoring();anchors.Stop();}
                    report.AppendLine($"{(partial?"Partial":"Full")}, {units} units: {pieces} pieces / {triangles} triangles; commit CPU {build.Elapsed.TotalMilliseconds:F3} ms; all-piece anchor sweep {anchors.Elapsed.TotalMilliseconds/3:F3} ms.");
                    water.ResetWater();
                    if(water.FrozenCount!=0||water.PartialStructureCount!=0||Resources.FindObjectsOfTypeAll<Mesh>().Count(m=>m.name=="Frozen water surface")!=baselineMeshes)throw new InvalidOperationException("Repeated stress case leaked frozen resources");
                }
                report.AppendLine($"PASS: equal 160/640-unit ABBA cases repeatedly construct and clean all meshes/colliders/objects. Default partial cap={defaultCap}; deliberate 640-unit stress temporarily raises it to 24 (12 partial + 4 full structures). Shared materials; no per-frame construction. Existing independent lifetime/melting tests run separately.");
                report.AppendLine("METHOD: same Unity process; native mesh cooking/physics queries invoked from Editor; floating neighboring sculpting fixtures, 3 anchor sweeps/case; fluid shaping wait excluded from commit time. First cases include warmup. Timings are CPU operation samples, not frame times/live FPS or a freehand route. Accumulating pieces costs more than committing equal water as one mesh; target-machine testing remains required.");
            }
            catch(Exception e){report.AppendLine("FAIL: "+e);UnityEngine.Debug.LogException(e);}
            finally{if(water!=null)water.ResetWater();File.WriteAllText(ProgressiveFreeze01Builder.Output+"/performance.txt",report.ToString());UnityEngine.Debug.Log(report.ToString());if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);}
        }
        static void Wait(WaterStream water){for(int i=0;i<25;i++)water.SimulateStep(1f/90);}
    }
}
