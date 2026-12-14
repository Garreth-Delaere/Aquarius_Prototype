using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04C
    {
        public const string Output="Builds/Combat04Task04C",Folder="Assets/Prototype/Combat04Task04C";
        public static void Apply()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            if(AssetDatabase.IsValidFolder(Folder))throw new Exception("Task04C already authored");
            AssetDatabase.CreateFolder("Assets/Prototype","Combat04Task04C");Directory.CreateDirectory(Output);
            var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();
            var e=s.player.GetComponent<CombatSurvival>().encounter;var changes=new HashSet<string>();
            void Track(UnityEngine.Object target)=>changes.Add(GlobalObjectId.GetGlobalObjectIdSlow(target).targetObjectId.ToString());
            var large=e.population.First(g=>g.meleeVariant==FireGhoul.MeleeVariant.Large).appearance;
            var original=large.torso.GetComponent<MeshFilter>().sharedMesh;
            File.WriteAllText(Output+"/original-torso.txt",AssetDatabase.GetAssetPath(original));
            var torso=UnityEngine.Object.Instantiate(original);torso.name="Heavy twisted trunk - original skull retained";
            var vertices=torso.vertices;
            for(int i=0;i<vertices.Length;i++)
            {
                var v=vertices[i];
                // Warp the ribcage/trunk below the original face, leaving eye/skull alignment intact.
                float trunk=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.58f,.92f,v.y));
                float chest=Mathf.Exp(-Mathf.Pow((v.y-.43f)/.48f,2))*trunk;
                v.x=v.x*(1+chest*(v.x<0?.42f:.2f))-.055f*chest;
                v.z=v.z*(1+chest*.3f)-.025f*chest;
                vertices[i]=v;
            }
            torso.vertices=vertices;torso.RecalculateNormals();torso.RecalculateBounds();
            // Merge reused limb/root geometry into two asymmetrical shoulder formations: no extra renderer.
            var arm=large.leftArm.GetComponent<MeshFilter>().sharedMesh;
            var combined=new Mesh{name="Asymmetrical large Withered trunk and broken shoulder roots"};
            combined.CombineMeshes(new[]{
                new CombineInstance{mesh=torso,transform=Matrix4x4.identity},
                new CombineInstance{mesh=arm,transform=Matrix4x4.TRS(new Vector3(-.32f,.64f,-.05f),Quaternion.Euler(-15,-20,-135),new Vector3(.8f,.55f,.8f))},
                new CombineInstance{mesh=arm,transform=Matrix4x4.TRS(new Vector3(.3f,.4f,-.1f),Quaternion.Euler(12,25,100),new Vector3(.6f,.32f,.6f))}
            },true,true);
            UnityEngine.Object.DestroyImmediate(torso);
            AssetDatabase.CreateAsset(combined,Folder+"/Heavy asymmetrical torso.asset");
            foreach(var g in e.population)
            {
                var a=g.appearance;bool heavy=g.meleeVariant==FireGhoul.MeleeVariant.Large;
                a.recoilFollowTime=heavy?.17f:.11f;a.secondaryMotionDegrees=heavy?3.5f:2;
                a.secondarySettleTime=heavy?.32f:.22f;a.bodyPulseScale=heavy?.1f:.2f;
                if(heavy)
                {
                    a.hunchedAngle=20;a.torsoCantDegrees=-4;
                    a.torso.GetComponent<MeshFilter>().sharedMesh=combined;Track(a.torso.GetComponent<MeshFilter>());
                    a.leftArm.localScale=Vector3.Scale(a.leftArm.localScale,new Vector3(1.55f,1.08f,1.4f));
                    a.rightArm.localScale=Vector3.Scale(a.rightArm.localScale,new Vector3(1.25f,.86f,1.25f));
                    a.leftLeg.localScale=Vector3.Scale(a.leftLeg.localScale,new Vector3(1.4f,.96f,1.3f));
                    a.rightLeg.localScale=Vector3.Scale(a.rightLeg.localScale,new Vector3(1.2f,1.04f,1.2f));
                    Track(a.leftArm);Track(a.rightArm);Track(a.leftLeg);Track(a.rightLeg);
                }
                Track(a);
            }
            e.soundscape.lowImpactBlend=.55f;e.soundscape.impactBassFrequency=72;Track(e.soundscape);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            File.WriteAllLines(Output+"/changed.txt",changes);
            File.WriteAllText(Output+"/authoring.txt","One shared torso mesh from original anatomy/root geometry; original face and materials retained. No added renderers/actors/lights/physics bodies. Combat values and physical recoil integration unchanged.\n");
        }
        public static void ApplyAndValidate(){Apply();Combat04Task04CValidation.Run();}
    }
}
