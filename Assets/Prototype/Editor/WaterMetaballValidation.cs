using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;
namespace Aquarius.Prototype.Editor
{
    public static class WaterMetaballValidation
    {
        [MenuItem("Aquarius/Validate Metaball Surface")]
        public static void Run()
        {
            var previous=SceneManager.GetActiveScene();
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,Application.isBatchMode?NewSceneMode.Single:NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
            try
            {
                var cheap=new GameObject("Default lightweight renderer").AddComponent<WaterStream>();cheap.Initialize();
                var cheapDisplay=cheap.GetComponent<WaterDropletRenderer>();
                Require(!cheapDisplay.useMetaballSurface,"New water must default to lightweight particles.");
                var cheapDrops=(List<WaterStream.Droplet>)cheap.Droplets;
                cheapDrops.Add(new WaterStream.Droplet{position=Vector3.zero});cheapDisplay.Show(cheap);
                Require(cheap.GetComponent<ParticleSystemRenderer>().enabled&&cheap.GetComponent<ParticleSystem>().particleCount==1&&cheap.GetComponent<WaterMetaballSurface>()==null,"Default path must render liquid without creating or rebuilding a metaball surface.");
                UnityEngine.Object.DestroyImmediate(cheap.gameObject);
                var water=new GameObject("Metaball validation").AddComponent<WaterStream>();water.Initialize();
                var display=water.GetComponent<WaterDropletRenderer>();display.useMetaballSurface=true;display.material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/ChannelWater.mat");
                water.gameObject.AddComponent<WaterMetaballSurface>(); // Existing scene component must be reused.
                var drops=(List<WaterStream.Droplet>)water.Droplets;
                drops.Add(new WaterStream.Droplet{position=Vector3.left*0.25f});drops.Add(new WaterStream.Droplet{position=Vector3.right*0.25f});display.Show(water);
                Require(water.GetComponents<WaterMetaballSurface>().Length==1,"Renderer must reuse existing Inspector surface settings.");
                var surface=water.GetComponent<WaterMetaballSurface>();surface.cellSize=0.04f;surface.Hide();display.Show(water);
                Mesh mesh=water.GetComponentInChildren<MeshFilter>().sharedMesh;
                Require(!surface.BudgetExceeded&&mesh.vertexCount>0,"Two droplets must generate geometry.");
                Require(Components(mesh)==2,"Distant droplets must remain separate surfaces.");
                drops[0]=new WaterStream.Droplet{position=Vector3.left*0.075f};drops[1]=new WaterStream.Droplet{position=Vector3.right*0.075f};
                surface.Hide();display.Show(water);Require(Components(mesh)==1,"Nearby droplet fields must blend into one connected surface.");
                CheckMesh(mesh);Require(water.GetComponentInChildren<MeshCollider>()==null,"Liquid metaballs must not create traversal collision.");
                Require(!water.GetComponent<ParticleSystemRenderer>().enabled,"Successful metaball surface must hide the faceted particle renderer.");
                Require(water.GetComponent<ParticleSystem>().particleCount==0,"Hidden particles must not be populated in metaball mode.");
                var deadline=typeof(WaterMetaballSurface).GetField("nextUpdate",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
                deadline.SetValue(surface,float.PositiveInfinity);Bounds cachedBounds=mesh.bounds;int cachedCount=mesh.vertexCount;
                drops.Add(new WaterStream.Droplet{position=Vector3.right*2});display.Show(water);
                Require(mesh.bounds==cachedBounds&&mesh.vertexCount==cachedCount,"New emitted droplets must not bypass the rebuild interval.");
                Require(water.GetComponent<ParticleSystem>().particleCount==0,"Count changes must not upload hidden particles.");
                deadline.SetValue(surface,-1f);display.Show(water);Require(mesh.bounds.max.x>1.5f,"A due rebuild must include newly emitted water.");drops.RemoveAt(2);
                display.useMetaballSurface=false;display.Show(water);Require(water.GetComponent<ParticleSystemRenderer>().enabled&&water.GetComponent<ParticleSystem>().particleCount==drops.Count,"Toggle off must immediately upload the current original particles.");
                typeof(WaterDropletRenderer).GetField("particleRenderer",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(display,null);
                display.useMetaballSurface=true;surface.maximumSamples=1;surface.Hide();display.Show(water);
                Require(surface.BudgetExceeded&&water.GetComponent<ParticleSystemRenderer>().enabled&&water.GetComponent<ParticleSystem>().particleCount==drops.Count,"Budget overflow must retain all liquid through particle fallback.");
                surface.maximumSamples=60000;surface.cellSize=0.1f;drops.Clear();
                for(int i=0;i<160;i++){float t=i/159f;drops.Add(new WaterStream.Droplet{position=new Vector3((t-0.5f)*8,Mathf.Sin(t*Mathf.PI*2)*0.5f,Mathf.Sin(t*Mathf.PI*2)*0.4f),shapeId=1});}
                var saved=new Vector3[drops.Count];for(int i=0;i<saved.Length;i++)saved[i]=drops[i].position;
                double fineMilliseconds=Measure(display,surface,water,0.08f);int fineVertices=mesh.vertexCount;
                double milliseconds=Measure(display,surface,water,0.1f);
                Require(!surface.BudgetExceeded&&mesh.vertexCount>0&&mesh.vertexCount<fineVertices,"Coarser 160-droplet surface must fit the budget with fewer vertices.");CheckMesh(mesh);
                Require(water.GetComponent<ParticleSystem>().particleCount==0,"Returning from fallback must clear the hidden particle buffer.");
                for(int i=0;i<saved.Length;i++)Require(drops[i].position==saved[i],"Visual extraction must never change simulation positions.");
                int count=mesh.vertexCount;
                drops.Clear();deadline.SetValue(surface,float.PositiveInfinity);display.Show(water);Require(mesh.vertexCount==0&&water.GetComponent<ParticleSystem>().particleCount==0,"Clearing water must remove all liquid visuals.");
                string pass="PASS: default particle path creates no metaball component; count changes respect rebuild interval, hidden particles skipped/cleared, toggle/fallback immediately upload current water, zero-water clears immediately; real field merging/separation, finite vertices/normals, outward winding, no liquid collider, original particle toggle, overflow fallback, unchanged simulation positions, empty cleanup; 160-droplet stream vertices="+count+", median extraction 0.08m="+fineMilliseconds.ToString("F2")+" ms ("+fineVertices+" vertices), 0.10m="+milliseconds.ToString("F2")+" ms (5 warm runs each; isolated Editor, not a gameplay benchmark).";
                File.WriteAllText("WaterMetaballValidation.txt",pass);Debug.Log(pass);
            }
            catch(Exception e){File.WriteAllText("WaterMetaballValidation.txt","FAIL: "+e);Debug.LogException(e);}
            finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);if(SceneManager.sceneCount>1)EditorSceneManager.CloseScene(scene,true);}
        }
        static double Measure(WaterDropletRenderer display,WaterMetaballSurface surface,WaterStream water,float cell)
        {
            surface.cellSize=cell;surface.Hide();display.Show(water); // Warm buffers and JIT before timing.
            var times=new double[5];
            for(int i=0;i<times.Length;i++){surface.Hide();var clock=Stopwatch.StartNew();display.Show(water);clock.Stop();times[i]=clock.Elapsed.TotalMilliseconds;}
            System.Array.Sort(times);return times[times.Length/2];
        }
        static void CheckMesh(Mesh mesh)
        {
            var vs=mesh.vertices;var ns=mesh.normals;var ts=mesh.triangles;
            for(int i=0;i<vs.Length;i++)Require(float.IsFinite(vs[i].x)&&float.IsFinite(vs[i].y)&&float.IsFinite(vs[i].z)&&ns[i].sqrMagnitude>0.9f,"Mesh data must be finite with unit normals.");
            for(int i=0;i<ts.Length;i+=3){int a=ts[i],b=ts[i+1],c=ts[i+2];Require(Vector3.Dot(Vector3.Cross(vs[b]-vs[a],vs[c]-vs[a]),ns[a]+ns[b]+ns[c])>=-0.00001f,"Triangle winding must face outward.");}
        }
        static int Components(Mesh mesh)
        {
            var vertices=mesh.vertices;var triangles=mesh.triangles;var keys=new Dictionary<Vector3Int,int>();var parent=new List<int>();var ids=new int[vertices.Length];
            for(int i=0;i<vertices.Length;i++){var key=Vector3Int.RoundToInt(vertices[i]*10000);if(!keys.TryGetValue(key,out int id)){id=parent.Count;keys.Add(key,id);parent.Add(id);}ids[i]=id;}
            for(int i=0;i<triangles.Length;i+=3){Join(parent,ids[triangles[i]],ids[triangles[i+1]]);Join(parent,ids[triangles[i]],ids[triangles[i+2]]);}
            var roots=new HashSet<int>();for(int i=0;i<parent.Count;i++)roots.Add(Root(parent,i));return roots.Count;
        }
        static int Root(List<int> p,int i){while(p[i]!=i){p[i]=p[p[i]];i=p[i];}return i;}
        static void Join(List<int> p,int a,int b){p[Root(p,a)]=Root(p,b);}
        static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
        public static void RunAll(){Run();WaterBasinReturnValidation.RunAll();}
    }
}
