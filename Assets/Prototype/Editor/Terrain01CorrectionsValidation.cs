using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class Terrain01CorrectionsValidation
    {
        const float Dt=1f/60;
        static int failures;static string Output=>Terrain01Corrections.Output;
        static void Check(bool yes,string message){File.AppendAllText(Output+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new Exception(message);}
        static void Group(string name,Action action){try{action();}catch(Exception ex){failures++;File.AppendAllText(Output+"/validation.txt","GROUP FAILURE "+name+": "+ex+"\n");}}
        static CavernRescueOnboarding Setup(){var s=Frozone03Validation.SetupChamber();s.enabled=true;s.fountainChapter.Initialize();s.player.GetComponent<CombatSurvival>().Initialize();s.player.GetComponent<CombatSurvival>().encounter.Initialize();return s;}
        public static void Run()
        {
            Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Terrain01 playtest corrections: arranged input, native capsule/physics and geometric probes, not human freehand.\n");failures=0;
            Group("headbob",Headbob);Group("watershed and geography",Geography);Group("cave",Cave);Group("water support and regional pursuit",NetworkInspection);
            Group("approved chapter and combat",()=>{SpiritFountain01Validation.Run();Check(true,"fountain access/rescue/name/completion, cavern and Combat04D/prior regression chain pass");});
            if(failures>0)throw new Exception(failures+" correction validation groups failed");
        }
        static float Bob(float angle,bool sprint,bool held)
        {
            var s=Setup();s.enabled=false;s.player.ExternalInputBlocked=false;
            var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Temporary native camera slope test";floor.transform.position=new Vector3(5000,30,5000);floor.transform.localScale=new Vector3(24,1,80);floor.transform.rotation=Quaternion.Euler(-angle,0,0);
            Physics.SyncTransforms();var cc=floor.GetComponent<Collider>();cc.Raycast(new Ray(new Vector3(5000,100,4990),Vector3.down),out var hit,150);
            SpiritFountain01Validation.Pose(s,hit.point+Vector3.up*.03f,hit.point+Vector3.forward*3);
            if(held)s.bending.water.AddControlledWater(160,s.player.transform.position+Vector3.forward*2);
            for(int i=0;i<30;i++){s.player.SimulateMovement(Vector2.up,false,Dt,sprint);s.cameraOwner.Simulate(Dt,true);}
            int steps=s.cameraOwner.StepCount;float sum=0,maximum=0;int samples=0;float start=s.player.transform.position.y;
            for(int i=0;i<180;i++)
            {
                s.player.SimulateMovement(Vector2.up,false,Dt,sprint);s.cameraOwner.Simulate(Dt,true);sum+=s.cameraOwner.CurrentOffset.y*s.cameraOwner.CurrentOffset.y;maximum=Mathf.Max(maximum,s.cameraOwner.CurrentOffset.magnitude);samples++;
                if(s.cameraOwner.CombinedOffset.magnitude>s.cameraOwner.maximumCameraOffset+.0001f)throw new Exception("Camera exceeds approved bounded offset");
            }
            Check(s.cameraOwner.StepCount-steps>=(sprint?8:4)&&sum>0,"walking cadence remains active on slope "+angle+" sprint="+sprint+" held="+held);
            Check(maximum<=Mathf.Sqrt(s.cameraOwner.verticalAmplitude*s.cameraOwner.verticalAmplitude+s.cameraOwner.lateralAmplitude*s.cameraOwner.lateralAmplitude)*s.cameraOwner.sprintAmplitudeMultiplier+.002f,"slope elevation never becomes additional bob amplitude");
            File.AppendAllText(Output+"/headbob.txt",$"angle={angle} sprint={sprint} held={held} RMS={Mathf.Sqrt(sum/samples):F5} steps={s.cameraOwner.StepCount-steps} rise={s.player.transform.position.y-start:F2}\n");
            return Mathf.Sqrt(sum/samples);
        }
        static void Headbob()
        {
            File.WriteAllText(Output+"/headbob.txt","");foreach(float a in new[]{0f,15f,25f,-15f,-25f})foreach(bool sprint in new[]{false,true})Bob(a,sprint,false);
            float normal=Bob(15,true,false),bending=Bob(15,true,true);Check(bending<normal*.4f&&bending>normal*.1f,"approved reduced bob while waterbending preserved");
            var s=Setup();s.enabled=false;s.player.ExternalInputBlocked=false;var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(5000,29.5f,5000);floor.transform.localScale=new Vector3(20,1,20);Physics.SyncTransforms();SpiritFountain01Validation.Pose(s,new Vector3(5000,30.05f,5000),new Vector3(5000,30,5005));
            for(int i=0;i<20;i++)s.player.SimulateMovement(Vector2.zero,false,Dt);int steps=s.cameraOwner.StepCount;
            s.player.SimulateMovement(Vector2.up,true,Dt);for(int i=0;i<10;i++){s.player.SimulateMovement(Vector2.up,false,Dt);s.cameraOwner.Simulate(Dt,true);}
            Check(!s.player.IsGroundedForPresentation&&s.cameraOwner.StepCount==steps,"real jumps suppress steps even while a short ground probe can still see the floor");
        }
        static void Geography()
        {
            var s=Setup();s.SkipFullTutorial();var p=AssetDatabase.LoadAssetAtPath<Terrain01WaterProfile>(Terrain01Corrections.Folder+"/Watershed profile.asset");var e=s.player.GetComponent<CombatSurvival>().encounter;
            var middle=GameObject.Find("Middle lake - ordinary water, not sanctuary").GetComponent<WaterSource>();var upper=GameObject.Find("Upper lake - ordinary water, not sanctuary").GetComponent<WaterSource>();
            Check(e.atmosphere.lake!=middle&&e.atmosphere.lake!=upper&&!e.atmosphere.Contains(middle.transform.position)&&!e.atmosphere.Contains(upper.transform.position),"only original landing lake remains an enemy sanctuary");
            foreach(var lake in new[]{middle,upper})Check(lake.TryPick(new Ray(lake.transform.position+Vector3.up*3,Vector3.down),5,out _),"new lake supports existing water gathering: "+lake.name);
            Check(upper.transform.position.y>middle.transform.position.y&&middle.transform.position.y>e.atmosphere.lake.transform.position.y,"three distinct water levels descend towards original lake");
            foreach(var river in p.rivers)
            {
                for(int i=1;i<river.points.Length;i++)Check(river.points[i].y<=river.points[i-1].y+.0001f,"downhill segment "+river.name+" "+i);
                Check(s.bending.additionalSources.Any(w=>w.name==river.name&&w.useSurfaceMeshPicking),"river uses existing triangle-based source picking: "+river.name);
            }
            var ground=GameObject.Find("Expanded continuous valley - terrain 01").GetComponent<MeshFilter>().sharedMesh;var v=ground.vertices;var triangles=ground.GetTriangles(0);float maximum=0;
            for(int i=0;i<triangles.Length;i+=3){var n=Vector3.Cross(v[triangles[i+1]]-v[triangles[i]],v[triangles[i+2]]-v[triangles[i]]).normalized;maximum=Mathf.Max(maximum,Vector3.Angle(n,Vector3.up));}
            Check(maximum<=30.02f,"grass-labelled walkable terrain is at most30 degrees; steep rock remains distinct");
            int probes=0;var col=GameObject.Find("Expanded continuous valley - terrain 01").GetComponent<Collider>();
            for(float z=-6;z<154;z+=4)for(float x=-66;x<80;x+=4){if(!col.Raycast(new Ray(new Vector3(x,150,z),Vector3.down),out _,300))throw new Exception("Ground hole "+x+","+z);probes++;}
            Check(probes>1400,"revised continuous terrain contains no holes in coverage grid");
            var gem=UnityEngine.Object.FindObjectsByType<LandmarkCollectible>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single();Check(!gem.gameObject.activeInHierarchy&&!gem.showCompletionIndicator&&!gem.TryCollect(),"orange gem and obsolete collection/indicator disabled, implementation retained");
            Check(Mathf.Abs(s.fountainGoal.position.y-50.35f)<.01f&&Mathf.Abs(s.fountainGoal.position.z-107)<.01f,"whole approved fountain district moved closer without changing elevation/ascent proportions");
            File.WriteAllText(Output+"/geography.txt",$"Footprint154x216m vs192x244m. Fountain z135 ->107, elevation50.35 unchanged. Lakes: original{e.atmosphere.lake.transform.position}; middle{middle.transform.position}; upper{upper.transform.position}. Maximum grassy triangle angle={maximum:F2}.\n");
        }
        public static void NetworkInspection()
        {
            var s=Setup();s.SkipFullTutorial();Physics.SyncTransforms();var p=AssetDatabase.LoadAssetAtPath<Terrain01WaterProfile>(Terrain01Corrections.Folder+"/Watershed profile.asset");
            var report=new List<string>();int bad=0,total=0;
            foreach(var river in p.rivers)
            {
                for(int i=1;i<river.points.Length;i++)
                {
                    var a=river.points[i-1];var b=river.points[i];int n=Mathf.CeilToInt(Vector3.Distance(a,b));
                    for(int j=0;j<=n;j++)
                    {
                        var at=Vector3.Lerp(a,b,j/(float)n);var hits=Physics.RaycastAll(new Vector3(at.x,150,at.z),Vector3.down,300,~0,QueryTriggerInteraction.Ignore).Where(h=>h.collider.GetComponentInParent<FireGhoul>()==null&&h.collider.GetComponentInParent<FirstPersonMotor>()==null).OrderBy(h=>h.distance).ToArray();
                        total++;if(hits.Length==0||hits[0].point.y>at.y+.35f||hits[0].point.y<at.y-1.6f){bad++;report.Add(river.name+" at "+at+" ground="+(hits.Length==0?"NONE":hits[0].point+" "+hits[0].collider.name));}
                    }
                }
            }
            File.WriteAllLines(Output+"/network-inspection.txt",report);
            report.Insert(0,"Water centreline static support/overburial probes: "+bad+" / "+total+" outside +.35/-1.6m tolerance. Not human usability testing.");
            foreach(var name in new[]{"Middle lake - ordinary water, not sanctuary","Upper lake - ordinary water, not sanctuary"})
            {
                var w=GameObject.Find(name).GetComponent<WaterSource>();var hp=s.player.GetComponent<CombatSurvival>();SpiritFountain01Validation.Pose(s,w.transform.position,w.transform.position+Vector3.forward);hp.Initialize();hp.Simulate(2);typeof(WitheredEncounter).GetProperty("Running").SetValue(hp.encounter,true);
                Check(hp.TryDamage(1,w.transform.position+Vector3.forward),"ordinary lake occupant remains damageable: "+name);
            }
            typeof(Terrain01Validation).GetMethod("Pursuit",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
            Check(true,"regional native cliff arrivals recover within revised bounds");
            var meshes=UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None).Where(m=>m.transform.IsChildOf(GameObject.Find(Terrain01Corrections.RootName).transform)).ToArray();
            report.Add("New correction-root mesh filters="+meshes.Length+" total triangles="+meshes.Sum(m=>m.sharedMesh.triangles.Length/3)+" rigidbodies="+GameObject.Find(Terrain01Corrections.RootName).GetComponentsInChildren<Rigidbody>().Length+" lights="+GameObject.Find(Terrain01Corrections.RootName).GetComponentsInChildren<Light>().Length);
            var particles=GameObject.Find(Terrain01Corrections.RootName).GetComponentsInChildren<ParticleSystem>();report.Add("Cosmetic fall particle systems="+particles.Length+" combined maximum="+particles.Sum(ps=>ps.main.maxParticles));
            report.Add("Replacement ground triangles="+GameObject.Find("Expanded continuous valley - terrain 01").GetComponent<MeshFilter>().sharedMesh.triangles.Length/3);File.WriteAllLines(Output+"/network-inspection.txt",report);Check(bad==0,"river centreline rests on ground without rock overburial or floating spans");Evidence();
        }
        public static void CaveOnly(){Directory.CreateDirectory(Output);Cave();}
        static void Cave()
        {
            var s=Setup();s.enabled=false;s.player.ExternalInputBlocked=false;var f=s.tutorial.tutorialSpace;
            var from=f.TransformPoint(new Vector3(8,-1.16f,-38.4f));var goal=f.TransformPoint(new Vector3(0,1.8f,-36.6f));SpiritFountain01Validation.Pose(s,from,goal);
            foreach(var waypoint in new[]{f.TransformPoint(new Vector3(2.8f,1.84f,-38.3f)),goal})for(int i=0;i<240;i++){var delta=Vector3.ProjectOnPlane(waypoint-s.player.transform.position,Vector3.up);if(delta.magnitude<.3f)break;s.player.transform.rotation=Quaternion.LookRotation(delta);s.player.SimulateMovement(Vector2.up,false,Dt);}
            var end=f.InverseTransformPoint(s.player.transform.position);File.WriteAllText(Output+"/recovery-ramp.txt","Native walk from floor to portal approach: "+end+"\n");
            Check(Vector3.ProjectOnPlane(s.player.transform.position-goal,Vector3.up).magnitude<.65f&&end.y>1.3f,"fall recovery ramp reaches original shove approach without jumping");
            var ramp=GameObject.Find("Portal recovery ramp - return to shove approach").GetComponent<MeshFilter>().sharedMesh;var counts=new Dictionary<string,int>();var vertices=ramp.vertices;var ix=ramp.triangles;
            for(int i=0;i<ix.Length;i+=3)for(int j=0;j<3;j++){int a=ix[i+j],b=ix[i+(j+1)%3];var key=Mathf.Min(a,b)+":"+Mathf.Max(a,b);counts[key]=counts.TryGetValue(key,out int n)?n+1:1;}
            Check(counts.All(k=>k.Value==2),"ramp is a closed two-manifold solid, not a backface-culled plane");
            foreach(var p in new[]{new Vector3(32,5.5f,0),new Vector3(32,5.5f,6),new Vector3(23,5.5f,12),new Vector3(31,5.5f,18)})
                Check(Physics.Raycast(f.TransformPoint(p),Vector3.up,out var hit,12)&&hit.point.y>f.TransformPoint(p).y+1,"solid ceiling coverage with clearance above lesson route "+p);
        }
        public static void Evidence()
        {
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var f=s.tutorial.tutorialSpace;
            var cam=new GameObject("Temporary corrections evidence camera").AddComponent<Camera>();cam.fieldOfView=70;cam.farClipPlane=650;
            var shots=new[]{("01-original-lake",new Vector3(-10,7,-8),new Vector3(7,0,-26)),("02-middle-lake",new Vector3(-20,17,14),new Vector3(4,8,32)),("03-upper-lake",new Vector3(3,31,53),new Vector3(30,22,78)),("04-waterfall-network",new Vector3(42,45,57),new Vector3(70,43,105)),("05-overview",new Vector3(135,145,-70),new Vector3(8,19,51)),("06-cave-recovery",f.TransformPoint(new Vector3(10,3,-41)),f.TransformPoint(new Vector3(5,.8f,-38))), ("07-cave-closure",f.TransformPoint(new Vector3(25,4,0)),f.TransformPoint(new Vector3(32,8,10)))};
            foreach(var shot in shots){cam.transform.position=shot.Item2;cam.transform.LookAt(shot.Item3);Narrative01Evidence.Capture(cam,Output+"/"+shot.Item1+".png");}UnityEngine.Object.DestroyImmediate(cam.gameObject);
        }
    }
}
