using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04AValidation
    {
        const float Dt=1f/60;
        static int failures;
        static string Output=>Combat04Task04A.Output;
        static void Check(bool success,string message)
        {
            File.AppendAllText(Output+"/validation.txt",(success?"PASS ":"FAIL ")+message+"\n");
            if(!success)throw new Exception(message);
        }
        static void Group(string name,Action action)
        {
            try{action();}catch(Exception ex){failures++;File.AppendAllText(Output+"/validation.txt","GROUP FAILURE "+name+": "+ex+"\n");}
        }
        static CavernRescueOnboarding Arena()=>(CavernRescueOnboarding)typeof(Combat04Task03Validation)
            .GetMethod("Arena",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        static WitheredEncounter Encounter(CavernRescueOnboarding s)=>s.player.GetComponent<CombatSurvival>().encounter;
        static FireGhoul Place(CavernRescueOnboarding s,FireGhoul.MeleeVariant variant)
        {
            var g=Encounter(s).population.First(x=>x.meleeVariant==variant);
            g.gameObject.SetActive(true);g.Initialize();g.ResetEnemy();
            var c=g.GetComponent<CharacterController>();c.enabled=false;
            g.transform.SetPositionAndRotation(s.player.transform.position+Vector3.forward*4,Quaternion.Euler(0,180,0));
            c.enabled=true;g.activationArea=Encounter(s).playableArea;Physics.SyncTransforms();return g;
        }
        static void LiquidAt(WaterStream water,Vector3 position)
        {
            water.ResetWater();water.AddControlledWater(32,position);
            var drops=(List<WaterStream.Droplet>)water.Droplets;
            for(int i=0;i<drops.Count;i++)
            {
                var drop=drops[i];drop.position=position;drop.velocity=Vector3.right*12;drop.incomingVelocity=Vector3.zero;drops[i]=drop;
            }
        }
        static void FreezeBody(CavernRescueOnboarding s,FireGhoul g,float dt,float x=0)
        {
            s.bending.water.ResetWater();
            ProgressiveFreeze01Validation.Arrange(s.bending.water,g.transform.position+new Vector3(x,.95f,-.2f),g.transform.position+new Vector3(x,.95f,.2f));
            // Remove the helper's lateral decoration for exact contact-boundary comparisons.
            if(x!=0)
            {
                var points=(List<WaterStream.Droplet>)s.bending.water.Droplets;
                for(int i=0;i<points.Count;i++){var drop=points[i];drop.position.x=g.transform.position.x+x;points[i]=drop;}
            }
            s.bending.ProcessPrimaryClick();
            for(int i=0;i<600&&s.bending.water.IsHeld;i++)
            {
                if(i==5||i==10)s.bending.ProcessPrimaryClick(); // Extra presses during the same latched action cannot create extra attacks.
                if(i==8)s.bending.water.AdvanceProgressiveFreeze(true,0);
                s.bending.ProcessGameplayInput(true,false,false,Vector2.zero,0,dt,true);
            }
            Check(!s.bending.water.IsHeld,"continuous body freezing completes at "+1/dt+"Hz");
        }
        static void PriorRegression(string method)
        {
            typeof(Combat04Task03Validation).GetMethod(method,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
            Check(true,"approved Task03 "+method+" checks pass");
        }
        public static void Run()
        {
            Directory.CreateDirectory(Output);
            Directory.CreateDirectory(Combat04Task03.O);
            File.WriteAllText(Output+"/validation.txt","Localized Task04A scripted gameplay/collision checks, arranged poses and inputs; not human freehand or FPS measurement.\n");
            File.WriteAllText(Combat04Task03.O+"/validation.txt","Task04A runs only still-applicable Task03 groups.\n");
            failures=0;
            Group("parameters and instruction",Parameters);
            Group("cooldowns",Cooldowns);
            Group("distinct freezes",Freezes);
            Group("liquid contribution",LiquidContribution);
            Group("standard contact padding",ContactPadding);
            Group("spawn eligibility",Population);
            foreach(var method in new[]{"Rock","Shove","Dodge","Pursuit","Arrivals","Audio"})
            {string name=method;Group("regression "+name,()=>PriorRegression(name));}
            Group("freeform traversal",()=>{CoreRefocus01Validation.Chamber();Check(true,"native freeform ascent remains viable");});
            File.Copy(Combat04Task03.O+"/validation.txt",Output+"/focused-regression.txt",true);
            if(failures>0)throw new Exception(failures+" Task04A groups failed");
        }
        static void Parameters()
        {
            var s=Arena();var e=Encounter(s);var d=s.player.GetComponent<PlayerDefence>();
            Check(!e.allowSmallWithered&&e.population.Count(g=>g.meleeVariant==FireGhoul.MeleeVariant.Small)==4,"small implementation and four saved slots retained, spawning disabled");
            Check(e.population.Where(g=>g.meleeVariant==FireGhoul.MeleeVariant.Large).All(g=>g.health==160&&g.freezingDamage==80),"large health 160 / freeze damage 80");
            Check(e.population.Where(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard).All(g=>g.attackRange==1.85f&&g.GetComponent<CharacterController>().height==1.8f&&g.GetComponent<CharacterController>().radius==.35f),"standard attack range and physical capsule unchanged");
            Check(Mathf.Approximately(d.dodgeCooldown,.66f)&&Mathf.Approximately(d.shoveCooldown,.64f),"dodge .88 -> .66s; shove .85 -> .64s");
            Check(d.shoveContactTime==.075f&&d.shoveRetractionTime==.27f&&d.dodgeDistance==2&&d.dodgeDuration==.2f,"approved animation, contact, distance and duration unchanged");
            var cues=s.player.GetComponent<MechanicCues>();
            var active=typeof(MechanicCues).GetField("active",BindingFlags.NonPublic|BindingFlags.Instance);
            foreach(var screen in new[]{new Vector2(1920,1080),new Vector2(1280,720),new Vector2(800,600)})
            {
                active.SetValue(cues,"rockShove");var previous=MechanicCard.ProminentRect(screen);
                Check(cues.ActiveCardRect(screen)==previous&&cues.ActiveCardFontSize==cues.keyFontSize,"shove restored to normal prominent card at "+screen);
                active.SetValue(cues,"dodge");var box=cues.ActiveCardRect(screen);
                Check(box.height>previous.height*1.5f&&box.width<=screen.x-31&&cues.ActiveCardFontSize==42&&cues.ActiveCardKey.Contains("\n"),"dodge uses enlarged card, two-line chord and 42-point desired font at "+screen);
            }
        }
        static void Cooldowns()
        {
            var s=Arena();var d=s.player.GetComponent<PlayerDefence>();
            Check(d.TryDodge(Vector2.left),"dodge starts");
            for(int i=0;i<39;i++){s.player.SimulateMovement(Vector2.zero,false,Dt);d.Simulate(Dt);}
            Check(!d.TryDodge(Vector2.right),"dodge blocked at .65 seconds");
            s.player.SimulateMovement(Vector2.zero,false,.02f);d.Simulate(.02f);
            Check(d.TryDodge(Vector2.right),"dodge available after .66 seconds");
            s=Arena();d=s.player.GetComponent<PlayerDefence>();Check(d.TryShove(),"shove starts");d.Simulate(.63f);
            Check(!d.TryShove(),"shove blocked at .63 seconds");d.Simulate(.02f);Check(d.TryShove(),"shove available after .64 seconds");
        }
        static void Freezes()
        {
            foreach(float dt in new[]{1f/30,1f/60,1f/144})
            {
                var s=Arena();var g=Place(s,FireGhoul.MeleeVariant.Large);var w=s.bending.water;
                FreezeBody(s,g,dt);int first=w.ProgressiveFreezeActionId;
                Check(w.ProgressiveGeometryUpdates>2,"freeze generated multiple geometry sections");
                Check(!g.Defeated&&g.RemainingHealth==80&&g.FreezeHitCount==1,"one continuous freeze deals exactly one 80-point hit at "+1/dt+"Hz");
                w.AdvanceProgressiveFreeze(false,dt);w.AdvanceProgressiveFreeze(true,dt);
                Check(g.FreezeHitCount==1&&w.ProgressiveFreezeActionId==first,"empty tail/final release creates no phantom attack");
                FreezeBody(s,g,dt);
                Check(w.ProgressiveFreezeActionId!=first&&g.Defeated&&g.FreezeHitCount==2,"second distinct freeze defeats full-health large at "+1/dt+"Hz");
                Check(Encounter(s).remains.Count==1,"large death still leaves one corpse");
            }
            var group=Arena();var standard=Place(group,FireGhoul.MeleeVariant.Standard);var large=Place(group,FireGhoul.MeleeVariant.Large);
            FreezeBody(group,large,Dt);
            Check(standard.Defeated&&standard.FreezeHitCount==1&&!large.Defeated&&large.FreezeHitCount==1,"per-enemy guard allows one action to hit multiple targets");
            group=Arena();large=Place(group,FireGhoul.MeleeVariant.Large);
            ProgressiveFreeze01Validation.Arrange(group.bending.water,large.transform.position+new Vector3(3,.95f,-.2f),large.transform.position+new Vector3(3,.95f,.2f));
            group.bending.ProcessPrimaryClick();group.bending.water.AdvanceProgressiveFreeze(true,.1f);
            Check(large.FreezeHitCount==0,"missing section does not claim an enemy hit");
            var drops=(List<WaterStream.Droplet>)group.bending.water.Droplets;
            for(int i=0;i<drops.Count;i++){var drop=drops[i];drop.position=large.transform.position+Vector3.up*.95f;drops[i]=drop;}
            for(int i=0;i<180&&group.bending.water.IsHeld;i++)group.bending.water.AdvanceProgressiveFreeze(true,Dt);
            Check(large.FreezeHitCount==1&&large.RemainingHealth==80,"later contact in the same action can still hit after an initial miss");
        }
        static void LiquidContribution()
        {
            var s=Arena();var g=Place(s,FireGhoul.MeleeVariant.Large);var w=s.bending.water;
            LiquidAt(w,g.transform.position+Vector3.up*.95f);g.Simulate(Dt);
            Check(g.RemainingHealth==145&&w.SelectedCount==32,"large retains existing 15-point liquid damage and quantity");
            FreezeBody(s,g,Dt);Check(g.RemainingHealth==65&&!g.Defeated,"first freeze preserves prior liquid contribution");
            FreezeBody(s,g,Dt);Check(g.Defeated&&g.FreezeHitCount==2,"next independent freeze finishes damaged large");
            Check(w.FrozenStructures.Sum(ice=>ice.Snapshot.Count)==160,"freeze accounting unchanged");
            foreach(var ice in w.FrozenStructures.ToArray())w.Melt(ice);
            Check(w.Droplets.Count==160,"melting returns exact frozen quantity");
        }
        static void ContactPadding()
        {
            var s=Arena();var g=Place(s,FireGhoul.MeleeVariant.Standard);var w=s.bending.water;
            float edge=g.GetComponent<CharacterController>().radius+.12f+w.dropletRadius+.05f;
            LiquidAt(w,g.transform.position+new Vector3(edge,.95f,0));
            var points=(List<WaterStream.Droplet>)w.Droplets;
            for(int i=0;i<points.Count;i++){var drop=points[i];drop.velocity=Vector3.forward*12;points[i]=drop;}
            g.liquidContactPadding=.12f;g.Simulate(Dt);
            Check(g.RemainingHealth==100,"old liquid radius misses the edge fixture");
            g.liquidContactPadding=.22f;g.Simulate(.04f);
            Check(g.RemainingHealth==85,"expanded damage-only radius accepts the same liquid edge contact");
            s=Arena();g=Place(s,FireGhoul.MeleeVariant.Standard);w=s.bending.water;
            edge=g.GetComponent<CharacterController>().radius+.15f+w.dropletRadius+.05f;
            g.freezeContactPadding=.15f;FreezeBody(s,g,Dt,edge);
            Check(!g.Defeated&&g.FreezeHitCount==0,"old freezing radius misses the edge fixture");
            g.freezeContactPadding=.25f;FreezeBody(s,g,Dt,edge);
            Check(g.Defeated&&g.FreezeHitCount==1,"expanded damage-only radius accepts the same freeze edge contact");
        }
        static void Population()
        {
            var s=Frozone03Validation.SetupChamber();var e=Encounter(s);e.Initialize();
            // Variant eligibility fixture deliberately stays at the cavern spawn; geographic
            // entrance proximity is covered by Terrain01's actual-region arrival checks.
            e.maximumArrivalDistance=0;
            typeof(CavernRescueOnboarding).GetProperty("PowersShared").SetValue(s,true);
            typeof(WitheredEncounter).GetProperty("Running").SetValue(e,true);
            typeof(WitheredEncounter).GetMethod("StartEmergence",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(e,null);
            Check(e.ActiveCount>0&&e.population.Where(g=>g.gameObject.activeSelf).All(g=>g.meleeVariant!=FireGhoul.MeleeVariant.Small),"initial ground emergence excludes small Withered");
            e.ResetEncounter();var seen=new HashSet<FireGhoul.MeleeVariant>();
            for(int i=0;i<24;i++)
            {
                Check(e.TryArrival(),"eligible recycled cliff arrival "+i);
                var g=e.population.First(x=>x.Arriving&&x.gameObject.activeSelf);seen.Add(g.meleeVariant);g.gameObject.SetActive(false);
            }
            Check(seen.Count==2&&!seen.Contains(FireGhoul.MeleeVariant.Small),"repeated arrivals include standard/large only");
            for(int i=0;i<16;i++)e.TryArrival();
            Check(e.ActiveCount<=16&&e.population.Length==20&&e.population.Where(g=>g.gameObject.activeSelf).All(g=>g.meleeVariant!=FireGhoul.MeleeVariant.Small),"active encounters bounded by16 eligible slots, twenty-slot pool preserved");
            e.ResetEncounter();e.allowSmallWithered=true;bool small=false;
            for(int i=0;i<12;i++){Check(e.TryArrival(),"optional restored variant arrival "+i);var g=e.population.First(x=>x.Arriving&&x.gameObject.activeSelf);small|=g.meleeVariant==FireGhoul.MeleeVariant.Small;g.gameObject.SetActive(false);}
            Check(small,"Inspector toggle restores retained small variant without rebuilding");
        }
    }
}

