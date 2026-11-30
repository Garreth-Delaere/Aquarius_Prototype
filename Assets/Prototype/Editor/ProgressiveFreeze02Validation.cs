using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Aquarius.Prototype.Editor
{
    public static class ProgressiveFreeze02Validation
    {
        public const string Output="Builds/ProgressiveFreeze02Preview";
        static void Need(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
        [MenuItem("Aquarius/Progressive Freeze 02/Validate Continuous Freezing")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var previous=EditorSceneManager.GetSceneManagerSetup();var report=new StringBuilder();Directory.CreateDirectory(Output);
            try
            {
                foreach(string scene in new[]{ValleySceneBuilder.ScenePath,IsolatedStartingAreaBuilder.ScenePath})
                foreach(float dt in new[]{1f/30,1f/60,1f/144})
                {
                    EditorSceneManager.OpenScene(scene);var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();
                    water.maximumPartialStructures=1;
                    ProgressiveFreeze01Validation.Arrange(water,ProgressiveFreeze01Validation.Origin,ProgressiveFreeze01Validation.Origin+Vector3.forward*6);
                    var ordered=water.Droplets.Select(d=>d.position).ToArray();float time=0;int frozen=0;Vector3[] old=null;
                    for(int frame=0;frame<180&&water.IsHeld;frame++)
                    {
                        int n=water.AdvanceProgressiveFreeze(true,dt);time+=dt;
                        if(n==0)continue;frozen+=n;
                        Need(water.FrozenCount==1,"Normal body exceeded single growing structure");
                        var ice=water.FrozenStructures[0];
                        Need(ice.Snapshot.Select(d=>d.position).SequenceEqual(ordered.Take(frozen)),"Front did not consume leading-tip prefix in order");
                        Need(water.SelectedCount+ice.Snapshot.Count==160,"Water accounting");
                        var vertices=ice.Surface.Collision.sharedMesh.vertices;
                        if(old!=null)Need(vertices.Take(old.Length).SequenceEqual(old),"Committed geometry moved while growing");old=vertices;
                        Need(ice.IsSolid,"Collision unavailable during growth");
                        if(frozen<160)
                        {
                            int before=water.SelectedCount;water.AdvanceProgressiveFreeze(false,dt);
                            for(int k=0;k<3;k++)water.AdvanceProgressiveFreeze(false,dt);
                            Need(water.SelectedCount==before,"Release continued freezing");
                        }
                    }
                    Need(frozen==160&&!water.IsHeld&&water.FrozenCount==1,"Hold failed to freeze full body");
                    // Pause clears fractional credit; this interrupted test takes longer than uninterrupted .8s.
                    Need(time<1.2f,"Freezing unexpectedly slow");
                    Need(water.Melt(water.FrozenStructures[0])&&water.Droplets.Count==160,"Manual melt lost/duplicated units");water.ResetWater();
                    Need(water.PartialStructureCount==0&&water.FrozenCount==0,"Cleanup/count leak");
                    report.AppendLine($"PASS {scene} {1/dt:F0} Hz: tip-prefix direction, pause/resume, entire 160 units in one object despite cap=1, fixed old vertices, immediate collision, exact manual melt, cleanup. Active input time {time:F3}s.");
                }
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var input=UnityEngine.Object.FindFirstObjectByType<StreamManipulator>();var w=input.water;w.Initialize();w.ResetWater();
                ProgressiveFreeze01Validation.Arrange(w,ProgressiveFreeze01Validation.Origin,ProgressiveFreeze01Validation.Origin+Vector3.forward*6);
                input.portableWater.Initialize();int reserve=input.portableWater.StoredQuantity;
                for(int i=0;i<12;i++)input.ProcessBendingInput(true,false,false,new Vector2(3,1),i==1?1:0,1f/60,false,false,false,false,true);
                Need(w.SelectedCount<160&&w.SelectedCount>0&&w.IsHeld,"Native continuous input not wired");Need(input.portableWater.StoredQuantity==reserve,"C spent gourd automatically");
                int count=w.SelectedCount;input.ProcessBendingInput(true,false,false,Vector2.zero,0,1f/60,false,false,false,false,false);
                Need(w.SelectedCount==count,"C release froze units");Need(w.FreezeHeld(),"F remainder failed");Need(w.FrozenStructures.Sum(s=>s.Snapshot.Count)==160,"F transition total");
                report.AppendLine("PASS: continuous input preserves guiding/scroll path, does not spend reserve without Q; release stops and F finishes remainder.");
                w.ResetWater();input.portableWater.gateWithTutorial=false;
                ProgressiveFreeze01Validation.Arrange(w,ProgressiveFreeze01Validation.Origin,ProgressiveFreeze01Validation.Origin+Vector3.forward*6);
                reserve=input.portableWater.StoredQuantity;
                for(int i=0;i<300&&(w.IsHeld||input.portableWater.StoredQuantity>0);i++)
                    input.ProcessBendingInput(true,false,false,new Vector2(5,0),0,1f/60,false,true,false,false,true);
                Need(!w.IsHeld&&input.portableWater.StoredQuantity==0&&w.FrozenStructures.Sum(s=>s.Snapshot.Count)==160+reserve,"Explicit Q+C accounting or completion failed");
                report.AppendLine("PASS: explicit simultaneous Q+C adds the finite reserve and freezes all initial plus drawn units without duplication; C alone does not draw.");
                w.ResetWater();
                var sensory=input.GetComponent<PlayerSensoryFeedback>();Need(sensory!=null,"Sensory component missing");sensory.Initialize();
                foreach(var pair in new[]{("Grass floor",PlayerSensoryFeedback.SurfaceKind.Grass),("Rock",PlayerSensoryFeedback.SurfaceKind.Rock),("Dirt",PlayerSensoryFeedback.SurfaceKind.Dirt),("Puddle",PlayerSensoryFeedback.SurfaceKind.Water)})
                {var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);obj.name=pair.Item1;Need(sensory.Classify(obj.GetComponent<Collider>())==pair.Item2,"Surface classification "+pair.Item1);UnityEngine.Object.DestroyImmediate(obj);}
                sensory.Burst(ProgressiveFreeze01Validation.Origin,1,PlayerSensoryFeedback.SurfaceKind.Dirt);Need(sensory.LandingBurstCount==1,"Landing burst");sensory.ResetFeedback();Need(sensory.WindVolume==0,"Wind reset");
                report.AppendLine("PASS: four surface categories, reusable landing burst and wind reset. Actual audio sound/comfort and freehand continuity require human playtesting.");
                w.ResetWater();File.WriteAllText(Output+"/validation.txt",report.ToString());
            }
            catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText(Output+"/validation.txt",report.ToString());throw;}
            finally{if(previous.Any(s=>s.isLoaded))EditorSceneManager.RestoreSceneManagerSetup(previous);}
        }
    }
}
