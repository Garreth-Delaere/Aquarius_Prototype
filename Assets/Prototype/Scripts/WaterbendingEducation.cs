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
        [Min(1)] public float spokenHintDuration=8;
        [Min(5)] public float reminderInterval=24;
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
        bool initialized,hadHeld,hasWaterOrigin,observedNaturalMelt,meaningfulSculpt;
        string lastFeedback,lastSpeech,lastAction;float feedbackAge;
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
            heldTime=supportTime=effectiveDepth=lessonAge=temporaryAge=0;hadHeld=hasWaterOrigin=observedNaturalMelt=meaningfulSculpt=false;CurrentLesson=Lesson.Draw;CurrentHint=null;lastSpeech=lastAction=null;lastFeedback=null;feedbackAge=0;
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
            ManuallyMelted|=bending.MeltCount>meltStart&&water.ManualMeltRecoveredTotal>recoveredStart;
            foreach(var ice in water.FrozenStructures)if(ice!=null&&ice.UsesGradualMelting&&ice.MeltProgress>.01f)observedNaturalMelt=true;
            Lesson next=!Acquired?Lesson.Draw:!Sculpted?Lesson.Sculpt:!DistanceAdjusted?Lesson.Distance:!Constructed?Lesson.Freeze:!Supported?Lesson.StandOnIce:!ManuallyMelted?Lesson.Melt:!Reclaimed?Lesson.Reclaim:Lesson.TemporaryIce;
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
            if(Completed&&lessonAge>=8){CurrentHint=null;return;}
            string action=ActionText();
            bool speak=lessonAge<spokenHintDuration||(lessonAge%reminderInterval)<4;
            string speech=speak?SpiritText():null;
            if(CurrentHint==null||speech!=lastSpeech||action!=lastAction)
            {lastSpeech=speech;lastAction=action;CurrentHint=(speak?"Water Spirit: "+speech+"\n\n":"")+action;}
        }
        string ActionText()
        {
            switch(CurrentLesson)
            {
                case Lesson.Draw:return bending.water.BudgetFull&&!bending.water.IsHeld?"Pick up loose water with RMB, or reclaim an earlier ice structure.":"Hold RMB towards ordinary water to draw and guide it.";
                case Lesson.Sculpt:return bending.water.IsHeld?"Guide with mouse and movement. Try slow turns and quicker gestures.":"Hold RMB to gather water again, then guide it around you.";
                case Lesson.Distance:return "While guiding water, scroll to bring it closer or push it farther away.";
                case Lesson.Freeze:return "Hold LMB: freeze from tail to tip. Release to pause; guide the remaining liquid.";
                case Lesson.StandOnIce:return bending.water.FrozenCount==0?"That ice has melted. Draw and freeze another low shape on clear ground.":"Step or jump onto your ice. A low shape on the clear ground is enough.";
                case Lesson.Melt:return bending.water.FrozenCount==0?"Make another small ice shape, then aim at its blue outline and press F.":"Step onto safe ground, aim at outlined ice and press F to melt it.";
                case Lesson.Reclaim:return "Hold RMB towards the loose melted water to gather it again. If it returned to a basin, try melting a shape on clear ground.";
                case Lesson.TemporaryIce:return "Your ice gradually melts. Keep moving, or reclaim and reshape your path.";
                default:return lessonAge<8?"Experiment freely. The cavern continues beyond the practice area.":null;
            }
        }
        string SpiritText()
        {
            switch(CurrentLesson)
            {
                case Lesson.Draw:return "Draw the water towards you.";
                case Lesson.Sculpt:return "Let the water follow your movements.";
                case Lesson.Distance:return "Bring it closer, or push it away.";
                case Lesson.Freeze:return "Make that shape stay. Try freezing it.";
                case Lesson.StandOnIce:return "Your ice can carry you.";
                case Lesson.Melt:return "Return it to water when you need it.";
                case Lesson.Reclaim:return "Gather it, and shape it again.";
                case Lesson.TemporaryIce:return observedNaturalMelt?"See how the ice changes? It won't last forever. Keep moving, or reshape your path.":"Remember, your ice won't last forever. Keep moving, or reshape your path when necessary.";
                default:return "You've discovered what water can do. Find your own way forward.";
            }
        }
        void OnGUI()
        {
            string shown=feedbackAge<4&&!string.IsNullOrEmpty(lastFeedback)?lastFeedback:CurrentHint;
            if(!showHints||!OwnsPresentation||story.ControlsLocked||string.IsNullOrEmpty(shown))return;
            int previous=GUI.depth;GUI.depth=-90;presentation.Draw(shown,false,fontSize);GUI.depth=previous;
        }
        void OnDisable(){if(companion!=null)companion.ClearFocus();}
    }
}
