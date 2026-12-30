using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype
{
    // Valley-only, deliberately specific opening/rescue. No quest engine, inventory or companion AI.
    [DefaultExecutionOrder(-1000)]
    public sealed class CavernRescueOnboarding : MonoBehaviour
    {
        public enum RescuePhase { Awakening, SeekingSpirit, CarryingSpirit, Rejuvenating, Rescued }
        public enum Conversation { None, SharedPurpose, OrdinaryWater, GuidedTraversal }
        [Header("Stage B - Valley only")]
        public bool stageBEnabled;
        public WaterSpiritCompanion companion;
        public WaterbendingEducation education;
        public WaterSource ordinaryWaterSource;
        public Transform fountainGoal;
        public SpiritFountainChapter fountainChapter;
        public Bounds ordinaryWaterArea=new Bounds(new Vector3(0,1,0),new Vector3(14,7,10));
        public Conversation CurrentConversation { get; private set; }
        public int ConversationLineIndex { get; private set; }
        public bool PlayerOfferedHelp { get; private set; }
        public bool SharedPurposeEstablished { get; private set; }
        public bool OrdinaryWaterArrived { get; private set; }
        public bool OrdinaryWaterIntroduced { get; private set; }
        public bool CompanionActivated=>companion!=null&&companion.IsActive;
        public string ObjectiveText=>fountainChapter!=null&&fountainChapter.OwnsPresentation?(fountainChapter.NameRevealed?"Umi has reached the Spirit Fountain.":"Speak to the water spirit"):Phase==RescuePhase.SeekingSpirit&&!SpiritDiscovered?"Find whoever is calling for help":SharedPurposeEstablished?"Help the water spirit reach the Spirit Fountain.":null;
        public int ConversationLineCount=>CurrentConversation==Conversation.SharedPurpose?PurposeLines.Length:CurrentConversation==Conversation.OrdinaryWater?WaterLines.Length:CurrentConversation==Conversation.GuidedTraversal?1:0;
        public SpiritPowerSharing powerSharing;
        public bool PowersShared {get;private set;}
        [Header("Repeat-playtest introduction skips")]
        [Min(.5f)] public float dialogueSkipHoldTime=1;
        [Header("Full tutorial skip")]
        [Min(.25f)] public float tutorialSkipHoldTime=1;
        public Transform tutorialSkipExit;
        public bool FullTutorialSkipped {get;private set;}
        public float TutorialSkipProgress=>Mathf.Clamp01(tutorialSkipClock/Mathf.Max(.25f,tutorialSkipHoldTime));
        float tutorialSkipClock;bool tutorialSkipArmed=true;
        public bool CanSkipTutorial {get{if(combatSurvival!=null&&combatSurvival.IsDead)return false;if(!isActiveAndEnabled||FullTutorialSkipped||tutorialSkipExit==null||tutorial==null||tutorial.tutorialSpace==null)return false;var p=tutorial.tutorialSpace.InverseTransformPoint(player.transform.position);return p.z>=-90&&p.z<=56&&Mathf.Abs(p.x)<45&&p.y<35;}}

        public Transform introductionWaitingPoint;
        public int IntroductionSkipCount {get;private set;}
        public bool IntroductionInProgress=>stageBEnabled&&IntroductionSkipCount==0&&!OrdinaryWaterIntroduced&&CurrentConversation!=Conversation.OrdinaryWater&&
            (Phase==RescuePhase.CarryingSpirit||Phase==RescuePhase.Rejuvenating||Phase==RescuePhase.Rescued||
             (Phase==RescuePhase.SeekingSpirit&&SpiritDiscovered));
        float dialogueHoldClock;bool holdSkipConsumed,spaceHoldArmed;
        const int ResponseBeat = 3;
        public bool AwaitingAcceptance=>false; // Response menu archived: concise rescue leads directly into the approved transfer.
        public bool SpiritIdentityKnown {get;private set;}
        public string PresentedSubtitle=>fountainChapter!=null&&fountainChapter.NameRevealed&&CurrentSubtitle!=null?CurrentSubtitle.Replace("Water Spirit:","Umi:"):!SpiritIdentityKnown&&CurrentSubtitle!=null?CurrentSubtitle.Replace("Water Spirit:","...:"):CurrentSubtitle;
        public int SelectedResponseIndex { get; private set; }
        public int ChosenResponseIndex { get; private set; } = -1;
        static readonly string[] responseOptions = {
            "Yes, of course!",
            "I'm not sure... Who are you and what do you need?"
        };
        public static IReadOnlyList<string> ResponseOptions => responseOptions;
        bool choiceConfirmHeld = true;
        bool sharingPending;float sharingClock;
        static readonly string[] PurposeLines={
            "Water Spirit: Thank you... I feel a little stronger.",
            "Water Spirit: But the damage I've suffered is too great. This little puddle won't be enough to heal me completely.",
            "Water Spirit: Could you help me?",
            "Water Spirit: I'm a water spirit. I need to reach the Spirit Fountain, atop one of the summits in the valley.",
            "Water Spirit: I was being chased by a... Well, I'll tell you about that later.",
            "Water Spirit: We need to get to the fountain as soon as possible.",
            "Water Spirit: Take a little of my power."
        };
        static readonly string[] WaterLines={
            "Water Spirit: With a bit of my power, you can guide water."
        };
        public FirstPersonMotor player;
        public StreamManipulator bending;
        public FirstPersonLook look;
        public FirstPersonHeadBob cameraOwner;
        public EnvironmentalOnboarding tutorial;
        public Transform spirit,spiritHome,pondRestPoint;
        public WaterGourdPickup gourdPickup;
        public Renderer[] spiritSurfaces;
        public Transform[] eyes;
        public AudioClip shortCry,longCry,recoverySound,cavernAmbience;
        [Header("Opening")]
        public bool playOpening=true,replayOpeningOnReset=false;
        [HideInInspector] public bool combatPractice;
        [Tooltip("Legacy timed-opening value retained for serialized compatibility; dialogue now waits for Space.")]
        [HideInInspector] public float openingDuration=10.5f;
        [Min(.1f)] public float openingFadeDuration=1.2f;
        [Min(.1f)] public float gettingUpDuration=.85f;
        [Range(0,1)] public float awakeningCameraDrop=.75f;
        [Header("Rescue interaction")]
        public Key interactionKey=Key.E;
        [Min(.5f)] public float pickupDistance=2f;
        [Min(1)] public float discoveryDistance=3.5f;
        [Min(.3f)] public float pondPlacementDistance=1.4f;
        [Tooltip("Additional vertical reach beyond the player's capsule, for elevated pools.")]
        [Range(.1f,1f)] public float pondPlacementVerticalReach = .5f;
        [Min(.1f)] public float carryResponse=14;
        public Vector3 carryOffset=new Vector3(.42f,-.42f,.85f);
        [Min(.2f)] public float placementDuration=.45f,rejuvenationDuration=2;
        [Header("Placeholder presentation")]
        public Color weakenedColor=new Color(.12f,.29f,.34f),revivedColor=new Color(.12f,.65f,.78f);
        [Range(0,1)] public float cryVolume=.6f,ambienceVolume=.035f;
        [Min(6)] public float cryInterval=14;
        public bool showSubtitles=true,showObjective=true;
        [Range(18,32)] public int subtitleFontSize=24;
        public RescuePhase Phase { get; private set; }
        public bool AwakeningCompleted { get; private set; }
        public bool SpiritDiscovered { get; private set; }
        public bool SpiritPartiallyRejuvenated=>Phase==RescuePhase.Rescued;
        public bool ControlsLocked=>initialized&&isActiveAndEnabled&&(Phase==RescuePhase.Awakening||CurrentConversation!=Conversation.None||(sharingPending&&!PowersShared)||(combatSurvival!=null&&combatSurvival.IsDead)||(fountainChapter!=null&&fountainChapter.BlocksControls));
        public int OpeningLineIndex { get; private set; }
        public bool AwaitingOpeningAcknowledgement=>ControlsLocked&&Phase==RescuePhase.Awakening&&OpeningLineIndex<5;
        public int ScheduledCryCount { get; private set; }
        public int RescueCount { get; private set; }
        public string CurrentSubtitle { get; private set; }
        public string InteractionPrompt { get; private set; }
        public float BlackOpacity { get; private set; }
        CharacterController body;
        AudioSource voice,ambience;MaterialPropertyBlock colors;
        readonly RaycastHit[] hits=new RaycastHit[16];
        float openingClock,recoveryClock,worldClock,cryClock,subtitleClock,successClock;
        int resetVersion;bool initialized,firstCry,secondCry,successSound;
        bool interactionHeld=true;
        public bool InteractionPressConsumed { get; private set; }
        public bool HasInteractionTarget=>isActiveAndEnabled&&!ControlsLocked&&(CanPickUp||CanPlaceAtPond||(fountainChapter!=null&&fountainChapter.HasInteractionTarget)||(gourdPickup!=null&&gourdPickup.CanPickUp));
        public bool BlocksSharedStorageKey=>isActiveAndEnabled&&(ControlsLocked||InteractionPressConsumed||HasInteractionTarget);
        bool continuationHeld=true;float openingFadeClock;
        CombatSurvival combatSurvival;
        bool encounterRemarkProtected;
        public float GetUpDuration=>Mathf.Max(.1f,Mathf.Max(gettingUpDuration,openingFadeDuration));
        Vector3 placeStart,baseScale;Quaternion homeRotation;
        GUIStyle subtitleStyle,promptStyle;
        readonly AdventureDialoguePresentation dialoguePresentation=new AdventureDialoguePresentation();

        void Awake(){Initialize();}
        public bool Initialize()
        {
            if(initialized)return true;
            if(player==null)player=GetComponent<FirstPersonMotor>();
            if(bending==null)bending=GetComponent<StreamManipulator>();
            if(look==null)look=GetComponent<FirstPersonLook>();
            if(cameraOwner==null)cameraOwner=GetComponent<FirstPersonHeadBob>();
            if(combatPractice)
            {
                combatSurvival=GetComponent<CombatSurvival>();
                PowersShared=true;
                Phase=RescuePhase.Rescued;
                initialized=true;
                ApplyPresentation();
                return true;
            }
            if(player==null||bending==null||bending.view==null||cameraOwner==null||look==null||spirit==null||spiritHome==null||pondRestPoint==null)
            {Debug.LogError("Narrative rescue references are incomplete; approved player controls remain available.",this);enabled=false;return false;}
            body=player.GetComponent<CharacterController>();colors=new MaterialPropertyBlock();baseScale=spirit.localScale;homeRotation=spiritHome.rotation;
            voice=NewSource("Spirit - distant cries and recovery",true);voice.minDistance=5;voice.maxDistance=90;voice.rolloffMode=AudioRolloffMode.Linear;
            voice.transform.SetParent(spiritHome,false);voice.transform.position=spiritHome.position;
            ambience=NewSource("Cavern - quiet placeholder ambience",false);ambience.loop=true;ambience.clip=cavernAmbience;ambience.volume=0;
            initialized=true;resetVersion=player.ResetVersion;
            combatSurvival=GetComponent<CombatSurvival>();
            RestartRescue(playOpening);StartAmbience();return true;
        }
        AudioSource NewSource(string name,bool spatial)
        {
            var obj=new GameObject(name);obj.transform.SetParent(transform,false);
            var source=obj.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=spatial?1:0;source.dopplerLevel=0;return source;
        }
        void StartAmbience(){if(ambience!=null&&ambience.clip!=null&&!ambience.isPlaying)ambience.Play();}
        void OnEnable(){if(initialized){StartAmbience();ApplyPresentation();}}
        void Update()
        {
            if(!Initialize()||combatPractice)return;
            bool focused=Application.isFocused;
            bool spaceHeld=Keyboard.current!=null&&Keyboard.current.spaceKey.isPressed;
            ProcessSkipInput(Keyboard.current!=null&&(Keyboard.current.enterKey.isPressed||Keyboard.current.numpadEnterKey.isPressed),focused,Time.unscaledDeltaTime);
            int direction=ReadChoiceDirection(Keyboard.current);
            bool confirmed=ProcessChoiceInput(Mouse.current!=null?Mouse.current.scroll.ReadValue().y:0,
                Mouse.current!=null&&Mouse.current.leftButton.isPressed,direction,
                focused&&Cursor.lockState==CursorLockMode.Locked);
            if(confirmed)continuationHeld=spaceHeld; // One frame cannot confirm and advance again.
            else ProcessDialogueInput(spaceHeld,focused,Time.unscaledDeltaTime);
            Advance(Time.unscaledDeltaTime,focused);
            ProcessInteractionInput(Keyboard.current!=null&&interactionKey!=Key.None&&Keyboard.current[interactionKey].isPressed,
                focused&&Cursor.lockState==CursorLockMode.Locked);
        }
        // The narrative owns a successful environmental press until release, so the same
        // held E cannot also refill/return water or place a just-picked-up spirit.
        public bool ProcessInteractionInput(bool held,bool focused=true)
        {
            if(!Initialize())return false;
            if(!focused){interactionHeld=true;InteractionPressConsumed=held;return false;}
            bool pressed=held&&!interactionHeld;interactionHeld=held;
            if(!held){InteractionPressConsumed=false;return false;}
            if(ControlsLocked){InteractionPressConsumed=true;return false;}
            if(InteractionPressConsumed||!pressed)return false;
            if(!TryInteract())return false;
            InteractionPressConsumed=true;UpdatePrompt();return true;
        }
        static int ReadChoiceDirection(Keyboard keyboard)
        {
            if(keyboard==null)return 0;
            return ((keyboard.downArrowKey.wasPressedThisFrame||keyboard.sKey.wasPressedThisFrame)?1:0)-
                ((keyboard.upArrowKey.wasPressedThisFrame||keyboard.wKey.wasPressedThisFrame)?1:0);
        }
        // Same state path as Update; editor/native verification can supply deterministic time.
        public void Advance(float dt,bool focused=true)
        {
            if(!Initialize()||dt<=0)return;
            if(resetVersion!=player.ResetVersion){resetVersion=player.ResetVersion;RestartRescue(replayOpeningOnReset);}
            if(combatSurvival!=null&&combatSurvival.IsDead){ApplyPresentation();return;}
            worldClock+=dt;
            bool hasCaveFrame=tutorial!=null&&tutorial.tutorialSpace!=null;
            Vector3 local=hasCaveFrame?tutorial.tutorialSpace.InverseTransformPoint(player.transform.position):Vector3.zero;
            bool insideCave=!hasCaveFrame||(Mathf.Abs(local.x)<8&&local.z>-72&&local.z<tutorial.outsideStartZ&&local.y>-1&&local.y<8);
            ambience.volume=Mathf.Lerp(ambience.volume,focused&&insideCave?ambienceVolume:0,1-Mathf.Exp(-dt*6));
            if(focused)
            {
                if(Phase==RescuePhase.Awakening)
                {
                    if(!firstCry){firstCry=true;PlayCry(false);}
                    if(OpeningLineIndex>=5)openingFadeClock+=dt;
                    if(OpeningLineIndex==3&&!secondCry){secondCry=true;PlayCry(true);}
                    CurrentSubtitle=OpeningLine(Mathf.Min(4,OpeningLineIndex));
                    if(OpeningLineIndex>=5)
                    {
                        openingClock+=dt;
                        if(openingClock>=GetUpDuration)SkipOpening();
                    }
                }
                else
                {
                    if(CurrentConversation==Conversation.None){subtitleClock=Mathf.Max(0,subtitleClock-dt);if(subtitleClock==0){CurrentSubtitle=null;encounterRemarkProtected=false;}}
                    else CurrentSubtitle=ConversationText();
                    if(Phase==RescuePhase.SeekingSpirit)
                    {
                        if(!SpiritDiscovered&&CanSee(spirit.position,discoveryDistance,.15f))
                        {SpiritDiscovered=true;voice.Stop();CurrentSubtitle="A small creature lies barely moving.";subtitleClock=3;}
                        cryClock-=dt;
                        if(!SpiritDiscovered&&cryClock<=0){PlayCry(false);CurrentSubtitle="Water Spirit: Heeeelp!";subtitleClock=1.5f;cryClock=Mathf.Max(6,cryInterval);}
                    }
                    if(Phase==RescuePhase.Rejuvenating)
                    {
                        recoveryClock+=dt;
                        if(!successSound&&recoveryClock>=.35f){successSound=true;voice.transform.position=pondRestPoint.position;if(recoverySound!=null)voice.PlayOneShot(recoverySound,.45f);}
                        if(recoveryClock>=Mathf.Max(.2f,rejuvenationDuration))
                        {SetSpiritAppearance(1);Phase=RescuePhase.Rescued;RescueCount++;successClock=4;CurrentSubtitle="Water Spirit: Thank you.";subtitleClock=4;if(stageBEnabled)BeginConversation(Conversation.SharedPurpose);}
                    }
                    successClock=Mathf.Max(0,successClock-dt);
                }
            }
            if(focused&&stageBEnabled&&Phase==RescuePhase.Rescued&&SharedPurposeEstablished&&!OrdinaryWaterIntroduced&&CurrentConversation==Conversation.None&&
               ordinaryWaterArea.Contains(local)&&!bending.water.IsHeld&&!bending.IsFreezingInputHeld&&body.isGrounded&&!player.IsClimbing)
            {OrdinaryWaterArrived=true;BeginConversation(Conversation.OrdinaryWater);}
            if(sharingPending&&powerSharing!=null)powerSharing.SetPaused(!focused);
            if(sharingPending&&focused)
            {
                sharingClock+=dt;
                bool hasEffect=powerSharing!=null&&powerSharing.isActiveAndEnabled;
                if(hasEffect)powerSharing.Advance(dt,spirit.position,bending.view.transform.TransformPoint(new Vector3(.1f,-.12f,.65f)));
                if(!PowersShared&&(hasEffect?powerSharing.AcquisitionReached:sharingClock>=.7f))PowersShared=true;
                if(sharingClock>=(hasEffect?powerSharing.Duration:.7f))
                {sharingPending=false;PowersShared=true;CurrentSubtitle="Water Spirit: Follow me.";subtitleClock=3;if(companion!=null)companion.BeginGuidance();}
            }
            if(fountainChapter==null||!fountainChapter.OwnsSpirit||fountainChapter.CarryingSpirit)AnimateSpirit(dt);
            if(companion!=null&&companion.IsActive&&(fountainChapter==null||!fountainChapter.OwnsSpirit))companion.Advance(dt,!focused||CurrentConversation!=Conversation.None);
            if(focused&&(CurrentConversation!=Conversation.None||sharingPending))
            {
                Vector3 toward=bending.view.transform.position-spirit.position;toward.y=0;
                if(toward.sqrMagnitude>.001f)spirit.rotation=Quaternion.Slerp(spirit.rotation,
                    Quaternion.LookRotation(-toward),1-Mathf.Exp(-5*dt));
            }
            ApplyPresentation();UpdatePrompt();
        }
        // A held key cannot acknowledge more than one line. A key already held on scene
        // load or while focus is lost must first be released; no synthetic resume press.
        public void ProcessDialogueInput(bool held,bool focused=true,float dt=0)
        {
            if(!Initialize())return;
            if(!focused){continuationHeld=true;spaceHoldArmed=false;dialogueHoldClock=0;return;}
            if(!held){continuationHeld=false;spaceHoldArmed=true;holdSkipConsumed=false;dialogueHoldClock=0;return;}
            bool pressed=held&&!continuationHeld;
            continuationHeld=held;
            if(pressed)TryContinueDialogue();
            bool dialogue=CurrentConversation!=Conversation.None||AwaitingOpeningAcknowledgement;
            if(!dialogue){dialogueHoldClock=0;return;}
            if(spaceHoldArmed&&!holdSkipConsumed){dialogueHoldClock+=Mathf.Max(0,dt);if(dialogueHoldClock>=Mathf.Max(.5f,dialogueSkipHoldTime)){SkipCurrentConversation();holdSkipConsumed=true;spaceHoldArmed=false;player.RequireJumpRelease();}}
        }
        public void ProcessSkipInput(bool held,bool focused=true,float dt=0)
        {
            if(!Initialize())return;
            if(combatSurvival!=null&&combatSurvival.IsDead){tutorialSkipClock=0;tutorialSkipArmed=false;return;}
            if(!focused){tutorialSkipClock=0;tutorialSkipArmed=false;return;}
            if(!held){tutorialSkipClock=0;tutorialSkipArmed=true;return;}
            if(!CanSkipTutorial||!tutorialSkipArmed){tutorialSkipClock=0;return;}
            tutorialSkipClock+=Mathf.Max(0,dt);
            if(TutorialSkipProgress>=1){SkipFullTutorial();tutorialSkipArmed=false;}
        }
        public bool SkipFullTutorial()
        {
            if(!Initialize()||!CanSkipTutorial)return false;
            FullTutorialSkipped=true;tutorialSkipClock=0;
            AwakeningCompleted=SpiritDiscovered=SpiritIdentityKnown=PlayerOfferedHelp=SharedPurposeEstablished=OrdinaryWaterArrived=OrdinaryWaterIntroduced=PowersShared=true;
            Phase=RescuePhase.Rescued;RescueCount=Mathf.Max(1,RescueCount);OpeningLineIndex=5;
            CurrentConversation=Conversation.None;ConversationLineIndex=0;CurrentSubtitle=null;InteractionPrompt=null;
            sharingPending=false;sharingClock=dialogueHoldClock=successClock=subtitleClock=0;
            continuationHeld=holdSkipConsumed=InteractionPressConsumed=interactionHeld=true;spaceHoldArmed=false;
            powerSharing?.CompleteImmediately();voice.Stop();SetSpiritAppearance(1);
            bending.water.Release();bending.StopGuided();bending.ResetHeldWaterOffset();
            player.ReviveAt(tutorialSkipExit);
            tutorial.traversal?.CompleteForTutorialSkip();tutorial.CompleteForTutorialSkip();education?.CompleteForTutorialSkip();
            var storage=bending.portableWater;storage?.Initialize();storage?.TryAcquireGourd();storage?.CancelInput();
            if(gourdPickup!=null)gourdPickup.gameObject.SetActive(false);
            var combat=player.GetComponent<CombatSurvival>();combat?.Initialize();combat?.encounter.ResetEncounter();
            if(companion!=null){companion.ResetCompanion();spirit.position=bending.view.transform.TransformPoint(companion.followOffset);companion.BeginGuidance();companion.FollowPlayer();}
            player.GetComponent<MechanicCues>()?.CompleteForTutorialSkip();ApplyPresentation();UpdatePrompt();return true;
        }

        public bool TrySkipSpiritIntroduction()
        {
            if(!Initialize()||!IntroductionInProgress)return false;
            IntroductionSkipCount++;
            if(Phase!=RescuePhase.Rescued)RescueCount++;
            Phase=RescuePhase.Rescued;SpiritDiscovered=true;SetSpiritAppearance(1);
            SpiritIdentityKnown=PlayerOfferedHelp=SharedPurposeEstablished=PowersShared=true;
            CurrentConversation=Conversation.None;ConversationLineIndex=0;
            sharingPending=false;sharingClock=dialogueHoldClock=successClock=subtitleClock=0;
            CurrentSubtitle=null;continuationHeld=holdSkipConsumed=true;spaceHoldArmed=false;
            interactionHeld=InteractionPressConsumed=true;
            powerSharing?.CompleteImmediately();voice.Stop();
            var wait=introductionWaitingPoint!=null?introductionWaitingPoint:
                companion!=null&&companion.guidePoints!=null&&companion.guidePoints.Length>1?companion.guidePoints[1]:null;
            if(wait!=null)spirit.position=wait.position;
            if(companion!=null){companion.ResetCompanion();companion.BeginGuidance();companion.LeadTo(wait,null);}
            player.RequireJumpRelease();bending.portableWater?.CancelInput();ApplyPresentation();UpdatePrompt();return true;
        }
        // Mouse wheel + LMB works with the captured first-person cursor; no cursor handoff.
        // Held clicks on arrival or refocus must be released before they can confirm.
        public bool ProcessChoiceInput(float scroll,bool confirmHeld,int direction=0,bool focused=true)
        {
            if(!Initialize())return false;
            if(!focused||!AwaitingAcceptance){choiceConfirmHeld=true;return false;}
            bool pressed=confirmHeld&&!choiceConfirmHeld;choiceConfirmHeld=confirmHeld;
            if(direction==0&&Mathf.Abs(scroll)>.01f)direction=scroll>0?-1:1;
            if(direction!=0)SelectedResponseIndex=(SelectedResponseIndex+(direction>0?1:-1)+responseOptions.Length)%responseOptions.Length;
            return pressed&&TryContinueDialogue();
        }
        public bool SkipCurrentConversation()
        {
            if(!Initialize())return false;
            if(CurrentConversation!=Conversation.None){FinishConversation();return true;}
            if(!AwaitingOpeningAcknowledgement)return false;
            OpeningLineIndex=5;openingClock=openingFadeClock=0;voice.Stop();
            player.RequireJumpRelease();ApplyPresentation();return true;
        }
        public bool TryContinueDialogue()
        {
            if(CurrentConversation==Conversation.None)return TryContinueOpening();
            if(AwaitingAcceptance){ChosenResponseIndex=SelectedResponseIndex;PlayerOfferedHelp=true;}
            bool wasChoice=AwaitingAcceptance;
            ConversationLineIndex++;
            // Acknowledge the introduction before changing the speaker label. No response-menu beat.
            if(CurrentConversation==Conversation.SharedPurpose&&ConversationLineIndex>3)SpiritIdentityKnown=true;
            if(ConversationLineIndex>=ConversationLineCount)FinishConversation();
            else CurrentSubtitle=ConversationText();
            if(AwaitingAcceptance&&!wasChoice)choiceConfirmHeld=true;
            ApplyPresentation();
            return true;
        }
        public bool ShowCompanionRemark(string text,float duration=3)
        {
            if(!PowersShared||CurrentConversation!=Conversation.None||ControlsLocked||encounterRemarkProtected)return false;
            CurrentSubtitle="Water Spirit: "+text;subtitleClock=Mathf.Max(.5f,duration);return true;
        }
        public bool CanShowEncounterRemark=>PowersShared&&!ControlsLocked&&(fountainChapter==null||!fountainChapter.OwnsPresentation)&&CurrentConversation==Conversation.None&&string.IsNullOrEmpty(CurrentSubtitle);
        public bool TryShowEncounterRemark(string text,float duration)
        {
            if(!CanShowEncounterRemark||!ShowCompanionRemark(text,duration))return false;
            encounterRemarkProtected=true;return true;
        }
        public void ClearNonblockingRemark()
        {
            if(CurrentConversation!=Conversation.None)return;
            CurrentSubtitle=null;subtitleClock=0;encounterRemarkProtected=false;
        }
        public const string GuidedTraversalLine="Water Spirit: You're getting the hang of it. Here, I'll show you something else you can do. When holding water, hold F and freeze a path beneath your feet as you go!";
        public bool BeginGuidedTraversalConversation()
        {
            if(!bending.enableGuidedConstruction||!PowersShared||ControlsLocked||CurrentConversation!=Conversation.None)return false;
            BeginConversation(Conversation.GuidedTraversal);return true;
        }
        string ConversationText()
        {
            if(CurrentConversation==Conversation.GuidedTraversal)return GuidedTraversalLine;
            if(AwaitingAcceptance)return null;
            var lines=CurrentConversation==Conversation.SharedPurpose?PurposeLines:WaterLines;
            return lines[Mathf.Clamp(ConversationLineIndex,0,lines.Length-1)];
        }
        void BeginConversation(Conversation conversation)
        {
            CurrentConversation=conversation;ConversationLineIndex=0;
            dialogueHoldClock=0;spaceHoldArmed=false;holdSkipConsumed=false;
            SelectedResponseIndex=0;ChosenResponseIndex=-1;choiceConfirmHeld=true;
            continuationHeld=true;CurrentSubtitle=ConversationText();
            player.RequireJumpRelease();ApplyPresentation();
        }
        void FinishConversation()
        {
            var completed=CurrentConversation;CurrentConversation=Conversation.None;ConversationLineIndex=0;
            player.RequireJumpRelease();CurrentSubtitle=null;subtitleClock=successClock=0;
            continuationHeld=true;
            if(completed==Conversation.SharedPurpose)
            {
                SpiritIdentityKnown=true;PlayerOfferedHelp=SharedPurposeEstablished=true;
                sharingPending=true;sharingClock=0;if(powerSharing!=null&&powerSharing.isActiveAndEnabled)powerSharing.Begin();
                voice.transform.position=spirit.position;
            }
            else if(completed==Conversation.OrdinaryWater)
            {
                OrdinaryWaterIntroduced=true;
                if(companion!=null){companion.CancelLead();companion.FollowPlayer();}
            }
            ApplyPresentation();UpdatePrompt();
        }
        public bool TryContinueOpening()
        {
            if(!Initialize()||!AwaitingOpeningAcknowledgement)return false;
            OpeningLineIndex++;
            if(OpeningLineIndex==5)player.RequireJumpRelease();
            if(OpeningLineIndex==3)
            {
                // Preserve the spirit's second cry at the same dialogue beat.
                voice.Stop();secondCry=true;PlayCry(true);
            }
            CurrentSubtitle=OpeningLine(Mathf.Min(4,OpeningLineIndex));
            ApplyPresentation();return true;
        }
        static string OpeningLine(int line)
        {
            switch(line)
            {
                case 0:return "Water Spirit: Heeeelp!";
                case 1:return "Player: ...What? Did I just hear something? Or am I dreaming...?";
                case 2:return "Player: Wait, where am I?";
                case 3:return "Water Spirit: Please! Help!";
                default:return "Player: I have to see what's going on.";
            }
        }
        void ApplyPresentation()
        {
            bool blocked=ControlsLocked;
            player.ExternalInputBlocked=blocked;
            bending.ExternalInputBlocked=blocked||(education!=null&&!education.WaterbendingAvailable);
            look.ExternalInputBlocked=(Phase==RescuePhase.Awakening||AwaitingAcceptance||(fountainChapter!=null&&fountainChapter.BlocksLook))&&isActiveAndEnabled;
            look.ExternalCursorReleased=fountainChapter!=null&&fountainChapter.Stage==SpiritFountainChapter.ChapterStage.Complete&&isActiveAndEnabled;
            if(Phase==RescuePhase.Awakening&&isActiveAndEnabled)
            {
                BlackOpacity=OpeningLineIndex<5?1:1-Mathf.SmoothStep(0,1,openingFadeClock/Mathf.Max(.1f,openingFadeDuration));
                float rise=OpeningLineIndex>=5?Mathf.Clamp01(openingClock/GetUpDuration):0;
                cameraOwner.NarrativeCameraOffset=Vector3.down*awakeningCameraDrop*(1-Mathf.SmoothStep(0,1,rise));
            }
            else{BlackOpacity=0;cameraOwner.NarrativeCameraOffset=Vector3.zero;}
            if(tutorial!=null)tutorial.ExternalPresentationSuppressed=blocked||Phase==RescuePhase.CarryingSpirit||Phase==RescuePhase.Rejuvenating||
                (Phase==RescuePhase.SeekingSpirit&&SpiritDiscovered)||(Phase==RescuePhase.Rescued&&(successClock>0||(stageBEnabled&&!OrdinaryWaterIntroduced)))||(education!=null&&education.OwnsPresentation);
        }
        public void RefreshCombatPresentation(){if(initialized&&player!=null&&bending!=null&&look!=null&&cameraOwner!=null)ApplyPresentation();}
        public void SkipOpening()
        {
            if(!Initialize()||Phase!=RescuePhase.Awakening)return;
            if(OpeningLineIndex<5)player.RequireJumpRelease();AwakeningCompleted=true;Phase=RescuePhase.SeekingSpirit;CurrentSubtitle=null;subtitleClock=0;cryClock=Mathf.Max(6,cryInterval);voice.Stop();ApplyPresentation();UpdatePrompt();
        }
        public void RestartRescue(bool includeOpening)
        {
            if(!initialized)return;
            fountainChapter?.ResetChapter();
            CurrentConversation=Conversation.None;ConversationLineIndex=0;
            interactionHeld=true;InteractionPressConsumed=true;
            SelectedResponseIndex=0;ChosenResponseIndex=-1;choiceConfirmHeld=true;
            FullTutorialSkipped=false;tutorialSkipClock=0;tutorialSkipArmed=false;IntroductionSkipCount=0;SpiritIdentityKnown=false;PlayerOfferedHelp=SharedPurposeEstablished=OrdinaryWaterArrived=OrdinaryWaterIntroduced=PowersShared=false;sharingPending=false;sharingClock=dialogueHoldClock=0;spaceHoldArmed=false;holdSkipConsumed=false;if(powerSharing!=null)powerSharing.ResetEffect();
            if(companion!=null)companion.ResetCompanion();
            openingClock=openingFadeClock=recoveryClock=subtitleClock=successClock=0;OpeningLineIndex=0;continuationHeld=true;firstCry=secondCry=successSound=false;SpiritDiscovered=false;RescueCount=0;
            Phase=includeOpening?RescuePhase.Awakening:RescuePhase.SeekingSpirit;AwakeningCompleted=!includeOpening;cryClock=Mathf.Max(6,cryInterval);
            CurrentSubtitle=null;InteractionPrompt=null;spirit.SetPositionAndRotation(spiritHome.position,homeRotation);spirit.localScale=baseScale;
            voice.Stop();voice.transform.position=spiritHome.position;SetSpiritAppearance(0);ApplyPresentation();
        }
        bool ClearLine(Vector3 point)
        {
            Vector3 from=bending.view.transform.position,delta=point-from;float length=delta.magnitude;
            if(length<.001f)return true;
            int count=Physics.RaycastNonAlloc(from,delta/length,hits,length-.03f,~0,QueryTriggerInteraction.Ignore);
            if(count==hits.Length)return false;
            for(int i=0;i<count;i++)if(hits[i].collider!=null&&!hits[i].transform.IsChildOf(player.transform))return false;
            return true;
        }
        bool CanSee(Vector3 point,float distance,float dot)
        {
            var delta=point-bending.view.transform.position;
            return delta.sqrMagnitude<=distance*distance&&(delta.sqrMagnitude<.01f||Vector3.Dot(bending.view.transform.forward,delta.normalized)>=dot)&&ClearLine(point);
        }
        public bool CanReachSpiritPoint(Vector3 point,float distance,float dot)=>initialized&&CanSee(point,distance,dot);
        // Shared raised-pool reach: body-height tolerance, view direction and obstruction checks.
        public bool CanReachSpiritPool(Transform pool,float reach)
        {
            if(!initialized||pool==null)return false;
            Vector3 delta=player.transform.position-pool.position;
            float horizontalReach=Mathf.Max(.3f,reach)+body.radius;
            float verticalGap=Mathf.Max(0,body.bounds.min.y-pool.position.y,pool.position.y-body.bounds.max.y);
            return new Vector2(delta.x,delta.z).sqrMagnitude<=horizontalReach*horizontalReach&&
                verticalGap<=Mathf.Clamp(pondPlacementVerticalReach,.1f,1f)&&CanSee(pool.position,Mathf.Clamp(reach+1.5f,2.5f,4.5f),.25f);
        }
        public bool CanPickUp=>initialized&&Phase==RescuePhase.SeekingSpirit&&CanSee(spirit.position,Mathf.Max(.5f,pickupDistance),.55f);
        public bool CanPlaceAtPond
        {
            get
            {
                if(!initialized||Phase!=RescuePhase.CarryingSpirit)return false;
                return CanReachSpiritPool(pondRestPoint,pondPlacementDistance);
            }
        }
        public bool TryInteract()
        {
            if(!Initialize()||ControlsLocked)return false;
            if(fountainChapter!=null&&fountainChapter.TryInteract())return true;
            if(CanPickUp){Phase=RescuePhase.CarryingSpirit;SpiritDiscovered=true;voice.Stop();CurrentSubtitle=null;ApplyPresentation();return true;}
            if(CanPlaceAtPond){placeStart=spirit.position;recoveryClock=0;successSound=false;Phase=RescuePhase.Rejuvenating;ApplyPresentation();return true;}
            if(gourdPickup!=null&&gourdPickup.TryCollect()){UpdatePrompt();return true;}
            return false; // Never drop the creature into an arbitrary gap or consume unrelated water.
        }
        void AnimateSpirit(float dt)
        {
            if(Phase==RescuePhase.CarryingSpirit||(fountainChapter!=null&&fountainChapter.CarryingSpirit))
            {
                Transform view=bending.view.transform;Vector3 target=view.TransformPoint(carryOffset);
                target.y=Mathf.Max(target.y,body.bounds.min.y+.25f);
                Vector3 from=view.position,delta=target-from;float length=delta.magnitude;
                if(length>.01f)
                {
                    int count=Physics.SphereCastNonAlloc(from,.17f,delta/length,hits,length,~0,QueryTriggerInteraction.Ignore);float nearest=length;
                    for(int i=0;i<count;i++)if(hits[i].collider!=null&&!hits[i].transform.IsChildOf(player.transform))nearest=Mathf.Min(nearest,Mathf.Max(.2f,hits[i].distance-.04f));
                    target=from+delta/length*nearest;
                }
                spirit.position=Vector3.Lerp(spirit.position,target,1-Mathf.Exp(-Mathf.Max(.1f,carryResponse)*dt));
                spirit.rotation=Quaternion.Slerp(spirit.rotation,view.rotation,1-Mathf.Exp(-12*dt));
            }
            else if(Phase==RescuePhase.Rejuvenating)
            {
                spirit.position=Vector3.Lerp(placeStart,pondRestPoint.position,Mathf.SmoothStep(0,1,recoveryClock/Mathf.Max(.1f,placementDuration)));
                spirit.rotation=Quaternion.Slerp(homeRotation,Quaternion.identity,Mathf.Clamp01(recoveryClock/Mathf.Max(.2f,rejuvenationDuration)));
                SetSpiritAppearance(Mathf.Clamp01(recoveryClock/Mathf.Max(.2f,rejuvenationDuration)));
            }
            else if(Phase==RescuePhase.Rescued)
            {if(companion!=null&&companion.IsActive&&companion.isActiveAndEnabled)return;spirit.position=pondRestPoint.position+Vector3.up*(.035f+Mathf.Sin(worldClock*3)*.045f);if(CurrentConversation==Conversation.None&&!sharingPending)spirit.rotation=Quaternion.Euler(0,Mathf.Sin(worldClock)*12,0);}
            else
            {spirit.position=spiritHome.position+Vector3.up*(Mathf.Sin(worldClock*2)*Mathf.Sin(worldClock*.7f)*.008f);spirit.rotation=homeRotation*Quaternion.Euler(0,0,Mathf.Sin(worldClock*1.3f)*1.5f);}
        }
        void SetSpiritAppearance(float recovery)
        {
            var color=Color.Lerp(weakenedColor,revivedColor,recovery);colors.SetColor("_BaseColor",color);colors.SetColor("_Color",color);colors.SetColor("_EmissionColor",color*Mathf.Lerp(.08f,.55f,recovery));
            if(spiritSurfaces!=null)foreach(var surface in spiritSurfaces)if(surface!=null)surface.SetPropertyBlock(colors);
            if(eyes!=null)foreach(var eye in eyes)if(eye!=null)eye.localScale=new Vector3(.038f,Mathf.Lerp(.008f,.04f,recovery),.025f);
        }
        void PlayCry(bool longer)
        {ScheduledCryCount++;voice.transform.position=spirit.position;var clip=longer?longCry:shortCry;if(clip!=null)voice.PlayOneShot(clip,cryVolume);}
        void UpdatePrompt()
        {
            InteractionPrompt=null;
            if(fountainChapter!=null&&fountainChapter.OwnsPresentation)return; // Same E arbitration; chapter owns its contextual card.
            if(CurrentConversation!=Conversation.None)return;
            if(Phase==RescuePhase.SeekingSpirit&&SpiritDiscovered)InteractionPrompt=CanPickUp?interactionKey+" - gently pick up the weakened creature":null;
            if(Phase==RescuePhase.CarryingSpirit)InteractionPrompt=CanPlaceAtPond?interactionKey+" - place the creature in the glowing pool":"Carry the creature to the glowing pool";
            if(Phase==RescuePhase.Rejuvenating)InteractionPrompt="The creature is beginning to stir...";
            if(!ControlsLocked&&!CanPickUp&&!CanPlaceAtPond&&gourdPickup!=null&&gourdPickup.CanPickUp)
                InteractionPrompt=interactionKey+" \u2014 Pick up water gourd.";
        }
        void OnGUI()
        {
            if(!initialized||combatPractice)return;int previousDepth=GUI.depth;GUI.depth=-100;
            var old=GUI.color;
            if(BlackOpacity>0){GUI.color=new Color(0,0,0,BlackOpacity);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=old;}
            if(subtitleStyle==null)subtitleStyle=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=true,normal={textColor=Color.white}};
            if(promptStyle==null)promptStyle=new GUIStyle(subtitleStyle){fontSize=20};subtitleStyle.fontSize=subtitleFontSize;
            bool awaiting=CurrentConversation!=Conversation.None||sharingPending||(Phase==RescuePhase.Awakening&&AwaitingOpeningAcknowledgement);
            string controls="[SPACE] Next | hold 1s: skip dialogue";
            if(AwaitingAcceptance)dialoguePresentation.DrawChoices(ResponseOptions,SelectedResponseIndex,subtitleFontSize);
            else if(showSubtitles&&!string.IsNullOrEmpty(CurrentSubtitle))dialoguePresentation.Draw(PresentedSubtitle,awaiting,subtitleFontSize,controls);
            else if(awaiting)dialoguePresentation.DrawControls(subtitleFontSize,controls);
            if(Phase!=RescuePhase.Awakening&&CurrentConversation==Conversation.None)
            {
                if(Cursor.lockState!=CursorLockMode.Locked&&(tutorial==null||tutorial.ExternalPresentationSuppressed))Panel("Click to resume",.64f,promptStyle);
                else if(!string.IsNullOrEmpty(InteractionPrompt)&&!(player.GetComponent<MechanicCues>()!=null&&HasInteractionTarget))Panel(InteractionPrompt,.64f,promptStyle);

            }
            if(showObjective&&!string.IsNullOrEmpty(ObjectiveText)&&(fountainChapter==null||fountainChapter.CompletionOpacity==0))DrawQuestObjective();
            if(CanSkipTutorial){var r=new Rect(Screen.width-270,18,250,27);var c=GUI.color;GUI.color=new Color(1,1,1,.65f);GUI.Label(r,"Hold ENTER to skip tutorial");GUI.color=new Color(.2f,.8f,1,.7f);GUI.DrawTexture(new Rect(r.x,r.yMax,250*TutorialSkipProgress,2),Texture2D.whiteTexture);GUI.color=c;}
            GUI.color=old;GUI.depth=previousDepth;
        }
        GUIStyle questStyle;
        readonly GUIContent questContent=new GUIContent();
        [Range(14,22)]public int questFontSize=17;
        public static Rect QuestRect(Vector2 screen,float height)=>new Rect(Mathf.Clamp(screen.x*.02f,12,28),Mathf.Clamp(screen.y*.025f,12,24),Mathf.Min(390,screen.x-24),height);
        void DrawQuestObjective()
        {
            var box=ObjectiveRect;
            var color=GUI.color;GUI.color=new Color(.025f,.035f,.05f,.55f);GUI.DrawTexture(box,Texture2D.whiteTexture);GUI.color=color;GUI.Label(new Rect(box.x+12,box.y+10,box.width-24,box.height-20),questContent,questStyle);
        }
        // GUI-only layout, shared with the learned-controls reference so wrapping never overlaps it.
        public Rect ObjectiveRect
        {
          get{
            if(questStyle==null)questStyle=new GUIStyle(GUI.skin.label){wordWrap=true,alignment=TextAnchor.MiddleLeft,normal={textColor=new Color(.87f,.91f,.94f)}};
            questContent.text=ObjectiveText;questStyle.fontSize=questFontSize;var box=QuestRect(new Vector2(Screen.width,Screen.height),0);box.height=questStyle.CalcHeight(questContent,box.width-24)+20;
            return box;
          }
        }
        void Panel(string text,float y,GUIStyle style)
        {float width=Mathf.Min(780,Screen.width-48),height=style.CalcHeight(new GUIContent(text),width);var box=new Rect((Screen.width-width)*.5f,Screen.height*y,width,height+16);GUI.Box(box,GUIContent.none);GUI.Label(new Rect(box.x+8,box.y+8,width-16,height),text,style);}
        void ClearPresentation()
        {
            if(player!=null){if(player.ExternalInputBlocked)player.RequireJumpRelease();player.ExternalInputBlocked=false;}if(look!=null)look.ExternalInputBlocked=false;if(bending!=null)bending.ExternalInputBlocked=false;
            if(cameraOwner!=null)cameraOwner.NarrativeCameraOffset=Vector3.zero;if(tutorial!=null)tutorial.ExternalPresentationSuppressed=false;
        }
        void OnDestroy(){if(voice!=null)Dispose(voice.gameObject);if(ambience!=null)Dispose(ambience.gameObject);}
        static void Dispose(Object obj){if(Application.isPlaying)Destroy(obj);else DestroyImmediate(obj);}
        void OnDisable(){if(!initialized)return;ClearPresentation();if(voice!=null)voice.Stop();if(ambience!=null)ambience.Stop();}
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        [ContextMenu("Development/Skip awakening")]
        void DevSkip(){if(Application.isPlaying)SkipOpening();}
        [ContextMenu("Development/Preview partial rejuvenation")]
        void DevPreview(){if(!Application.isPlaying||!Initialize())return;SkipOpening();placeStart=spirit.position;recoveryClock=0;Phase=RescuePhase.Rejuvenating;ApplyPresentation();}
#endif
    }
}
