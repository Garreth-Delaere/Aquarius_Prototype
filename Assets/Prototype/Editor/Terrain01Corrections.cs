using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class Terrain01Corrections
    {
        public const string Output="Builds/Terrain01Corrections",Folder="Assets/Prototype/Terrain01Corrections",RootName="Terrain 01 corrections - lakes and catchments";
        public static void Inspect()
        {
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);
            var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var f=s.tutorial.tutorialSpace;var lines=new List<string>{"Frame="+f.position};
            foreach(var c in UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None))
            {var at=f.InverseTransformPoint(c.bounds.center);if(at.z> -48&&at.z< -27||at.z> -7&&at.z<70&&at.y>8&&at.y<28)lines.Add(c.name+" local="+at+" bounds="+c.bounds+" mesh="+(c is MeshCollider m?AssetDatabase.GetAssetPath(m.sharedMesh):c.GetType().Name));}
            foreach(var g in UnityEngine.Object.FindObjectsByType<LandmarkCollectible>(FindObjectsSortMode.None))lines.Add("GEM="+g.name+" "+g.transform.position+" parent="+g.transform.parent?.name);
            File.WriteAllLines(Output+"/inspection.txt",lines);
        }
        static Terrain01WaterProfile profile;
        static Transform root;
        static Material stone,water;
        static readonly HashSet<string> changed=new HashSet<string>();
        static void Track(UnityEngine.Object o){changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString());EditorUtility.SetDirty(o);}
        static float Smooth(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));
        static float Hill(float x,float z,float cx,float cz,float sx,float sz,float h)=>h*Mathf.Exp(-Mathf.Pow((x-cx)/sx,2)-Mathf.Pow((z-cz)/sz,2));
        public static float RawHeight(float x,float z)
        {
            // Alternating broad saddles and depressions, not a continuous uphill ramp.
            float h=.6f+9*Smooth(-8,24,z)+12*Smooth(43,76,z)+9*Smooth(86,106,z);
            h+=.65f*Mathf.Sin(x*.07f)*Mathf.Sin(z*.07f)+Hill(x,z,-30,49,22,22,5)+Hill(x,z,44,52,22,26,4);
            h+=Hill(x,z,26,71,35,30,4)+Hill(x,z,10,57,18,12,8);
            float edge=Mathf.Max(Smooth(profile.minimumX+20,profile.minimumX,x),Smooth(profile.maximumX-22,profile.maximumX,x));
            edge=Mathf.Max(edge,Smooth(profile.maximumZ-25,profile.maximumZ,z));return h+34*edge;
        }
        static float Basin(float current,float x,float z,Vector3 centre,Vector2 size)
        {
            float d=new Vector2((x-centre.x)/(size.x*.5f),(z-centre.z)/(size.y*.5f)).magnitude;
            if(d<=1)return centre.y-profile.basinDepth+(profile.basinDepth-.1f)*d*d*d;
            if(d>=1.8f)return current;
            float shore=Mathf.Min(current,centre.y+4);return Mathf.Lerp(centre.y-.1f,shore,Smooth(1,1.8f,d));
        }
        public static float Height(float x,float z)
        {
            float h=RawHeight(x,z);h=Basin(h,x,z,profile.middleLake,profile.middleSize);h=Basin(h,x,z,profile.upperLake,profile.upperSize);
            float nearest=float.MaxValue;Vector3 closest=Vector3.zero;float halfWidth=0;
            foreach(var river in profile.rivers)for(int i=1;i<river.points.Length;i++)
            {
                var a=river.points[i-1];var b=river.points[i];var delta=new Vector2(b.x-a.x,b.z-a.z);float t=delta.sqrMagnitude>.001f?Mathf.Clamp01(Vector2.Dot(new Vector2(x-a.x,z-a.z),delta)/delta.sqrMagnitude):0;
                var p=Vector3.Lerp(a,b,t);float distance=Vector2.Distance(new Vector2(x,z),new Vector2(p.x,p.z));
                if(distance<nearest){nearest=distance;closest=p;halfWidth=river.width*.5f;}
            }
            float inner=halfWidth+1.1f;
            if(nearest<=inner)h=closest.y-profile.channelDepth;
            else if(nearest<inner+2.4f)h=Mathf.Lerp(closest.y-profile.channelDepth,closest.y+.4f,Smooth(inner,inner+2.4f,nearest));
            else if(nearest<inner+10)h=Mathf.Lerp(closest.y+.4f,h,Smooth(inner+2.4f,inner+10,nearest));
            // Inflow joins the water surface; it must never raise a ridge through a lake bed.
            foreach(var pair in new[]{(profile.middleLake,profile.middleSize),(profile.upperLake,profile.upperSize)})
            {float d=new Vector2((x-pair.Item1.x)/(pair.Item2.x*.5f),(z-pair.Item1.z)/(pair.Item2.y*.5f)).magnitude;if(d<1)h=Mathf.Min(h,pair.Item1.y-profile.basinDepth+(profile.basinDepth-.1f)*d*d*d);}
            return h;
        }
        static Mesh Save(Mesh mesh,string name)
        {mesh.name=name;var path=Folder+"/"+name+".asset";var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(existing!=null){EditorUtility.CopySerialized(mesh,existing);UnityEngine.Object.DestroyImmediate(mesh);EditorUtility.SetDirty(existing);return existing;}AssetDatabase.CreateAsset(mesh,path);return mesh;}
        static GameObject MeshObject(string name,Mesh mesh,Material mat,bool solid)
        {
            var go=new GameObject(name);go.transform.SetParent(root,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=mat;
            if(solid){go.AddComponent<MeshCollider>().sharedMesh=mesh;go.isStatic=true;}return go;
        }
        public static void Apply()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);changed.Clear();
            if(GameObject.Find(RootName)!=null)throw new Exception("Corrections already authored; preserve hand edits.");
            AssetDatabase.CreateFolder("Assets/Prototype","Terrain01Corrections");root=new GameObject(RootName).transform;
            var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;
            stone=GameObject.Find("Fountain broken stone crown 0").GetComponent<Renderer>().sharedMaterial;
            water=new Material(Shader.Find("Aquarius/Greybox Downstream Water"));water.SetColor("_BaseColor",new Color(.025f,.38f,.57f));AssetDatabase.CreateAsset(water,Folder+"/Downstream water.mat");
            profile=ScriptableObject.CreateInstance<Terrain01WaterProfile>();
            ConfigureRivers();AssetDatabase.CreateAsset(profile,Folder+"/Watershed profile.asset");
            MoveUpperDistrict(s,new Vector3(0,0,-28));
            ReshapeLandmarks();BakeTerrain();
            var sources=s.bending.additionalSources.Where(w=>w!=null&&w.gameObject.activeInHierarchy).ToList();
            foreach(var w in sources.ToArray())
            {
                if(w.transform.position.z< -34)continue;
                bool keep=w==e.atmosphere.lake||w.name=="Final approach spring"||new[]{"Western high seep","Eastern high seep","Upper saddle seep"}.Contains(w.name);
                if(!keep){sources.Remove(w);w.gameObject.SetActive(false);Track(w.gameObject);}
            }
            sources.Add(Lake("Middle lake - ordinary water, not sanctuary",profile.middleLake,profile.middleSize));sources.Add(Lake("Upper lake - ordinary water, not sanctuary",profile.upperLake,profile.upperSize));
            sources.Add(Lake("Upper feeder crevice pool",new Vector3(22,31,101),new Vector2(4,3)));
            foreach(var river in profile.rivers)sources.Add(River(river));CreviceSeep();
            foreach(var w in sources.Where(w=>new[]{"Western high seep","Eastern high seep","Upper saddle seep","Final approach spring"}.Contains(w.name)))StoneBasin(w);
            s.bending.additionalSources=sources.Where(w=>w.gameObject.activeInHierarchy).Distinct().ToArray();Track(s.bending);
            var gem=UnityEngine.Object.FindFirstObjectByType<LandmarkCollectible>();if(gem!=null){gem.showCompletionIndicator=false;Track(gem);gem.gameObject.SetActive(false);Track(gem.gameObject);}
            RepositionArrivals(e);CaveRepairs(s);UpdateGuidance(s,e);Track(s.cameraOwner);
            e.playableArea=new Bounds(new Vector3(7,45,38),new Vector3(190,150,260));e.progressionDistanceForNight=28;e.progressionHeightForNight=7;Track(e);
            foreach(var g in e.population){g.activationArea=e.playableArea;Track(g);}
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllLines(Output+"/changed.txt",changed);
        }
        static void ConfigureRivers()
        {
            profile.rivers=new[]{
                new GreyboxWatercourse("Main waterfall and upper river",2.8f,new Vector3(80,58,113),new Vector3(78,50,109),new Vector3(74,39,103),new Vector3(64,32,94),new Vector3(49,26,87),new Vector3(37,21,84),new Vector3(34,21,82)),
                new GreyboxWatercourse("Crevice overflow to upper lake",1.5f,new Vector3(22,31,101),new Vector3(20,29,92),new Vector3(22,25,89),new Vector3(23,21,87),new Vector3(23,21,86)),
                new GreyboxWatercourse("Upper lake outlet and smaller falls",2.3f,new Vector3(23,21,66),new Vector3(23,21,65),new Vector3(21,21,63),new Vector3(20,18,61),new Vector3(15,15,51),new Vector3(11,11,43),new Vector3(7,8.8f,38),new Vector3(7,7.7f,37.5f),new Vector3(5,7,36)),
                new GreyboxWatercourse("Middle lake outlet to sanctuary lake",2,new Vector3(2,7,20),new Vector3(4,6,14),new Vector3(7,3.8f,6),new Vector3(8,2.2f,-4),new Vector3(7,2.1f,-8),new Vector3(7,.055f,-12),new Vector3(7,.055f,-15))
            };
        }
        static void MoveUpperDistrict(CavernRescueOnboarding s,Vector3 delta)
        {
            var all=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None);var selected=new List<Transform>{s.fountainGoal,s.fountainChapter.transform};
            foreach(var t in all)
            {
                if(t==s.fountainChapter.transform||t.IsChildOf(s.fountainChapter.transform)||t==s.fountainGoal)continue;
                if(t.name.StartsWith("Fountain ")||t.name.StartsWith("Spirit Fountain ")||new[]{"09 Final approach terrace","10 Spirit Fountain summit landing","Final approach spring","Final ledge waterfall","Western fountain shoulder","Eastern fountain shoulder","Western upper saddle","Western high seep","Eastern high seep","Upper saddle seep","Tall leaning spire","Short split spire","Spire foot"}.Contains(t.name))selected.Add(t);
            }
            foreach(var t in selected.Distinct().Where(t=>!selected.Any(p=>p!=t&&t.IsChildOf(p)))){t.position+=delta;Track(t);}
        }
        static void ReshapeLandmarks()
        {
            var specs=new[]{("Central west weathered mesa",new Vector3(-28,15,39),new Vector3(24,18,23)),("Central east split buttress",new Vector3(39,20,50),new Vector3(23,22,25)),("Upper west broken ridge",new Vector3(-25,24,80),new Vector3(26,19,25)),("Upper east weathered shoulder",new Vector3(69,27,73),new Vector3(23,20,27))};
            foreach(var spec in specs){var t=GameObject.Find(spec.Item1).transform;t.position=spec.Item2;t.localScale=spec.Item3;Track(t);}
            var gate=GameObject.Find("Landmark 3 - Stone gate - placeholder");if(gate!=null){gate.transform.position=new Vector3(-24,17,65);Track(gate.transform);}
        }
        static void BakeTerrain()
        {
            var old=AssetDatabase.LoadAssetAtPath<Terrain01Profile>(Terrain01.Folder+"/Terrain01 profile.asset");
            var probe=new GameObject("Temporary approved basin sampler");probe.transform.SetPositionAndRotation(old.approvedPosition,old.approvedRotation);probe.transform.localScale=old.approvedScale;
            var col=probe.AddComponent<MeshCollider>();col.sharedMesh=old.approvedGround;Physics.SyncTransforms();
            float Sample(float x,float z){return col.Raycast(new Ray(new Vector3(Mathf.Clamp(x,-57.99f,57.99f),150,z),Vector3.down),out var h,300)?h.point.y:30;}
            const float step=1;int nx=Mathf.RoundToInt((profile.maximumX-profile.minimumX)/step),nz=Mathf.RoundToInt((profile.maximumZ-profile.minimumZ)/step);
            var v=new List<Vector3>();var uv=new List<Vector2>();var grass=new List<int>();var rock=new List<int>();
            for(int z=0;z<=nz;z++)for(int x=0;x<=nx;x++)
            {
                float wx=profile.minimumX+x*step,wz=profile.minimumZ+z*step;
                float baseHeight=Sample(wx,Mathf.Min(-8,wz));
                float h=wz<=-8?baseHeight+Mathf.Max(0,-58-wx,wx-58)*.22f:Mathf.Lerp(baseHeight,Height(wx,wz),Smooth(-8,6,wz));
                v.Add(new Vector3(wx,h,wz));uv.Add(new Vector2(wx,wz)*.1f);
            }
            void Tri(int a,int b,int c){var normal=Vector3.Cross(v[b]-v[a],v[c]-v[a]).normalized;(normal.y>=.8660254f?grass:rock).AddRange(new[]{a,b,c});}
            for(int z=0;z<nz;z++)for(int x=0;x<nx;x++)
            {
                float wx=profile.minimumX+x*step,wz=profile.minimumZ+z*step;if(wz+step<=-8&&wx>=-58&&wx+step<=58)continue;
                int a=z*(nx+1)+x,b=a+1,c=a+nx+1,d=c+1;Tri(a,c,b);Tri(b,c,d);
            }
            void Skirt(int a,int b){int c=v.Count;v.Add(new Vector3(v[a].x,-45,v[a].z));uv.Add(Vector2.zero);v.Add(new Vector3(v[b].x,-45,v[b].z));uv.Add(Vector2.one);rock.AddRange(new[]{a,b,c,b,c+1,c});}
            for(int z=0;z<nz;z++){Skirt(z*(nx+1),(z+1)*(nx+1));Skirt((z+1)*(nx+1)+nx,z*(nx+1)+nx);}for(int x=0;x<nx;x++)Skirt(nz*(nx+1)+x,nz*(nx+1)+x+1);
            var mesh=new Mesh();mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.subMeshCount=2;mesh.SetTriangles(grass,0);mesh.SetTriangles(rock,1);mesh.RecalculateNormals();mesh.RecalculateBounds();mesh=Save(mesh,"Three lake valley ground");
            var ground=GameObject.Find("Expanded continuous valley - terrain 01");ground.GetComponent<MeshFilter>().sharedMesh=mesh;ground.GetComponent<MeshCollider>().sharedMesh=mesh;Track(ground.GetComponent<MeshFilter>());Track(ground.GetComponent<MeshCollider>());
            UnityEngine.Object.DestroyImmediate(probe);Physics.SyncTransforms();
        }
        static Mesh Disc()
        {
            var v=new List<Vector3>{Vector3.zero};var uv=new List<Vector2>{new Vector2(.5f,.5f)};var ix=new List<int>();
            const int n=32;for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n;float r=1+.025f*Mathf.Sin(i*2.7f);v.Add(new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r));uv.Add(new Vector2(v.Last().x,v.Last().z)*.5f+Vector2.one*.5f);}
            for(int i=0;i<n;i++)ix.AddRange(new[]{0,1+(i+1)%n,1+i});var m=new Mesh();m.SetVertices(v);m.SetTriangles(ix,0);m.SetUVs(0,uv);m.RecalculateNormals();m.RecalculateBounds();return Save(m,"Irregular lake surface");
        }
        static Mesh lakeMesh;
        static WaterSource Lake(string name,Vector3 position,Vector2 size)
        {
            if(lakeMesh==null)lakeMesh=Disc();var go=new GameObject(name);go.transform.SetParent(root,false);go.transform.position=position;
            var source=go.AddComponent<WaterSource>();source.limitDraws=false;source.surfaceSize=size;source.ellipticalSurface=true;source.useSurfaceMeshPicking=true;
            var surface=new GameObject("Water surface");surface.transform.SetParent(go.transform,false);surface.transform.localScale=new Vector3(size.x*.5f,1,size.y*.5f);surface.AddComponent<MeshFilter>().sharedMesh=lakeMesh;
            var r=surface.AddComponent<MeshRenderer>();r.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Combat03/Readable ordinary water.mat");source.waterSurfaceRenderer=r;source.ResetDraws();return source;
        }
        static WaterSource River(GreyboxWatercourse definition)
        {
            var samples=new List<Vector3>();
            for(int i=1;i<definition.points.Length;i++){var a=definition.points[i-1];var b=definition.points[i];int count=Mathf.Max(1,Mathf.CeilToInt(Vector3.Distance(a,b)/2));for(int j=0;j<count;j++)samples.Add(Vector3.Lerp(a,b,j/(float)count));}samples.Add(definition.points.Last());
            var v=new List<Vector3>();var uv=new List<Vector2>();var ix=new List<int>();float length=0;
            for(int i=0;i<samples.Count;i++)
            {if(i>0)length+=Vector3.Distance(samples[i-1],samples[i]);var dir=samples[Mathf.Min(samples.Count-1,i+1)]-samples[Mathf.Max(0,i-1)];var right=Vector3.Cross(Vector3.up,dir).normalized*definition.width*.5f;v.Add(samples[i]-right+Vector3.up*.015f);v.Add(samples[i]+right+Vector3.up*.015f);uv.Add(new Vector2(0,length));uv.Add(new Vector2(1,length));if(i>0){int k=i*2;ix.AddRange(new[]{k-2,k,k-1,k-1,k,k+1});}}
            var mesh=new Mesh();mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(ix,0);mesh.RecalculateNormals();mesh.RecalculateBounds();mesh=Save(mesh,definition.name);
            var go=GameObject.Find(definition.name);bool created=go==null;if(created)go=MeshObject(definition.name,mesh,water,false);else go.GetComponent<MeshFilter>().sharedMesh=mesh;
            var source=go.GetComponent<WaterSource>()??go.AddComponent<WaterSource>();source.limitDraws=false;source.useSurfaceMeshPicking=true;source.waterSurfaceRenderer=go.GetComponent<Renderer>();source.ResetDraws();
            if(created)for(int i=1;i<definition.points.Length;i++)
            {var a=definition.points[i-1];var b=definition.points[i];if(a.y-b.y<3||Vector3.ProjectOnPlane(b-a,Vector3.up).magnitude>(a.y-b.y)*2)continue;Fall(a,b,definition.width);}
            return source;
        }
        static bool InsideLake(Vector3 point)
        {
            foreach(var p in new[]{(profile.middleLake,profile.middleSize),(profile.upperLake,profile.upperSize)})
                if(new Vector2((point.x-p.Item1.x)/(p.Item2.x*.5f),(point.z-p.Item1.z)/(p.Item2.y*.5f)).magnitude<1.12f)return true;
            var first=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>().player.GetComponent<CombatSurvival>().encounter.atmosphere.lake.waterSurfaceRenderer.bounds;
            return new Vector2((point.x-first.center.x)/first.extents.x,(point.z-first.center.z)/first.extents.z).magnitude<1.05f;
        }
        static void CreviceSeep()
        {
            var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var obsolete=GameObject.Find("Upper collecting crevice branch");
            if(obsolete!=null){story.bending.additionalSources=story.bending.additionalSources.Where(w=>w!=null&&w.gameObject!=obsolete).ToArray();Track(story.bending);UnityEngine.Object.DestroyImmediate(obsolete);AssetDatabase.DeleteAsset(Folder+"/Upper collecting crevice branch.asset");}
            if(GameObject.Find("Cosmetic crevice seep - bounded16")==null)Fall(new Vector3(23.4f,36,101),new Vector3(22,31,101),1).name="Cosmetic crevice seep - bounded16";
        }
        static void RemoveBankPrototype()
        {
            // Superseded by the finer static terrain mesh; no duplicate collision strips.
            var go=GameObject.Find("Solid river banks - no floating water ribbons");if(go!=null)UnityEngine.Object.DestroyImmediate(go);
            AssetDatabase.DeleteAsset(Folder+"/Closed fitted river banks.asset");
        }
        static GameObject Fall(Vector3 a,Vector3 b,float width)
        {
            var template=GameObject.Find("Cheap spirit-water trickle - no gameplay droplets").GetComponent<ParticleSystem>();
            var go=UnityEngine.Object.Instantiate(template.gameObject,root);go.name="Cosmetic downhill fall - bounded16";go.transform.position=a;var ps=go.GetComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            float duration=Mathf.Clamp(Vector3.Distance(a,b)/7,.4f,3);var m=ps.main;m.maxParticles=16;m.startLifetime=duration;m.gravityModifier=0;m.startSpeed=0;m.startSize=.11f;
            var emission=ps.emission;emission.rateOverTime=4;var velocity=ps.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.World;var speed=(b-a)/duration;velocity.x=speed.x;velocity.y=speed.y;velocity.z=speed.z;
            var shape=ps.shape;shape.radius=Mathf.Min(.4f,width*.2f);m.playOnAwake=true;return go;
        }
        static Mesh rimMesh;
        static void StoneBasin(WaterSource source)
        {
            if(rimMesh==null)
            {
                const int n=12;var v=new List<Vector3>();var ix=new List<int>();
                for(int ring=0;ring<4;ring++)for(int i=0;i<n;i++){float a=i*2*Mathf.PI/n;float radius=ring%2==0?1.13f:1;v.Add(new Vector3(Mathf.Cos(a)*radius,ring<2?-.12f:.17f,Mathf.Sin(a)*radius));}
                for(int i=0;i<n;i++){int j=(i+1)%n;ix.AddRange(new[]{i,j,2*n+i,j,2*n+j,2*n+i,n+i,3*n+i,n+j,n+j,3*n+i,3*n+j,2*n+i,2*n+j,3*n+i,2*n+j,3*n+j,3*n+i,i,n+i,j,j,n+i,n+j});}
                rimMesh=new Mesh();rimMesh.SetVertices(v);rimMesh.SetTriangles(ix,0);rimMesh.uv=v.Select(p=>new Vector2(p.x,p.z)).ToArray();rimMesh.RecalculateNormals();rimMesh.RecalculateBounds();Save(rimMesh,"Closed collecting stone basin rim");
                var winding=rimMesh.triangles;for(int i=0;i<winding.Length;i+=3){int swap=winding[i+1];winding[i+1]=winding[i+2];winding[i+2]=swap;}rimMesh.triangles=winding;rimMesh.RecalculateNormals();EditorUtility.SetDirty(rimMesh);
            }
            var go=MeshObject(source.name+" - collecting rock depression",rimMesh,stone,true);go.transform.position=source.transform.position;go.transform.localScale=new Vector3(source.surfaceSize.x*.5f,1,source.surfaceSize.y*.5f);
        }
        static Vector3 Top(float x,float z)
        {
            var hits=Physics.RaycastAll(new Vector3(x,150,z),Vector3.down,300,~0,QueryTriggerInteraction.Ignore).Where(h=>h.collider.GetComponentInParent<FireGhoul>()==null&&h.collider.GetComponentInParent<FirstPersonMotor>()==null).OrderBy(h=>h.distance).ToArray();
            return hits.Length>0?hits[0].point:new Vector3(x,Height(x,z),z);
        }
        static void RepositionArrivals(WitheredEncounter e)
        {
            var positions=new[]{new Vector2(-32,9),new Vector2(32,12),new Vector2(-43,30),new Vector2(48,38),new Vector2(-25,50),new Vector2(45,55),new Vector2(-38,72),new Vector2(58,82),new Vector2(8,93),new Vector2(58,114),new Vector2(-14,117),new Vector2(20,133)};
            for(int i=0;i<e.entryLandings.Length;i++)
            {
                var p=positions[i%positions.Length];var end=Top(p.x,p.y)+Vector3.up*.03f;var side=Vector3.right*(p.x<10?-1:1);
                e.entryLandings[i].position=end;e.entryStarts[i].position=end+side*7+Vector3.up*10;e.entryCrests[i].position=end+side*3+Vector3.up*12;
                Track(e.entryLandings[i]);Track(e.entryStarts[i]);Track(e.entryCrests[i]);
                var outcrop=GameObject.Find("Perimeter weathered arrival outcrop "+i);if(outcrop!=null){outcrop.transform.position=end+side*7+Vector3.up*4.5f;Track(outcrop.transform);}
            }
            var lower=new[]{new Vector2(-14,7),new Vector2(19,9),new Vector2(-23,23),new Vector2(25,27),new Vector2(8,40),new Vector2(26,45)};
            for(int i=0;i<e.emergencePoints.Length;i++){var p=lower[i%lower.Length];e.emergencePoints[i].position=Top(p.x,p.y)+Vector3.up*.03f;Track(e.emergencePoints[i]);}
        }
        static void UpdateGuidance(CavernRescueOnboarding s,WitheredEncounter e)
        {
            var g=e.atmosphere.nightGuidance;if(g==null)return;
            var pools=s.bending.additionalSources.Where(w=>w.transform.position.z> -8&&!w.name.Contains("river")&&!w.name.Contains("outlet")&&!w.name.Contains("overflow")&&!w.name.Contains("branch")).OrderBy(w=>w.transform.position.z).ToArray();
            for(int i=0;i<g.crystals.Length;i++){var r=g.crystals[i];if(r==null||r.transform.position.z< -34)continue;var w=pools[i%pools.Length];var at=w.transform.position+Vector3.right*(w.waterSurfaceRenderer.bounds.extents.x+1.1f)+Vector3.forward*.4f;r.transform.position=Top(at.x,at.z)+Vector3.up*.45f;Track(r.transform);}
            for(int i=0;i<g.waterLights.Length;i++){var l=g.waterLights[i];if(l==null||l.transform.position.z< -34)continue;l.transform.position=pools[i%pools.Length].transform.position+Vector3.up*2;Track(l.transform);}
            for(int i=0;i<g.environmentFillLights.Length;i++){var l=g.environmentFillLights[i];if(l==null||l.transform.position.z< -34)continue;l.transform.position=pools[Mathf.Min(pools.Length-1,i*pools.Length/Mathf.Max(1,g.environmentFillLights.Length))].transform.position+Vector3.up*6;Track(l.transform);}
        }
        static Mesh Wedge(Vector3 start,Vector3 end,float width,string name)
        {
            var right=Vector3.Cross(Vector3.up,Vector3.ProjectOnPlane(end-start,Vector3.up)).normalized*width*.5f;float bottom=Mathf.Min(start.y,end.y)-.45f;
            var v=new[]{start-right,start+right,end-right,end+right,new Vector3(start.x-right.x,bottom,start.z-right.z),new Vector3(start.x+right.x,bottom,start.z+right.z),new Vector3(end.x-right.x,bottom,end.z-right.z),new Vector3(end.x+right.x,bottom,end.z+right.z)};
            var m=new Mesh();m.vertices=v;m.triangles=new[]{0,2,1,1,2,3,4,5,6,5,7,6,0,4,2,4,6,2,1,3,5,5,3,7,0,1,4,1,5,4,2,6,3,3,6,7};m.uv=v.Select(p=>new Vector2(p.x,p.z)*.2f).ToArray();m.RecalculateNormals();m.RecalculateBounds();return Save(m,name);
        }
        static void CaveBox(Transform frame,string name,Vector3 position,Vector3 size)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(root,false);go.transform.SetPositionAndRotation(frame.TransformPoint(position),frame.rotation);go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=stone;go.isStatic=true;
        }
        static void CaveRepairs(CavernRescueOnboarding s)
        {
            var frame=s.tutorial.tutorialSpace;
            var ramp=Wedge(frame.TransformPoint(new Vector3(8,-1.2f,-38.4f)),frame.TransformPoint(new Vector3(2.8f,1.8f,-38.3f)),2.4f,"Closed portal recovery ramp");MeshObject("Portal recovery ramp - return to shove approach",ramp,stone,true);
            CaveBox(frame,"Recovery ramp level landing - flush approach join",new Vector3(1.25f,.2f,-37.6f),new Vector3(3.1f,3.2f,2.8f));
            var fill=Wedge(frame.TransformPoint(new Vector3(31.7f,9.4f,-7)),frame.TransformPoint(new Vector3(31.7f,10.3f,6.2f)),4.8f,"Closed first water room roof infill");MeshObject("Closed stone above first crossing east edge",fill,stone,true);
            CaveBox(frame,"Closed room transition roof shoulder",new Vector3(22.7f,9.2f,5.5f),new Vector3(23,2.4f,2));
            CaveBox(frame,"Closed second water room low vaulted mass",new Vector3(22.8f,9,13),new Vector3(22.4f,3,15.2f));
            CaveBox(frame,"Closed eastern cave backing - no one-sided wall",new Vector3(34.5f,4.5f,6.5f),new Vector3(1.4f,12,28));
        }
        [MenuItem("Aquarius/Terrain 01 Corrections/Rebake configured watershed")]
        public static void RebakeConfigured()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            root=GameObject.Find(RootName)?.transform;if(root==null)return;
            profile=AssetDatabase.LoadAssetAtPath<Terrain01WaterProfile>(Folder+"/Watershed profile.asset");if(profile==null)return;
            stone=GameObject.Find("Fountain broken stone crown 0").GetComponent<Renderer>().sharedMaterial;water=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/Downstream water.mat");
            foreach(var spec in new[]{("Middle lake - ordinary water, not sanctuary",profile.middleLake,profile.middleSize),("Upper lake - ordinary water, not sanctuary",profile.upperLake,profile.upperSize)})
            {
                var source=GameObject.Find(spec.Item1).GetComponent<WaterSource>();source.transform.position=spec.Item2;source.surfaceSize=spec.Item3;
                source.waterSurfaceRenderer.transform.localScale=new Vector3(spec.Item3.x*.5f,1,spec.Item3.y*.5f);EditorUtility.SetDirty(source);
            }
            BakeTerrain();foreach(var river in profile.rivers)River(river);Physics.SyncTransforms();AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
            Debug.Log("Configured watershed rebaked. Review shores, existing rocks, sources and arrival-marker support before saving the scene.");
        }
        public static void ApplyAndValidate(){Apply();Terrain01CorrectionsValidation.Run();Terrain01CorrectionsValidation.Evidence();}
        public static void RefineAndValidate()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);root=GameObject.Find(RootName).transform;var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var f=s.tutorial.tutorialSpace;
            stone=GameObject.Find("Fountain broken stone crown 0").GetComponent<Renderer>().sharedMaterial;
            var mesh=Wedge(f.TransformPoint(new Vector3(8,-1.2f,-38.4f)),f.TransformPoint(new Vector3(2.8f,1.8f,-38.3f)),2.4f,"Closed portal recovery ramp");var go=GameObject.Find("Portal recovery ramp - return to shove approach");go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshCollider>().sharedMesh=mesh;
            if(GameObject.Find("Recovery ramp level landing - flush approach join")==null)CaveBox(f,"Recovery ramp level landing - flush approach join",new Vector3(1.25f,.2f,-37.6f),new Vector3(3.1f,3.2f,2.8f));
            else{var landing=GameObject.Find("Recovery ramp level landing - flush approach join").transform;landing.position=f.TransformPoint(new Vector3(1.25f,.2f,-37.6f));landing.localScale=new Vector3(3.1f,3.2f,2.8f);}
            s.cameraOwner.slopeContactGrace=.16f;Track(s.cameraOwner);var ids=File.ReadAllLines(Output+"/changed.txt").Concat(changed).Distinct();File.WriteAllLines(Output+"/changed.txt",ids);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();try{Terrain01CorrectionsValidation.Run();}finally{Terrain01CorrectionsValidation.Evidence();}
        }
        public static void RefineNetworkAndValidate()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);root=GameObject.Find(RootName).transform;profile=AssetDatabase.LoadAssetAtPath<Terrain01WaterProfile>(Folder+"/Watershed profile.asset");stone=GameObject.Find("Fountain broken stone crown 0").GetComponent<Renderer>().sharedMaterial;water=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/Downstream water.mat");
            ConfigureRivers();profile.channelDepth=.7f;
            var cliff=GameObject.Find("Upper east weathered shoulder").transform;cliff.position=new Vector3(69,27,73);Track(cliff);EditorUtility.SetDirty(profile);BakeTerrain();foreach(var river in profile.rivers)River(river);RemoveBankPrototype();CreviceSeep();
            var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();RepositionArrivals(story.player.GetComponent<CombatSurvival>().encounter);UpdateGuidance(story,story.player.GetComponent<CombatSurvival>().encounter);
            File.WriteAllLines(Output+"/changed.txt",File.ReadAllLines(Output+"/changed.txt").Concat(changed).Distinct());EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();try{Terrain01CorrectionsValidation.Run();}finally{Terrain01CorrectionsValidation.Evidence();}
        }
    }
}
