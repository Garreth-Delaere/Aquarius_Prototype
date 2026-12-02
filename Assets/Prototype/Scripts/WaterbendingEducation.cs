using UnityEngine;
namespace Aquarius.Prototype
{
    // Observes the approved gameplay system. Never creates, moves or consumes water/ice.
    [DefaultExecutionOrder(350)]
    public sealed class WaterbendingEducation : MonoBehaviour
    {
        public enum Lesson { Draw, Sculpt, Distance, Freeze, StandOnIce, Melt, Reclaim, TemporaryIce, FreePractice }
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
        public Lesson CurrentLesson {get;private set;}
        public bool Acquired {get;private set;}
        public bool Sculpted {get;private set;}
        public bool DistanceAdjusted {get;private set;}
        public bool Constructed {get;private set;}
        public bool Supported {get;private set;}
        public bool ManuallyMelted {get;private set;}
        public bool Reclaimed {get;private set;}
        public bool TemporaryIceIntroduced {get;private set;}
        public bool Completed {get;private set;}
        public bool WaterbendingAvailable=>!isActiveAndEnabled||story==null||!story.isActiveAndEnabled||story.PowersShared;
        public bool OwnsPresentation=>isActiveAndEnabled&&story!=null&&story.OrdinaryWaterIntroduced;
        public string CurrentHint {get;private set;}
        int resetVersion,acquisitionStart,freezeStart,meltStart,scrollObserved,reclaimStart,recoveredStart;
        float heldTime,supportTime,effectiveDepth,previousDistance,lessonAge,temporaryAge;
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
            scrollObserved=bending.ScrollCount;reclaimStart=bending.water.ReclaimedAcquisitionCount;recoveredStart=bending.water.ManualMeltRecoveredTotal;
            Acquired=Sculpted=DistanceAdjusted=Constructed=Supported=ManuallyMelted=Reclaimed=TemporaryIceIntroduced=Completed=false;
            heldTime=supportTime=effectiveDepth=lessonAge=temporaryAge=0;hadHeld=hasWaterOrigin=meaningfulSculpt=false;CurrentLesson=Lesson.Draw;CurrentHint=null;lastFeedback=null;feedbackAge=0;
            if(companion!=null)companion.ClearFocus();
        }
        public void Evaluate(float dt)
        {
            if(!Initialize()||dt<=0)return;
            if(resetVersion!=player.ResetVersion)ResetLessons();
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
                    bool intentional=Vector3.Distance(firstPlayer,player.transform.position)>=bodyTravelRequired||Quaternion.Angle(firstLook,bending.view.transform.rotation)>=lookChangeRequired;
                    // Remember an early swipe even if the player settles back before the experience window ends.
                    meaningfulSculpt|=intentional&&Vector3.Distance(firstWater,center)>=waterTravelRequired;
                    Sculpted|=heldTime>=manipulationExperienceTime&&meaningfulSculpt;
                }
                if(hadHeld&&bending.ScrollCount>scrollObserved)effectiveDepth+=Mathf.Abs(bending.CurrentHoldDistance-previousDistance);
                DistanceAdjusted|=effectiveDepth>=depthChangeRequired;
                Reclaimed|=water.ReclaimedAcquisitionCount>reclaimStart;
            }
            previousDistance=bending.CurrentHoldDistance;scrollObserved=bending.ScrollCount;hadHeld=held;
            if(bending.FreezeCount>freezeStart)
                foreach(var ice in water.FrozenStructures)if(ice!=null&&ice.IsSolid&&ice.Owner==water){Constructed=true;break;}
            if(player.GroundIce!=null&&player.GroundIce.Owner==water&&player.GroundIce.IsSolid&&!player.IsClimbing)
            {supportTime+=dt;if(supportTime>=iceSupportTime)Supported=true;}else supportTime=0;
            bool firstMelt=!ManuallyMelted&&bending.MeltCount>meltStart&&water.ManualMeltRecoveredTotal>recoveredStart;
            ManuallyMelted|=firstMelt;
            if(firstMelt){temporaryAge=0;TemporaryIceIntroduced=true;story.ShowCompanionRemark("The ice will also melt slowly over time.",temporaryExplanationTime);}

            Lesson next=firstMelt?Lesson.TemporaryIce:!Acquired?Lesson.Draw:!Sculpted?Lesson.Sculpt:!DistanceAdjusted?Lesson.Distance:!Constructed?Lesson.Freeze:!Supported?Lesson.StandOnIce:!ManuallyMelted?Lesson.Melt:Lesson.TemporaryIce;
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
                case Lesson.Draw:return bending.water.BudgetFull&&!bending.water.IsHeld?"Water limit reached. Aim at ice and click LMB.":"Hold RMB over water to draw and guide it.";
                case Lesson.Sculpt:return bending.water.IsHeld?"Guide water with your mouse and movement.":"Hold RMB over water.";
                case Lesson.Distance:return "Scroll to bring water closer or push it away.";
                case Lesson.Freeze:return "You can freeze it with LMB.";
                case Lesson.StandOnIce:return bending.water.FrozenCount==0?"Draw and freeze another shape.":"Step or jump onto your ice.";
                case Lesson.Melt:return bending.water.FrozenCount==0?"Draw and freeze a small shape.":"Aim at ice and click LMB to melt it.";
                case Lesson.TemporaryIce:return "The ice will also melt slowly over time.";
                default:return null;
            }
        }
        void OnGUI()
        {
            string shown=feedbackAge<4&&!string.IsNullOrEmpty(lastFeedback)?lastFeedback:CurrentHint;
            if(!showHints||!OwnsPresentation||story.ControlsLocked||string.IsNullOrEmpty(shown))return;
            if(story.tutorial!=null&&story.tutorial.traversal!=null&&story.tutorial.traversal.IndependenceHintActive)return;
            int previous=GUI.depth;GUI.depth=-90;presentation.Draw(shown,false,fontSize);GUI.depth=previous;
        }
        void OnDisable(){if(companion!=null)companion.ClearFocus();}
    }
}
