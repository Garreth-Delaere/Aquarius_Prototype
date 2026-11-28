using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aquarius.Prototype.Editor
{
    // Explicit editor migration; no procedural decoration or simulation at runtime.
    public static class IceLifecycle02Builder
    {
        public const string Folder="Assets/Prototype/Valley/Readability02";
        public const string Output="Builds/IceLifecycle02Preview";
        public const string RootName="Readability 02 - static sky references";

        public static void Build()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            if(GameObject.Find(RootName)!=null)throw new InvalidOperationException("Readability 02 already applied; refusing to overwrite tuning.");
            Directory.CreateDirectory(Folder);Directory.CreateDirectory(Output);AssetDatabase.Refresh();
            var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();
            water.frozenWaterLifetime=30;water.iceMeltingDuration=25;
            water.tutorialFrozenWaterLifetime=60;water.tutorialIceMeltingDuration=50;
            // Existing 16 stages / two recooks per frame are intentionally unchanged.
            MakeDetail("GroundDetail",false);MakeDetail("RockDetail",true);
            int changed=0;
            foreach(var renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                // Change shared scene references only; water, ice and sandbox material assets stay intact.
                var mats=renderer.sharedMaterials;bool dirty=false;
                for(int i=0;i<mats.Length;i++)
                {
                    var old=mats[i];if(old==null)continue;
                    bool ground=old.name=="M_Ground";
                    bool rock=old.name=="CourseRock"||old.name=="CourseWood"||old.name.StartsWith("CaveRock",StringComparison.OrdinalIgnoreCase)||old.name.StartsWith("CavernRock",StringComparison.OrdinalIgnoreCase);
                    if(!ground&&!rock)continue;
                    string path=Folder+"/"+old.name+"Detail.mat";
                    var material=AssetDatabase.LoadAssetAtPath<Material>(path);
                    if(material==null)
                    {
                        material=new Material(old){name=old.name+"Detail"};
                        var palette=old.HasProperty("_BaseColor")?old.GetColor("_BaseColor"):old.color;
                        material.SetColor("_BaseColor",new Color(palette.r*2,palette.g*2,palette.b*2,palette.a));
                        material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"/"+(ground?"GroundDetail":"RockDetail")+".png"));
                        material.SetTextureScale("_BaseMap",Vector2.one*(ground?.65f:.45f));
                        AssetDatabase.CreateAsset(material,path);
                    }
                    mats[i]=material;dirty=true;
                }
                if(dirty){renderer.sharedMaterials=mats;AddDetailUV(renderer);changed++;}
            }
            var sun=UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l=>l.type==LightType.Directional&&l.enabled).OrderByDescending(l=>l.intensity).First();
            RenderSettings.sun=sun;
            var sky=new Material(RenderSettings.skybox){name="Readable sky - fixed sun"};
            if(!sky.HasProperty("_SunSize"))throw new InvalidOperationException("Expected existing procedural skybox");
            sky.SetFloat("_SunSize",.045f);sky.SetFloat("_SunDisk",2);sky.EnableKeyword("_SUNDISK_HIGH_QUALITY");sky.DisableKeyword("_SUNDISK_SIMPLE");sky.DisableKeyword("_SUNDISK_NONE");
            AssetDatabase.CreateAsset(sky,Folder+"/ReadableSky.mat");RenderSettings.skybox=sky;
            MakeClouds();AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            File.WriteAllText(Output+"/build.txt","Shared standard URP Lit detail assigned to "+changed+" renderers; render-only UV copies retain positions/normals/indices. No gameplay geometry/collider changes. Six static cloud quads, one shared material; procedural sun follows existing light.\n");
        }


        static void AddDetailUV(MeshRenderer renderer)
        {
            var filter=renderer.GetComponent<MeshFilter>();
            if(filter==null||filter.sharedMesh==null)return;
            var source=filter.sharedMesh;var scale=renderer.transform.lossyScale;
            string key=GlobalObjectId.GetGlobalObjectIdSlow(source)+scale.ToString("F4");
            string path=Folder+"/UV-"+Hash128.Compute(key)+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(mesh==null)
            {
                // Shared render-only variants: no vertex splitting, topology changes or collider cooking.
                mesh=UnityEngine.Object.Instantiate(source);mesh.name=source.name+" - detail UV";
                var vertices=mesh.vertices;var normals=mesh.normals;var uv=new Vector2[vertices.Length];
                for(int i=0;i<vertices.Length;i++)
                {
                    Vector3 at=Vector3.Scale(vertices[i],scale),normal=normals[i];
                    if(Mathf.Abs(normal.y)>=Mathf.Abs(normal.x)&&Mathf.Abs(normal.y)>=Mathf.Abs(normal.z))uv[i]=new Vector2(at.x,at.z);
                    else if(Mathf.Abs(normal.x)>=Mathf.Abs(normal.z))uv[i]=new Vector2(at.z,at.y);
                    else uv[i]=new Vector2(at.x,at.y);
                }
                // The continuous terrain already has seamless XZ coordinates (one unit / 10 m).
                // Keep that continuity at the smooth cliff transitions rather than switching axes per vertex.
                if(source.name.StartsWith("Valley ground",StringComparison.Ordinal)&&source.uv.Length==vertices.Length)
                {
                    var existing=source.uv;
                    for(int i=0;i<uv.Length;i++)uv[i]=existing[i]*10;
                }
                mesh.uv=uv;AssetDatabase.CreateAsset(mesh,path);
            }
            filter.sharedMesh=mesh;
        }

        static void MakeDetail(string name,bool rock)
        {
            const int size=256;var image=new Texture2D(size,size,TextureFormat.RGB24,false);
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                float u=x/(float)size,v=y/(float)size;
                // Blended periodic noise avoids distracting stripes/checkers on large cliff faces.
                float low=TileNoise(u,v,4,13.7f),medium=TileNoise(u,v,13,29.3f),fine=TileNoise(u,v,37,43.1f);
                float broad=(low-.5f)*.8f+(medium-.5f)*.45f+(fine-.5f)*.2f;
                float strata=rock?Mathf.Sin(2*Mathf.PI*(v*5+low*.45f))*.035f:0;
                uint h=(uint)(x*374761393+y*668265263);h=(h^(h>>13))*1274126177u;float grain=(h%1000)/999f;
                float value=Mathf.Clamp01(.5f+(broad+strata+(grain-.5f)*.13f)*.5f);
                if(!rock&&grain>.985f)value=.34f; // Sparse grit gives readable movement/scale cues.
                image.SetPixel(x,y,new Color(value,value,value));
            }
            File.WriteAllBytes(Folder+"/"+name+".png",image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);
            AssetDatabase.ImportAsset(Folder+"/"+name+".png");
            var importer=(TextureImporter)AssetImporter.GetAtPath(Folder+"/"+name+".png");
            importer.sRGBTexture=false;importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Repeat;importer.maxTextureSize=size;importer.textureCompression=TextureImporterCompression.Compressed;importer.SaveAndReimport();
        }

        static float TileNoise(float u,float v,float frequency,float offset)
        {
            float a=Mathf.PerlinNoise(offset+u*frequency,offset+v*frequency);
            float b=Mathf.PerlinNoise(offset+(u-1)*frequency,offset+v*frequency);
            float c=Mathf.PerlinNoise(offset+u*frequency,offset+(v-1)*frequency);
            float d=Mathf.PerlinNoise(offset+(u-1)*frequency,offset+(v-1)*frequency);
            return Mathf.Lerp(Mathf.Lerp(a,b,u),Mathf.Lerp(c,d,u),v);
        }

        static void MakeClouds()
        {
            const int width=256,height=128;var tex=new Texture2D(width,height,TextureFormat.RGBA32,false);
            for(int y=0;y<height;y++)for(int x=0;x<width;x++)
            {
                float u=x/(float)(width-1),v=y/(float)(height-1),density=0;
                foreach(var puff in new[]{new Vector3(.28f,.43f,.23f),new Vector3(.5f,.58f,.3f),new Vector3(.73f,.44f,.22f)})
                    density=Mathf.Max(density,Mathf.Clamp01(1-new Vector2((u-puff.x)/puff.z,(v-puff.y)/(puff.z*1.45f)).sqrMagnitude));
                float alpha=Mathf.SmoothStep(0,.82f,density)*.8f;
                tex.SetPixel(x,y,new Color(.86f+.14f*v,.9f+.1f*v,1,alpha));
            }
            string path=Folder+"/Cloud.png";File.WriteAllBytes(path,tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(path);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.alphaIsTransparency=true;importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Clamp;importer.maxTextureSize=256;importer.SaveAndReimport();
            var material=new Material(Shader.Find("Universal Render Pipeline/Unlit")){name="Shared placeholder clouds"};
            material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(path));material.SetColor("_BaseColor",Color.white);
            material.SetFloat("_Surface",1);material.SetFloat("_Blend",0);material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);material.SetFloat("_ZWrite",0);material.SetFloat("_Cull",0);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");material.SetOverrideTag("RenderType","Transparent");material.renderQueue=3000;
            material.SetShaderPassEnabled("ShadowCaster",false);material.SetShaderPassEnabled("DepthOnly",false);material.SetShaderPassEnabled("DepthNormalsOnly",false);
            AssetDatabase.CreateAsset(material,Folder+"/Cloud.mat");
            var vertices=new Vector3[24];var uv=new Vector2[24];var indices=new int[36];
            for(int i=0;i<6;i++)
            {
                float angle=(i*60+17)*Mathf.Deg2Rad;var centre=new Vector3(Mathf.Sin(angle)*230,100+(i%3)*22,Mathf.Cos(angle)*230);
                var right=Vector3.Cross(Vector3.up,-centre.normalized).normalized;var up=Vector3.Cross(-centre.normalized,right).normalized;
                float halfWidth=25+(i%3)*7,halfHeight=halfWidth*.35f;int j=i*4;
                vertices[j]=centre-right*halfWidth-up*halfHeight;vertices[j+1]=centre+right*halfWidth-up*halfHeight;vertices[j+2]=centre+right*halfWidth+up*halfHeight;vertices[j+3]=centre-right*halfWidth+up*halfHeight;
                uv[j]=new Vector2(0,0);uv[j+1]=new Vector2(1,0);uv[j+2]=new Vector2(1,1);uv[j+3]=new Vector2(0,1);
                int k=i*6;indices[k]=j;indices[k+1]=j+1;indices[k+2]=j+2;indices[k+3]=j;indices[k+4]=j+2;indices[k+5]=j+3;
            }
            var mesh=new Mesh{name="Six cloud cards - 12 triangles"};mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=indices;mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh,Folder+"/CloudCards.asset");
            var go=new GameObject(RootName);go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            renderer.lightProbeUsage=LightProbeUsage.Off;renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;go.isStatic=true;
        }
    }
}
