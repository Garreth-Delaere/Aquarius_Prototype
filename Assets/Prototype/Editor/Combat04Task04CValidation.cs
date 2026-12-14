using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04CValidation
    {
        const float Dt=1f/60;
        static int failures;
        static string Output=>Combat04Task04C.Output;
        static void Check(bool success,string message)
        {
            File.AppendAllText(Output+"/validation.txt",(success?"PASS ":"FAIL ")+message+"\n");
            if(!success)throw new Exception(message);
        }
        static void Group(string name,Action action)
        {
            try{action();}catch(Exception ex){failures++;File.AppendAllText(Output+"/validation.txt","GROUP FAILURE "+name+": "+ex+"\n");}
        }
        static CavernRescueOnboarding Arena()=>(CavernRescueOnboarding)typeof(Combat04Task03Validation).GetMethod("Arena",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
        static FireGhoul Enemy(CavernRescueOnboarding s,FireGhoul.MeleeVariant kind)
        {
            var g=s.player.GetComponent<CombatSurvival>().encounter.population.First(x=>x.meleeVariant==kind);
            g.gameObject.SetActive(true);g.Initialize();g.ResetEnemy();var cc=g.GetComponent<CharacterController>();
            cc.enabled=false;g.transform.SetPositionAndRotation(s.player.transform.position+Vector3.forward*5,Quaternion.Euler(0,180,0));cc.enabled=true;
            g.activationArea=s.player.GetComponent<CombatSurvival>().encounter.playableArea;Physics.SyncTransforms();return g;
        }
        static void Step(FireGhoul g,float dt){g.Simulate(dt);g.appearance.Animate(dt);}
        public static void Run()
        {
            Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Task04C scripted audiovisual/property checks with arranged inputs; not human listening/freehand/FPS validation.\n");failures=0;
            Group("large identity",Identity);
            Group("visible recoil",Recoil);
            Group("ground impact timing",Impacts);
            Group("sound layers",Audio);
            Group("approved knockdowns and balancing",()=>{Combat04Task04BValidation.Run();Check(true,"complete Task04B/04A regression and freeform ascent pass");});
            foreach(var pair in new[]{("validation.txt","task04b-regression.txt"),("task04a-regression.txt","task04a-regression.txt"),("prior-regression.txt","prior-regression.txt")})
                if(File.Exists(Combat04Task04B.Output+"/"+pair.Item1))File.Copy(Combat04Task04B.Output+"/"+pair.Item1,Output+"/"+pair.Item2,true);
            if(failures>0)throw new Exception(failures+" Task04C groups failed");
        }
        static void Identity()
        {
            var s=Arena();var e=s.player.GetComponent<CombatSurvival>().encounter;
            var original=AssetDatabase.LoadAssetAtPath<Mesh>(File.ReadAllText(Output+"/original-torso.txt"));
            var standard=e.population.First(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard);
            foreach(var large in e.population.Where(g=>g.meleeVariant==FireGhoul.MeleeVariant.Large))
            {
                var a=large.appearance;var mesh=a.torso.GetComponent<MeshFilter>().sharedMesh;
                Check(mesh!=original&&mesh.vertexCount>original.vertexCount,"large uses deformed/reused geometry rather than whole-actor scaling");
                var source=original.vertices;var next=mesh.vertices;int head=0,changed=0;bool aligned=true;
                for(int i=0;i<source.Length;i++)
                {
                    if(source[i].y>=.92f){head++;aligned&=(source[i]-next[i]).sqrMagnitude<.0000001f;}
                    else if((source[i]-next[i]).sqrMagnitude>.00001f)changed++;
                }
                Check(aligned,"original skull vertices and eye alignment preserved");
                Check(head>0&&changed>20,"ribcage has nonuniform asymmetric deformation below retained head");
                Check(a.leftArm.localScale!=a.rightArm.localScale&&a.leftLeg.localScale!=a.rightLeg.localScale&&a.hunchedAngle==20&&a.torsoCantDegrees==-4,"unequal thick limbs, hunched/canted torso");
                Check(large.model.GetComponentsInChildren<Renderer>(true).Length==standard.model.GetComponentsInChildren<Renderer>(true).Length,"merged branches add no renderer/draw slot");
                Check(large.model.GetComponentsInChildren<Renderer>(true).Where(r=>r.name.StartsWith("Glaring eyes")).All(r=>r.sharedMaterial.name=="Glaring red eyes"),"original glowing red-eye material preserved");
                Check(large.health==160&&large.freezingDamage==80&&large.knockbackMultiplier==.55f&&large.waterBalanceThreshold==9,"large combat balancing remains intact");
            }
            Check(e.maximumActive==16&&!e.allowSmallWithered&&e.remains.maximumCorpses==24,"population eligibility and corpse limits preserved");
        }
        static void Recoil()
        {
            foreach(float dt in new[]{1f/30,1f/60,1f/144})
            {
                var s=Arena();var g=Enemy(s,FireGhoul.MeleeVariant.Large);g.ReceiveShove(Vector3.right*7.5f,.65f);
                Check(Mathf.Abs(g.KnockbackVelocity.x-4.125f)<.001f,"approved weighted impulse unchanged at "+1/dt+"Hz");
                Step(g,dt);Check(g.appearance.VisibleRecoilLean.magnitude>.1f&&g.appearance.VisibleRecoilLean.magnitude<11,"bounded visible inertia reacts without changing force");
                for(int i=0;i<Mathf.CeilToInt(2/dt);i++)Step(g,dt);
                Check(g.appearance.VisibleRecoilLean.magnitude<.15f,"recoil/branch secondary response settles smoothly");
                Check(!g.IsKnockedDown&&g.RemainingHealth==160,"visual inertia adds no damage or knockdown");
            }
        }
        static void Impacts()
        {
            foreach(var kind in new[]{FireGhoul.MeleeVariant.Standard,FireGhoul.MeleeVariant.Large})
            {
                var s=Arena();var g=Enemy(s,kind);g.ReceiveShove(Vector3.right*7.5f,.65f);g.ReceiveShove(Vector3.right*7.5f,.65f);
                for(int i=0;i<7;i++)Step(g,Dt);
                Check(g.appearance.GroundImpactCount==0,"body thud waits for collapse contact, "+kind);
                for(int i=0;i<15;i++)Step(g,Dt);
                Check(g.appearance.GroundImpactCount==1,"one body impact occurs at end of accelerated fall, "+kind);
                float remaining=g.KnockdownRemaining;
                for(int i=0;i<30;i++)Step(g,Dt);
                Check(g.appearance.GroundImpactCount==1&&g.KnockdownRemaining<remaining,"settling never repeats thud or extends recovery");
                g.ResetEnemy();Check(g.appearance.GroundImpactCount==0,"reset clears audiovisual event state");
                var end=s.player.transform.position+Vector3.forward*7;
                g.BeginArrival(end+Vector3.up*12,end+Vector3.up*8,end,1);
                for(int i=0;i<90;i++)Step(g,Dt);
                Check(!g.Arriving&&g.appearance.GroundImpactCount==1,"authored cliff landing triggers one weighted ground impact");
            }
        }
        static void Audio()
        {
            Combat04Task04CAudio.Revised();
            var s=Frozone03Validation.SetupChamber();var bank=s.player.GetComponent<CombatSurvival>().encounter.soundscape;bank.Initialize();
            Check(bank.volume==.55f&&bank.maximumVoices==8&&bank.GetComponentsInChildren<AudioSource>().Length==8,"master volume and eight spatial voices unchanged");
            var clips=(AudioClip[,])typeof(WitheredSoundscape).GetField("clips",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(bank);
            Check(clips.GetLength(0)==10&&clips.GetLength(1)==3,"existing thirty shared sound variations reused");
            foreach(var kind in new[]{WitheredSoundscape.Sound.Twig,WitheredSoundscape.Sound.Fracture,WitheredSoundscape.Sound.Stone,WitheredSoundscape.Sound.Lethal})
            {
                var clip=clips[(int)kind,0];var data=new float[clip.samples];clip.GetData(data,0);
                var before=File.ReadAllBytes(Output+"/before-"+kind+".wav");double oldEnergy=0,newEnergy=0;float peak=0;
                for(int i=0;i<data.Length;i++){float old=BitConverter.ToInt16(before,44+i*2)/32767f;oldEnergy+=old*old;newEnergy+=data[i]*data[i];peak=Mathf.Max(peak,Mathf.Abs(data[i]));}
                float ratio=Mathf.Sqrt((float)(newEnergy/oldEnergy));
                Check(data.All(x=>!float.IsNaN(x)&&!float.IsInfinity(x))&&peak<=.891f,"finite peak-limited low-end layer "+kind);
                Check(ratio<=1.02f&&ratio>.65f,"sound RMS does not increase; "+kind+" ratio="+ratio);
            }
        }
    }
}
