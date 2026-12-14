using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class Terrain01Validation
    {
        const float Dt=1f/60;
        static int failures;
        static string Output=>Terrain01.Output;
        static void Check(bool yes,string message){File.AppendAllText(Output+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new Exception(message);}
        static void Group(string name,Action action){try{action();}catch(Exception ex){failures++;File.AppendAllText(Output+"/validation.txt","GROUP FAILURE "+name+": "+ex+"\n");}}
        static CavernRescueOnboarding Setup()
        {
            var s=Frozone03Validation.SetupChamber();s.enabled=true;Physics.SyncTransforms();s.player.GetComponent<CombatSurvival>().Initialize();s.player.GetComponent<CombatSurvival>().encounter.Initialize();s.fountainChapter.Initialize();Check(s.SkipFullTutorial(),"approved full cavern skip initializes powers, gourd and new valley destination");return s;
        }
        static bool Surface(float x,float z,out RaycastHit result)
        {
            result=default;float min=500;bool found=false;
            foreach(var name in new[]{"Expanded continuous valley - terrain 01","Valley floor and continuous cliff rim - 116 x 116 m mesh"})
            {var c=GameObject.Find(name)?.GetComponent<Collider>();if(c!=null&&c.Raycast(new Ray(new Vector3(x,150,z),Vector3.down),out var h,300)&&h.distance<min){min=h.distance;result=h;found=true;}}return found;
        }
        static Vector3 Top(float x,float z)
        {
            var hits=Physics.RaycastAll(new Vector3(x,150,z),Vector3.down,300,~0,QueryTriggerInteraction.Ignore).Where(h=>h.collider.GetComponentInParent<FireGhoul>()==null&&h.collider.GetComponentInParent<FirstPersonMotor>()==null).OrderBy(h=>h.distance).ToArray();if(hits.Length==0)throw new Exception("No support at "+x+","+z);return hits[0].point;
        }
        public static void Run()
        {
            Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Terrain 01: baked geography, offline route probes and native movement with arranged water shapes/inputs, not human freehand.\n");failures=0;
            foreach(var name in new[]{"routes.txt","nightfall.txt","journey.txt"})File.WriteAllText(Output+"/"+name,"");
            Group("geometry/scale",Geometry);Group("lake and nightfall",LakeAndNight);Group("sources and routes",SourcesAndRoutes);Group("pursuit",Pursuit);
            Group("native complete approach",NativeJourney);
            Group("final ascent and conclusion",()=>{SpiritFountain01Validation.Run();Check(true,"fountain rescue, name, completion, restart-compatible state and approved combat/retry regression chain pass");});
            if(failures>0)throw new Exception(failures+" Terrain01 groups failed");
        }
        public static void JourneyOnly(){Directory.CreateDirectory(Output);NativeJourney();Evidence();}
        static void Geometry()
        {
            var s=Setup();var p=AssetDatabase.LoadAssetAtPath<Terrain01Profile>(Terrain01.Folder+"/Terrain01 profile.asset");
            Check(p.maximumX-p.minimumX>=190&&p.maximumZ-p.minimumZ>=240,"valley footprint expands from about116x116 to192x244 metres");
            Check(Vector3.Distance(s.tutorialSkipExit.position,new Vector3(7,21.34f,-37.9f))<.05f&&Vector3.Distance(s.player.GetComponent<CombatSurvival>().revivalPoint.position,new Vector3(7,21.31f,-37.9f))<.05f,"approved cave mouth and cavern-top retry unchanged");
            var lake=s.player.GetComponent<CombatSurvival>().encounter.atmosphere.lake.waterSurfaceRenderer.bounds;
            float DistanceToShore(Vector3 goal){var d=Vector3.ProjectOnPlane(goal-lake.center,Vector3.up);var n=d.normalized;float r=1/Mathf.Sqrt(n.x*n.x/Mathf.Pow(lake.extents.x+4,2)+n.z*n.z/Mathf.Pow(lake.extents.z+4,2));return d.magnitude-r;}
            float before=DistanceToShore(new Vector3(35.97f,20.85f,34.71f)),after=DistanceToShore(s.fountainGoal.position);
            File.WriteAllText(Output+"/distances.txt",$"Ground footprint before~116x116m; after{p.maximumX-p.minimumX:F0}x{p.maximumZ-p.minimumZ:F0}m. Shore/departure ellipse to fountain horizontal straight-line lower bound: before{before:F2}m after{after:F2}m ratio{after/before:F2}. Fountain elevation20.85m ->{s.fountainGoal.position.y:F2}m; tall major spire top~71m. This is a geometric lower bound, not a measured human route/time.\n");
            Check(after/before>2.8f&&after/before<3.6f,"meaningful shore-to-destination displacement is approximately tripled");
            Check(GameObject.Find("Tall leaning spire").GetComponent<Renderer>().bounds.max.y>s.fountainGoal.position.y+10&&Mathf.Abs(GameObject.Find("10 Spirit Fountain summit landing").GetComponent<Renderer>().bounds.max.y-s.fountainGoal.position.y)<.2f,"fountain sits on preserved landing at second-highest major spire");
            int probes=0;
            for(float z=-30;z<p.maximumZ-2;z+=4)for(float x=p.minimumX+2;x<p.maximumX-2;x+=4){if(!Surface(x,z,out _))throw new Exception("Terrain hole at "+x+","+z);probes++;}
            Check(probes>2400,"dense lower/central/upper coverage probes find no missing ground");
            for(float x=-50;x<=50;x+=5){Surface(x,p.seamZ-.02f,out var a);Surface(x,p.seamZ+.02f,out var b);Check(Mathf.Abs(a.point.y-b.point.y)<.15f,"southern terrain join continuous at x="+x);}
            var eye=s.tutorialSkipExit.position+Vector3.up*1.6f;var target=s.fountainGoal.position+Vector3.up*3;
            Check(!Physics.Linecast(eye,target,~0,QueryTriggerInteraction.Ignore),"fountain luminous crown visible from cavern overlook");
            Check(s.bending.view.farClipPlane>=500,"camera covers expanded geography without changing FOV or aim");
        }
        static void LakeAndNight()
        {
            var s=Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;
            for(int i=0;i<500&&!e.HasBegun;i++){s.player.SimulateMovement(Vector2.up,i==0,Dt);s.Advance(Dt,true);e.Simulate(Dt);}
            Check(e.HasBegun&&e.Stage==WitheredEncounter.EncounterStage.Peaceful&&e.atmosphere.Contains(s.player.transform.position,1),"native cavern leap reaches original lake and begins peaceful sanctuary");
            for(int i=0;i<300;i++)e.Simulate(Dt);Check(e.ActiveCount==0&&e.NightProgress==0,"lake remains peaceful without forced nightfall");
            foreach(float speed in new[]{3f,12f})
            {
                e.ResetEncounter();e.Begin();var start=e.atmosphere.lake.waterSurfaceRenderer.bounds.center+Vector3.forward*20;
                float t=0;for(int i=0;i<1500&&e.Stage!=WitheredEncounter.EncounterStage.Emergence;i++){var pos=start+Vector3.forward*(t*speed);Surface(pos.x,pos.z,out var ground);pos.y=ground.point.y+.05f;SpiritFountain01Validation.Pose(s,pos,pos+Vector3.forward*4);s.Advance(Dt,true);e.Simulate(Dt);t+=Dt;}
                Check(e.Stage==WitheredEncounter.EncounterStage.Emergence&&s.player.transform.position.z<45&&e.DarknessWarningIssued,"slow/fast departure darkens and emerges in lower valley before central journey at speed="+speed);
                File.AppendAllText(Output+"/nightfall.txt",$"arranged speed={speed} emergence age={t:F2}s z={s.player.transform.position.z:F2}\n");
            }
        }
        static void SourcesAndRoutes()
        {
            var s=Setup();var outdoor=s.bending.additionalSources.Where(w=>w.isActiveAndEnabled&&w.transform.position.z>=0).ToArray();Check(outdoor.Length>=14,"provisional water available throughout lower, central and upper valley");
            foreach(var w in outdoor)
            {
                var at=w.transform.position;var top=Top(at.x,at.z);Check(Mathf.Abs(top.y-at.y)<.2f,"source has physical supporting ground/rock: "+w.name);
                Check(w.TryPick(new Ray(at+Vector3.up*2,Vector3.down),5,out _),"source responds to existing bending ray: "+w.name);
            }
            // Offline heightfield graph, distinct broad west/east corridors, not enemy pathfinding.
            foreach(bool east in new[]{false,true})
            {
                var path=GroundRoute(east);Check(path.Count>20,"continuous "+(east?"east":"west")+" ground approach around central ravine exists");
                float length=0;for(int i=1;i<path.Count;i++)length+=Vector3.Distance(path[i-1],path[i]);
                File.AppendAllText(Output+"/routes.txt",$"offline {(east?"east":"west")} ground approach length={length:F1}m, nodes={path.Count}; ends at upper spring district, before deliberate final ice ascent. Not capsule/freehand proof.\n");
            }
        }
        public static List<Vector3> GroundRoute(bool east)
        {
            const int nx=41,nz=35;float x0=-70,z0=-6,step=4;var height=new Vector3[nx*nz];var valid=new bool[height.Length];
            for(int z=0;z<nz;z++)for(int x=0;x<nx;x++){float wx=x0+x*step,wz=z0+z*step;int k=z*nx+x;valid[k]=Surface(wx,wz,out _);height[k]=valid[k]?Top(wx,wz):Vector3.zero;if(wz>32&&wz<100&&(east?wx<25:wx>0))valid[k]=false;}
            int start=Enumerable.Range(0,height.Length).Where(i=>valid[i]).OrderBy(i=>Vector3.Distance(height[i],new Vector3(7,0,-5))).First();
            int end=Enumerable.Range(0,height.Length).Where(i=>valid[i]).OrderBy(i=>Vector3.Distance(height[i],new Vector3(17,30,130))).First();
            var dist=Enumerable.Repeat(float.PositiveInfinity,height.Length).ToArray();var prev=Enumerable.Repeat(-1,height.Length).ToArray();var closed=new bool[height.Length];dist[start]=0;
            for(int n=0;n<height.Length;n++)
            {
                int k=-1;float best=float.PositiveInfinity;for(int j=0;j<dist.Length;j++)if(!closed[j]&&dist[j]<best){best=dist[j];k=j;}if(k<0||k==end)break;closed[k]=true;
                int x=k%nx,z=k/nx;
                for(int dz=-1;dz<=1;dz++)for(int dx=-1;dx<=1;dx++){int xx=x+dx,zz=z+dz;if(xx<0||xx>=nx||zz<0||zz>=nz||dx==0&&dz==0)continue;int j=zz*nx+xx;if(!valid[j])continue;var d=height[j]-height[k];float horizontal=new Vector2(d.x,d.z).magnitude;if(Mathf.Abs(d.y)>horizontal*.85f)continue;float cost=d.magnitude;if(dist[k]+cost<dist[j]){dist[j]=dist[k]+cost;prev[j]=k;}}
            }
            var result=new List<Vector3>();if(float.IsInfinity(dist[end]))return result;for(int k=end;k>=0;k=prev[k]){result.Add(height[k]);if(k==start)break;}result.Reverse();return result;
        }
        static void Pursuit()
        {
            var s=Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;var g=e.population.First(x=>x.meleeVariant==FireGhoul.MeleeVariant.Standard);
            foreach(var at in new[]{new Vector2(10,18),new Vector2(-30,60),new Vector2(46,86),new Vector2(20,120)})
            {
                var pos=Top(at.x,at.y)+Vector3.up*.05f;SpiritFountain01Validation.Pose(s,pos,pos+Vector3.forward);
                typeof(WitheredEncounter).GetProperty("Running").SetValue(e,true);foreach(var enemy in e.population)enemy.gameObject.SetActive(false);
                Check(e.TryArrival(),"nearby authored cliff arrival available in region "+at);
                var arrival=e.population.First(x=>x.gameObject.activeSelf);float distance=Vector3.Distance(pos,arrival.transform.position);for(int i=0;i<240;i++)arrival.Simulate(Dt);
                Check(!arrival.Arriving&&!arrival.IsRecoveringFromFall&&e.playableArea.Contains(arrival.transform.position),"cliff arrival recovers inside expanded bounds "+at);
            }
            Check(e.maximumActive==16&&!e.allowSmallWithered&&e.maximumArrivalDistance==55,"population/variant policy preserved; arrivals limited to useful nearby geography");
        }
        static bool Walk(CavernRescueOnboarding s,Vector3 goal,int frames=180,bool jump=false)
        {
            float best=float.MaxValue;int stalled=0;
            for(int i=0;i<frames;i++)
            {
                var delta=Vector3.ProjectOnPlane(goal-s.player.transform.position,Vector3.up);if(delta.magnitude<.38f)return true;
                if(delta.magnitude<best-.02f){best=delta.magnitude;stalled=0;}else stalled++;
                s.player.transform.rotation=Quaternion.LookRotation(delta);s.player.SimulateMovement(Vector2.up,jump&&i==0||stalled==40,Dt);
                s.cameraOwner.Simulate(Dt,true);
            }
            return Vector3.ProjectOnPlane(goal-s.player.transform.position,Vector3.up).magnitude<.6f;
        }
        static void NativeJourney()
        {
            var s=Setup();var route=GroundRoute(false);Check(route.Count>0,"western terrain route available for native collision run");
            SpiritFountain01Validation.Pose(s,route[0]+Vector3.up*.05f,route[1]);
            for(int i=1;i<route.Count;i++)Check(Walk(s,route[i]+Vector3.up*.04f),"native west approach waypoint "+i+" / "+route.Count+" at "+s.player.transform.position);
            File.AppendAllText(Output+"/journey.txt","Native ground approach ended at "+s.player.transform.position+"; offline route supplied steering only. No path teleportation after starting at shore.\n");
            var source=s.bending.additionalSources.OrderBy(w=>Vector3.Distance(w.transform.position,s.player.transform.position)).First();
            var west=GameObject.Find("Western high seep").GetComponent<WaterSource>();var saddle=GameObject.Find("Upper saddle seep").GetComponent<WaterSource>();var final=GameObject.Find("Final approach spring").GetComponent<WaterSource>();
            IceLeg(s,source,west.transform.position-Vector3.up*.04f,new Vector3(20,0,129));
            IceLeg(s,west,saddle.transform.position-Vector3.up*.04f,null);
            IceLeg(s,saddle,final.transform.position-Vector3.up*.04f,null);
            var goal=s.fountainGoal.position;IceLeg(s,final,goal,null,3.7f,goal+Vector3.forward*3.2f);
            Check(s.player.transform.position.y>goal.y-.4f&&Vector3.Distance(s.player.transform.position,goal)<5,"continuous native approach and source-to-source freeform ascent reach fountain sanctuary");
            s.fountainChapter.Advance(2,true);Check(s.fountainChapter.OwnsPresentation&&!s.player.GetComponent<CombatSurvival>().encounter.Running,"journey hands off to approved fountain sanctuary/ending");
        }
        static void IceLeg(CavernRescueOnboarding s,WaterSource source,Vector3 destination,Vector3? approach,float endInset=3,Vector3? landingTarget=null)
        {
            var w=s.bending.water;w.ResetWater();Check(Vector3.Distance(source.transform.position,s.player.transform.position)<s.bending.reach,"next spring within existing gathering reach: "+source.name);
            Check(source.TryBeginDraw(w,source.transform.position),"real new-region source draw: "+source.name);
            for(int i=0;i<180;i++){w.SetTarget(s.bending.view.transform.position+s.player.transform.forward*2,0,2);w.SimulateStep(Dt);}
            Check(w.SelectedCount==160,"standard water body unchanged for terrain ascent");
            if(approach.HasValue){var point=approach.Value;point.y=Top(point.x,point.z).y;Check(Walk(s,point),"walk closer to natural shoulder while retaining water");}
            var start=s.player.transform.position;var direction=Vector3.ProjectOnPlane(destination-start,Vector3.up).normalized;
            var tail=start+direction*1.1f+Vector3.up*.1f;var head=destination-direction*endInset+Vector3.up*.15f;
            Check(Vector3.Distance(tail,head)<=w.maximumStreamLength+.05f,"arranged freeform span respects approved stream length: "+Vector3.Distance(tail,head));
            typeof(CoreRefocus01Validation).GetMethod("ArrangeExisting",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{w,tail,head});
            s.bending.ProcessPrimaryClick();for(int i=0;i<300&&w.IsHeld;i++)s.bending.ProcessGameplayInput(true,false,false,Vector2.zero,0,Dt,s.bending.CompleteFreezeActive);
            Physics.SyncTransforms();Check(w.FrozenCount>0&&!w.IsHeld,"progressive freezing makes physical terrain-ascent structure");
            bool a=Walk(s,head,360,true),b=Walk(s,landingTarget??destination,360,true);
            File.AppendAllText(Output+"/journey.txt","Ice leg source="+source.name+" from="+start+" target="+destination+" tail="+tail+" head="+head+" end="+s.player.transform.position+" firstWaypoint="+a+" last="+b+"\n");
            Check(b&&s.player.transform.position.y>destination.y-.45f,"native walking/jumping reaches next water-bearing formation");
        }
        public static void Evidence()
        {
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Output);Physics.SyncTransforms();var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var goal=s.fountainGoal.position;
            var camera=new GameObject("Temporary Terrain01 evidence camera").AddComponent<Camera>();camera.fieldOfView=70;camera.farClipPlane=650;
            var shots=new[]{("01-cavern-overlook",s.tutorialSkipExit.position+Vector3.up*1.6f,new Vector3(32,34,105)),("02-lake-basin",new Vector3(-10,7,-8),new Vector3(7,0,-26)),("03-central-valley",new Vector3(-47,34,65),new Vector3(35,25,95)),("04-upper-valley",new Vector3(18,40,110),goal+Vector3.up*2), ("05-fountain-lookback",goal+new Vector3(0,2,-2),new Vector3(7,4,-18)),("06-entire-valley",new Vector3(170,170,-80),new Vector3(5,20,65))};
            foreach(var shot in shots){camera.transform.position=shot.Item2;camera.transform.LookAt(shot.Item3);Narrative01Evidence.Capture(camera,Output+"/"+shot.Item1+".png");}
            var root=GameObject.Find(Terrain01.RootName);var meshes=root.GetComponentsInChildren<MeshFilter>(true);var ground=GameObject.Find("Expanded continuous valley - terrain 01").GetComponent<MeshFilter>().sharedMesh;
            File.WriteAllText(Output+"/performance.txt","Expanded terrain mesh: vertices="+ground.vertexCount+", triangles="+ground.triangles.Length/3+". New geography root (including source discs): mesh renderers="+meshes.Length+", triangles="+meshes.Sum(m=>m.sharedMesh.triangles.Length/3)+", static colliders="+root.GetComponentsInChildren<Collider>().Length+", rigidbodies="+root.GetComponentsInChildren<Rigidbody>().Length+", lights="+root.GetComponentsInChildren<Light>().Length+". Two authored ground assets (preserved south + expanded north/wings); static geometry only; no runtime terrain generation, new physics bodies, AI framework or population increase. Existing lights/crystals redistributed, not multiplied. No FPS benchmark.\n");
            UnityEngine.Object.DestroyImmediate(camera.gameObject);
        }
    }
}
