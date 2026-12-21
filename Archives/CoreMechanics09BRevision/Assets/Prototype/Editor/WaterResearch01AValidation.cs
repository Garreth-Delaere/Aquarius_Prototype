using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class WaterResearch01AValidation
    {
        const string O=WaterResearch01A.O;const float Dt=1f/60;
        static int passed,failed;
        static void Check(bool yes,string message){File.AppendAllText(O+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new Exception(message);passed++;}
        static void Group(string name,Action action){try{action();}catch(Exception e){failed++;File.AppendAllText(O+"/validation.txt",name+": "+e+"\n");}}
        public static void Run(){
            Directory.CreateDirectory(O);File.WriteAllText(O+"/validation.txt","Native arranged inputs/physics and static rendered evidence. Not human freehand or gameplay FPS.\n");File.WriteAllText(O+"/metrics.txt","");passed=failed=0;
            foreach(var mode in new[]{WaterResearchComparison.Variant.A_Droplets,WaterResearchComparison.Variant.B_Continuous,WaterResearchComparison.Variant.C_Hybrid}){var copy=mode;Group(mode.ToString(),()=>Variant(copy));}
            Group("render equivalence and performance",Rendering);
            Group("approved08B baseline regression",()=>{CoreMechanics08BValidation.Run();Check(true,"approved45-check08B controls/impact/combat/freezing/tree regression passes with reference mode");});
            File.AppendAllText(O+"/validation.txt","SUMMARY passes="+passed+" failed groups="+failed+"\n");if(failed>0)throw new Exception(failed+" WaterResearch01A groups failed");
        }
        static CavernRescueOnboarding Setup(WaterResearchComparison.Variant mode){var s=Terrain04C.Arena();s.bending.water.GetComponent<WaterResearchComparison>().variant=mode;return s;}
        static void Variant(WaterResearchComparison.Variant mode){
            var s=Setup(mode);var w=s.bending.water;var origin=new Vector3(7000,34,7000);w.ResetWater();w.AddControlledWater(160,origin);w.SetPrecisionControl(true);
            for(int i=1;i<=180;i++){var target=origin+new Vector3(Mathf.Sin(i*Dt*4)*3,Mathf.Sin(i*Dt*2)*.3f,0);w.SetTarget(target,.95f,4);w.SimulateStep(Dt);}
            Check(w.SelectedCount==160&&w.Droplets.All(d=>Finite(d.position)&&Finite(d.velocity)),mode+" repeated Ctrl reversals preserve finite moving units");
            w.LeadingMotion(out var p,out var v,out _);Check(Vector3.Distance(p,w.SmoothedTarget)<2,mode+" leading water follows fast locked gestures");
            var last=w.SmoothedTarget;for(int i=0;i<120;i++){w.SetTarget(last,0,4);w.SimulateStep(Dt);}
            float span=Combat06B.Span(w);Check(span<1.5f&&w.SculptedLength<.5f,mode+" stopping rapidly recollects the physical water");
            var before=w.Droplets.Select(d=>d.position).ToArray();for(int i=0;i<60;i++){w.SetTarget(last,0,4);w.SimulateStep(Dt);}Check(w.Droplets.Select((d,i)=>Vector3.Distance(d.position,before[i])).Average()>.015f,mode+" gathered water retains actual organic internal movement");
            Check(w.PrecisionControlActive,mode+" Ctrl profile remains active without altering ordinary camera code");
            // Same slow deliberate shape, real ice/collider and native motor gap crossing in every variant.
            s=Setup(mode);w=s.bending.water;origin=new Vector3(7000,30.23f,7000);w.ResetWater();w.AddControlledWater(160,origin);Vector3 end=origin;
            for(int i=1;i<=480;i++){end=origin+Vector3.right*(1.2f*i/60);w.SetTarget(end,.05f,4);w.SimulateStep(Dt);}float beforeFreeze=Combat06B.Span(w);Check(beforeFreeze>7,mode+" slow deliberate gestures retain long bridge construction");
            for(int i=0;i<300&&w.IsHeld;i++){w.AdvanceProgressiveFreeze(true,Dt);w.SetTarget(end,0,4);w.SimulateStep(Dt);}
            Check(!w.IsHeld&&w.FrozenStructures.Sum(f=>f.Snapshot.Count)==160,mode+" progressive ice captures all160 simulated units");
            GameObject.Find("04C damage test floor").SetActive(false);Terrain03C.Box("Research bridge start",new Vector3(7000,29.5f,7000),new Vector3(3,1,5));float destination=end.x-.4f;Terrain03C.Box("Research bridge landing",new Vector3(destination,29.5f,7000),new Vector3(3,1,5));Physics.SyncTransforms();Terrain03C.Pose(s,new Vector3(7000,30.03f,7000),new Vector3(destination,30.03f,7000));int support=0;bool arrived=false;
            for(int i=0;i<1000;i++){var delta=new Vector3(destination-s.player.transform.position.x,0,0);if(delta.magnitude<.5f){arrived=true;break;}s.player.transform.rotation=Quaternion.LookRotation(delta);s.player.SimulateMovement(Vector2.up,i==0,Dt);if(Physics.Raycast(s.player.transform.position+Vector3.up*.25f,Vector3.down,out var h,1.2f)&&w.FrozenStructures.Any(f=>f.Surface.Collision==h.collider))support++;}
            Check(arrived&&support>30,mode+" native player walks across actual gap using slowly shaped ice");
            // Identical physical impact input must remain independent of representation.
            s=Setup(mode);var tree=UnityEngine.Object.FindObjectsByType<WaterBreakableTree>(FindObjectsSortMode.None).First();tree.story=null;var capsule=WaterContactCapsule.From(tree.contacts[0]);w=s.bending.water;w.ResetWater();w.AddControlledWater(160,(capsule.Bottom+capsule.Top)*.5f);CoreMechanics08B.Motion(w,(capsule.Bottom+capsule.Top)*.5f,Vector3.right*10);tree.Simulate(.08f);
            Check(tree.Broken&&w.SelectedCount==160,mode+" powerful environmental break preserves water quantity");
            File.AppendAllText(O+"/metrics.txt",mode+" stationary span="+span+" slow bridge span="+beforeFreeze+" ice support frames="+support+"\n");
        }
        static bool Finite(Vector3 v)=>!float.IsNaN(v.x)&&!float.IsNaN(v.y)&&!float.IsNaN(v.z)&&!float.IsInfinity(v.x)&&!float.IsInfinity(v.y)&&!float.IsInfinity(v.z);
        static void Rendering(){
            var s=Setup(WaterResearchComparison.Variant.A_Droplets);var w=s.bending.water;var profile=w.GetComponent<WaterResearchComparison>();var renderer=w.GetComponent<WaterDropletRenderer>();var origin=new Vector3(7000,34,7000);w.ResetWater();w.AddControlledWater(160,origin);w.SetPrecisionControl(true);
            for(int i=0;i<100;i++){w.SetTarget(origin+new Vector3(i*.045f,Mathf.Sin(i*.018f),Mathf.Sin(i*.04f)),.8f,4);w.SimulateStep(Dt);}
            var data=w.Droplets.ToArray();float reserve=-1;var camera=new GameObject("Temporary research evidence").AddComponent<Camera>();camera.fieldOfView=55;camera.transform.position=origin+new Vector3(2.5f,2,-6);camera.transform.LookAt(origin+new Vector3(2.5f,0,0));
            foreach(WaterResearchComparison.Variant mode in Enum.GetValues(typeof(WaterResearchComparison.Variant))){
                profile.variant=mode;for(int i=0;i<5;i++)renderer.Show(w);Check(w.Droplets.Select((d,i)=>d.position==data[i].position&&d.velocity==data[i].velocity).All(x=>x)&&w.SelectedCount==160,"live switch "+mode+" changes no physical position, momentum or quantity");
                Check(renderer.LeadingSurfaceVisible==(mode==WaterResearchComparison.Variant.CurrentRibbonReference||mode==WaterResearchComparison.Variant.B_Continuous||mode==WaterResearchComparison.Variant.C_Hybrid),mode+" selects intended bounded surface");
                if(reserve<0)reserve=renderer.LeadingVisualRadius;else Check(Mathf.Abs(renderer.LeadingVisualRadius-reserve)<.00001f,mode+" preserves identical guide boundary reserve");
                Check(renderer.SecondaryCount<=64&&renderer.LeadingSurfaceTriangles<=768,mode+" retains fixed geometry and secondary budgets");
                if(mode==WaterResearchComparison.Variant.A_Droplets||mode==WaterResearchComparison.Variant.OriginalDropletReference)Check(renderer.DisplayedDroplets==160,mode+" visibly renders each original simulated unit");
                if(mode==WaterResearchComparison.Variant.C_Hybrid)Check(renderer.DisplayedDroplets>0&&renderer.DisplayedDroplets<160,"hybrid exposes a subset of real simulated droplets");
                Narrative01Evidence.Capture(camera,O+"/"+mode+".png");
                for(int i=0;i<50;i++)renderer.Show(w);long bytes=GC.GetAllocatedBytesForCurrentThread();var watch=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<200;i++)renderer.Show(w);watch.Stop();long allocated=GC.GetAllocatedBytesForCurrentThread()-bytes;
                File.AppendAllText(O+"/metrics.txt",mode+" renderer-only ms/call="+watch.Elapsed.TotalMilliseconds/200+" managed bytes/200 calls="+allocated+" displayed="+renderer.DisplayedDroplets+"\n");Check(allocated<2048,mode+" warmed rendering avoids per-frame managed allocations");
            }
            UnityEngine.Object.DestroyImmediate(camera.gameObject);
            File.WriteAllText(O+"/evidence.txt","Matching cameras and identical simulated positions for all five render modes. Static native render, not human freehand or live FPS. Renderer-only warm timings exclude simulation, GPU and whole-game cost.\n");
        }
    }
}
