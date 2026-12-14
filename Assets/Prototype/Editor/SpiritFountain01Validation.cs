using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class SpiritFountain01Validation
    {
        const float Dt=1f/60;
        static int failures;
        static string Output=>SpiritFountain01.Output;
        static void Check(bool yes,string message){File.AppendAllText(Output+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new Exception(message);}
        static void Set(object o,string name,object value)=>o.GetType().GetProperty(name).SetValue(o,value);
        static void Group(string name,Action action){try{action();}catch(Exception ex){failures++;File.AppendAllText(Output+"/validation.txt","GROUP FAILURE "+name+": "+ex+"\n");}}
        static CavernRescueOnboarding Setup()
        {
            var s=Frozone03Validation.SetupChamber();s.enabled=true;s.fountainChapter.Initialize();Check(s.SkipFullTutorial(),"approved tutorial skip still initializes valley powers and gourd");
            s.player.GetComponent<CombatSurvival>().Initialize();s.player.GetComponent<CombatSurvival>().encounter.Initialize();return s;
        }
        public static void Pose(CavernRescueOnboarding s,Vector3 position,Vector3 target)
        {
            var cc=s.player.GetComponent<CharacterController>();cc.enabled=false;s.player.transform.position=position;cc.enabled=true;
            var d=Vector3.ProjectOnPlane(target-position,Vector3.up);if(d.sqrMagnitude>.001f)s.player.transform.rotation=Quaternion.LookRotation(d);
            s.look.ResetPitch();s.bending.view.transform.LookAt(target);Physics.SyncTransforms();s.cameraOwner.Simulate(Dt,true);
        }
        public static void Tick(CavernRescueOnboarding s,float dt=Dt)
        {s.Advance(dt,true);s.fountainChapter.Advance(dt,true);s.player.GetComponent<CombatSurvival>().encounter.Simulate(dt);s.player.GetComponent<CombatSurvival>().Simulate(dt);}
        static void Beside(CavernRescueOnboarding s)
        {
            var c=s.fountainChapter;Pose(s,s.fountainGoal.position+new Vector3(0,.02f,-2.8f),c.waterContact.position);
            for(int i=0;i<130;i++)Tick(s);
        }
        static void PressE(CavernRescueOnboarding s){s.ProcessInteractionInput(false);Check(s.ProcessInteractionInput(true),"one E press performs valid environmental action");}
        public static void Run()
        {
            Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Spirit Fountain 01: arranged states/geometry, existing E/Space and native motor/ice entry methods; not human freehand.\n");failures=0;
            Group("world and final ascent",WorldAndAscent);Group("sanctuary",Sanctuary);
            foreach(float dt in new[]{1f/30,1f/60,1f/144})Group("ending "+dt,()=>Ending(dt));
            Group("reset and prior regression",()=>{ResetAndRetry();Combat04Task04DValidation.Run();Check(true,"Task04D/04C/04B/04A/prior regression chain passes");});
            if(failures>0)throw new Exception(failures+" fountain validation groups failed");
        }
        public static void AscentOnly(){Directory.CreateDirectory(Output);WorldAndAscent();}
        static void WorldAndAscent()
        {
            var s=Setup();var c=s.fountainChapter;var water=s.bending.water;var source=GameObject.Find("Final approach spring").GetComponent<WaterSource>();
            Check(source.isActiveAndEnabled&&!source.limitDraws&&s.bending.additionalSources.Contains(source),"existing final-approach spring remains available and configured for bending");
            var goal=s.fountainGoal.position;var start=source.transform.position+Vector3.up*.03f;
            Pose(s,start,goal);for(int i=0;i<20;i++)s.player.SimulateMovement(Vector2.zero,false,Dt);
            Check(s.player.HasGroundProbe,"existing final terrace supports a safe water-gathering position");
            water.Initialize();water.ResetWater();Check(source.TryBeginDraw(water,source.transform.position),"real final spring begins water draw");
            for(int i=0;i<180;i++){water.SetTarget(s.bending.view.transform.position+s.player.transform.forward*2,0,2);water.SimulateStep(Dt);}
            Check(water.SelectedCount==water.dropletsPerDraw,"one standard held-water body gathered without gourd spending");
            var dir=Vector3.ProjectOnPlane(goal-start,Vector3.up).normalized;
            var tail=start+dir*1.1f+Vector3.up*.1f;var head=goal-dir*3.7f+Vector3.up*.1f;
            typeof(CoreRefocus01Validation).GetMethod("ArrangeExisting",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{water,tail,head});
            s.bending.ProcessPrimaryClick();for(int i=0;i<300&&water.IsHeld;i++)s.bending.ProcessGameplayInput(true,false,false,Vector2.zero,0,Dt,s.bending.CompleteFreezeActive);
            Check(!water.IsHeld&&water.FrozenCount>0,"existing single-click progressive freezing builds an ascent from one real draw");
            Physics.SyncTransforms();int jump=s.player.JumpCount;
            var target=goal+new Vector3(0,0,3.2f);
            File.WriteAllText(Output+"/ascent-trace.txt","");
            foreach(var waypoint in new[]{head,target})for(int i=0;i<600;i++){var delta=Vector3.ProjectOnPlane(waypoint-s.player.transform.position,Vector3.up);if(delta.magnitude<.3f)break;s.player.transform.rotation=Quaternion.LookRotation(delta);s.player.SimulateMovement(Vector2.up,i==0,Dt);if(i%20==0)File.AppendAllText(Output+"/ascent-trace.txt",i+" "+s.player.transform.position+" ground="+s.player.HasGroundProbe+" normal="+s.player.LastGroundNormal+"\n");}
            var end=s.player.transform.position;
            File.WriteAllText(Output+"/final-ascent.txt","Arranged freeform shape; real source draw, progressive freeze and CharacterController walking/jumping through two waypoints. Not freehand.\nstart="+start+" target="+target+" tail="+tail+" head="+head+" end="+end+" frozen structures="+water.FrozenCount+" jumps="+(s.player.JumpCount-jump)+"\n");
            Check(Vector3.ProjectOnPlane(end-target,Vector3.up).magnitude<.6f&&end.y>goal.y-.4f,"native motor reaches summit over player-created freeform ice");
            var mouth=s.tutorialSkipExit.position+Vector3.up*1.6f;var sight=goal+Vector3.up*4.5f;
            Check(!Physics.Linecast(mouth,sight,~0,QueryTriggerInteraction.Ignore),"fountain silhouette remains visible from the established cave-mouth reveal");
            Check(c.rejuvenation.motes.Length==12&&c.spiral.main.maxParticles==64&&c.rejuvenation.particlesPerSecond<=36,"bounded reused motes/particles, no water simulation or resource allocation");
        }
        static void Sanctuary()
        {
            var s=Setup();var c=s.fountainChapter;var hp=s.player.GetComponent<CombatSurvival>();var e=hp.encounter;var centre=c.waterContact.position;
            Set(e,"Running",true);Set(e,"HasBegun",true);Set(e,"Stage",WitheredEncounter.EncounterStage.Pursuit);
            Pose(s,s.fountainGoal.position+new Vector3(0,.02f,-3.3f),centre);
            Check(c.Contains(s.player.transform.position)&&!hp.TryDamage(20,centre+Vector3.forward*3),"fountain sanctuary rejects combat damage before/after encounter completion");
            for(int i=0;i<30;i++){float angle=i*Mathf.PI*2/30;var outward=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));var from=centre+outward*10;from.y=s.player.transform.position.y;
                var move=c.ConstrainEnemyStep(from,-outward*20,.5f);Check(!c.Contains(from+move,.45f),"swept sanctuary boundary stops high-speed intrusion direction "+i);}
            var enemy=e.population.First(x=>x.meleeVariant==FireGhoul.MeleeVariant.Standard);enemy.gameObject.SetActive(true);enemy.Initialize();enemy.ResetEnemy();
            var cc=enemy.GetComponent<CharacterController>();cc.enabled=false;enemy.transform.position=s.player.transform.position+Vector3.forward*1.3f;cc.enabled=true;
            for(int i=0;i<120;i++)enemy.Simulate(Dt);Check(enemy.AttackCount==0,"Withered cannot attack sanctuary occupant, including an enemy already inside");
            float start=e.soundscape.SanctuaryGain;Tick(s);float first=e.soundscape.SanctuaryGain;for(int i=0;i<180;i++)Tick(s);
            Check(first<start&&first>c.pursuitSoundGain&&Mathf.Abs(e.soundscape.SanctuaryGain-c.pursuitSoundGain)<.01f,"pursuit audio fades over time instead of cutting, sanctuary ambience remains local");
            Check(e.FountainReached&&!e.Running&&c.Stage==SpiritFountainChapter.ChapterStage.Ready,"arrival completes pursuit and allows a rest before intentional rescue");
        }
        static void Ending(float dt)
        {
            var s=Setup();var c=s.fountainChapter;Beside(s);
            Check(c.Stage==SpiritFountainChapter.ChapterStage.Ready&&!c.NameRevealed,"arrival preserves anonymous spirit and waits for player interaction");
            Check(c.CanConclude&&!c.CanPickUp&&!c.CanPlace&&s.ObjectiveText=="Speak to the water spirit","arrival offers speech, never fountain carrying or placement");
            int stored=s.bending.portableWater.StoredQuantity;
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=Vector3.Lerp(s.bending.view.transform.position,s.spirit.position,.55f);wall.transform.localScale=Vector3.one*.5f;Physics.SyncTransforms();
            Check(!c.CanConclude,"solid obstruction prevents speaking through walls");UnityEngine.Object.DestroyImmediate(wall);Physics.SyncTransforms();
            PressE(s);Check(c.Stage==SpiritFountainChapter.ChapterStage.Placing&&!c.CarryingSpirit&&s.ControlsLocked,"one E starts independent fountain entry without carrying");
            Check(!s.ProcessInteractionInput(true),"held E cannot trigger the sequence twice");
            for(int i=0;i<Mathf.CeilToInt((c.placementDuration+c.rejuvenation.Duration+.3f)/dt);i++)Tick(s,dt);
            Check(c.Stage==SpiritFountainChapter.ChapterStage.Gratitude&&c.RejuvenationCount==1&&c.rejuvenation.AcquisitionCount==1,"one E continues through rejuvenation into introduction at "+1/dt+"Hz");
            Check(!c.NameRevealed&&c.CurrentLine.StartsWith("Water Spirit:")&&c.CurrentLine.Contains("forgotten"),"anonymous gratitude precedes name revelation");
            for(int i=0;i<3;i++){c.ProcessDialogueInput(false,true,dt);c.ProcessDialogueInput(true,true,dt);}
            Check(c.NameRevealed&&c.CurrentLine=="Umi: I'm Umi.","name is revealed exactly on introduction and speaker becomes Umi");
            c.ProcessDialogueInput(false,true,dt);c.ProcessDialogueInput(true,true,dt);
            Check(c.Stage==SpiritFountainChapter.ChapterStage.Quiet&&!s.ControlsLocked,"quiet lookout moment restores movement/look before farewell");
            for(int i=0;i<Mathf.CeilToInt((c.restoredRestDuration+.1f)/dt);i++)Tick(s,dt);
            Check(c.CurrentLine=="Umi: There are others like me out there.","restrained farewell follows quiet pause");
            c.ProcessDialogueInput(false,true,dt);c.ProcessDialogueInput(true,true,dt);Check(c.CurrentLine.Contains("going to need our help"),"final line preserves continuing-journey implication");
            c.ProcessDialogueInput(false,true,dt);c.ProcessDialogueInput(true,true,dt);
            for(int i=0;i<Mathf.CeilToInt((c.completionFadeDuration+.1f)/dt);i++)Tick(s,dt);
            Check(c.Stage==SpiritFountainChapter.ChapterStage.Complete&&c.CompletionOpacity==1&&s.ControlsLocked&&s.look.ExternalInputBlocked,"chapter completion fades fully and disables gameplay");
            Check(s.bending.portableWater.StoredQuantity==stored&&!c.TryInteract()&&c.RejuvenationCount==1,"ending cannot refill water, repeat rescue or consume extra E");
        }
        static void ResetAndRetry()
        {
            var s=Setup();var c=s.fountainChapter;Beside(s);c.ResetChapter();
            Check(c.Stage==SpiritFountainChapter.ChapterStage.Travelling&&!c.NameRevealed&&c.RejuvenationCount==0,"chapter reset clears name, sequence and effects");
            s.player.ResetPlayer();s.Advance(Dt);c.Advance(Dt);
            Check(!c.OwnsPresentation&&!s.PowersShared&&!s.ControlsLocked,"normal scene reset clears ending alongside original narrative reset");
            Check(s.SkipFullTutorial()&&!c.OwnsPresentation&&!c.NameRevealed,"full tutorial skip never skips rejuvenation or prematurely reveals Umi");
        }
    }
}
