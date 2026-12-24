using UnityEngine;
namespace Aquarius.Prototype
{
    // Observes the approved gameplay system. Never creates, moves or consumes water/ice.
    [DefaultExecutionOrder(350)]
    public sealed class WaterbendingEducation : MonoBehaviour
    {
        public enum Lesson { Draw, Sculpt, Distance, Freeze, StandOnIce, Melt, Reclaim, TemporaryIce, FreePractice, MomentumPractice }
        public CavernRescueOnboarding story;
        public FirstPersonMotor player;
        public StreamManipulator bending;
        public WaterSpiritCompanion companion;
        public Transform sourceAttention,practiceAttention,continuationAttention;
        [Header("Meaningful discoveries")]
        [Min(.1f)] public float manipulationExperienceTime=2.5f;
        [Min(.05f)] public float waterTravelRequired=.5f;
        [Min(.05f)] public float bodyTravelRequired=.35f;
        [Min(1)] public float lookChangeRequired=12;
        [Min(.05f)] public float depthChangeRequired=.5f;
        [Min(.05f)] public float iceSupportTime=.2f;
        [Header("Quiet non-blocking guidance")]
        [HideInInspector] public float spokenHintDuration=8; // Legacy serialized tuning; duplicate spoken instructions removed.
        [HideInInspector] public float reminderInterval=24;
        [Min(1)] public float temporaryExplanationTime=4.5f;
        [Range(18,32)] public int fontSize=24;
        public bool showHints=true;
        [Range(3,10)]public float prominentInstructionDuration=7;
        [Range(24,44)]public int prominentKeySize=30;
        [Header("Safe momentum practice — observation, never a hit quota")]
        public WaterResponsiveProp[] practiceProps;
        [Min(2)] public float momentumPracticeDuration=7;
        public bool MomentumIntroduced {get;private set;}
        float momentumAge;
        public Lesson CurrentLesson {get;private set;}
        public bool Acquired {get;private set;}
        public bool Sculpted {get;private set;}
        public bool DistanceAdjusted {get;private set;}
        public float ExtendedDistance {get;private set;}
        public float RetractedDistance {get;private set;}
        float closestHeldDistance,farthestHeldDistance;
        public bool Constructed {get;private set;}
        public bool Supported {get;private set;}
        public bool ManuallyMelted {get;private set;}
        public bool Reclaimed {get;private set;}
        public bool TemporaryIceIntroduced {get;private set;}
        public bool Completed {get;private set;}
        public bool WaterbendingAvailable=>!isActiveAndEnabled||story==null||!story.isActiveAndEnabled||story.PowersShared;
        public bool OwnsPresentation=>isActiveAndEnabled&&story!=null&&story.OrdinaryWaterIntroduced;
        public string CurrentHint {get;private set;}
        int resetVersion,acquisitionStart,freezeStart,meltStart,reclaimStart,recoveredStart;
        float heldTime,supportTime,lessonAge,temporaryAge;
        Vector3 firstWater,firstPlayer;
        Quaternion firstLook;
        bool initialized,hadHeld,hasWaterOrigin,meaningfulSculpt;
        string lastFeedback;float feedbackAge;
        readonly AdventureDialoguePresentation presentation=new AdventureDialoguePresentation();
        public bool Initialize()
        {
            if(initialized)return true;
            if(story==null||player==null||bending==null||bending.water==null)return false;
            initialized=true;ResetLessons();return true;
        }
        void Awake(){Initialize();}
        void LateUpdate(){Evaluate(Time.deltaTime);}
        public void ResetLessons()
        {
            if(!initialized)return;
            resetVersion=player.ResetVersion;acquisitionStart=bending.AcquisitionCount;freezeStart=bending.FreezeCount;meltStart=bending.MeltCount;
            reclaimStart=bending.water.ReclaimedAcquisitionCount;recoveredStart=bending.water.ManualMeltRecoveredTotal;
            Acquired=Sculpted=DistanceAdjusted=Constructed=Supported=ManuallyMelted=Reclaimed=TemporaryIceIntroduced=Completed=MomentumIntroduced=false;momentumAge=0;
            heldTime=supportTime=lessonAge=temporaryAge=0;ExtendedDistance=RetractedDistance=0;hadHeld=hasWaterOrigin=meaningfulSculpt=false;CurrentLesson=Lesson.Draw;CurrentHint=null;lastFeedback=null;feedbackAge=0;
            if(companion!=null)companion.ClearFocus();
        }
        public void CompleteForTutorialSkip(){Initialize();ResetLessons();Acquired=Sculpted=DistanceAdjusted=Constructed=Supported=ManuallyMelted=Reclaimed=TemporaryIceIntroduced=Completed=MomentumIntroduced=true;CurrentLesson=Lesson.FreePractice;CurrentHint=null;}
        public void Evaluate(float dt)
        {
            if(!Initialize()||dt<=0)return;
            if(resetVersion!=player.ResetVersion)ResetLessons();
            if(story.FullTutorialSkipped){CurrentHint=null;return;}
            if(!story.PowersShared||!story.isActiveAndEnabled){CurrentHint=null;return;}
            var water=bending.water;lessonAge+=dt;feedbackAge+=dt;
            if(lastFeedback!=water.FreezeMessage){lastFeedback=water.FreezeMessage;feedbackAge=0;}
            bool held=water.IsHeld&&water.SelectedCount>0;
            if(held)
            {
                Acquired|=bending.AcquisitionCount>acquisitionStart;
                if(water.TryGetControlledWaterOrigin(water.SelectedCount,out var center))
                {
                    if(!hasWaterOrigin){firstWater=center;firstPlayer=player.transform.position;firstLook=bending.view.transform.rotation;hasWaterOrigin=true;}
                    heldTime+=dt;
                    bool intentional=Vector3.Distance(firstPlayer,player.transform.position)>=bodyTravelRequired||Quaternion.Angle(firstLook,bending.view.transform.rotation)>=lookChangeRequired||(story.look.CameraLocked&&bending.PointerGestureStrength>.01f);
                    // Remember an early swipe even if the player settles back before the experience window ends.
                    meaningfulSculpt|=intentional&&Vector3.Distance(firstWater,center)>=waterTravelRequired;
                    Sculpted|=heldTime>=manipulationExperienceTime&&meaningfulSculpt;
                }
                float distance=bending.CurrentHoldDistance;
                if(!hadHeld)closestHeldDistance=farthestHeldDistance=distance;
                ExtendedDistance=Mathf.Max(ExtendedDistance,distance-closestHeldDistance);RetractedDistance=Mathf.Max(RetractedDistance,farthestHeldDistance-distance);
                closestHeldDistance=Mathf.Min(closestHeldDistance,distance);farthestHeldDistance=Mathf.Max(farthestHeldDistance,distance);
                float range=Mathf.Max(0,bending.maximumManipulationDistance-bending.minimumManipulationDistance);
                float needed=Mathf.Min(depthChangeRequired,range*.8f);
                DistanceAdjusted|=range<.02f||(ExtendedDistance>=needed&&RetractedDistance>=needed);
                Reclaimed|=water.ReclaimedAcquisitionCount>reclaimStart;
            }
            if(Acquired&&Sculpted&&!MomentumIntroduced){
                momentumAge+=dt;bool observed=false;if(practiceProps!=null)foreach(var prop in practiceProps)if(prop!=null&&prop.ImpactCount>0){observed=true;break;}
                MomentumIntroduced=(observed&&momentumAge>=3)||momentumAge>=momentumPracticeDuration;
            }
            hadHeld=held;
            if(bending.FreezeCount>freezeStart)
                foreach(var ice in water.FrozenStructures)if(ice!=null&&ice.IsSolid&&ice.Owner==water){Constructed=true;break;}
            if(player.GroundIce!=null&&player.GroundIce.Owner==water&&player.GroundIce.IsSolid&&!player.IsClimbing)
            {supportTime+=dt;if(supportTime>=iceSupportTime)Supported=true;}else supportTime=0;
            bool firstMelt=!ManuallyMelted&&bending.MeltCount>meltStart&&water.ManualMeltRecoveredTotal>recoveredStart;
            ManuallyMelted|=firstMelt;
            if(firstMelt){temporaryAge=0;TemporaryIceIntroduced=true;story.ShowCompanionRemark("Don't forget that your ice will melt over time.",temporaryExplanationTime);}

            Lesson next=firstMelt?Lesson.TemporaryIce:!Acquired?Lesson.Draw:!Sculpted?Lesson.Sculpt:!MomentumIntroduced?Lesson.MomentumPractice:!DistanceAdjusted?Lesson.Distance:!Constructed?Lesson.Freeze:!Supported?Lesson.StandOnIce:!ManuallyMelted?Lesson.Melt:Lesson.TemporaryIce;
            if(next==Lesson.TemporaryIce)
            {
                TemporaryIceIntroduced=true;temporaryAge+=dt;
                if(temporaryAge>=temporaryExplanationTime){Completed=true;next=Lesson.FreePractice;}
            }
            if(next!=CurrentLesson)
            {
                CurrentLesson=next;lessonAge=0;
                if(companion!=null)companion.FocusOn(next==Lesson.Draw?sourceAttention:next==Lesson.FreePractice?continuationAttention:practiceAttention);
            }
            else if(CurrentLesson==Lesson.Draw&&companion!=null)companion.FocusOn(sourceAttention);
            string action=ActionText();
            if(action!=CurrentHint)CurrentHint=action;
        }
        string ActionText()
        {
            switch(CurrentLesson)
            {
                case Lesson.Draw:return bending.water.BudgetFull&&!bending.water.IsHeld?("Water limit reached. Aim at ice and press "+bending.FreezeControl+"."):(bending.TargetControlActive?"Hold RMB over water to grasp and guide it. Release to let go.":"Hold RMB over water to draw and guide it.");
                case Lesson.Sculpt:return bending.water.IsHeld?"Guide water with your mouse and movement.":(bending.TargetControlActive?"Hold RMB over water.":"Hold RMB over water.");
                case Lesson.MomentumPractice:return "Sweep water into the loose objects. Faster gestures hit harder.";
                case Lesson.Distance:return "Scroll to extend your water, then bring it closer.";
                case Lesson.Freeze:return ("You can freeze it with "+bending.FreezeControl+".");
                case Lesson.StandOnIce:return null;
                case Lesson.Melt:return bending.water.FrozenCount==0?"Draw and freeze a small shape.":("Aim at ice and press "+bending.FreezeControl+" to melt it.");
                case Lesson.TemporaryIce:return "Don't forget that your ice will melt over time.";
                default:return null;
            }
        }
        void OnGUI()
        {
            string shown=feedbackAge<4&&!string.IsNullOrEmpty(lastFeedback)?lastFeedback:CurrentHint;
            if(!showHints||!OwnsPresentation||story.ControlsLocked||string.IsNullOrEmpty(shown))return;
            if(story.tutorial!=null&&story.tutorial.traversal!=null&&story.tutorial.traversal.IndependenceHintActive)return;
            // Mechanical cards and their completion animation have one owner. Keep genuine
            // simulation feedback and the temporary-ice narrative separate from learned controls.
            if(player.GetComponent<MechanicCues>()!=null&&shown==CurrentHint&&CurrentLesson!=Lesson.TemporaryIce&&!shown.Contains("limit"))return;
            if(lessonAge<prominentInstructionDuration&&CurrentLesson!=Lesson.TemporaryIce&&CurrentLesson!=Lesson.FreePractice&&shown==CurrentHint){
                string key=CurrentLesson==Lesson.Draw?bending.DrawControl:CurrentLesson==Lesson.Distance?"SCROLL":CurrentLesson==Lesson.Freeze||CurrentLesson==Lesson.Melt?bending.FreezeControl:CurrentLesson==Lesson.StandOnIce?"WASD / SPACE":"MOUSE";
                string action=CurrentLesson==Lesson.Draw?"Draw and guide water.":CurrentLesson==Lesson.Sculpt?"Move to stretch and curve your water.":CurrentLesson==Lesson.Distance?"Push water farther away, then bring it closer.":CurrentLesson==Lesson.Freeze?"Freeze your water.":CurrentLesson==Lesson.Melt?"Aim at ice to melt it.":"Walk or jump onto your ice.";
                MechanicCard.Draw(key,action,lessonAge,prominentKeySize);return;
            }
            int previous=GUI.depth;GUI.depth=-90;presentation.Draw(shown,false,fontSize);GUI.depth=previous;
        }
        void OnDisable(){if(companion!=null)companion.ClearFocus();}
    }
}
