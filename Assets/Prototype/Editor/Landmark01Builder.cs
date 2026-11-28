using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aquarius.Prototype.Editor
{
    public static class Landmark01Builder
    {
        public const string Folder = "Assets/Prototype/Valley/Landmark01";
        public const string Output = "Builds/Landmark01Preview";
        public const string RootName = "Landmark 01 - Mesa summit reward";

        // Deliberate one-time migration; never silently rebuild a hand-edited level.
        public static void Build()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            if(GameObject.Find(RootName)!=null)throw new InvalidOperationException("Landmark 01 already installed; refusing to overwrite tuning.");
            Directory.CreateDirectory(Folder);Directory.CreateDirectory(Output);AssetDatabase.Refresh();
            var player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();
            var bob=player.GetComponent<FirstPersonHeadBob>();var fall=player.GetComponent<PlayerFallPresentation>();
            var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();
            File.WriteAllText(Output+"/settings-before.txt",
                $"Head bob: vertical {bob.verticalAmplitude}, lateral {bob.lateralAmplitude}, walk {bob.walkingFrequency}, sprint {bob.sprintingFrequency}, sprint amplitude {bob.sprintAmplitudeMultiplier}.\n"+
                $"Fall shake: amplitude {fall.shakeAmplitude}, frequency {fall.shakeFrequency}; speed thresholds {fall.shakeStartSpeed}/{fall.shakeFullSpeed}.\n"+
                $"Water: wobble {water.wobbleAmplitude}/{water.wobbleSpeed}/{water.wobbleCycles}; previous internal motion 0 m, gathered swirl 0.5 rad/s. Head response {water.headResponsiveness}.\n");
            bob.verticalAmplitude=.085f;bob.lateralAmplitude=.035f;bob.walkingFrequency=2.2f;bob.sprintingFrequency=3.4f;bob.sprintAmplitudeMultiplier=1.3f;bob.blendSpeed=18;
            fall.shakeAmplitude=.12f;fall.shakeFrequency=8.5f;
            player.GetComponent<PlayerFallDamage>().enableFallDamage=false;
            water.wobbleSpeed=.85f;water.internalMotionAmplitude=.055f;water.internalMotionSpeed=1.3f;water.restingSwirlSpeed=1.25f;

            var summit=GameObject.Find("Upper mesa crown");
            if(summit==null)throw new InvalidOperationException("Existing mesa crown missing.");
            Physics.SyncTransforms();
            Vector3 centre=summit.GetComponent<Collider>().bounds.center;
            if(!Physics.Raycast(new Vector3(centre.x,40,centre.z),Vector3.down,out var hit,50,~0,QueryTriggerInteraction.Ignore)||hit.collider.gameObject!=summit)
                throw new InvalidOperationException("Cannot locate the existing summit top.");
            var amber=Material("Amber reward",new Color(1,.62f,.08f));
            var pale=Material("Amber halo",new Color(1,.88f,.42f));
            var mesh=new Mesh{name="Placeholder summit crystal - eight triangles"};
            mesh.vertices=new[]{Vector3.up*.65f,Vector3.right*.38f,Vector3.forward*.38f,Vector3.left*.38f,Vector3.back*.38f,Vector3.down*.65f};
            mesh.triangles=new[]{0,2,1,0,3,2,0,4,3,0,1,4,5,1,2,5,2,3,5,3,4,5,4,1};mesh.RecalculateNormals();mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh,Folder+"/SummitCrystal.asset");
            var ring=Ring();AssetDatabase.CreateAsset(ring,Folder+"/SummitHalo.asset");
            var root=new GameObject(RootName);root.transform.position=hit.point+Vector3.up*1.05f;
            var visual=new GameObject("Amber crystal - idle bob and spin");visual.transform.SetParent(root.transform,false);
            Mesh(visual.transform,"Crystal",mesh,amber,Vector3.zero);
            var halo=Mesh(visual.transform,"Readable halo",ring,pale,Vector3.zero);halo.localRotation=Quaternion.Euler(70,0,0);
            var burst=Mesh(root.transform,"Collection pulse",ring,pale,Vector3.zero);burst.localRotation=Quaternion.Euler(90,0,0);burst.gameObject.SetActive(false);
            var audio=root.AddComponent<AudioSource>();audio.playOnAwake=false;audio.spatialBlend=0;audio.volume=.35f;
            audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Folder+"/SummitChime.wav");
            if(audio.clip==null)throw new InvalidOperationException("Missing small collection chime.");
            var objective=root.AddComponent<LandmarkCollectible>();objective.player=player;objective.collectibleVisual=visual.transform;objective.completionVisual=burst;objective.collectionAudio=audio;
            AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            File.WriteAllText(Output+"/build.txt","Existing Broken Mesa chosen: broad summit at "+hit.point+", reward "+root.transform.position+". Nearest endless rock-shelf pool and western/northern ground pools unchanged; no terrain/collider/source changes. One reusable objective, shared meshes/materials, short mono chime; no light, trigger collider, particles or inventory.\n");
        }

        static Material Material(string name,Color colour)
        {
            var material=new Material(Shader.Find("Universal Render Pipeline/Unlit")){name=name};material.SetColor("_BaseColor",colour);
            AssetDatabase.CreateAsset(material,Folder+"/"+name.Replace(" ","")+".mat");return material;
        }
        static Transform Mesh(Transform parent,string name,Mesh mesh,Material material,Vector3 local)
        {
            var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=local;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;
            renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;renderer.lightProbeUsage=LightProbeUsage.Off;renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;return go.transform;
        }
        static Mesh Ring()
        {
            const int count=24;var vertices=new Vector3[count*2];var indices=new int[count*12];
            for(int i=0;i<count;i++)
            {
                float angle=i*Mathf.PI*2/count;
                vertices[i*2]=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*.68f;
                vertices[i*2+1]=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*.73f;
                int a=i*2,b=a+1,c=(i+1)%count*2,d=c+1,k=i*12;
                // Double-sided thin ribbon; no transparent shader or bloom.
                int[] face={a,c,b,b,c,d,b,c,a,d,c,b};for(int j=0;j<12;j++)indices[k+j]=face[j];
            }
            var mesh=new Mesh{name="Shared thin reward halo - 96 triangles"};mesh.vertices=vertices;mesh.triangles=indices;mesh.RecalculateBounds();return mesh;
        }
    }
}
