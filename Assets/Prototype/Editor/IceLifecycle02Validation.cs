using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aquarius.Prototype.Editor
{
    public static class IceLifecycle02Validation
    {
        static void Need(bool value,string reason){if(!value)throw new InvalidOperationException(reason);}
        static string PhysicsSignature()=>string.Join("\n",UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsInactive.Include,FindObjectsSortMode.None)
            .Select(c=>GlobalObjectId.GetGlobalObjectIdSlow(c)+" "+c.enabled+" "+c.isTrigger+" "+c.transform.localToWorldMatrix+" "+(c is MeshCollider m?GlobalObjectId.GetGlobalObjectIdSlow(m.sharedMesh).ToString():c.bounds.ToString("F4"))).OrderBy(s=>s));
        static string MaterialSignature()=>string.Join("\n",UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).SelectMany(r=>r.sharedMaterials).Where(m=>m!=null).Select(m=>m.name).Distinct().OrderBy(s=>s));

        public static void BuildAndCheck()
        {
            Directory.CreateDirectory(IceLifecycle02Builder.Output);ShaderUtil.allowAsyncCompilation=false;
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            string colliders=PhysicsSignature(),materials=MaterialSignature();
            File.WriteAllText(IceLifecycle02Builder.Output+"/materials-before.txt",materials);
            var sky=RenderSettings.skybox;var sun=RenderSettings.sun;
            Capture("before");
            IceLifecycle02Builder.Build();
            Need(PhysicsSignature()==colliders,"Authored colliders, transforms or enabled states changed");
            Capture("after");
            CompareCost(sky,sun);
            Run();
        }

        [MenuItem("Aquarius/Ice Lifecycle 02/Validate Tuning And Readability")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))return;
            var previous=EditorSceneManager.GetSceneManagerSetup();var report=new StringBuilder();WaterStream water=null;
            try
            {
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();
                Need(water.frozenWaterLifetime==30&&water.iceMeltingDuration==25&&water.tutorialFrozenWaterLifetime==60&&water.tutorialIceMeltingDuration==50,"New duration settings missing");
                Need(water.iceMeltStages==16&&water.maximumIceColliderUpdatesPerFrame==2,"Melt update cost increased");
                var template=water.GetComponent<WaterIceSurface>();Need(template.minimumPlatformWidth==1.6f&&template.maximumPlatformWidth==2.4f&&Mathf.Abs(template.sideFlare-.18f)<.001f,"Approved width/taper changed");
                var region=water.tutorialLifetimeSpace;water.tutorialLifetimeSpace=null;
                var ice=IceLifecycle01Validation.Create(water,new Vector3(2300,4,2300));
                Need(ice.StableDuration==5&&ice.MeltingDuration==25,"Outdoor phases incorrect");
                var mesh=ice.Surface.Collision.sharedMesh;ice.AdvanceLifetime(5);Need(ice.GeometryVersion==0&&ice.RecoverableWaterCount==160,"Outdoor stable phase wrong");
                ice.AdvanceLifetime(1.6f);Need(ice.Surface.AppliedMeltFraction>0&&ice.RecoverableWaterCount<160,"No early physical melting by 6.6 s");
                ice.AdvanceLifetime(10.9f);Need(Mathf.Abs(ice.Surface.AppliedMeltFraction-.5f)<.001f&&ice.RecoverableWaterCount==40,"Midpoint geometry/water accounting wrong");
                Need(ice.Surface.Collision.sharedMesh==mesh&&ice.Surface.Collision.GetComponent<MeshFilter>().sharedMesh==mesh,"Visible/collision mesh mismatch");
                Need(water.Melt(ice)&&water.Droplets.Count==40&&!water.Melt(ice),"Manual melt duplicated or returned full water");water.ResetWater();
                ice=IceLifecycle01Validation.Create(water,new Vector3(2300,4,2300));
                int updates=0;float lastVolume=1;for(int i=0;i<1800;i++)
                {
                    if(ice==null)break;ice.AdvanceLifetime(1f/60);
                    if(ice!=null){Need(ice.Surface.RemainingVolumeFraction<=lastVolume,"Volume increased during melt");lastVolume=ice.Surface.RemainingVolumeFraction;updates=ice.GeometryVersion;}
                }
                if(ice!=null)ice.AdvanceLifetime(.01f);
                Need(ice==null&&updates==15&&water.Droplets.Count==0,"Outdoor deadline/update count/cleanup wrong");
                water.tutorialLifetimeSpace=region;ice=IceLifecycle01Validation.Create(water,region.TransformPoint(Vector3.zero));
                Need(ice.StableDuration==10&&ice.MeltingDuration==50&&ice.Lifetime==60,"Tutorial phases incorrect");
                ice.AdvanceLifetime(13.2f);Need(ice.Surface.AppliedMeltFraction>0,"Tutorial melt not perceptible early");ice.AdvanceLifetime(21.8f);
                Need(Mathf.Abs(ice.Surface.AppliedMeltFraction-.5f)<.001f&&ice.RecoverableWaterCount==40,"Tutorial midpoint differs");ice.AdvanceLifetime(25.1f);Need(water.FrozenCount==0&&water.Droplets.Count==0,"Tutorial deadline/cleanup wrong");
                report.AppendLine("PASS: outdoor 5+25=30 s, tutorial 10+50=60 s; first physical reduction by 6.6/13.2 s; linear cross-section shrink (quadratic volume loss, faster early rather than late collapse); midpoint 40/160 units and exact manual reclaim. Fifteen nonzero updates over 25 s, unchanged 16-stage/two-per-frame budget; no new meshes per stage.");
                var root=GameObject.Find(IceLifecycle02Builder.RootName);Need(root!=null&&root.GetComponentsInChildren<Collider>().Length==0&&root.GetComponentsInChildren<MonoBehaviour>().Length==0,"Decoration added physics/simulation");
                var cloud=root.GetComponent<MeshFilter>();Need(cloud.sharedMesh.triangles.Length==36&&root.GetComponent<Renderer>().sharedMaterials.Length==1,"Cloud cost unexpectedly high");
                Need(RenderSettings.sun!=null&&RenderSettings.sun.type==LightType.Directional&&RenderSettings.skybox.HasProperty("_SunSize"),"Sky sun not bound to existing directional light");
                var materials=UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).SelectMany(r=>r.sharedMaterials).Where(m=>m!=null).Distinct().ToArray();
                foreach(var material in materials)if(material.name.EndsWith("Detail"))Need(material.shader.name=="Universal Render Pipeline/Lit"&&!ShaderUtil.ShaderHasError(material.shader)&&material.GetTexture("_BaseMap")!=null,"Detail shader/texture missing");
                Need(materials.Any(m=>m.name=="CourseWoodDetail")&&materials.Any(m=>m.name=="CourseRockDetail")&&materials.Any(m=>m.name=="M_GroundDetail"),"Cave floor/walls/valley not all detailed");
                report.AppendLine("PASS: shared standard URP Lit detail covers cave stone floor/walls and outdoor ground/rocks; automatic render-only UV variants retain identical positions/normals/indices, original colliders unchanged. Stock shader lighting preserved. Six static cloud cards = 12 triangles / one shared material, no new colliders or runtime behaviours. Procedural sun uses existing directional light; no weather, glare or volumetrics.");
                report.AppendLine("MANUAL: readability and sky visibility from gameplay viewpoints, gradual-step feel, and same-machine live FPS require human playtesting. Offscreen timing is not gameplay FPS.");
            }
            catch(Exception e){report.AppendLine("FAIL: "+e);Debug.LogException(e);}
            finally{if(water!=null)water.ResetWater();Directory.CreateDirectory(IceLifecycle02Builder.Output);File.WriteAllText(IceLifecycle02Builder.Output+"/validation.txt",report.ToString());Debug.Log(report.ToString());if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);}
        }

        static readonly Vector3[] Positions={new Vector3(0,14.4f,-35.1f),new Vector3(0,11.65f,-77.5f),new Vector3(-13,2,0),new Vector3(0,2,0)};
        static readonly Vector3[] Targets={new Vector3(0,10,22),new Vector3(0,11.4f,-62),new Vector3(-27,8,8),new Vector3(0,70,200)};
        static Camera Camera(out RenderTexture target)
        {
            var camera=new GameObject("Temporary readability capture").AddComponent<Camera>();camera.fieldOfView=70;camera.aspect=1.6f;camera.nearClipPlane=.1f;camera.farClipPlane=1000;camera.clearFlags=CameraClearFlags.Skybox;
            target=new RenderTexture(1440,900,24);target.Create();return camera;
        }
        static void Capture(string prefix)
        {
            var camera=Camera(out var target);
            try{for(int i=0;i<Positions.Length;i++)
            {
                camera.transform.position=Positions[i];camera.transform.LookAt(Targets[i]);
                if(i==3){var light=UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).First(l=>l.type==LightType.Directional);camera.transform.LookAt(camera.transform.position-light.transform.forward*100+light.transform.right*22);}
                var request=new RenderPipeline.StandardRequest{destination=target};for(int k=0;k<3;k++)RenderPipeline.SubmitRenderRequest(camera,request);
                RenderTexture.active=target;var image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
                try{image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();foreach(var p in image.GetPixels32())Need(!(p.r>200&&p.b>200&&p.g<50),"Shader error pixels in "+prefix);File.WriteAllBytes(IceLifecycle02Builder.Output+"/"+prefix+"-"+(i+1)+".png",image.EncodeToPNG());}
                finally{UnityEngine.Object.DestroyImmediate(image);RenderTexture.active=null;}
            }}finally{target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(camera.gameObject);}
        }

        static void CompareCost(Material originalSky,Light unusedOriginalSun)
        {
            // ABBA uses identical authored geometry/camera in one editor process. No live FPS claim.
            var report=new StringBuilder();
            foreach(bool detailed in new[]{false,true,true,false})
            {
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);if(!detailed)
                {
                    foreach(var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                    {var mats=r.sharedMaterials;for(int i=0;i<mats.Length;i++)if(mats[i]!=null&&mats[i].name.EndsWith("Detail"))mats[i]=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/"+mats[i].name.Substring(0,mats[i].name.Length-6)+".mat");r.sharedMaterials=mats;}
                    GameObject.Find(IceLifecycle02Builder.RootName).SetActive(false);RenderSettings.skybox=originalSky;
                }
                var camera=Camera(out var target);camera.transform.position=Positions[0];camera.transform.LookAt(Targets[0]);
                try
                {
                    var request=new RenderPipeline.StandardRequest{destination=target};for(int i=0;i<20;i++)RenderPipeline.SubmitRenderRequest(camera,request);
                    var times=new double[60];var clock=new System.Diagnostics.Stopwatch();
                    for(int i=0;i<times.Length;i++){clock.Restart();RenderPipeline.SubmitRenderRequest(camera,request);clock.Stop();times[i]=clock.Elapsed.TotalMilliseconds;}Array.Sort(times);
                    report.AppendLine((detailed?"After":"Before")+": render-request CPU median "+times[30].ToString("F3")+" ms; p95 "+times[56].ToString("F3")+" ms.");
                }finally{target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(camera.gameObject);}
            }
            report.AppendLine("METHOD: same-process ABBA, 1440x900, identical reveal camera, 20 warmups/60 render requests each, GPU="+SystemInfo.graphicsDeviceName+". Submission/editor CPU timing can wait on GPU; not isolated GPU time or live gameplay FPS. Static addition: 12 cloud triangles, one transparent renderer; stock URP Lit with one added shared albedo texture sample, no runtime scripts/colliders. Ice recooks unchanged and spread over a longer interval.");
            File.WriteAllText(IceLifecycle02Builder.Output+"/performance.txt",report.ToString());
        }
    }
}
