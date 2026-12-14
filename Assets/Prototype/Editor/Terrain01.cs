using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class Terrain01
    {
        public const string Output="Builds/Terrain01",Folder="Assets/Prototype/Terrain01",RootName="Terrain 01 - expanded valley geography";
        public static void Inspect()
        {
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);
            var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;
            var lines=new List<string>{"Goal="+s.fountainGoal.position,"Cave mouth="+s.tutorialSkipExit.position,"Retry="+e.survival.revivalPoint.position,"Play bounds="+e.playableArea,"Night distance="+e.progressionDistanceForNight+" height="+e.progressionHeightForNight,"Lake="+e.atmosphere.lake.waterSurfaceRenderer.bounds};
            foreach(var r in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None).Where(x=>x.GetComponent<Collider>()!=null&&x.GetComponent<Collider>().bounds.max.z> -34&&x.GetComponent<Renderer>()!=null))
                lines.Add("GEOMETRY "+PathOf(r.transform)+" at="+r.transform.position+" bounds="+r.GetComponent<Renderer>().bounds+" mesh="+AssetDatabase.GetAssetPath(r.sharedMesh));
            foreach(var w in UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).Where(x=>x.transform.position.z> -35))lines.Add("SOURCE "+PathOf(w.transform)+" at="+w.transform.position+" size="+w.surfaceSize);
            for(int i=0;i<e.entryLandings.Length;i++)lines.Add("ENTRY "+i+" "+e.entryStarts[i].position+" "+e.entryCrests[i].position+" "+e.entryLandings[i].position);
            foreach(var t in e.emergencePoints)lines.Add("EMERGE "+t.position);
            File.WriteAllLines(Output+"/before-inspection.txt",lines);
        }
        static string PathOf(Transform t)=>t.parent==null?t.name:PathOf(t.parent)+"/"+t.name;
        static Terrain01Profile profile;
        static Transform root;
        static Material rock,grass,waterMaterial;
        static Mesh rockMesh;
        static readonly HashSet<string> changed=new HashSet<string>();
        static void Track(UnityEngine.Object o){changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString());EditorUtility.SetDirty(o);}
        static float Smooth(float a,float b,float v)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,v));
        static float Hill(float x,float z,float cx,float cz,float sx,float sz,float h)=>h*Mathf.Exp(-Mathf.Pow((x-cx)/sx,2)-Mathf.Pow((z-cz)/sz,2));
        public static float InteriorHeight(float x,float z,Terrain01Profile p)
        {
            float h=.6f+p.upperValleyHeight*Smooth(-4,148,z)+1.2f*Mathf.Sin(x*.07f+z*.035f)*Mathf.Sin(z*.045f);
            h+=Hill(x,z,-42,66,21,30,11)+Hill(x,z,54,81,24,33,10)+Hill(x,z,-31,111,25,25,8);
            h-=Hill(x,z,-15,56,17,18,8);
            float valley=7+13*Mathf.Sin(z*.043f);
            h-=p.ravineDepth*Mathf.Exp(-Mathf.Pow((x-valley)/6.5f,4))*Smooth(24,43,z)*(1-Smooth(94,117,z));
            float edge=Mathf.Max(Smooth(p.minimumX+22,p.minimumX,x),Smooth(p.maximumX-22,p.maximumX,x));
            edge=Mathf.Max(edge,Smooth(p.maximumZ-28,p.maximumZ,z));
            return Mathf.Max(.2f,h)+p.rimHeight*edge*(.9f+.1f*Mathf.Sin(x*.035f+z*.07f));
        }
        static Mesh SaveMesh(Mesh mesh,string name)
        {
            string path=Folder+"/"+name+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(old==null){AssetDatabase.CreateAsset(mesh,path);return mesh;}
            EditorUtility.CopySerialized(mesh,old);UnityEngine.Object.DestroyImmediate(mesh);EditorUtility.SetDirty(old);return old;
        }
        static GameObject Geometry(string name,Vector3 position,Vector3 scale,Mesh mesh,Material mat)
        {
            var go=new GameObject(name);go.transform.SetParent(root,false);go.transform.position=position;go.transform.localScale=scale;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=mat;go.AddComponent<MeshCollider>().sharedMesh=mesh;go.isStatic=true;return go;
        }
        public static void Apply()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);changed.Clear();
            if(GameObject.Find(RootName)!=null)throw new Exception("Terrain 01 already exists; preserve hand edits. Use ground-only rebake instead.");
            AssetDatabase.CreateFolder("Assets/Prototype","Terrain01");
            var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;
            var ground=UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None).First(x=>x.name.Contains("continuous cliff rim"));
            var bounds=ground.GetComponent<Renderer>().bounds;var mats=ground.GetComponent<Renderer>().sharedMaterials;
            rock=mats.Last();grass=mats[0];waterMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Combat03/Readable ordinary water.mat");
            rockMesh=GameObject.Find("Weathered outcrop 1").GetComponent<MeshFilter>().sharedMesh;
            root=new GameObject(RootName).transform;
            profile=ScriptableObject.CreateInstance<Terrain01Profile>();profile.minimumX=Mathf.Round(bounds.min.x)-32;profile.maximumX=Mathf.Round(bounds.max.x)+44;profile.minimumZ=Mathf.Round(bounds.min.z);profile.maximumZ=186;profile.seamZ=Mathf.Round(e.atmosphere.lake.waterSurfaceRenderer.bounds.max.z+4);
            profile.approvedGround=ground.sharedMesh;profile.approvedPosition=ground.transform.position;profile.approvedRotation=ground.transform.rotation;profile.approvedScale=ground.transform.lossyScale;
            AssetDatabase.CreateAsset(profile,Folder+"/Terrain01 profile.asset");
            BakeGround(ground);
            // Preserve cave, lake, retry and all player/water tuning. Move the complete destination as a group of authored records.
            Vector3 oldGoal=s.fountainGoal.position;Vector3 delta=new Vector3(45,50.35f,135)-oldGoal;
            var shift=new List<Transform>{s.fountainGoal,s.fountainChapter.transform};
            foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if(t.IsChildOf(s.fountainChapter.transform)||t==s.fountainChapter.transform||t==s.fountainGoal)continue;
                if(t.name.StartsWith("Fountain ")||t.name.StartsWith("Spirit Fountain ")||t.name=="09 Final approach terrace"||t.name=="10 Spirit Fountain summit landing"||t.name=="Final approach spring"||t.name=="Final ledge waterfall"||t.name=="Final ledge waterfall feeder cliff")shift.Add(t);
            }
            foreach(var t in shift.Distinct().Where(t=>!shift.Any(p=>p!=t&&t.IsChildOf(p)))){t.position+=delta;Track(t);}
            // Replace the former stepping-rock chain with broadly spaced natural formations.
            foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(x=>x.position.z> -8&&System.Text.RegularExpressions.Regex.IsMatch(x.name,"^0[1-8] "))){t.gameObject.SetActive(false);Track(t.gameObject);}
            var shortSpire=GameObject.Find("Short split spire").transform;shortSpire.position=s.fountainGoal.position+new Vector3(0,-12.85f,0);shortSpire.localScale=new Vector3(13,25,13);Track(shortSpire);
            var tall=GameObject.Find("Tall leaning spire").transform;tall.position=new Vector3(7,51,150);tall.localScale=new Vector3(13,40,17);Track(tall);
            var foot=GameObject.Find("Spire foot").transform;foot.position=new Vector3(42,34,136);foot.localScale=new Vector3(25,11,26);Track(foot);
            var gate=GameObject.Find("Landmark 3 - Stone gate - placeholder");if(gate!=null){gate.transform.position=new Vector3(-28,InteriorHeight(-28,104,profile),104);Track(gate.transform);}
            Geometry("Central west weathered mesa",new Vector3(-43,19,59),new Vector3(27,24,23),rockMesh,rock);
            Geometry("Central east split buttress",new Vector3(40,23,68),new Vector3(25,25,32),rockMesh,rock);
            Geometry("Upper west broken ridge",new Vector3(-27,29,116),new Vector3(29,23,27),rockMesh,rock);
            Geometry("Upper east weathered shoulder",new Vector3(69,32,115),new Vector3(25,23,32),rockMesh,rock);
            // Two optional water-bearing shoulders permit distinct final approaches, not a prescribed staircase.
            Geometry("Western fountain shoulder",new Vector3(32,31,126),new Vector3(17,13,16),rockMesh,rock);
            Geometry("Eastern fountain shoulder",new Vector3(57,34,132),new Vector3(18,19,18),rockMesh,rock);
            Geometry("Western upper saddle",new Vector3(28,33,140),new Vector3(23,16,24),rockMesh,rock);
            Physics.SyncTransforms();
            var sources=new List<WaterSource>(s.bending.additionalSources);
            // Retire the obsolete narrow ascent's sources/effects, retaining their implementation for rollback.
            foreach(var name in new[]{"Exposed shelf pool","East recovery spring","High waterfall spring","Midway waterfall spring"})
            {var go=GameObject.Find(name);if(go==null)continue;var src=go.GetComponent<WaterSource>();if(src!=null)sources.Remove(src);go.SetActive(false);Track(go);}
            foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(x=>x.position.z> -8&&(x.name.Contains("recovery shoulder")||x.name.Contains("feeder cliff")||x.name.Contains("waterfall spring visible falling water")||x.name=="East spire waterfall"||x.name=="Continuous visual water ribbon"&&x.position.z<100&&x.position.y>5)))
            {if(shift.Any(p=>t==p||t.IsChildOf(p)))continue;t.gameObject.SetActive(false);Track(t.gameObject);}
            foreach(var at in new[]{new Vector2(-24,17),new Vector2(30,26),new Vector2(-35,44),new Vector2(32,47),new Vector2(-19,71),new Vector2(55,80),new Vector2(-37,94),new Vector2(24,104),new Vector2(65,118),new Vector2(17,130)})
                sources.Add(Pool("Provisional terrain spring "+sources.Count,TopAt(at.x,at.y)+Vector3.up*.07f,new Vector2(3.8f,3.2f)));
            sources.Add(Pool("Western high seep",TopAt(32,126)+Vector3.up*.07f,new Vector2(3.5f,3)));
            sources.Add(Pool("Eastern high seep",TopAt(57,132)+Vector3.up*.07f,new Vector2(3.5f,3)));
            sources.Add(Pool("Upper saddle seep",TopAt(28,140)+Vector3.up*.07f,new Vector2(3.5f,3)));
            s.bending.additionalSources=sources.Where(w=>w!=null&&w.gameObject.activeInHierarchy).ToArray();Track(s.bending);
            foreach(var name in new[]{"Contested spring","Rock shelf pool"}){var w=GameObject.Find(name)?.GetComponent<WaterSource>();if(w!=null){w.transform.position=TopAt(w.transform.position.x,w.transform.position.z)+Vector3.up*.07f;Track(w.transform);}}
            var guidance=e.atmosphere.nightGuidance;
            var outdoor=s.bending.additionalSources.Where(w=>w.transform.position.z>=0).OrderBy(w=>w.transform.position.z).ToArray();
            if(guidance!=null&&outdoor.Length>0)
            {
                for(int i=0;i<guidance.crystals.Length;i++){var r=guidance.crystals[i];if(r==null||r.transform.position.z< -34)continue;var at=outdoor[i%outdoor.Length].transform.position;r.transform.position=at+new Vector3(2.2f+(i%2)*.35f,.45f,.5f);Track(r.transform);}
                for(int i=0;i<guidance.waterLights.Length;i++){var l=guidance.waterLights[i];if(l==null)continue;l.transform.position=outdoor[i%outdoor.Length].transform.position+Vector3.up*2;Track(l.transform);}
                for(int i=0;i<guidance.environmentFillLights.Length;i++){var l=guidance.environmentFillLights[i];if(l==null)continue;l.transform.position=outdoor[Mathf.Min(outdoor.Length-1,i*outdoor.Length/Mathf.Max(1,guidance.environmentFillLights.Length))].transform.position+Vector3.up*7;Track(l.transform);}
                if(guidance.celestialSky!=null){var sky=guidance.celestialSky;sky.transform.localScale*=Mathf.Max(1,650/Mathf.Max(1,sky.bounds.size.x));Track(sky.transform);}
            }
            e.playableArea=new Bounds(new Vector3(10,45,65),new Vector3(230,150,290));e.progressionDistanceForNight=36;e.progressionHeightForNight=9;e.duskDuration=16;e.maximumArrivalDistance=55;Track(e);
            foreach(var enemy in e.population){enemy.activationArea=e.playableArea;Track(enemy);}
            AuthorArrivals(e);
            s.bending.view.farClipPlane=Mathf.Max(s.bending.view.farClipPlane,500);Track(s.bending.view);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            File.WriteAllLines(Output+"/changed.txt",changed);
            File.WriteAllText(Output+"/layout.txt","Old ground bounds="+bounds+"\nNew ground extents="+profile.minimumX+","+profile.maximumX+" / "+profile.minimumZ+","+profile.maximumZ+"\nOld goal="+oldGoal+" new goal="+s.fountainGoal.position+"\nCave mouth="+s.tutorialSkipExit.position+" retry="+e.survival.revivalPoint.position+" lake="+e.atmosphere.lake.waterSurfaceRenderer.bounds+"\n");
        }
        static float GroundAt(float x,float z)
        {
            var col=GameObject.Find("Expanded continuous valley - terrain 01").GetComponent<MeshCollider>();return col.Raycast(new Ray(new Vector3(x,150,z),Vector3.down),out var hit,300)?hit.point.y:throw new Exception("Missing terrain at "+x+","+z);
        }
        static Vector3 TopAt(float x,float z)
        {
            var all=Physics.RaycastAll(new Vector3(x,150,z),Vector3.down,300,~0,QueryTriggerInteraction.Ignore).Where(h=>h.collider.GetComponentInParent<FireGhoul>()==null).OrderBy(h=>h.distance).ToArray();
            if(all.Length==0)throw new Exception("Missing shoulder support");return all[0].point;
        }
        static WaterSource Pool(string name,Vector3 at,Vector2 size)
        {
            var go=new GameObject(name);go.transform.SetParent(root,false);go.transform.position=at;var source=go.AddComponent<WaterSource>();source.limitDraws=false;source.ellipticalSurface=true;source.surfaceSize=size;
            var disk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);disk.name="Water surface";disk.transform.SetParent(go.transform,false);disk.transform.localPosition=Vector3.down*.025f;disk.transform.localScale=new Vector3(size.x,.025f,size.y);UnityEngine.Object.DestroyImmediate(disk.GetComponent<Collider>());disk.GetComponent<Renderer>().sharedMaterial=waterMaterial;source.waterSurfaceRenderer=disk.GetComponent<Renderer>();source.ResetDraws();return source;
        }
        static Transform Marker(string name,Vector3 at){var t=new GameObject(name).transform;t.SetParent(root,false);t.position=at;return t;}
        static void AuthorArrivals(WitheredEncounter e)
        {
            var landings=new List<Transform>();var starts=new List<Transform>();var crests=new List<Transform>();
            foreach(var at in new[]{new Vector2(-35,12),new Vector2(36,15),new Vector2(-49,39),new Vector2(56,44),new Vector2(-24,66),new Vector2(49,72),new Vector2(-46,88),new Vector2(67,101),new Vector2(9,113),new Vector2(66,142),new Vector2(-19,145),new Vector2(23,161)})
            {var end=new Vector3(at.x,GroundAt(at.x,at.y)+.05f,at.y);var outwards=new Vector3(at.x<10?-1:1,0,0);Geometry("Perimeter weathered arrival outcrop "+landings.Count,end+outwards*7+Vector3.up*4.5f,new Vector3(7,11,8),rockMesh,rock);landings.Add(Marker("Terrain arrival landing "+landings.Count,end));starts.Add(Marker("Terrain cliff departure "+starts.Count,end+outwards*7+Vector3.up*10));crests.Add(Marker("Terrain reckless fall crest "+crests.Count,end+outwards*3+Vector3.up*12));}
            e.entryLandings=landings.ToArray();e.entryStarts=starts.ToArray();e.entryCrests=crests.ToArray();
            e.emergencePoints=new[]{new Vector2(-9,6),new Vector2(23,9),new Vector2(-22,25),new Vector2(39,29),new Vector2(6,35),new Vector2(27,39)}.Select(p=>Marker("Lower valley emergence",new Vector3(p.x,GroundAt(p.x,p.y)+.02f,p.y))).ToArray();
        }
        static void BakeGround(MeshFilter original)
        {
            var probe=new GameObject("Temporary approved terrain sampler");probe.transform.SetPositionAndRotation(profile.approvedPosition,profile.approvedRotation);probe.transform.localScale=profile.approvedScale;
            var collider=probe.AddComponent<MeshCollider>();collider.sharedMesh=profile.approvedGround;Physics.SyncTransforms();var oldBounds=collider.bounds;
            float Sample(float x,float z)
            {
                x=Mathf.Clamp(x,oldBounds.min.x+.005f,oldBounds.max.x-.005f);z=Mathf.Clamp(z,oldBounds.min.z+.005f,oldBounds.max.z-.005f);
                return collider.Raycast(new Ray(new Vector3(x,160,z),Vector3.down),out var hit,350)?hit.point.y:30;
            }
            var south=UnityEngine.Object.Instantiate(profile.approvedGround);south.name="Preserved southern lake and cavern ground";
            var oldVertices=south.vertices;
            for(int part=0;part<south.subMeshCount;part++)
            {
                var triangles=south.GetTriangles(part);var keep=new List<int>();
                for(int i=0;i<triangles.Length;i+=3){float max=float.MinValue;for(int j=0;j<3;j++)max=Mathf.Max(max,original.transform.TransformPoint(oldVertices[triangles[i+j]]).z);if(max<=profile.seamZ+.01f)keep.AddRange(new[]{triangles[i],triangles[i+1],triangles[i+2]});}
                south.SetTriangles(keep,part);
            }
            south.RecalculateBounds();var southAsset=SaveMesh(south,"Approved southern basin");
            original.sharedMesh=southAsset;original.GetComponent<MeshCollider>().sharedMesh=southAsset;Track(original);Track(original.GetComponent<MeshCollider>());
            int nx=Mathf.RoundToInt((profile.maximumX-profile.minimumX)/profile.gridSpacing),nz=Mathf.CeilToInt((profile.maximumZ-profile.minimumZ)/profile.gridSpacing);float step=profile.gridSpacing;
            var vertices=new List<Vector3>();var uv=new List<Vector2>();var green=new List<int>();var stone=new List<int>();
            for(int z=0;z<=nz;z++)for(int x=0;x<=nx;x++)
            {
                float wx=profile.minimumX+x*step,wz=profile.minimumZ+z*step;
                float h;
                if(wz<=profile.seamZ)h=Sample(wx,wz)+Mathf.Max(0,oldBounds.min.x-wx,wx-oldBounds.max.x)*.22f;
                else h=Mathf.Lerp(Sample(wx,profile.seamZ),InteriorHeight(wx,wz,profile),Smooth(profile.seamZ,profile.seamZ+25,wz));
                vertices.Add(new Vector3(wx,h,wz));uv.Add(new Vector2(wx,wz)*.1f);
            }
            void Triangle(int a,int b,int c){var normal=Vector3.Cross(vertices[b]-vertices[a],vertices[c]-vertices[a]).normalized;(normal.y>.68f?green:stone).AddRange(new[]{a,b,c});}
            for(int z=0;z<nz;z++)for(int x=0;x<nx;x++)
            {
                float wx=profile.minimumX+x*step,wz=profile.minimumZ+z*step;
                if(wz+step<=profile.seamZ+.01f&&wx>=oldBounds.min.x-.01f&&wx+step<=oldBounds.max.x+.01f)continue;
                int a=z*(nx+1)+x,b=a+1,c=a+nx+1,d=c+1;Triangle(a,c,b);Triangle(b,c,d);
            }
            void Skirt(int a,int b){int c=vertices.Count;vertices.Add(new Vector3(vertices[a].x,-45,vertices[a].z));uv.Add(Vector2.zero);vertices.Add(new Vector3(vertices[b].x,-45,vertices[b].z));uv.Add(Vector2.one);stone.AddRange(new[]{a,b,c,b,c+1,c});}
            for(int z=0;z<nz;z++){Skirt(z*(nx+1),(z+1)*(nx+1));Skirt((z+1)*(nx+1)+nx,z*(nx+1)+nx);}
            for(int x=0;x<nx;x++)Skirt(nz*(nx+1)+x,nz*(nx+1)+x+1);
            var mesh=new Mesh{name="Expanded valley - two metre grid, static collision"};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.subMeshCount=2;mesh.SetTriangles(green,0);mesh.SetTriangles(stone,1);mesh.RecalculateNormals();mesh.RecalculateBounds();var asset=SaveMesh(mesh,"Expanded valley ground");
            var existing=GameObject.Find("Expanded continuous valley - terrain 01");
            if(existing==null)existing=Geometry("Expanded continuous valley - terrain 01",Vector3.zero,Vector3.one,asset,grass);
            existing.GetComponent<MeshFilter>().sharedMesh=asset;existing.GetComponent<MeshCollider>().sharedMesh=asset;existing.GetComponent<Renderer>().sharedMaterials=new[]{grass,rock};
            UnityEngine.Object.DestroyImmediate(probe);Physics.SyncTransforms();
        }
        [MenuItem("Aquarius/Terrain 01/Rebake ground")]
        public static void RebakeGround()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            profile=AssetDatabase.LoadAssetAtPath<Terrain01Profile>(Folder+"/Terrain01 profile.asset");if(profile==null)return;
            root=GameObject.Find(RootName)?.transform;if(root==null)return;
            var original=UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None).First(x=>x.name.Contains("continuous cliff rim"));var materials=original.GetComponent<Renderer>().sharedMaterials;grass=materials[0];rock=materials.Last();
            BakeGround(original);EditorSceneManager.MarkSceneDirty(original.gameObject.scene);AssetDatabase.SaveAssets();
        }
        public static void ApplyAndValidate(){Apply();Terrain01Validation.Run();}
        public static void RefineAndValidate()
        {RefineGeography();Terrain01Validation.Run();Terrain01Validation.Evidence();}
        public static void RefineJourney()
        {RefineGeography();Terrain01Validation.JourneyOnly();}
        static void RefineGeography()
        {
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();
            var west=GameObject.Find("Western fountain shoulder").transform;west.position=new Vector3(32,31,126);west.localScale=new Vector3(17,13,16);
            var saddle=GameObject.Find("Western upper saddle").transform;saddle.position=new Vector3(28,33,140);saddle.localScale=new Vector3(23,16,24);Physics.SyncTransforms();
            foreach(var name in new[]{"Western high seep","Upper saddle seep"}){var t=GameObject.Find(name).transform;t.position=TopAt(t.position.x,t.position.z)+Vector3.up*.07f;}
            EditorSceneManager.MarkSceneDirty(west.gameObject.scene);EditorSceneManager.SaveOpenScenes();
        }
    }
}
