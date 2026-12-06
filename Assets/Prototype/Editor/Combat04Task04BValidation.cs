using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04BValidation
    {
        const float Dt=1f/60;
        static int failures;
        static string Output=>Combat04Task04B.Output;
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
        static FireGhoul Place(CavernRescueOnboarding s,FireGhoul.MeleeVariant variant,Vector3? at=null)
        {
            var g=Encounter(s).population.First(x=>x.meleeVariant==variant&&!x.gameObject.activeSelf);
            g.gameObject.SetActive(true);g.Initialize();g.ResetEnemy();
            var c=g.GetComponent<CharacterController>();c.enabled=false;
            g.transform.SetPositionAndRotation(at??s.player.transform.position+Vector3.forward*5,Quaternion.Euler(0,180,0));
            c.enabled=true;g.activationArea=Encounter(s).playableArea;Physics.SyncTransforms();return g;
        }
        static void Motion(WaterStream water,FireGhoul g,Vector3 velocity)
        {
            var point=g.IsKnockedDown
                ?g.transform.position+Vector3.up*g.GetComponent<CharacterController>().radius*1.6f+g.KnockdownDirection*.7f
                :g.transform.position+Vector3.up*.95f;
            if(water.Droplets.Count!=32){water.ResetWater();water.AddControlledWater(32,point);}
            var drops=(List<WaterStream.Droplet>)water.Droplets;
            for(int i=0;i<drops.Count;i++){var d=drops[i];d.position=point;d.velocity=velocity;d.incomingVelocity=Vector3.zero;drops[i]=d;}
        }
        static void Step(CavernRescueOnboarding s,FireGhoul g,float dt)
        {
            g.Simulate(dt);g.appearance.Animate(dt);Encounter(s).soundscape.Simulate(dt);
        }
        static void Stream(CavernRescueOnboarding s,FireGhoul g,float speed,float seconds,float dt=Dt)
        {
            for(int i=0;i<Mathf.CeilToInt(seconds/dt);i++){Motion(s.bending.water,g,Vector3.right*speed);Step(s,g,dt);}
        }
        public static void Run()
        {
            Directory.CreateDirectory(Output);
            File.WriteAllText(Output+"/validation.txt","Task04B scripted native damage, collision and input checks with arranged contact/pose fixtures. Not human freehand or FPS measurement.\n");failures=0;
            Group("water balance",Water);
            Group("two physical shoves",Shoves);
            Group("fixed recovery",Recovery);
            Group("ground freezing",GroundFreeze);
            Group("simultaneous enemies",GroupKnockdown);
            Group("reset and arrival",Reset);
            Group("approved Task04A",()=>{Combat04Task04AValidation.Run();Check(true,"approved Task04A complete suite and native freeform ascent pass");});
            if(File.Exists(Combat04Task04A.Output+"/validation.txt"))File.Copy(Combat04Task04A.Output+"/validation.txt",Output+"/task04a-regression.txt",true);
            if(File.Exists(Combat04Task04A.Output+"/focused-regression.txt"))File.Copy(Combat04Task04A.Output+"/focused-regression.txt",Output+"/prior-regression.txt",true);
            if(failures>0)throw new Exception(failures+" Task04B groups failed");
        }
        static void Water()
        {
            foreach(var kind in new[]{FireGhoul.MeleeVariant.Standard,FireGhoul.MeleeVariant.Large})
            {
                var s=Arena();var g=Place(s,kind);Stream(s,g,1.6f,.35f);
                Check(!g.IsKnockedDown&&g.KnockdownCount==0&&g.KnockbackVelocity.x>0,kind+" weak stream gives ordinary velocity recoil");
                Check(g.RemainingHealth<g.health&&s.bending.water.SelectedCount==32,kind+" liquid damage and quantity remain intact");
            }
            foreach(float dt in new[]{1f/30,1f/60,1f/144})
            {
                var s=Arena();var g=Place(s,FireGhoul.MeleeVariant.Standard);Stream(s,g,12,dt,dt);
                Check(g.IsKnockedDown&&g.KnockdownCount==1,"one strong standard hit topples at "+1/dt+"Hz");
                Check(g.RemainingHealth==85&&g.KnockbackVelocity.x>8,"strong liquid damage/velocity preserved");
                s=Arena();g=Place(s,FireGhoul.MeleeVariant.Large);Stream(s,g,12,dt,dt);
                Check(!g.IsKnockedDown&&g.WaterBalance<g.waterBalanceThreshold,"large resists same single strong hit at "+1/dt+"Hz");
                Stream(s,g,12,.45f,dt);
                Check(g.IsKnockedDown&&g.KnockdownCount==1,"accumulated strong force eventually topples large");
            }
            var repeat=Arena();var target=Place(repeat,FireGhoul.MeleeVariant.Standard);Stream(repeat,target,4,.1f);
            Check(!target.IsKnockedDown,"one medium impulse destabilizes without falling");
            Stream(repeat,target,4,.8f);
            Check(target.IsKnockedDown&&target.KnockdownCount==1,"repeated medium impulses accumulate into one fall");
            var decay=Arena();target=Place(decay,FireGhoul.MeleeVariant.Standard);Stream(decay,target,4,.1f);decay.bending.water.ResetWater();
            for(int i=0;i<180;i++)Step(decay,target,Dt);
            Check(target.WaterBalance==0&&!target.IsKnockedDown,"separated impacts lose accumulated balance damage");
        }
        static void Shoves()
        {
            foreach(var kind in new[]{FireGhoul.MeleeVariant.Standard,FireGhoul.MeleeVariant.Large})
            {
                var s=Arena();var g=Place(s,kind,s.player.transform.position+Vector3.forward*1.3f);
                var d=s.player.GetComponent<PlayerDefence>();var bank=Encounter(s).soundscape;int sounds=bank.PlayedCount;
                Check(d.TryShove(),kind+" first actual F contact starts");d.Simulate(.08f);
                Check(g.Destabilized&&!g.IsKnockedDown&&d.ShoveContacts==1,kind+" first successful shove destabilizes");
                Check(g.RemainingHealth==g.health&&bank.PlayedCount>sounds,kind+" first stage is audible and damage-free");
                Step(s,g,.05f);Check(Quaternion.Angle(g.model.localRotation,Quaternion.identity)>1,"first stage has readable lean/recoil");
                // Re-establish contact after the actual recoil; closing the distance is arranged, not human footwork.
                var cc=g.GetComponent<CharacterController>();cc.enabled=false;g.transform.position=s.player.transform.position+Vector3.forward*1.3f;cc.enabled=true;Physics.SyncTransforms();
                d.Simulate(.57f);Check(d.TryShove(),"approved .64s shove cooldown allows follow-up");d.Simulate(.08f);
                Check(g.IsKnockedDown&&g.KnockdownCount==1&&d.ShoveContacts==2,kind+" second actual F contact knocks down");
                Check(g.RemainingHealth==g.health,kind+" two shoves retain damage-free balancing");
            }
            var late=Arena();var target=Place(late,FireGhoul.MeleeVariant.Standard);target.ReceiveShove(Vector3.right*7.5f,.65f);
            for(int i=0;i<150;i++)Step(late,target,Dt);
            target.ReceiveShove(Vector3.forward*7.5f,.65f);
            Check(target.Destabilized&&!target.IsKnockedDown,"late follow-up starts a fresh destabilization");
        }
        static void Recovery()
        {
            foreach(float dt in new[]{1f/30,1f/60,1f/144})
            {
                var s=Arena();var g=Place(s,FireGhoul.MeleeVariant.Standard);
                g.ReceiveShove(Vector3.right*7.5f,.65f);g.ReceiveShove(Vector3.right*7.5f,.65f);
                float duration=g.KnockdownRemaining;int attacks=g.AttackCount;
                for(int i=0;i<Mathf.CeilToInt(.4f/dt);i++)Step(s,g,dt);
                Check(g.KnockdownPose>.95f&&Vector3.Dot(g.model.up,Vector3.right)>.9f,"fall follows applied force at "+1/dt+"Hz");
                float elapsed=.4f;
                bool clockNeverExtended=true,attacksBlocked=true;
                while(g.IsKnockedDown&&elapsed<duration+.2f)
                {
                    float before=g.KnockdownRemaining;
                    g.ReceiveShove(Vector3.forward*7.5f,.65f);
                    Step(s,g,dt);elapsed+=dt;
                    clockNeverExtended&=g.KnockdownRemaining<=before;
                    if(g.IsKnockedDown)attacksBlocked&=g.AttackCount==attacks;
                }
                Check(clockNeverExtended,"repeated impact never extends fixed recovery");
                Check(attacksBlocked,"fallen/getting-up enemy cannot attack");
                Check(!g.IsKnockedDown&&g.KnockdownCount==1&&elapsed<duration+.15f,"recovery completes despite repeated shoves");
                Check(g.KnockdownProtectionRemaining>0&&Vector3.Dot(g.model.up,Vector3.up)>.99f,"upright pose and brief protection restored");
                g.ReceiveShove(Vector3.forward*7.5f,.65f);g.ReceiveShove(Vector3.forward*7.5f,.65f);
                Check(!g.IsKnockedDown&&g.KnockdownCount==1,"grace period prevents instant re-knockdown");
                for(int i=0;i<Mathf.CeilToInt(1.1f/dt);i++)Step(s,g,dt);
                var beforeMove=g.transform.position;
                for(int i=0;i<Mathf.CeilToInt(1.5f/dt);i++)Step(s,g,dt);
                Check(Vector3.ProjectOnPlane(g.transform.position-beforeMove,Vector3.up).magnitude>.1f||g.AttackAnticipating||g.AttackCount>attacks,"normal pursuit or anticipated attack resumes");
            }
            var stream=Arena();var victim=Place(stream,FireGhoul.MeleeVariant.Standard);
            Stream(stream,victim,12,Dt);float end=victim.KnockdownRemaining;int count=victim.KnockdownCount;
            Stream(stream,victim,4,end+.1f);
            Check(!victim.IsKnockedDown&&victim.KnockdownCount==count,"ongoing liquid force cannot indefinitely restart get-up");
        }
        static void FreezeGrounded(CavernRescueOnboarding s,FireGhoul g)
        {
            var cc=g.GetComponent<CharacterController>();
            Vector3 at=g.transform.position+Vector3.up*cc.radius*1.6f+g.KnockdownDirection*cc.height*.6f;
            s.bending.water.ResetWater();
            ProgressiveFreeze01Validation.Arrange(s.bending.water,at-g.KnockdownDirection*.2f,at+g.KnockdownDirection*.2f);
            s.bending.ProcessPrimaryClick();
            for(int i=0;i<180&&s.bending.water.IsHeld;i++)s.bending.water.AdvanceProgressiveFreeze(true,Dt);
        }
        static void GroundFreeze()
        {
            foreach(var kind in new[]{FireGhoul.MeleeVariant.Standard,FireGhoul.MeleeVariant.Large})
            {
                var s=Arena();var g=Place(s,kind);
                g.ReceiveShove(Vector3.right*7.5f,.65f);g.ReceiveShove(Vector3.right*7.5f,.65f);
                for(int i=0;i<22;i++)Step(s,g,Dt);
                Check(g.IsKnockedDown&&g.KnockdownPose>.99f,kind+" prone freeze fixture");
                float remaining=g.KnockdownRemaining;
                FreezeGrounded(s,g);
                Check(g.FreezeHitCount==1,kind+" freezing reaches the horizontal ground body");
                if(kind==FireGhoul.MeleeVariant.Large)
                {
                    Check(!g.Defeated&&g.RemainingHealth==80&&g.KnockdownRemaining==remaining,"large survives first prone freeze without recovery reset");
                    FreezeGrounded(s,g);Check(g.Defeated&&g.FreezeHitCount==2,"second distinct prone freeze defeats large");
                }
                else Check(g.Defeated,"standard prone freeze remains decisive");
                Check(Encounter(s).remains.Count==1,"prone defeat leaves one ordinary bounded corpse");
            }
        }
        static void GroupKnockdown()
        {
            var s=Arena();var e=Encounter(s);var targets=new List<FireGhoul>();
            for(int i=0;i<3;i++)targets.Add(Place(s,i==2?FireGhoul.MeleeVariant.Large:FireGhoul.MeleeVariant.Standard,s.player.transform.position+new Vector3((i-1)*.65f,0,1.3f)));
            var d=s.player.GetComponent<PlayerDefence>();Check(d.TryShove(),"group first shove");d.Simulate(.08f);d.Simulate(.57f);
            Check(d.TryShove(),"group second shove");d.Simulate(.08f);
            Check(targets.All(g=>g.IsKnockedDown&&g.KnockdownCount==1)&&d.ShoveContacts==6,"one pair of physical shoves topples multiple standard/large enemies");
            Check(e.soundscape.GetComponentsInChildren<AudioSource>().Length==8&&e.remains.maximumCorpses==24,"shared audio/corpse limits preserved under simultaneous falls");
        }
        static void Reset()
        {
            var s=Arena();var g=Place(s,FireGhoul.MeleeVariant.Standard);g.ReceiveShove(Vector3.right*7.5f,.65f);g.ReceiveShove(Vector3.right*7.5f,.65f);
            Step(s,g,.3f);g.ResetEnemy();
            Check(!g.IsKnockedDown&&!g.Destabilized&&g.WaterBalance==0&&g.KnockdownCount==0,"pooled reset clears fall, follow-up, balance and protection");
            Check(Vector3.Dot(g.model.up,Vector3.up)>.99f&&g.GetComponent<CharacterController>().enabled,"reset restores normal pose/collision");
            g.BeginArrival(g.transform.position+Vector3.up*12,g.transform.position+Vector3.up*8,g.transform.position,1);
            for(int i=0;i<65;i++)Step(s,g,Dt);
            Check(!g.Arriving&&g.IsRecoveringFromFall&&!g.IsKnockedDown,"cliff collapse/recovery remains separate and operational");
        }
    }
}
