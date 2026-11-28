using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class NaturalCaveBuilder
    {
        public const string RootName = "Awakening A - Natural cave";
        public const string Folder = "Assets/Prototype/Valley/AwakeningCave";
        struct Section
        {
            public float z, centre, width, roof;
            public Section(float z,float centre,float width,float roof){this.z=z;this.centre=centre;this.width=width;this.roof=roof;}
        }
        static readonly Section[] Sections = {
            new Section(-34,0,4.3f,5),new Section(-30,-.3f,4.7f,5.6f),new Section(-26,-.6f,6.3f,6.2f),
            new Section(-22,.6f,4.8f,4.8f),new Section(-19,0,4.5f,5),new Section(-17,.4f,5.2f,5.5f),
            new Section(-14,-.5f,4.7f,5.7f),new Section(-12.5f,0,4.8f,5.3f),new Section(-10,0,5.2f,5.5f),
            new Section(-7,.5f,4.9f,5),new Section(-6,0,4.3f,5),new Section(-4,-.3f,6.8f,6.3f),
            new Section(0,0,7.1f,7.2f),new Section(3,.4f,7,6.7f),new Section(5.8f,0,6.4f,6.5f)};

        [MenuItem("Aquarius/Awakening A/Open Natural Cave")]
        public static void Open()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            foreach(var root in scene.GetRootGameObjects())if(root.name==RootName){Selection.activeGameObject=root;SceneView.lastActiveSceneView?.FrameSelected();return;}
            Debug.Log("Natural cave has not been installed in this saved scene.");
        }
        // Explicit one-time editor migration. Never rebuild an existing authored cave.
        public static void Build()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            foreach(var go in scene.GetRootGameObjects())if(go.name==RootName)return;
            var area=IsolatedStartingAreaBuilder.FindArea(scene);
            var onboarding=EnvironmentalOnboardingBuilder.Find(scene);
            if(area==null || onboarding==null)throw new InvalidOperationException("Approved tutorial missing.");
            var tutorial=onboarding.GetComponent<EnvironmentalOnboarding>();
            var valley=GameObject.Find(ValleySceneBuilder.RootName);
            if(valley==null)throw new InvalidOperationException("Valley root missing.");
            if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder(ValleySceneBuilder.AssetFolder,"AwakeningCave");
            // Keep source, reset marker and tutorial transform identities; all gameplay references remain valid.
            for(int i=area.transform.childCount-1;i>=0;i--)
            {
                var child=area.transform.GetChild(i);
                if(child==tutorial.puddle.transform || child.name.StartsWith("Spawn marker") || child.name.StartsWith("Future onboarding"))continue;
                UnityEngine.Object.DestroyImmediate(child.gameObject);
            }
            for(int i=onboarding.transform.childCount-1;i>=0;i--)UnityEngine.Object.DestroyImmediate(onboarding.transform.GetChild(i).gameObject);
            var oldShell=valley.transform.Find("Cave shell - preserves tutorial collision and exit");
            if(oldShell!=null)
            {
                for(int i=oldShell.childCount-1;i>=0;i--)
                {
                    var child=oldShell.GetChild(i);
                    if(child.name=="Southern cliff join") { child.GetComponent<Renderer>().enabled=false; continue; }
                    UnityEngine.Object.DestroyImmediate(child.gameObject);
                }
                oldShell.name="Buried southern cliff joins - original boundary collision";
            }
            var root=new GameObject(RootName);root.transform.position=area.transform.position;
            var rock=Load("CourseRock");var floor=Load("CourseWood");
            var shell=Group(root.transform,"Cavern walls and varied ceiling - static mesh");
            MeshObject(shell,"Continuous faceted cavern",MakeShell(),rock,"CavernShell");
            MeshObject(root.transform,"Natural stone floor and optional alcoves",MakeFloor(),floor,"CavernFloor");
            var obstacles=Group(root.transform,"Natural movement landmarks");
            RockShelf(obstacles,"Fallen stone - jump",new[]{new Vector2(-5.3f,-18.2f),new Vector2(-3.5f,-18.6f),new Vector2(-1.1f,-18.65f),new Vector2(1.2f,-18.65f),new Vector2(3.7f,-18.5f),new Vector2(5.3f,-18.1f),new Vector2(5.1f,-17.8f),new Vector2(2,-17.55f),new Vector2(-2,-17.65f),new Vector2(-4.9f,-17.9f)},-.1f,.6f,rock,"JumpStone");
            RockShelf(obstacles,"Raised rock shelf - forgiving climb",new[]{new Vector2(-5.4f,-12),new Vector2(-3,-12.4f),new Vector2(-1.2f,-12.5f),new Vector2(1.2f,-12.5f),new Vector2(3.4f,-12.3f),new Vector2(5.5f,-12),new Vector2(5.1f,-9),new Vector2(2,-8.8f),new Vector2(-2,-8.7f),new Vector2(-5,-8.9f)},-.1f,1.55f,rock,"ClimbShelf");
            RockShelf(obstacles,"Lower shelf into water chamber",new[]{new Vector2(-2,-8.9f),new Vector2(2.4f,-8.9f),new Vector2(2.2f,-6.8f),new Vector2(-2.2f,-6.8f)},-.1f,.75f,rock,"EntryShelf");
            var exit=Group(root.transform,"Water chamber - natural ice-required exit");
            Extrude(exit,"Central exit stone - 2.8 m",new[]{new Vector2(-2,5.8f),new Vector2(2,5.8f),new Vector2(2.2f,7.2f),new Vector2(-2.2f,7.2f)},-.1f,2.8f,rock,"ExitStone");
            Extrude(exit,"West exit cliff",new[]{new Vector2(-7.2f,5.4f),new Vector2(-2,5.8f),new Vector2(-2,7.2f),new Vector2(-7.2f,7.2f)},-.5f,6.7f,rock,"WestExit");
            Extrude(exit,"East exit cliff",new[]{new Vector2(2,5.8f),new Vector2(7.2f,5.4f),new Vector2(7.2f,7.2f),new Vector2(2,7.2f)},-.5f,6.7f,rock,"EastExit");
            Extrude(exit,"Exit arch lintel",new[]{new Vector2(-2.4f,5.8f),new Vector2(2.4f,5.8f),new Vector2(2.4f,8.5f),new Vector2(-2.4f,8.5f)},5.25f,6.7f,rock,"ExitLintel");
            Extrude(exit,"Rock terrace - existing reveal and drop",new[]{new Vector2(-2,7.1f),new Vector2(2,7.1f),new Vector2(2,12.9f),new Vector2(-2,12.9f)},2.5f,2.8f,rock,"RevealTerrace");
            // Back closure is rock, never an invisible trigger. Floor and shell meet below the standing surface.
            Extrude(shell,"Cavern rear rock face",new[]{new Vector2(-5,-34.5f),new Vector2(5,-34.5f),new Vector2(5,-34),new Vector2(-5,-34)},-.5f,6,rock,"BackFace");
            var dressing=Group(root.transform,"Optional alcove outcrops - shared 44 triangle mesh");
            var shared=AssetDatabase.LoadAssetAtPath<Mesh>(ValleySceneBuilder.AssetFolder+"/BlockoutRock.asset");
            Rock(dressing,"Chamber mouth outcrop - two walk-around approaches",new Vector3(0,2.1f,-3.3f),new Vector3(4.8f,4.8f,4),8,shared,rock);
            Rock(dressing,"West observation nook",new Vector3(-4.7f,.35f,-26),new Vector3(2.2f,1.1f,2),22,shared,rock);
            Rock(dressing,"East observation stone",new Vector3(4.8f,.3f,-25),new Vector3(2,1,2.6f),-15,shared,rock);
            Rock(dressing,"Chamber edge outcrop",new Vector3(5.7f,.6f,1.5f),new Vector3(2,1.5f,3),18,shared,rock);
            Rock(dressing,"Pool-side low stone",new Vector3(-5.8f,.22f,1.4f),new Vector3(1.4f,.7f,2),30,shared,rock);
            Rock(dressing,"Reveal arch crown",new Vector3(0,6.2f,6.7f),new Vector3(6,2.2f,4),12,shared,rock);
            var lights=Group(root.transform,"Readability fill lights - no shadows");
            Fill(lights,new Vector3(-1,3.7f,-26),14,1.8f);
            Fill(lights,new Vector3(1,3.6f,-13),13,1.5f);
            Fill(lights,new Vector3(-2,4.5f,-1),13,1.8f);
            tutorial.movementRoom=new Bounds(new Vector3(0,2,-19.5f),new Vector3(15,9,27));
            tutorial.waterRoom=new Bounds(new Vector3(0,3,0),new Vector3(16,10,15));
            var bob=tutorial.player.GetComponent<FirstPersonHeadBob>();if(bob==null)bob=tutorial.player.gameObject.AddComponent<FirstPersonHeadBob>();
            bob.cameraTransform=tutorial.bending.view.transform;
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Debug.Log("Natural cave Stage A installed in Valley01 only. Existing outdoor transforms and gameplay remain intact.");
        }
        static Material Load(string name)=>AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/"+name+".mat");
        static Transform Group(Transform parent,string name){var go=new GameObject(name);go.transform.SetParent(parent,false);return go.transform;}
        static void Fill(Transform parent,Vector3 at,float range,float intensity)
        {var t=Group(parent,"Cave fill");t.localPosition=at;var light=t.gameObject.AddComponent<Light>();light.type=LightType.Point;light.range=range;light.intensity=intensity;light.color=new Color(.65f,.78f,.9f);light.shadows=LightShadows.None;}
        static void Rock(Transform parent,string name,Vector3 at,Vector3 scale,float yaw,Mesh mesh,Material material)
        {var t=Group(parent,name);t.localPosition=at;t.localScale=scale;t.localRotation=Quaternion.Euler(0,yaw,0);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;t.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;t.gameObject.isStatic=true;}
        static void MeshObject(Transform parent,string name,Mesh mesh,Material material,string asset)
        {
            AssetDatabase.CreateAsset(mesh,Folder+"/"+asset+".asset");
            var t=Group(parent,name);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
            t.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;t.gameObject.isStatic=true;
        }
        static Mesh Flat(List<Vector3> vertices,List<int> indices,string name)
        {
            var flat=new Vector3[indices.Count];var order=new int[flat.Length];
            for(int i=0;i<flat.Length;i++){flat[i]=vertices[indices[i]];order[i]=i;}
            var mesh=new Mesh{name=name};mesh.vertices=flat;mesh.triangles=order;mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
        }
        static Mesh MakeShell()
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();
            foreach(var s in Sections)
            {
                vertices.AddRange(new[]{new Vector3(s.centre-s.width,-.5f,s.z),new Vector3(s.centre-s.width*1.02f,1.4f+.35f*Mathf.Sin(s.z*.43f),s.z),
                    new Vector3(s.centre-s.width*.78f,s.roof*.82f,s.z),new Vector3(s.centre-.3f,s.roof,s.z),
                    new Vector3(s.centre+s.width*.78f,s.roof*.85f,s.z),new Vector3(s.centre+s.width,1.5f+.3f*Mathf.Cos(s.z*.5f),s.z),new Vector3(s.centre+s.width,-.5f,s.z)});
            }
            for(int row=0;row<Sections.Length-1;row++)for(int j=0;j<6;j++)
            {int a=row*7+j,b=(row+1)*7+j,c=a+1,d=b+1;triangles.AddRange(new[]{a,c,b,b,c,d});}
            return Flat(vertices,triangles,"Faceted interior rock shell");
        }
        static Mesh MakeFloor()
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();
            const int across=8;
            foreach(var s in Sections)for(int j=0;j<=across;j++)
            {
                float x=s.centre+Mathf.Lerp(-s.width,s.width,j/(float)across);
                // Tiny edge undulation, with level central routes/pool and no particle-scale collision noise.
                float y=Mathf.Abs(x)>3.8f?.025f*Mathf.Sin(s.z*.6f+x):0;
                vertices.Add(new Vector3(x,y,s.z));
            }
            for(int row=0;row<Sections.Length-1;row++)for(int j=0;j<across;j++)
            {int a=row*(across+1)+j,b=a+1,c=a+across+1,d=c+1;triangles.AddRange(new[]{a,c,b,b,c,d});}
            return Flat(vertices,triangles,"Stone floor - broad walkable triangles");
        }
        static void RockShelf(Transform parent,string name,Vector2[] polygon,float bottom,float top,Material material,string asset)
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();int n=polygon.Length;Vector2 centre=Vector2.zero;
            foreach(var p in polygon)centre+=p;centre/=n;
            for(int ring=0;ring<3;ring++)for(int i=0;i<n;i++)
            {
                var p=centre+(polygon[i]-centre)*(ring==0?1.02f:ring==1?1:.94f);
                float y=ring==0?bottom:ring==2?top:Mathf.Lerp(bottom,top,.7f)+.045f*Mathf.Sin(i*1.7f);
                vertices.Add(new Vector3(p.x,y,p.y));
            }
            for(int ring=0;ring<2;ring++)for(int i=0;i<n;i++)
            {int a=ring*n+i,b=ring*n+(i+1)%n,c=a+n,d=b+n;triangles.AddRange(new[]{a,c,b,b,c,d});}
            for(int i=1;i<n-1;i++){triangles.AddRange(new[]{0,i,i+1});triangles.AddRange(new[]{2*n,2*n+i+1,2*n+i});}
            MeshObject(parent,name,Flat(vertices,triangles,name),material,asset);
        }
        static void Extrude(Transform parent,string name,Vector2[] polygon,float bottom,float top,Material material,string asset)
        {
            var v=new List<Vector3>();var tri=new List<int>();int n=polygon.Length;
            foreach(var p in polygon)v.Add(new Vector3(p.x,bottom,p.y));foreach(var p in polygon)v.Add(new Vector3(p.x,top,p.y));
            for(int i=1;i<n-1;i++){tri.AddRange(new[]{0,i,i+1});tri.AddRange(new[]{n,n+i+1,n+i});}
            for(int i=0;i<n;i++){int j=(i+1)%n;tri.AddRange(new[]{i,n+i,j,j,n+i,n+j});}
            MeshObject(parent,name,Flat(v,tri,name),material,asset);
        }
    }
}
