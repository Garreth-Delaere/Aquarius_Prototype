using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aquarius.Prototype.Editor
{
    // Authored, saved blockout only. No level generation or extra simulation at runtime.
    public static class ValleySceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Valley01.unity";
        public const string AssetFolder = "Assets/Prototype/Valley";
        public const string RootName = "Valley 01 - Blockout";
        public static readonly Vector3 TutorialOrigin = new Vector3(0, 10, -48);

        [MenuItem("Aquarius/Exploration 01/Open Valley")]
        public static void Open()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null) Build();
            EditorSceneManager.OpenScene(ScenePath);
        }

        // Refuses to overwrite an existing scene or its hand edits.
        public static void Build()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null) return;
            if (!AssetDatabase.IsValidFolder(AssetFolder)) AssetDatabase.CreateFolder("Assets/Prototype", "Valley");
            if (!AssetDatabase.CopyAsset(IsolatedStartingAreaBuilder.ScenePath, ScenePath)) throw new InvalidOperationException("Could not copy sandbox.");
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var area = IsolatedStartingAreaBuilder.FindArea(scene);
            var tutorialRoot = EnvironmentalOnboardingBuilder.Find(scene);
            if (area == null || tutorialRoot == null) throw new InvalidOperationException("Approved tutorial is missing.");
            var tutorial = tutorialRoot.GetComponent<EnvironmentalOnboarding>();
            var player = tutorial.player;
            var controls = tutorial.bending;
            var water = controls.water;
            var displacement = TutorialOrigin - area.transform.position;
            // Move both authored room groups and player together; local lesson/lifetime regions stay valid.
            area.transform.position += displacement;
            tutorialRoot.transform.position += displacement;
            player.transform.position += displacement;
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root == area || root == tutorialRoot || root == player.gameObject || root == water.gameObject ||
                    root.GetComponent<Light>() != null || root.name == "Global Volume") continue;
                UnityEngine.Object.DestroyImmediate(root);
            }
            var descent = tutorialRoot.transform.Find("Outside transition - walking descent");
            if (descent != null) UnityEngine.Object.DestroyImmediate(descent.gameObject);
            tutorial.projectilePracticeTarget = null; // No optional outdoor shooting prompt over the reveal.
            controls.source = tutorial.puddle;
            controls.additionalSources = Array.Empty<WaterSource>();
            var rootObject = new GameObject(RootName);
            var terrain = Group(rootObject.transform, "Terrain - static low poly collision");
            var rock = Load("CourseRock"); var grass = Load("M_Ground");
            var ground = new GameObject("Valley floor and continuous cliff rim - 116 x 116 m mesh");
            ground.transform.SetParent(terrain, false);
            var mesh = MakeTerrain(); SaveMesh(mesh, "ValleyGround");
            ground.AddComponent<MeshFilter>().sharedMesh = mesh;
            ground.AddComponent<MeshRenderer>().sharedMaterials = new[] { grass, rock };
            ground.AddComponent<MeshCollider>().sharedMesh = mesh;
            ground.isStatic = true;
            var rockMesh = MakeRock(); SaveMesh(rockMesh, "BlockoutRock");
            var formations = Group(rootObject.transform, "Landmarks - silhouettes only");
            var mesa = Group(formations, "Landmark 1 - Broken mesa - challenge deferred"); mesa.position = new Vector3(-27, 0, 8);
            Rock(mesa, "Broad asymmetric base", new Vector3(0, 4, 0), new Vector3(16, 9, 13), 12, rockMesh, rock);
            Rock(mesa, "Upper mesa crown", new Vector3(-1, 10, 1), new Vector3(11, 7, 9), -8, rockMesh, rock);
            Rock(mesa, "Lower shoulder", new Vector3(8, 2.5f, -2), new Vector3(7, 5, 8), 30, rockMesh, rock);
            var spires = Group(formations, "Landmark 2 - Twin spires - placeholder"); spires.position = new Vector3(25, 0, 20);
            Rock(spires, "Tall leaning spire", new Vector3(-3, 11, 0), new Vector3(6, 23, 8), -18, rockMesh, rock);
            Rock(spires, "Short split spire", new Vector3(4, 8, 1), new Vector3(5, 17, 6), 22, rockMesh, rock);
            Rock(spires, "Spire foot", new Vector3(0, 1, 0), new Vector3(15, 4, 13), 5, rockMesh, rock);
            var arch = Group(formations, "Landmark 3 - Stone gate - placeholder"); arch.position = new Vector3(0, 0, 34);
            Rock(arch, "West gate support", new Vector3(-7, 6, 0), new Vector3(7, 13, 9), -10, rockMesh, rock);
            Rock(arch, "East gate support", new Vector3(7, 6.5f, 0), new Vector3(7, 14, 9), 20, rockMesh, rock);
            Rock(arch, "Bridge stone", new Vector3(0, 13.5f, 0), new Vector3(20, 5, 8), 0, rockMesh, rock);

            var cave = Group(rootObject.transform, "Cave shell - preserves tutorial collision and exit");
            // Broad opaque roofs and outer walls shelter both rooms, without changing their internal obstacles.
            Box(cave, "Movement cave roof", new Vector3(0, 15.6f, -68), new Vector3(12, .6f, 29), rock);
            Box(cave, "Water cave roof", new Vector3(0, 15.6f, -46.8f), new Vector3(19, .6f, 15), rock);
            foreach (float sign in new[] { -1f, 1f })
            {
                Box(cave, "Movement outer cliff", new Vector3(sign * 5.2f, 11, -68), new Vector3(2, 10, 30), rock);
                Box(cave, "Water outer cliff", new Vector3(sign * 8.1f, 11, -48), new Vector3(1, 10, 13), rock);
                Box(cave, "Reveal portal side", new Vector3(sign * 5, 8, -38.5f), new Vector3(5.5f, 16, 4), rock);
                // Close the south rim's cave cutout around the authored shelter; no visible invisible wall.
                Box(cave, "Southern cliff join", new Vector3(sign * 10.5f, 15, -49), new Vector3(5, 30, 12), rock);
            }
            Box(cave, "Movement cave back cap", new Vector3(0, 12, -82.5f), new Vector3(12, 8, .8f), rock);
            Box(cave, "Reveal portal lintel", new Vector3(0, 16.3f, -39), new Vector3(6, 1.4f, 2), rock);
            var detail = Group(rootObject.transform, "Valley rocks - shared simple meshes");
            var random = new System.Random(2184);
            var positions = new[] { new Vector3(-16,0,-14),new Vector3(16,0,-10),new Vector3(-35,0,-17),new Vector3(34,0,-3),
                new Vector3(-15,0,25),new Vector3(14,0,34),new Vector3(-34,0,29),new Vector3(33,0,36),new Vector3(-9,0,5),new Vector3(11,0,7) };
            for (int i = 0; i < positions.Length; i++)
            {
                var at = positions[i]; float height = 1.5f + (float)random.NextDouble() * 2.2f;
                at.y = GroundHeight(at.x, at.z) + height * .35f;
                Rock(detail, "Weathered outcrop " + (i + 1), at, new Vector3(4 + (float)random.NextDouble() * 3, height, 4), random.Next(360), rockMesh, rock);
            }
            var supplies = Group(rootObject.transform, "Water sources - endless and inactive until drawn");
            var sources = new List<WaterSource>();
            sources.Add(Pool(supplies, "Landing pond - future safe landing surface", new Vector3(0,.045f,-24), new Vector2(22,28)));
            foreach (var at in new[] {new Vector3(-20,0,-25),new Vector3(21,0,-21),new Vector3(-38,0,2),new Vector3(10,0,1),
                new Vector3(-16,0,19),new Vector3(37,0,19),new Vector3(1,0,23),new Vector3(-24,0,37)})
                sources.Add(Pool(supplies, "Natural pool " + sources.Count, new Vector3(at.x, GroundHeight(at.x, at.z)+.045f,at.z), new Vector2(4.5f,3.5f)));
            // A broad lower rock shelf is accessible by walking around the mesa, without defining its future challenge.
            var shelf = Box(formations, "Low sheltered shelf with pool", new Vector3(-18, .9f, 7), new Vector3(6, 1.8f, 7), rock);
            sources.Add(Pool(supplies, "Rock shelf pool", new Vector3(-18,1.845f,7), new Vector2(3.6f,3)));
            controls.additionalSources = sources.ToArray();
            var markers = Group(rootObject.transform, "Editor markers - no triggers or runtime logic");
            Marker(markers,"Reveal viewpoint",new Vector3(0,14.4f,-36.5f));
            Marker(markers,"Valley interior extent 96 x 96 m",Vector3.zero);
            // Preserve camera/input/water tuning and the approved softlock guards. Only environmental atmosphere changes.
            RenderSettings.fog = false;
            player.GetComponent<CharacterController>().enabled = true;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("Valley Stage A saved. Sandbox preserved. No Landmark 1 challenge or gourd implemented.");
        }

        public static float GroundHeight(float x, float z)
        {
            float gentle = .6f + .45f * Mathf.Sin(x * .065f) * Mathf.Sin(z * .08f) + .35f * Mathf.Sin(z * .11f);
            // Flat, shallow pond and its walk-out banks. All other pools sit on local nearly flat ground.
            float pond = Mathf.SmoothStep(0, 1, Mathf.Clamp01((new Vector2(x / 13f, (z + 24) / 16f).magnitude - 1) * 1.5f));
            gentle *= pond;
            float edge = Mathf.Max(Mathf.Abs(x), z);
            if (Mathf.Abs(x) >= 9) edge = Mathf.Max(edge, -z);
            // Uneven cliff feet and crests break up the square footprint without adding objects/colliders.
            float cliffFoot = 41 + 2 * Mathf.Sin(x * .13f + z * .07f) + Mathf.Sin(z * .21f);
            float crest = 31 + 4 * Mathf.Sin(x * .11f + z * .065f) + 2 * Mathf.Cos(z * .18f - x * .07f);
            float rim = Mathf.Clamp01((edge - cliffFoot) / 8);
            return gentle + rim * crest;
        }
        static Mesh MakeTerrain()
        {
            const int cells = 58; const float step = 2;
            var vertices = new Vector3[(cells+1)*(cells+1)]; var uv = new Vector2[vertices.Length];
            for(int z=0;z<=cells;z++) for(int x=0;x<=cells;x++)
            { float wx=-58+x*step,wz=-58+z*step;int i=z*(cells+1)+x;vertices[i]=new Vector3(wx,GroundHeight(wx,wz),wz);uv[i]=new Vector2(wx,wz)*.1f; }
            var grass=new List<int>();var cliff=new List<int>();
            for(int z=0;z<cells;z++)for(int x=0;x<cells;x++)
            {
                int a=z*(cells+1)+x,b=a+1,c=a+cells+1,d=c+1;
                var list=Mathf.Max(vertices[a].y,vertices[b].y,vertices[c].y,vertices[d].y)>3?cliff:grass;
                list.AddRange(new[]{a,c,b,b,c,d});
            }
            var mesh=new Mesh{name="Valley ground - 6728 triangles"};mesh.vertices=vertices;mesh.uv=uv;mesh.subMeshCount=2;
            mesh.SetTriangles(grass,0);mesh.SetTriangles(cliff,1);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
        }
        static Mesh MakeRock()
        {
            const int sides=8;
            var points=new List<Vector3>();var triangles=new List<int>();
            float[] ys={-.5f,.12f,.5f};float[] radii={.52f,.5f,.34f};
            for(int ring=0;ring<3;ring++)for(int i=0;i<sides;i++)
            {float angle=i*Mathf.PI*2/sides;float wobble=1+.10f*Mathf.Sin(i*2.4f+ring);points.Add(new Vector3(Mathf.Cos(angle)*radii[ring]*wobble+(ring==2?.07f:0),ys[ring],Mathf.Sin(angle)*radii[ring]*wobble));}
            for(int ring=0;ring<2;ring++)for(int i=0;i<sides;i++)
            {int a=ring*sides+i,b=ring*sides+(i+1)%sides,c=a+sides,d=b+sides;triangles.AddRange(new[]{a,c,b,b,c,d});}
            for(int i=1;i<sides-1;i++){triangles.AddRange(new[]{0,i,(i+1)});triangles.AddRange(new[]{16,16+i+1,16+i});}
            // Flat-shaded facets share this single inexpensive mesh in every formation.
            var flat=new Vector3[triangles.Count];for(int i=0;i<flat.Length;i++)flat[i]=points[triangles[i]];
            var indices=new int[flat.Length];for(int i=0;i<indices.Length;i++)indices[i]=i;
            var mesh=new Mesh{name="Shared blockout rock - 44 triangles"};mesh.vertices=flat;mesh.triangles=indices;mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
        }
        static void SaveMesh(Mesh mesh,string name){AssetDatabase.CreateAsset(mesh,AssetFolder+"/"+name+".asset");}
        static Material Load(string name)=>AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/"+name+".mat") ?? throw new InvalidOperationException("Missing material "+name);
        static Transform Group(Transform parent,string name){var go=new GameObject(name);go.transform.SetParent(parent,false);return go.transform;}
        static void Marker(Transform parent,string name,Vector3 at){var t=Group(parent,name);t.position=at;}
        static GameObject Box(Transform parent,string name,Vector3 at,Vector3 scale,Material material)
        {var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent,false);go.transform.position=at;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=material;go.isStatic=true;return go;}
        static void Rock(Transform parent,string name,Vector3 local,Vector3 scale,float yaw,Mesh mesh,Material material)
        {var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=local;go.transform.localScale=scale;go.transform.localRotation=Quaternion.Euler(0,yaw,0);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=material;go.AddComponent<MeshCollider>().sharedMesh=mesh;go.isStatic=true;}
        static WaterSource Pool(Transform parent,string name,Vector3 at,Vector2 size)
        {
            var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.position=at;
            var source=go.AddComponent<WaterSource>();source.limitDraws=false;source.ellipticalSurface=true;source.surfaceSize=size;
            var surface=GameObject.CreatePrimitive(PrimitiveType.Cylinder);surface.name="Water surface";surface.transform.SetParent(go.transform,false);
            surface.transform.localPosition=Vector3.down*.025f;surface.transform.localScale=new Vector3(size.x,.025f,size.y);
            UnityEngine.Object.DestroyImmediate(surface.GetComponent<Collider>());
            source.waterSurfaceRenderer=surface.GetComponent<Renderer>();source.waterSurfaceRenderer.sharedMaterial=Load("CourseWater");source.ResetDraws();return source;
        }
    }
}
