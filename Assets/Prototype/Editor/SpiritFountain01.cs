using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class SpiritFountain01
    {
        public const string Output="Builds/SpiritFountain01";
        public static void Inspect()
        {
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);
            var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var at=s.fountainGoal.position;
            var lines=new List<string>{"Goal "+at,"Sources:"};
            foreach(var w in UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).OrderBy(x=>Vector3.Distance(at,x.transform.position)).Take(8))lines.Add(w.name+" "+w.transform.position+" size="+w.surfaceSize);
            lines.Add("Nearby geometry:");
            foreach(var r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(x=>Vector3.Distance(x.bounds.center,at)<20))lines.Add(r.name+" "+r.bounds+" material="+AssetDatabase.GetAssetPath(r.sharedMaterial));
            File.WriteAllLines(Output+"/inspection.txt",lines);
        }
        public static void Apply()
        {
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Output);
            var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;
            if(s.fountainChapter!=null)throw new Exception("Fountain chapter already authored; refusing duplicate.");
            var root=new GameObject("Spirit Fountain 01 - sacred refuge and chapter conclusion").transform;
            var c=root.gameObject.AddComponent<SpiritFountainChapter>();c.story=s;c.encounter=e;s.fountainChapter=c;e.fountain=c;
            var water=GameObject.Find("Spirit Fountain bright water").GetComponent<Renderer>();
            var contact=new GameObject("Magical water contact - shared raised-pool placement").transform;contact.SetParent(root,false);contact.position=water.bounds.center+Vector3.up*.25f;c.waterContact=contact;
            var rock=GameObject.Find("Fountain broken stone crown 0").GetComponent<Renderer>().sharedMaterial;
            var mesh=GameObject.Find("Weathered outcrop 1").GetComponent<MeshFilter>().sharedMesh;
            var glow=water.sharedMaterial;var at=s.fountainGoal.position;
            // Reused faceted rock blocks form a weathered rising horseshoe behind the existing basin.
            for(int i=0;i<15;i++)
            {
                float a=i*Mathf.PI/14;
                var t=new GameObject("Ancient weathered arch stone "+i).transform;t.SetParent(root,false);
                t.position=at+new Vector3(Mathf.Cos(a)*3.1f,.6f+Mathf.Sin(a)*4.9f,1.3f+Mathf.Sin(i*2.7f)*.1f);
                t.localRotation=Quaternion.Euler(0,i*17,Mathf.Lerp(-12,12,i/14f));t.localScale=new Vector3(1.3f,1.8f,1.35f);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=rock;
                var collider=t.gameObject.AddComponent<MeshCollider>();collider.sharedMesh=mesh;t.gameObject.isStatic=true;
            }
            // Low, walkable threshold stones. Keep the existing wide summit landing and approach unchanged.
            for(int i=0;i<5;i++)
            {
                float a=(i-2)*.38f;var stone=GameObject.CreatePrimitive(PrimitiveType.Cube);stone.name="Worn sanctuary threshold "+i;stone.transform.SetParent(root,false);
                stone.transform.position=at+new Vector3(Mathf.Sin(a)*3.4f,-.04f,-3.3f+Mathf.Cos(a)*.25f);stone.transform.localScale=new Vector3(1.15f,.12f,.85f);stone.transform.rotation=Quaternion.Euler(0,a*Mathf.Rad2Deg,0);stone.GetComponent<Renderer>().sharedMaterial=rock;stone.isStatic=true;
            }
            var light=new GameObject("Fountain - shadowless sacred water light");light.transform.SetParent(root,false);light.transform.position=at+Vector3.up*2.7f;
            c.sanctuaryLight=light.AddComponent<Light>();c.sanctuaryLight.type=LightType.Point;c.sanctuaryLight.color=new Color(.32f,.8f,1);c.sanctuaryLight.range=13;c.sanctuaryLight.intensity=1.3f;c.sanctuaryLight.shadows=LightShadows.None;
            var fx=new GameObject("Complete rejuvenation - reused spirit power effect");fx.transform.SetParent(root,false);
            c.rejuvenation=fx.AddComponent<SpiritPowerSharing>();c.rejuvenation.duration=4.8f;c.rejuvenation.gatheringRadius=.8f;c.rejuvenation.arcHeight=1;c.rejuvenation.particlesPerSecond=32;c.rejuvenation.lightIntensity=1.8f;c.rejuvenation.screenGlow=.1f;
            var source=s.powerSharing.motes.First(x=>x!=null);var motes=new List<Transform>();
            for(int i=0;i<12;i++){var mote=UnityEngine.Object.Instantiate(source.gameObject,fx.transform).transform;mote.name="Rejuvenating water mote "+i;mote.localScale=source.localScale*1.6f;mote.gameObject.SetActive(false);motes.Add(mote);}c.rejuvenation.motes=motes.ToArray();
            var spiral=new GameObject("Bounded upward water spiral - cosmetic only");spiral.transform.SetParent(root,false);c.spiral=spiral.AddComponent<ParticleSystem>();c.spiral.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=c.spiral.main;main.playOnAwake=false;main.loop=false;main.maxParticles=64;main.simulationSpace=ParticleSystemSimulationSpace.World;main.useUnscaledTime=true;main.startSpeed=0;main.gravityModifier=0;
            var emission=c.spiral.emission;emission.enabled=false;var shape=c.spiral.shape;shape.enabled=false;
            var renderer=c.spiral.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=s.powerSharing.motes[0].GetComponent<Renderer>().sharedMaterial;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
            var pulse=new GameObject("Fountain outward release - bounded light ring");pulse.transform.SetParent(root,false);c.pulse=pulse.AddComponent<LineRenderer>();c.pulse.loop=true;c.pulse.positionCount=48;c.pulse.useWorldSpace=true;c.pulse.sharedMaterial=glow;c.pulse.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;c.pulse.receiveShadows=false;c.pulse.enabled=false;
            foreach(var r in new UnityEngine.Object[]{s,e})EditorUtility.SetDirty(r);
            EditorSceneManager.MarkSceneDirty(s.gameObject.scene);EditorSceneManager.SaveScene(s.gameObject.scene);AssetDatabase.SaveAssets();
            File.WriteAllLines(Output+"/changed.txt",new UnityEngine.Object[]{s,e}.Select(x=>GlobalObjectId.GetGlobalObjectIdSlow(x).targetObjectId.ToString()));
            File.WriteAllText(Output+"/authoring.txt","Existing basin, crown, fountain water, waterfall, summit landing, final terrace and water sources retained. Added one local chapter controller, weathered shared-mesh arch, low threshold stones, shadowless local light, twelve cosmetic motes, bounded spiral and release ring. No global water/movement/combat tuning or terrain edits.\n");
        }
        public static void ApplyAndValidate(){Apply();SpiritFountain01Validation.Run();}
        public static void FinalizeAndValidate()
        {
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(x=>x.name.StartsWith("Ancient weathered arch stone ")))t.localScale=new Vector3(1.3f,1.8f,1.35f);
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();
            SpiritFountain01Validation.Run();Evidence();
        }
        public static void Evidence()
        {
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Output);Physics.SyncTransforms();
            var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var at=s.fountainGoal.position;var a=UnityEngine.Object.FindFirstObjectByType<ValleyAtmosphere>();
            var camera=new GameObject("Temporary fountain evidence camera").AddComponent<Camera>();camera.fieldOfView=65;camera.farClipPlane=350;
            foreach(float dark in new[]{0f,1f}){a.Apply(dark);camera.transform.position=at+new Vector3(7,4.2f,-10);camera.transform.LookAt(at+Vector3.up*2.1f);Narrative01Evidence.Capture(camera,Output+(dark==0?"/fountain-day.png":"/fountain-night.png"));}
            camera.transform.position=s.tutorialSkipExit.position+Vector3.up*1.6f;camera.transform.LookAt(at+Vector3.up*3);Narrative01Evidence.Capture(camera,Output+"/valley-silhouette.png");
            var root=s.fountainChapter;var filters=root.GetComponentsInChildren<MeshFilter>(true);int triangles=filters.Sum(f=>f.sharedMesh!=null?f.sharedMesh.triangles.Length/3:0);
            File.WriteAllText(Output+"/performance.txt","Authored chapter root (including inactive cosmetic motes): mesh renderers="+filters.Length+", triangles="+triangles+", static colliders="+root.GetComponentsInChildren<Collider>(true).Length+", shadowless point lights="+root.GetComponentsInChildren<Light>(true).Length+". Effect allocates one additional shadowless light/48-particle pool only when used; upward spiral bounded64; twelve reused motes. No additional fluid simulation, new textures/materials/meshes, population increase or per-frame sanctuary collision queries. No FPS benchmark.\n");
            UnityEngine.Object.DestroyImmediate(camera.gameObject);
        }
    }
}
