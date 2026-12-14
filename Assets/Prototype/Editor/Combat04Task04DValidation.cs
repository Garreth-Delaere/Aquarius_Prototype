using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04DValidation
    {
        const float Dt=1f/60;
        static int failures;
        static string Output=>Combat04Task04D.Output;
        static void Set(object owner,string name,object value)=>owner.GetType().GetProperty(name).SetValue(owner,value);
        static void Check(bool success,string message)
        {
            File.AppendAllText(Output+"/validation.txt",(success?"PASS ":"FAIL ")+message+"\n");
            if(!success)throw new Exception(message);
        }
        static void Group(string name,Action action)
        {
            float scale=Time.timeScale,volume=AudioListener.volume;
            try{action();}catch(Exception ex){failures++;File.AppendAllText(Output+"/validation.txt","GROUP FAILURE "+name+": "+ex+"\n");}
            finally
            {
                foreach(var hp in UnityEngine.Object.FindObjectsByType<CombatSurvival>(FindObjectsSortMode.None))if(hp.IsDead)hp.CancelFainting();
                Time.timeScale=scale;AudioListener.volume=volume;
            }
        }
        static CavernRescueOnboarding Setup()
        {
            var s=Frozone03Validation.SetupChamber();s.enabled=true;
            Check(s.SkipFullTutorial(),"approved complete tutorial skip available");
            s.player.GetComponent<CombatSurvival>().Initialize();s.player.GetComponent<CombatSurvival>().encounter.Initialize();return s;
        }
        static void Pose(CavernRescueOnboarding s,Vector3 position)
        {
            var c=s.player.GetComponent<CharacterController>();c.enabled=false;
            s.player.transform.SetPositionAndRotation(position,Quaternion.identity);c.enabled=true;
            s.look.ResetPitch();Physics.SyncTransforms();
        }
        static CavernRescueOnboarding Arena()
        {
            var s=Setup();var hp=s.player.GetComponent<CombatSurvival>();var e=hp.encounter;
            var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Temporary retry test floor";
            floor.transform.position=new Vector3(5000,29.5f,5000);floor.transform.localScale=new Vector3(60,1,60);
            Pose(s,new Vector3(5000,30.05f,5000));
            for(int i=0;i<15;i++)s.player.SimulateMovement(Vector2.zero,false,Dt);
            e.playableArea=new Bounds(new Vector3(5000,40,5000),Vector3.one*120);
            Set(e,"HasBegun",true);Set(e,"Running",true);Set(e,"SeenIntroduction",true);Set(e,"Stage",WitheredEncounter.EncounterStage.Pursuit);
            return s;
        }
        static void Tick(CavernRescueOnboarding s,float dt)
        {
            s.Advance(dt,true);s.player.GetComponent<CombatSurvival>().encounter.Simulate(dt);
            s.player.GetComponent<CombatSurvival>().Simulate(dt);s.cameraOwner.Simulate(dt,true);
        }
        public static void Run()
        {
            Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Task04D scripted pacing, native movement and transition-state checks. Arranged trajectories/input; not human freehand or a live audiovisual recording.\n");failures=0;
            Group("night pacing and warning",Night);
            Group("fainting phases",Fainting);
            Group("repeated retry and progression",Repeat);
            Group("interruption and hit-stop",Interruptions);
            Group("approved systems",()=>{Combat04Task04CValidation.Run();Check(true,"complete Task04C/04B/04A regression and freeform ascent pass");});
            foreach(var pair in new[]{("validation.txt","task04c-regression.txt"),("task04b-regression.txt","task04b-regression.txt"),("task04a-regression.txt","task04a-regression.txt"),("prior-regression.txt","prior-regression.txt")})
                if(File.Exists(Combat04Task04C.Output+"/"+pair.Item1))File.Copy(Combat04Task04C.Output+"/"+pair.Item1,Output+"/"+pair.Item2,true);
            if(failures>0)throw new Exception(failures+" Task04D groups failed");
        }
        static (float time,float travel) Traverse(float speed,float verticalSpeed=0,float distanceSetting=18)
        {
            var s=Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;var a=e.atmosphere;
            e.progressionDistanceForNight=distanceSetting;
            var centre=a.lake.waterSurfaceRenderer.bounds.center;centre.y=.05f;Pose(s,centre);
            for(int i=0;i<30;i++)s.player.SimulateMovement(Vector2.zero,false,Dt);
            e.Simulate(Dt);
            Check(e.HasBegun&&e.Stage==WitheredEncounter.EncounterStage.Peaceful,"native grounded lake arrival begins peaceful phase");
            for(int i=0;i<120;i++)Tick(s,.1f);
            Check(e.NightProgress==0&&e.ActiveCount==0&&!e.NightWarningIssued,"waiting in lake preserves daylight and sanctuary");
            Vector3 direction=Vector3.ProjectOnPlane(s.fountainGoal.position-centre,Vector3.up).normalized;
            var bounds=a.lake.waterSurfaceRenderer.bounds;
            float rx=bounds.extents.x+a.departureMargin,rz=bounds.extents.z+a.departureMargin;
            float radius=1/Mathf.Sqrt(direction.x*direction.x/(rx*rx)+direction.z*direction.z/(rz*rz));
            var shore=centre+direction*(radius+2);
            var lines=new List<string>();var times=new List<float>();float time=0;bool coherent=true,unblocked=true;float previous=0;
            while(e.Stage!=WitheredEncounter.EncounterStage.Emergence&&time<35)
            {
                Pose(s,shore+direction*(speed*time)+Vector3.up*(verticalSpeed*time));Tick(s,Dt);time+=Dt;
                coherent&=e.NightProgress>=previous-.00001f&&e.NightProgress-previous<=e.maximumDuskProgressPerSecond*Dt+.0001f;previous=e.NightProgress;
                unblocked&=!s.ControlsLocked&&!s.player.ExternalInputBlocked;
                if(!string.IsNullOrEmpty(s.CurrentSubtitle)&&(lines.Count==0||lines[lines.Count-1]!=s.CurrentSubtitle))
                {lines.Add(s.CurrentSubtitle);times.Add(time);}
            }
            Check(e.Stage==WitheredEncounter.EncounterStage.Emergence&&e.NightProgress>.999f,"night completes and initial emergence starts for speed="+speed+" rise="+verticalSpeed);
            Check(coherent&&unblocked,"progression acceleration remains smooth and never blocks player movement");
            Check(e.NightWarningIssued&&e.DarknessWarningIssued&&lines.Count>=2&&lines[0].EndsWith(WitheredEncounter.FirstWarning)&&lines[1].EndsWith(WitheredEncounter.DarknessWarning),"both exact warnings precede initial emergence");
            Check(times[1]-times[0]>=e.firstWarningDuration-.04f,"warning lines have separate readable durations");
            for(int i=0;i<600&&!e.CombatAdviceIssued;i++)Tick(s,Dt);
            Check(e.CombatAdviceIssued&&(lines.Any(line=>line.EndsWith(WitheredEncounter.WaterAdvice))||(!string.IsNullOrEmpty(s.CurrentSubtitle)&&s.CurrentSubtitle.EndsWith(WitheredEncounter.WaterAdvice))),"approved water/freezing advice follows warning without replacing it");
            if(string.IsNullOrEmpty(s.CurrentSubtitle))s.TryShowEncounterRemark("Reserved test remark",1);
            string active=s.CurrentSubtitle;
            Check(!s.ShowCompanionRemark("unrelated hint",1)&&s.CurrentSubtitle==active,"active encounter remark cannot be overwritten by another hint");
            for(int i=0;i<360;i++)Tick(s,Dt);
            Check(e.Running&&e.Stage==WitheredEncounter.EncounterStage.Pursuit,"existing emergence anticipation/grace leads into pursuit");
            float route=Vector3.ProjectOnPlane(s.fountainGoal.position-shore,Vector3.up).magnitude;
            File.AppendAllText(Output+"/pacing.txt",$"speed={speed}, rise={verticalSpeed}, distance threshold={distanceSetting}, emergence={time:F3}s, travel={speed*time:F2}m, remaining flat route={route:F2}m\n");
            if(speed>=7&&distanceSetting==18&&verticalSpeed==0)Check(speed*time<route*.5f,"efficient traversal sees emergence before halfway from lake shore to fountain");
            return(time,speed*time);
        }
        static void Night()
        {
            File.WriteAllText(Output+"/pacing.txt","Scripted lake departure trajectories, not human freehand.\n");
            var slow=Traverse(.75f);var fast=Traverse(7.5f);var climbing=Traverse(0,2.5f);var extended=Traverse(7.5f,0,60);
            Check(fast.time<slow.time*.65f&&climbing.time<slow.time*.65f,"horizontal and vertical progression accelerate nightfall relative to slow traversal");
            Check(extended.time>fast.time+1,"distance threshold remains tunable for the future expanded valley");
        }
        static void Fainting()
        {
            foreach(float dt in new[]{1f/30,1f/60,1f/144})
            {
                Time.timeScale=1;AudioListener.volume=.7f;
                var s=Arena();var hp=s.player.GetComponent<CombatSurvival>();var e=hp.encounter;
                var start=s.player.transform.position;int version=s.player.ResetVersion;
                Check(hp.TryDamage(1000,start+Vector3.forward),"fatal hit starts fainting at "+1/dt+"Hz");
                Check(hp.IsDead&&!e.Running&&s.player.ExternalInputBlocked&&s.bending.ExternalInputBlocked&&s.look.ExternalInputBlocked&&!s.CanSkipTutorial,"movement, look, water, interaction/skip and enemy pressure lock immediately");
                Check(!hp.TryDamage(1000,start)&&hp.DamageCount==1,"fainting cannot trigger repeatedly or accept more damage");
                float t=0;while(t<.5f){Tick(s,dt);t+=dt;}
                Check(hp.FadeOpacity>.1f&&hp.FadeOpacity<.9f&&Time.timeScale<1&&Time.timeScale>hp.faintTimeScale&&AudioListener.volume<.7f,"fade, time and audio change gradually before relocation");
                Check(!hp.RetryRelocated&&Vector3.Distance(start,s.player.transform.position)<.01f,"retry never relocates before black");
                bool sawBlack=false;
                while(!hp.RetryRelocated&&t<2){Tick(s,dt);t+=dt;sawBlack|=hp.FadeOpacity>.999f;}
                Check(sawBlack&&hp.RetryRelocated&&hp.IsDead&&hp.CurrentFaintStage==CombatSurvival.FaintStage.Awakening,"full black precedes safe relocation and locked awakening");
                Check(Vector3.Distance(s.player.transform.position,hp.revivalPoint.position)<.01f&&hp.Health==100&&e.ActiveCount==0,"relocation uses approved cavern-top point, full health and cleared live enemies");
                Check(s.cameraOwner.CombatCameraOffset.y<-.5f&&hp.FadeOpacity>.95f,"opening camera-drop/rise reused beneath fade-in");
                Set(s,"FullTutorialSkipped",false);
                Check(!s.CanSkipTutorial&&!s.SkipFullTutorial(),"Enter cannot replay tutorial skipping during awakening at the cavern retry point");
                Set(s,"FullTutorialSkipped",true);
                // Deliberately re-arm an enemy during waking: damage and attack guards must still hold.
                var g=e.population.First(x=>x.meleeVariant==FireGhoul.MeleeVariant.Standard);g.gameObject.SetActive(true);g.Initialize();g.ResetEnemy();
                var cc=g.GetComponent<CharacterController>();cc.enabled=false;g.transform.position=s.player.transform.position+Vector3.forward*1.3f;cc.enabled=true;
                Set(e,"Running",true);for(int i=0;i<60;i++)g.Simulate(Dt);
                Check(g.AttackCount==0&&!hp.TryDamage(10,g.transform.position),"enemies cannot attack or hurt the player during awakening");
                g.gameObject.SetActive(false);Set(e,"Running",false);
                while(hp.IsDead&&t<4){Tick(s,dt);t+=dt;}
                Check(!hp.IsDead&&hp.RevivalCount==1&&hp.FadeOpacity==0&&hp.CurrentFaintStage==CombatSurvival.FaintStage.None,"one brief faint/awakening completes on unscaled time");
                Check(Mathf.Abs(Time.timeScale-1)<.00001f&&Mathf.Abs(AudioListener.volume-.7f)<.00001f&&s.cameraOwner.CombatCameraOffset==Vector3.zero,"time, audio and camera restored exactly");
                Check(!s.player.ExternalInputBlocked&&!s.bending.ExternalInputBlocked&&!s.look.ExternalInputBlocked&&s.player.ResetVersion==version,"controls restored without narrative reset");
            }
        }
        static void Repeat()
        {
            Time.timeScale=.8f;AudioListener.volume=.63f;
            var s=Arena();var hp=s.player.GetComponent<CombatSurvival>();var e=hp.encounter;var storage=s.bending.portableWater;
            typeof(PortableWaterStorage).GetMethod("SpendForConstruction",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(storage,new object[]{23});int quantity=storage.StoredQuantity;
            var cues=s.player.GetComponent<MechanicCues>();var learned=cues.LearnedControls.Select(c=>c.key+":"+c.description).ToArray();
            int reset=s.player.ResetVersion;
            for(int attempt=0;attempt<5;attempt++)
            {
                Pose(s,new Vector3(5000,30.05f,5000));Set(e,"Running",true);Set(e,"HasBegun",true);Set(e,"SeenIntroduction",true);
                hp.Simulate(2);s.bending.water.ResetWater();s.bending.water.AddControlledWater(12,s.player.transform.position+Vector3.forward*3);
                Check(hp.TryDamage(1000,s.player.transform.position+Vector3.forward),"repeat faint "+attempt);
                for(int i=0;i<240&&hp.IsDead;i++)Tick(s,Dt);
                Check(!hp.IsDead&&hp.RevivalCount==attempt+1&&Mathf.Abs(Time.timeScale-.8f)<.00001f&&Mathf.Abs(AudioListener.volume-.63f)<.00001f,"repeat retry has one relocation and no accumulating time/audio state");
                Check(s.PowersShared&&s.SharedPurposeEstablished&&s.FullTutorialSkipped&&s.education.Completed&&s.tutorial.Finished&&storage.GourdAcquired&&storage.StoredQuantity==quantity,"abilities, objectives, skip state and spent gourd reserve persist");
                Check(cues.LearnedControls.Select(c=>c.key+":"+c.description).SequenceEqual(learned)&&s.player.ResetVersion==reset,"learned H controls and tutorial history retained");
                Check(s.bending.water.Droplets.Count==12&&!s.bending.water.IsHeld,"held water is released without refill/duplication");
                Check(e.Stage==WitheredEncounter.EncounterStage.AwaitingLake&&e.SeenIntroduction&&!e.Running&&e.ActiveCount==0,"safe retry rearms the approved peaceful lake attempt");
                Check(Vector3.Distance(s.spirit.position,s.player.transform.position)<6&&s.companion.IsActive,"spirit restored near retry with companion active");
            }
        }
        static void Interruptions()
        {
            Time.timeScale=.75f;AudioListener.volume=.42f;
            var s=Arena();var hp=s.player.GetComponent<CombatSurvival>();
            var feedback=s.player.GetComponent<WaterGameFeel>();
            typeof(WaterGameFeel).GetField("stopRemaining",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(feedback,.05f);
            typeof(WaterGameFeel).GetField("previousScale",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(feedback,.75f);Time.timeScale=0;
            Check(hp.TryDamage(1000,s.player.transform.position),"fatal input can recover an outstanding hit-stop");Tick(s,.5f);feedback.Simulate(.1f);
            Check(Time.timeScale>0&&Time.timeScale<.75f,"old hit-stop cannot restore over fainting slowdown");
            hp.CancelFainting();Check(!hp.IsDead&&Time.timeScale==.75f&&AudioListener.volume==.42f&&hp.FadeOpacity==0,"explicit interruption restores time/audio/input presentation");
            hp.Simulate(2);Set(hp.encounter,"Running",true);Check(hp.TryDamage(1000,s.player.transform.position),"second faint after cancellation");Tick(s,.4f);
            s.player.ResetPlayer();hp.Simulate(Dt);
            Check(!hp.IsDead&&Time.timeScale==.75f&&AudioListener.volume==.42f&&s.cameraOwner.CombatCameraOffset==Vector3.zero,"explicit manual reset restores transition-owned globals");
            var restarted=Setup();Check(!restarted.player.GetComponent<CombatSurvival>().IsDead&&restarted.FullTutorialSkipped,"fresh scene and approved full tutorial skip remain operational");
            var stalled=Arena();var stalledHp=stalled.player.GetComponent<CombatSurvival>();
            Check(stalledHp.TryDamage(1000,stalled.player.transform.position),"long-frame fatal hit begins once");Tick(stalled,10);
            Check(stalledHp.IsDead&&stalledHp.RetryRelocated&&stalledHp.FadeOpacity==1,"long frame keeps relocation black and control locked for its presentation frame");
            Tick(stalled,Dt);Check(!stalledHp.IsDead,"long-frame recovery restores control on the next step");
        }
    }
}
