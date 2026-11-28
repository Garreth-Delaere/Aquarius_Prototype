using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Aquarius.Prototype.Editor
{
    public static class Falling02Builder
    {
        public const string Output="Builds/Falling02Preview";
        public const string Folder="Assets/Prototype/Valley/Falling02";
        public const string Marker="Falling 02 - Refinement applied";
        public static void Build()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            if(GameObject.Find(Marker)!=null)return;
            Directory.CreateDirectory(Output);
            var player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();var damage=player.GetComponent<PlayerFallDamage>();
            var bob=player.GetComponent<FirstPersonHeadBob>();var effects=player.GetComponent<PlayerFallPresentation>();
            var lightsWithoutData=new List<Light>();foreach(var light in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))if(light.GetComponent<UniversalAdditionalLightData>()==null)lightsWithoutData.Add(light);
            var source=Array.Find(UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None),s=>s.name=="Natural pool 1");
            if(source==null)throw new Exception("Left outdoor pool missing");
            var terrain=GameObject.Find("Valley floor and continuous cliff rim - 116 x 116 m mesh").GetComponent<Collider>();
            Capture(source,"before");
            string previous="Bob "+bob.verticalAmplitude+" / "+bob.lateralAmplitude+" m; frequencies "+bob.walkingFrequency+" / "+bob.sprintingFrequency+" Hz.";
            bob.verticalAmplitude=.045f;bob.lateralAmplitude=.018f;bob.walkingFrequency=2;bob.sprintingFrequency=3.1f;bob.maximumCameraOffset=.18f;
            damage.enableFallDamage=false;
            effects.maximumLineOpacity=.65f;effects.lineCount=48;effects.minimumLineCount=14;effects.centreClearFraction=.65f;
            effects.maximumLineLength=.28f;effects.maximumLineThickness=3.5f;effects.enableFallingShake=true;effects.enableLandingImpact=true;
            // This one previously planar puddle intersects multiple non-coplanar terrain triangles.
            // Bake a small surface once; no terrain queries or mesh rebuilding happen at runtime.
            if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder(ValleySceneBuilder.AssetFolder,"Falling02");
            var surface=source.waterSurfaceRenderer.transform;var oldBounds=source.waterSurfaceRenderer.bounds;
            Vector3 centre=source.transform.position;
            if(!terrain.Raycast(new Ray(centre+Vector3.up*10,Vector3.down),out var centreHit,30))throw new Exception("No terrain under pool");
            centre.y=centreHit.point.y+.004f;
            var vertices=new List<Vector3>();var triangles=new List<int>();const int sectors=32,rings=4;
            var worldPoints=new List<Vector3>{centre};
            for(int ring=1;ring<=rings;ring++)for(int i=0;i<sectors;i++)
            {
                float angle=i*Mathf.PI*2/sectors;
                var point=centre+new Vector3(Mathf.Cos(angle)*oldBounds.extents.x*ring/rings,0,Mathf.Sin(angle)*oldBounds.extents.z*ring/rings);
                if(!terrain.Raycast(new Ray(point+Vector3.up*10,Vector3.down),out var hit,30))throw new Exception("No terrain under puddle edge");
                point.y=hit.point.y+.004f;worldPoints.Add(point);
            }
            source.transform.position=centre;surface.localPosition=Vector3.zero;surface.localRotation=Quaternion.identity;surface.localScale=Vector3.one;
            foreach(var point in worldPoints)vertices.Add(surface.InverseTransformPoint(point));
            for(int i=0;i<sectors;i++)triangles.AddRange(new[]{0,1+(i+1)%sectors,1+i});
            for(int ring=0;ring<rings-1;ring++)for(int i=0;i<sectors;i++)
            {int a=1+ring*sectors+i,b=1+ring*sectors+(i+1)%sectors,c=a+sectors,d=b+sectors;triangles.AddRange(new[]{a,b,c,b,d,c});}
            float extraClearance=0;
            for(int i=0;i<triangles.Count;i+=3)for(int a=0;a<=4;a++)for(int b=0;b<=4-a;b++)
            {
                Vector3 point=surface.TransformPoint((vertices[triangles[i]]*a+vertices[triangles[i+1]]*b+vertices[triangles[i+2]]*(4-a-b))/4);
                if(terrain.Raycast(new Ray(point+Vector3.up*10,Vector3.down),out var hit,30))extraClearance=Mathf.Max(extraClearance,hit.point.y-point.y+.004f);
            }
            Vector3 lift=surface.InverseTransformVector(Vector3.up*extraClearance);for(int i=0;i<vertices.Count;i++)vertices[i]+=lift;
            source.waterSurfaceRenderer.shadowCastingMode=ShadowCastingMode.Off;
            var mesh=new Mesh{name="Terrain-fitted left puddle - 224 triangles"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh,Folder+"/LeftPuddleSurface.asset");surface.GetComponent<MeshFilter>().sharedMesh=mesh;source.useSurfaceMeshPicking=true;
            new GameObject(Marker);
            foreach(var light in lightsWithoutData){var data=light.GetComponent<UniversalAdditionalLightData>();if(data!=null)UnityEngine.Object.DestroyImmediate(data);}
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Capture(source,"after");
            File.WriteAllText(Output+"/implementation.txt",previous+"\nUpdated bob .045 / .018 m, frequencies 2 / 3.1 Hz; shared camera cap .18 m.\nHealth/death disabled; impact severity and safe pond retained.\nNatural pool 1 at "+source.transform.position+" uses 129 sampled vertices / 224 triangles with adaptive additional clearance "+extraClearance.ToString("F4")+" m, matching mesh-based selection. Other sources/terrain unchanged.\n");
        }
        static void Capture(WaterSource source,string suffix)
        {
            ShaderUtil.allowAsyncCompilation=false;var go=new GameObject("Temporary puddle camera");var camera=go.AddComponent<Camera>();camera.fieldOfView=65;camera.aspect=1.6f;camera.nearClipPlane=.1f;camera.farClipPlane=300;
            var rt=new RenderTexture(1440,900,24,RenderTextureFormat.ARGB32);rt.Create();
            try
            {
                Shot(camera,rt,source.transform.position+new Vector3(4,1.8f,-3),source.transform.position,"01-left-puddle-"+suffix);
                Shot(camera,rt,new Vector3(0,14.4f,-35.1f),source.transform.position,"02-from-exit-"+suffix);
            }
            finally{rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);}
        }
        static void Shot(Camera camera,RenderTexture rt,Vector3 at,Vector3 look,string name)
        {
            camera.transform.position=at;camera.transform.LookAt(look);var request=new RenderPipeline.StandardRequest{destination=rt};
            if(!RenderPipeline.SupportsRenderRequest(camera,request))throw new Exception("URP capture unsupported");RenderPipeline.SubmitRenderRequest(camera,request);RenderPipeline.SubmitRenderRequest(camera,request);
            RenderTexture.active=rt;var texture=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            try{texture.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);texture.Apply();foreach(var p in texture.GetPixels32())if(p.r>200&&p.b>200&&p.g<50)throw new Exception("Shader error");File.WriteAllBytes(Output+"/"+name+".png",texture.EncodeToPNG());}
            finally{RenderTexture.active=null;UnityEngine.Object.DestroyImmediate(texture);}
        }
    }
}
