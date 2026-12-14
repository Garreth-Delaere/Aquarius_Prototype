using UnityEngine;
namespace Aquarius.Prototype
{
    [DefaultExecutionOrder(250)]
    public sealed class WaterbendingTraversal : MonoBehaviour
    {
        public FirstPersonMotor player;
        public CavernRescueOnboarding story;
        public WaterbendingEducation education;
        public Transform space;
        public GuidedTraversalChamber guidedChamber;
        public Transform[] companionPoints;
        public Bounds startArea = new Bounds(new Vector3(10,1,.5f),new Vector3(8,8,14));
        public bool requireRevealArea=false;
        public Bounds revealArea = new Bounds(new Vector3(0,4,10.5f),new Vector3(4.5f,4,5));
        [HideInInspector] public float firstHintDelay=15,secondHintDelay=28,ascentHintDelay=20;
        [Range(3,8)] public float independenceHintDuration=5;
        [Range(1,4)] public float firstInvitationInset=2.5f;
        [Range(18,32)] public int fontSize=24;
        public bool FirstCrossing { get; private set; }
        public bool SecondCrossing { get; private set; }
        public bool Ascended { get; private set; }
        public bool ExitReached { get; private set; }
        public bool ValleyObjectiveIntroduced { get; private set; }
        public bool InvitedIndependentCrossing { get; private set; }
        public bool IndependenceHintActive => invitationRemaining>0;
        public string CurrentHint { get; private set; }
        int resetVersion=-1,stage=-1;
        float revealAge,invitationRemaining,fountainCheckClock;
        bool fountainSeen;
        readonly AdventureDialoguePresentation presentation=new AdventureDialoguePresentation();
        public void CompleteForTutorialSkip(){resetVersion=player.ResetVersion;FirstCrossing=SecondCrossing=Ascended=ExitReached=ValleyObjectiveIntroduced=InvitedIndependentCrossing=true;stage=4;revealAge=8;invitationRemaining=0;CurrentHint=null;guidedChamber?.CompleteForTutorialSkip();}
        void LateUpdate(){Evaluate(Time.deltaTime,Application.isFocused&&Cursor.lockState==CursorLockMode.Locked);}
        public void Evaluate(float dt,bool presentationAvailable=true)
        {
            if(player==null||story==null||space==null||dt<=0)return;
            var companion=story.companion;
            if(resetVersion!=player.ResetVersion)
            {
                resetVersion=player.ResetVersion;
                FirstCrossing=SecondCrossing=Ascended=ExitReached=ValleyObjectiveIntroduced=InvitedIndependentCrossing=false;
                stage=-1;revealAge=invitationRemaining=fountainCheckClock=0;fountainSeen=false;CurrentHint=null;
                if(companion!=null){companion.CancelLead();companion.ClearFocus();companion.FacingTarget=null;}
            }
            CurrentHint=null;
            if(story.fountainChapter!=null&&story.fountainChapter.OwnsPresentation)return;
            if(!story.PowersShared)return;
            var at=space.InverseTransformPoint(player.transform.position);
            if(presentationAvailable&&!story.ControlsLocked)invitationRemaining=Mathf.Max(0,invitationRemaining-dt);
            // Preserve spatial evidence: alternate ice shapes, lanes and elevations are valid.
            if(at.x>=21&&at.x<=33&&at.z>=-6.5f&&at.z<=20.5f&&at.y>=.15f)FirstCrossing=true;
            if(FirstCrossing&&at.z>=13&&at.z<=20.5f&&at.x>=20.5f&&at.x<=33&&at.y>=.65f)SecondCrossing=true;
            if(SecondCrossing&&((at.x>=11.5f&&at.x<=18.5f&&at.z>=13.5f&&at.z<=20&&at.y>=3.4f)||(revealArea.Contains(at)&&at.y>=2.6f)))Ascended=true;
            if(Ascended&&(guidedChamber==null||guidedChamber.Completed)&&(requireRevealArea?revealArea.Contains(at):((revealArea.Contains(at)&&at.y>=2.6f)||(at.z>8&&at.x<2.5f)||(at.z>21&&at.z<70))))
                {ExitReached=true;ValleyObjectiveIntroduced=true;}
            int next=ExitReached?4:Ascended?3:SecondCrossing?2:FirstCrossing?1:0;
            if(next!=stage)
            {
                stage=next;
                if(companion!=null)
                {
                    companion.CancelLead();
                    if(stage>=3&&(guidedChamber==null||guidedChamber.Completed)&&companionPoints!=null&&companionPoints.Length>4)companion.FocusOn(companionPoints[4]);
                }
            }
            if(companion!=null&&companion.IsActive&&story.OrdinaryWaterIntroduced&&stage<3&&
                companionPoints!=null&&companionPoints.Length>stage+1)
            {
                bool onBank=stage==0?startArea.Contains(at)&&at.y>=-.1f:
                    stage==1?at.x>=21&&at.x<=33&&at.y>=.15f:at.x>=20.5f&&at.x<=33&&at.y>=.65f;
                if(onBank)
                {
                    if(stage==1&&!InvitedIndependentCrossing&&presentationAvailable&&!story.ControlsLocked)
                    {InvitedIndependentCrossing=true;invitationRemaining=independenceHintDuration;}
                    // The first bank is approached directly. After landing there, the line accompanies
                    // departure towards the next gap; no staged staring/waiting period.
                    if(stage!=1||InvitedIndependentCrossing)
                        companion.LeadTo(companionPoints[stage+1],companionPoints[stage]);
                }
                else if(at.y<-.3f)
                {
                    // A fall uses the approved nearby follow/recovery system; retrying the bank
                    // reissues the same destination without repeating the invitation.
                    companion.CancelLead();companion.ClearFocus();
                }
            }
            if(ExitReached)
            {
                invitationRemaining=0;
                // Wait for the actual destination to be in view, rather than spending the line
                // while the player is still behind cave walls. No forced camera rotation.
                if(!fountainSeen&&!story.FullTutorialSkipped&&presentationAvailable&&!story.ControlsLocked){
                    fountainCheckClock-=dt;
                    if(fountainCheckClock<=0){fountainCheckClock=.25f;if(FountainInView()){fountainSeen=true;revealAge=0;}}
                }
                if(fountainSeen){
                    if(presentationAvailable&&!story.ControlsLocked)revealAge+=dt;
                    if(companion!=null){companion.FacingTarget=revealAge<7?story.fountainGoal:null;if(revealAge>=7)companion.ClearFocus();}
                    if(revealAge<7)CurrentHint="Water Spirit: There it is! We need to get to that glowing fountain!";
                }
                return;
            }
            if(IndependenceHintActive)CurrentHint="Water Spirit: I'll wait for you on the other side.";
            // Destination placement replaces repeated solution hints; contextual controls remain
            // owned by WaterbendingEducation. No water is generated or shaped here.
        }
        bool FountainInView()
        {
            var camera=story.bending.view;if(camera==null||story.fountainGoal==null)return false;
            var target=story.fountainGoal.position+Vector3.up*3;
            var p=camera.WorldToViewportPoint(target);
            return p.z>0&&p.x>.05f&&p.x<.95f&&p.y>.05f&&p.y<.95f&&
                !Physics.Linecast(camera.transform.position,target,~0,QueryTriggerInteraction.Ignore);
        }
        void OnGUI()
        {
            if(story==null||story.ControlsLocked||!string.IsNullOrEmpty(story.CurrentSubtitle)||string.IsNullOrEmpty(CurrentHint)||
                (!IndependenceHintActive&&!(fountainSeen&&revealAge<7)&&!string.IsNullOrEmpty(story.bending.water.FreezeMessage)))return;
            int old=GUI.depth;GUI.depth=-89;presentation.Draw(CurrentHint,false,fontSize);GUI.depth=old;
        }
    }
}
