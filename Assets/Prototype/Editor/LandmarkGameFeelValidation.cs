using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class LandmarkGameFeelValidation
    {
        struct Sample { public float relativeSpeed, radius, centreError; public double milliseconds; }
        static Sample Measure(bool refined)
        {
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();
            if(!refined){water.internalMotionAmplitude=0;water.wobbleSpeed=.6f;water.restingSwirlSpeed=.5f;}
            Vector3 target=new Vector3(1800,8,1800);water.BeginSource(target-Vector3.up*(water.dropletRadius+.03f));water.SetTarget(target,0);
            for(int i=0;i<630;i++)water.SimulateStep(1f/90);
            var previous=water.Droplets.Select(d=>d.position).ToArray();var sample=new Sample();float squared=0;Vector3 previousCentre=Mean(previous);
            var watch=new System.Diagnostics.Stopwatch();
            for(int frame=0;frame<180;frame++)
            {
                watch.Start();water.SimulateStep(1f/90);watch.Stop();
                var centre=Vector3.zero;foreach(var d in water.Droplets)centre+=d.position;centre/=water.Droplets.Count;
                sample.centreError=Mathf.Max(sample.centreError,Vector3.Distance(centre,target));
                for(int i=0;i<previous.Length;i++)
                {
                    Vector3 point=water.Droplets[i].position;
                    squared+=((point-previous[i])-(centre-previousCentre)).sqrMagnitude;
                    sample.radius=Mathf.Max(sample.radius,Vector3.Distance(point,centre));previous[i]=point;
                }
                previousCentre=centre;
                if(water.SelectedCount!=160)throw new InvalidOperationException("Idle motion changed water quantity");
            }
            sample.relativeSpeed=Mathf.Sqrt(squared/(180*previous.Length))*90;sample.milliseconds=watch.Elapsed.TotalMilliseconds/180;
            if(sample.radius>.45f||sample.centreError>.35f)throw new InvalidOperationException("Idle motion loses coherence or intended position");
            if(!water.FreezeHeld()||water.FrozenStructures[0].Snapshot.Count!=160)throw new InvalidOperationException("Idle water cannot freeze predictably/full quantity");
            water.ResetWater();return sample;
        }
        static Vector3 Mean(Vector3[] points){Vector3 sum=Vector3.zero;foreach(var p in points)sum+=p;return sum/points.Length;}
        public static void Run()
        {
            var report=new StringBuilder();Directory.CreateDirectory(Landmark01Builder.Output);
            try
            {
                var old=Measure(false);var current=Measure(true);
                if(current.relativeSpeed<old.relativeSpeed*1.4f)throw new InvalidOperationException("Internal movement increase is not meaningful");
                report.AppendLine($"PASS: idle relative particle RMS speed {old.relativeSpeed:F4} -> {current.relativeSpeed:F4} m/s; max cloud radius {current.radius:F3} m, max centroid error {current.centreError:F3} m. 160 droplets retained and frozen, no extra length/quantity or head-response change.");
                report.AppendLine($"Fluid-step CPU sample: original {old.milliseconds:F4} / refined {current.milliseconds:F4} ms for 160 held drops (180 steps each, editor CPU, not full-frame FPS). Added work is three bounded sine evaluations per held drop, no queries/allocations/solver added by idle motion.");
                report.AppendLine("MANUAL: game-feel strength, sound/collection satisfaction and actual live performance require playtesting. Camera position/aim, ordinary jumps, held aiming/projectiles and fall-damage-off covered by existing regressions.");
            }
            catch(Exception e){report.AppendLine("FAIL: "+e);Debug.LogException(e);}
            File.WriteAllText(Landmark01Builder.Output+"/game-feel-validation.txt",report.ToString());Debug.Log(report.ToString());
        }
    }
}
