using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
    public static class Narrative02ParkourBuilder
    {
        public const string Root="Narrative 02 - Extended cavern approach";
        public const string Folder="Assets/Prototype/Narrative02Parkour";
        public const string Output="Builds/Narrative02ParkourPreview";
        [MenuItem("Aquarius/Narrative 02/Open Extended Cavern")]
        public static void Open()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            Selection.activeGameObject=GameObject.Find(Root);SceneView.lastActiveSceneView?.FrameSelected();
        }
        // One-time editor migration. Never run during gameplay or rebuild an authored installation.
        public static void Install()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            if(GameObject.Find(Root)!=null)throw new InvalidOperationException("Extended cave already installed; edit existing geometry instead.");
            var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var tutorial=story.tutorial;
            if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","Narrative02Parkour");
            var root=new GameObject(Root).transform;root.SetPositionAndRotation(tutorial.tutorialSpace.position,tutorial.tutorialSpace.rotation);
            var rock=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");
            var floor=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseWoodDetail.mat");
            var shell=MakeShell();Piece(root,"Varied enclosed approach - walls and ceiling",shell,rock,"ApproachShell");
            Slab(root,"Awakening floor",-69,-62,0,0,4.8f,floor);
            Slab(root,"Gentle rise - walking",-62,-59,0,.4f,4.8f,rock);
            Slab(root,"Timing jump takeoff",-59,-56,.4f,.4f,4.8f,rock);
            Slab(root,"Timing jump landing and sprint runway",-54,-47,.4f,.4f,4.8f,rock);
            Slab(root,"Sprint landing and ledge approach",-42.8f,-37.8f,.4f,.4f,4.8f,rock);
            Slab(root,"High ledge - maintain forward input",-37.8f,-34.5f,1.75f,1.75f,4.8f,rock);
            Slab(root,"Natural descending join to existing cave",-34.5f,-30,1.75f,0,4.5f,rock);
            Slab(root,"Timing jump catch floor",-57,-53,-1.2f,-1.2f,5.2f,floor);
            Slab(root,"Sprint jump catch floor",-48,-41.8f,-1.2f,-1.2f,5.2f,floor);
            // Side ramps return to the takeoff, not across the full gap. Walkable slope 28 degrees.
            Ramp(root,"Timing return ramp",new Vector3(3.5f,-1.2f,-55),new Vector3(3.5f,.4f,-58),1.25f,rock);
            Ramp(root,"Sprint return ramp",new Vector3(3.5f,-1.2f,-45),new Vector3(3.5f,.4f,-49),1.25f,rock);
            var oldBack=GameObject.Find("Cavern rear rock face");if(oldBack==null)throw new Exception("Original back closure missing");oldBack.SetActive(false);
            var marker=tutorial.tutorialSpace.GetComponentsInChildren<Transform>(true);
            foreach(var t in marker)if(t.name.StartsWith("Spawn marker"))t.localPosition=new Vector3(0,.08f,-65.5f);
            tutorial.player.transform.position=tutorial.tutorialSpace.TransformPoint(new Vector3(0,.08f,-65.5f));
            tutorial.player.transform.rotation=tutorial.tutorialSpace.rotation;
            tutorial.expandedParkour=true;tutorial.movementRoom=new Bounds(new Vector3(0,2,-39),new Vector3(15,10,62));
            // Reuse low-poly decorative rocks; no extra colliders or realtime shadows.
            RefineRecoveryBanks();
            var shared=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Prototype/Valley/BlockoutRock.asset");
            int count=0;
            foreach(var at in new[]{new Vector3(-4,.5f,-64),new Vector3(4.4f,1,-61),new Vector3(-4.4f,.3f,-52),new Vector3(-4.1f,.6f,-44),new Vector3(4.3f,2,-36)})
            {
                var go=new GameObject("Natural edge outcrop "+(++count));go.transform.SetParent(root,false);go.transform.localPosition=at;go.transform.localScale=new Vector3(1.4f,2.1f,2);go.transform.localRotation=Quaternion.Euler(0,count*37,0);
                go.AddComponent<MeshFilter>().sharedMesh=shared;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=rock;renderer.shadowCastingMode=ShadowCastingMode.Off;
            }
            foreach(var at in new[]{new Vector3(-1,3.5f,-63),new Vector3(1,4,-52),new Vector3(-1,4.5f,-41)})
            {
                var go=new GameObject("Approach fill - shadowless");go.transform.SetParent(root,false);go.transform.localPosition=at;
                var light=go.AddComponent<Light>();light.type=LightType.Point;light.shadows=LightShadows.None;light.range=13;light.intensity=1.5f;light.color=new Color(.65f,.78f,.9f);
            }
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Directory.CreateDirectory(Output);int triangles=0;foreach(var f in root.GetComponentsInChildren<MeshFilter>())triangles+=f.sharedMesh.triangles.Length/3;
            File.WriteAllText(Output+"/build.txt",$"Added ~35m approach, spawn local z=-65.5. Timing gap 2m; sprint gap 4.2m; ledge rise 1.35m. Catch floors 1.6m below banks with two short side-return ramps. Existing rear closure disabled; original cave/rescue/outdoors retained. Triangles={triangles}; colliders={root.GetComponentsInChildren<Collider>().Length}; shadowless lights=3; new runtime objects=0 beyond static scene content.\n");
        }
        public static void RefineRecoveryBanks()
        {
            // Recess only the side-return lane; the central takeoff edges stay unchanged.
            foreach(var item in new[]{("Timing_jump_takeoff",-59f,-56f),("Timing_jump_landing_and_sprint_runway",-54f,-47f)})
            {
                var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"/"+item.Item1+".asset");
                var vertices=new List<Vector3>();var indices=new List<int>();
                AddBox(vertices,indices,-6,6,item.Item2,item.Item3-2.1f);
                AddBox(vertices,indices,-6,2.7f,item.Item3-2.1f,item.Item3);
                var generated=Mesh(vertices,indices,item.Item1);mesh.Clear();mesh.vertices=generated.vertices;mesh.triangles=generated.triangles;mesh.uv=generated.uv;mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);UnityEngine.Object.DestroyImmediate(generated);
            }
            var ramp=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"/Sprint_return_ramp.asset");
            if(ramp!=null){var v=ramp.vertices;for(int i=0;i<v.Length;i++)if(v[i].y>0)v[i].z=-49;ramp.vertices=v;ramp.RecalculateNormals();ramp.RecalculateBounds();EditorUtility.SetDirty(ramp);}
            // Extend hidden floor edges behind the irregular walls, avoiding thin perimeter holes.
            foreach(string guid in AssetDatabase.FindAssets("t:Mesh",new[]{Folder}))
            {
                var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(AssetDatabase.GUIDToAssetPath(guid));var vertices=mesh.vertices;bool changed=false;
                for(int i=0;i<vertices.Length;i++)if(Mathf.Abs(Mathf.Abs(vertices[i].x)-4.8f)<.001f||Mathf.Abs(Mathf.Abs(vertices[i].x)-5.2f)<.001f){vertices[i].x=Mathf.Sign(vertices[i].x)*6;changed=true;}
                if(changed){mesh.vertices=vertices;mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);}
            }
            AssetDatabase.SaveAssets();
        }
        static void AddBox(List<Vector3> v,List<int> t,float left,float right,float z0,float z1)
        {
            int n=v.Count;v.AddRange(new[]{new Vector3(left,.4f,z0),new Vector3(right,.4f,z0),new Vector3(left,.4f,z1),new Vector3(right,.4f,z1),new Vector3(left,-2.1f,z0),new Vector3(right,-2.1f,z0),new Vector3(left,-2.1f,z1),new Vector3(right,-2.1f,z1)});
            foreach(int i in new[]{0,2,1,1,2,3,4,0,5,5,0,1,2,6,3,3,6,7,4,6,0,0,6,2,1,3,5,5,3,7,4,5,6,5,7,6})t.Add(n+i);
        }
        static void Slab(Transform root,string name,float z0,float z1,float y0,float y1,float half,Material mat)
        {
            var v=new List<Vector3>{new Vector3(-half,y0,z0),new Vector3(half,y0,z0),new Vector3(-half,y1,z1),new Vector3(half,y1,z1),new Vector3(-half,-2.1f,z0),new Vector3(half,-2.1f,z0),new Vector3(-half,-2.1f,z1),new Vector3(half,-2.1f,z1)};
            var tri=new List<int>{0,2,1,1,2,3,4,0,5,5,0,1,2,6,3,3,6,7,4,6,0,0,6,2,1,3,5,5,3,7,4,5,6,5,7,6};
            Piece(root,name,Mesh(v,tri,name),mat,name.Replace(" ","_").Replace("-",""));
        }
        static void Ramp(Transform root,string name,Vector3 low,Vector3 high,float width,Material mat)
        {
            var across=Vector3.right*width*.5f;var v=new List<Vector3>{low-across,low+across,high-across,high+across};
            // Path goes backwards in z, so this winding faces up.
            Piece(root,name,Mesh(v,new List<int>{0,1,2,1,3,2},name),mat,name.Replace(" ","_"));
        }
        static Mesh MakeShell()
        {
            var v=new List<Vector3>();var tri=new List<int>();
            float[] zs={-69,-65,-60,-56,-52,-48,-44,-40,-36,-34};
            for(int i=0;i<zs.Length;i++)
            {
                float w=5.1f+Mathf.Sin(i*1.7f)*.4f,h=6+Mathf.Cos(i*1.3f)*.7f,z=zs[i];
                if(i==zs.Length-1){w=4.5f;h=5.2f;}
                v.AddRange(new[]{new Vector3(-w,-2.2f,z),new Vector3(-w,2,z),new Vector3(-w*.8f,h*.85f,z),new Vector3(0,h,z),new Vector3(w*.8f,h*.85f,z),new Vector3(w,2,z),new Vector3(w,-2.2f,z)});
            }
            for(int row=0;row<zs.Length-1;row++)for(int j=0;j<6;j++){int a=row*7+j,b=a+7;tri.AddRange(new[]{a,a+1,b,b,a+1,b+1});}
            // Close the new awakening chamber at the back.
            v.AddRange(new[]{new Vector3(-6,-2.2f,-69),new Vector3(6,-2.2f,-69),new Vector3(-6,7,-69),new Vector3(6,7,-69)});int n=v.Count-4;tri.AddRange(new[]{n,n+1,n+2,n+1,n+3,n+2});
            return Mesh(v,tri,"Extended faceted cavern shell");
        }
        static Mesh Mesh(List<Vector3> v,List<int> tri,string name)
        {
            var flat=new Vector3[tri.Count];var order=new int[tri.Count];var uv=new Vector2[tri.Count];
            for(int i=0;i<tri.Count;i++){var point=v[tri[i]];flat[i]=point;order[i]=i;uv[i]=new Vector2(point.x+point.y,point.z+point.y);}
            var mesh=new Mesh{name=name};mesh.vertices=flat;mesh.triangles=order;mesh.uv=uv;mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
        }
        static void Piece(Transform root,string name,Mesh mesh,Material mat,string asset)
        {
            AssetDatabase.CreateAsset(mesh,Folder+"/"+asset+".asset");var go=new GameObject(name);go.transform.SetParent(root,false);go.isStatic=true;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=mat;renderer.shadowCastingMode=ShadowCastingMode.Off;
            go.AddComponent<MeshCollider>().sharedMesh=mesh;
        }
    }
}
