using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aquarius.Prototype.Editor
{
    public static class FallingIterationBuilder
    {
        public const string RootName="Falling 01 - Cave exterior rock envelope";
        public const string Folder="Assets/Prototype/Valley/CaveExterior";
        public const string Output="Builds/Falling01Preview";
        public static void Build()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            foreach(var root in scene.GetRootGameObjects())if(root.name==RootName)return;
            Directory.CreateDirectory(Output);
            var lightsWithoutData=new List<Light>();
            foreach(var light in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                if(light.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>()==null)lightsWithoutData.Add(light);
            CaptureExterior("before");
            var tutorial=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();var player=tutorial.player;
            var damage=player.GetComponent<PlayerFallDamage>();if(damage==null)damage=player.gameObject.AddComponent<PlayerFallDamage>();
            if(player.GetComponent<PlayerFallPresentation>()==null)player.gameObject.AddComponent<PlayerFallPresentation>();
            var bob=player.GetComponent<FirstPersonHeadBob>();bob.verticalAmplitude=.025f;bob.lateralAmplitude=.011f;
            var pond=Array.Find(UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None),s=>s.name.StartsWith("Landing pond"));
            if(pond==null)throw new InvalidOperationException("Landing pond missing");
            var safe=pond.gameObject.AddComponent<SafeWaterLanding>();safe.source=pond;safe.effectiveDepth=3;safe.bedContactTolerance=.2f;
            var terrain=GameObject.Find("Valley floor and continuous cliff rim - 116 x 116 m mesh");
            safe.bedCollider=terrain.GetComponent<Collider>();damage.safeWaterLandings=new[]{safe};
            if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder(ValleySceneBuilder.AssetFolder,"CaveExterior");
            var rootObject=new GameObject(RootName);rootObject.transform.position=tutorial.tutorialSpace.position;
            var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/CourseRock.mat");
            MeshObject(rootObject.transform,"Exterior faceted shell - decorative, shadows off",Envelope(),material,"ExteriorEnvelope",false);
            // Full lower face masks the previously exposed interior floor/water from the valley.
            MeshObject(rootObject.transform,"Faceted rock face around approved opening",FrontFacade(),material,"FrontFacade",false);
            var support=Prism(new[]{new Vector2(-3.2f,6.6f),new Vector2(3.2f,6.6f),new Vector2(2,12.9f),new Vector2(-2,12.9f)},-10,2.5f);
            MeshObject(rootObject.transform,"Solid rock beneath reveal terrace",support,material,"TerraceFoundation",true);
            // Only accessible foundations receive collision. No complex collider on the decorative shell.
            Box(rootObject.transform,"Buried foundation west chamber",new Vector3(0,-5.15f,-4.8f),new Vector3(12,9.7f,2.4f));
            Box(rootObject.transform,"Buried foundation water chamber",new Vector3(0,-5.15f,1.8f),new Vector3(16,9.7f,10.8f));
            var rockMesh=AssetDatabase.LoadAssetAtPath<Mesh>(ValleySceneBuilder.AssetFolder+"/BlockoutRock.asset");
            Outcrop(rootObject.transform,"West exterior rock foot",new Vector3(-6,-3,5.5f),new Vector3(6,14,6),-12,rockMesh,material,true);
            Outcrop(rootObject.transform,"East exterior rock foot",new Vector3(6,-3,5.5f),new Vector3(6,14,6),17,rockMesh,material,true);
            Outcrop(rootObject.transform,"Exterior arch crown",new Vector3(0,7.5f,6.7f),new Vector3(18,4,5),5,rockMesh,material,false);
            File.WriteAllText(Output+"/exterior-investigation.txt","CONFIRMED: the approved cave used inward-facing thin wall/ceiling surfaces and a single upward-facing floor, with no coherent exterior foundation. From valley ground viewpoints this exposed the terrace underside and allowed interior water to appear suspended where the floor backface was culled. Added a closed outward-facing rock envelope and front mask around the preserved opening, plus supported terrace rock. Interior mesh/collision/source transforms remain unchanged. Exterior decorative renderers cast no shadows to preserve approved interior lighting. Reference images were not attached; exact screenshot match unconfirmed.");
            // URP preview rendering can attach default light metadata. Do not serialize that unrelated change.
            foreach(var light in lightsWithoutData)
            {
                var data=light.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>();
                if(data!=null)UnityEngine.Object.DestroyImmediate(data);
            }
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();CaptureExterior("after");
        }
        static void Outcrop(Transform parent,string name,Vector3 position,Vector3 scale,float yaw,Mesh mesh,Material material,bool collision)
        {
            var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localScale=scale;go.transform.localRotation=Quaternion.Euler(0,yaw,0);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;
            if(collision)go.AddComponent<MeshCollider>().sharedMesh=mesh;go.isStatic=true;
        }
        static void Box(Transform parent,string name,Vector3 at,Vector3 scale)
        {var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=at;var collider=go.AddComponent<BoxCollider>();collider.size=scale;go.isStatic=true;}
        static void MeshObject(Transform parent,string name,Mesh mesh,Material material,string asset,bool collision)
        {
            AssetDatabase.CreateAsset(mesh,Folder+"/"+asset+".asset");var go=new GameObject(name);go.transform.SetParent(parent,false);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;
            if(collision)go.AddComponent<MeshCollider>().sharedMesh=mesh;go.isStatic=true;
        }
        static Mesh Flat(List<Vector3> vertices,List<int> indices,string name)
        {var v=new Vector3[indices.Count];var t=new int[v.Length];for(int i=0;i<v.Length;i++){v[i]=vertices[indices[i]];t[i]=i;}var m=new Mesh{name=name};m.vertices=v;m.triangles=t;m.RecalculateNormals();m.RecalculateBounds();return m;}
        static Mesh Envelope()
        {
            // z, centre, outer half-width, roof (local to the approved tutorial origin).
            Vector4[] sections={new Vector4(-35,0,5.7f,6.3f),new Vector4(-29,-.3f,6,7),new Vector4(-26,-.6f,7.7f,7.6f),
                new Vector4(-22,.6f,6,6.5f),new Vector4(-16,0,6.5f,7),new Vector4(-9,.3f,6.7f,7),new Vector4(-6,0,6,6.5f),
                new Vector4(-3,-.2f,8.7f,8),new Vector4(1,.2f,8.7f,8.5f),new Vector4(7.2f,0,8.4f,8)};
            var v=new List<Vector3>();var tri=new List<int>();
            foreach(var s in sections)
            {
                float z=s.x,c=s.y,w=s.z,h=s.w;
                v.AddRange(new[]{new Vector3(c-w,-10,z),new Vector3(c-w-1.1f,1.5f,z),new Vector3(c-w*.85f,h-.3f,z),new Vector3(c+.2f,h+.5f,z),
                    new Vector3(c+w*.85f,h-.15f,z),new Vector3(c+w+1,1.5f,z),new Vector3(c+w,-10,z)});
            }
            for(int row=0;row<sections.Length-1;row++)for(int j=0;j<7;j++)
            {int a=row*7+j,b=(row+1)*7+j,c=row*7+(j+1)%7,d=(row+1)*7+(j+1)%7;tri.AddRange(new[]{a,b,c,b,d,c});}
            for(int i=1;i<6;i++)tri.AddRange(new[]{0,i,i+1});
            return Flat(v,tri,"Closed exterior rock envelope - approved interior untouched");
        }
        static Mesh FrontFacade()
        {
            // Match the outer shell crest exactly; leave the approved opening unobstructed.
            Vector2[] outer={new Vector2(-8.4f,-10),new Vector2(0,-10),new Vector2(8.4f,-10),new Vector2(9.4f,1.5f),
                new Vector2(7.14f,7.85f),new Vector2(.2f,8.5f),new Vector2(-7.14f,7.7f),new Vector2(-9.5f,1.5f)};
            Vector2[] inner={new Vector2(-2.4f,2.5f),new Vector2(0,2.5f),new Vector2(2.4f,2.5f),new Vector2(2.4f,3.875f),
                new Vector2(2.4f,5.25f),new Vector2(0,5.25f),new Vector2(-2.4f,5.25f),new Vector2(-2.4f,3.875f)};
            var v=new List<Vector3>();var t=new List<int>();
            foreach(var p in outer)v.Add(new Vector3(p.x,p.y,7.2f));foreach(var p in inner)v.Add(new Vector3(p.x,p.y,7.2f));
            for(int i=0;i<8;i++){int j=(i+1)%8;t.AddRange(new[]{i,j,8+j,i,8+j,8+i});}
            return Flat(v,t,"Faceted exterior front with approved portal opening");
        }
        static Mesh Prism(Vector2[] polygon,float bottom,float top)
        {
            int n=polygon.Length;var v=new List<Vector3>();var t=new List<int>();
            foreach(var p in polygon)v.Add(new Vector3(p.x,bottom,p.y));foreach(var p in polygon)v.Add(new Vector3(p.x,top,p.y));
            for(int i=1;i<n-1;i++){t.AddRange(new[]{0,i,i+1});t.AddRange(new[]{n,n+i+1,n+i});}
            for(int i=0;i<n;i++){int j=(i+1)%n;t.AddRange(new[]{i,n+i,j,j,n+i,n+j});}
            return Flat(v,t,"Low triangle solid terrace foundation");
        }
        public static void CaptureExterior(string suffix)
        {
            Directory.CreateDirectory(Output);ShaderUtil.allowAsyncCompilation=false;var go=new GameObject("Temporary exterior comparison camera");
            var camera=go.AddComponent<Camera>();camera.fieldOfView=70;camera.aspect=1.6f;camera.nearClipPlane=.1f;camera.farClipPlane=300;
            var rt=new RenderTexture(1440,900,24,RenderTextureFormat.ARGB32);rt.Create();
            try
            {
                Shot(camera,rt,new Vector3(12,1.65f,-24),new Vector3(0,11,-48),"01-east-ground-"+suffix);
                Shot(camera,rt,new Vector3(-18,1.65f,-25),new Vector3(0,12,-46),"02-west-ground-"+suffix);
                Shot(camera,rt,new Vector3(0,1.65f,-24),new Vector3(0,11,-48),"03-pond-ground-"+suffix);
            }
            finally{rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);}
        }
        static void Shot(Camera camera,RenderTexture rt,Vector3 at,Vector3 look,string name)
        {
            camera.transform.position=at;camera.transform.LookAt(look);var request=new RenderPipeline.StandardRequest{destination=rt};
            if(!RenderPipeline.SupportsRenderRequest(camera,request))throw new InvalidOperationException("Capture unsupported");
            RenderPipeline.SubmitRenderRequest(camera,request);RenderPipeline.SubmitRenderRequest(camera,request);RenderTexture.active=rt;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            try{image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();foreach(var p in image.GetPixels32())if(p.r>200&&p.b>200&&p.g<50)throw new Exception("Shader error");File.WriteAllBytes(Output+"/"+name+".png",image.EncodeToPNG());}
            finally{RenderTexture.active=null;UnityEngine.Object.DestroyImmediate(image);}
        }
    }
}
