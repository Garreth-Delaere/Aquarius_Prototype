using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Aquarius.Prototype
{
    // Valley-only chapter ending. Uses the narrative owner's E press/hold arbitration and camera locks.
    [DefaultExecutionOrder(-900)]
    public sealed class SpiritFountainChapter : MonoBehaviour
    {
        public CavernRescueOnboarding story;
        public WitheredEncounter encounter;
        public Transform waterContact;
        public SpiritPowerSharing rejuvenation;
        public ParticleSystem spiral;
        public LineRenderer pulse;
        public Light sanctuaryLight;
        public AudioClip waterAmbience;
        [Header("Sanctuary and arrival")]
        [Min(3)] public float sanctuaryRadius=6;
        [Min(1)] public float sanctuaryBelow=2,sanctuaryAbove=8;
        [HideInInspector] public float arrivalRadius=5;
        [Min(.5f)] public float arrivalRestDuration=1.6f;
        [Range(0,1)] public float pursuitSoundGain=.04f;
        [Min(.1f)] public float soundTransitionTime=2;
        [Range(0,.5f)] public float waterVolume=.2f;
        [Header("Independent fountain entry after E")]
        [HideInInspector] public float pickupReach=3;
        [HideInInspector] public float placementReach=2.8f;
        [InspectorName("Spirit Entry Duration"), Tooltip("The spirit glides into the water after the player speaks with E.")]
        [Min(.1f)] public float placementDuration=.7f;
        [Header("Restored companion — deliberate conclusion")]
        public Transform restoredWaitingSpot;
        [Min(.5f)] public float conclusionReach=3;
        [Min(.2f)] public float restoredMoveDuration=1.2f;
        [Header("Conclusion")]
        [Min(1)] public float restoredRestDuration=4;
        [Min(.2f)] public float completionFadeDuration=1.5f;
        public Color restoredColor=new Color(.32f,.92f,1);
        public enum ChapterStage { Travelling, Arrival, Ready, Carrying, Placing, Rejuvenating, RestoredWaiting, Gratitude, Quiet, Farewell, Fading, Complete }
        public ChapterStage Stage {get;private set;}
        public int DialogueIndex {get;private set;}
        public bool NameRevealed {get;private set;}
        public int RejuvenationCount {get;private set;}
        public bool CarryingSpirit=>false; // The cavern rescue still carries through its own system.
        public bool OwnsSpirit=>Stage>=ChapterStage.Arrival;
        public bool OwnsPresentation=>Stage>=ChapterStage.Arrival;
        public bool BlocksControls=>Stage==ChapterStage.Placing||Stage==ChapterStage.Rejuvenating||Stage==ChapterStage.Gratitude||Stage>=ChapterStage.Farewell;
        public bool BlocksLook=>Stage==ChapterStage.Fading||Stage==ChapterStage.Complete;
        public float CompletionOpacity {get;private set;}
        public bool HasInteractionTarget=>CanConclude;
        public Vector3 RestoredWaitingPosition=>restoredWaitingSpot!=null?restoredWaitingSpot.position:waterContact.position+new Vector3(-2.2f,.8f,-1.4f);
        public string Prompt=>CanConclude?"Speak to the water spirit.":null;
        public string CurrentLine=>Stage==ChapterStage.Gratitude?(NameRevealed?"Umi: ":"Water Spirit: ")+Gratitude[DialogueIndex]:Stage==ChapterStage.Farewell?"Umi: "+Farewell[DialogueIndex]:null;
        static readonly string[] Gratitude={"Ah... I had almost forgotten what this felt like.","Thank you. I couldn't have made it here without you.","Oh! I never told you my name, did I?","I'm Umi."};
        static readonly string[] Farewell={"There are others like me out there.","And I think they're going to need our help."};
        int reset=-1;
        float clock,worldClock,holdClock,mix,emitCredit,restoredAt;
        bool continueHeld=true,holdArmed,skipConsumed,ready;
        Vector3 placementStart,initialScale,arrivalSpiritStart,waitingPoint;
        MaterialPropertyBlock colors;
        AudioSource ambience;
        AudioClip generatedAmbience;
        readonly AdventureDialoguePresentation presentation=new AdventureDialoguePresentation();
        CombatSurvival survival;
        public void Initialize()
        {
            if(ready||story==null||waterContact==null)return;
            ready=true;survival=story.player.GetComponent<CombatSurvival>();initialScale=story.spirit.localScale;
            colors=new MaterialPropertyBlock();reset=story.player.ResetVersion;
            var go=new GameObject("Fountain - local ripples and harmonic ambience");go.transform.SetParent(transform,false);go.transform.position=waterContact.position;
            ambience=go.AddComponent<AudioSource>();ambience.playOnAwake=false;ambience.loop=true;ambience.spatialBlend=1;ambience.dopplerLevel=0;
            ambience.minDistance=4;ambience.maxDistance=40;ambience.rolloffMode=AudioRolloffMode.Linear;
            ambience.clip=waterAmbience!=null?waterAmbience:(generatedAmbience=MakeWaterAmbience());ambience.volume=0;
            if(Application.isPlaying)ambience.Play();
            ResetChapter();
        }
        void Awake(){Initialize();}
        void Update()
        {
            if(!ready)Initialize();if(!ready)return;
            bool focus=Application.isFocused&&Cursor.lockState==CursorLockMode.Locked;
            ProcessDialogueInput(Keyboard.current!=null&&Keyboard.current.spaceKey.isPressed,focus,Time.unscaledDeltaTime);
            Advance(Time.unscaledDeltaTime,Application.isFocused);
            if(Stage==ChapterStage.Complete&&Keyboard.current!=null&&Keyboard.current.enterKey.wasPressedThisFrame)RestartChapter();
        }
        public bool Contains(Vector3 point,float margin=0)
        {
            if(waterContact==null)return false;
            var d=point-waterContact.position;
            return d.y>=-sanctuaryBelow&&d.y<=sanctuaryAbove&&d.x*d.x+d.z*d.z<=Mathf.Pow(sanctuaryRadius+margin,2);
        }
        // Swept horizontal boundary, including water/shove recoil. No per-frame physics query.
        public Vector3 ConstrainEnemyStep(Vector3 from,Vector3 step,float radius)
        {
            if(waterContact==null)return step;
            var to=from+step;float bottom=waterContact.position.y-sanctuaryBelow;
            if(Mathf.Max(from.y,to.y)<bottom||Mathf.Min(from.y,to.y)>waterContact.position.y+sanctuaryAbove)return step;
            var centre=waterContact.position;var a=new Vector2(from.x-centre.x,from.z-centre.z);var v=new Vector2(step.x,step.z);
            float r=sanctuaryRadius+radius;
            if(a.sqrMagnitude<r*r){var normal=a.sqrMagnitude>.001f?a.normalized:Vector2.right;var safe=normal*(r+.02f);return new Vector3(safe.x-a.x,step.y,safe.y-a.y);}
            float vv=v.sqrMagnitude;if(vv<.000001f)return step;
            float b=Vector2.Dot(a,v),disc=b*b-vv*(a.sqrMagnitude-r*r);
            if(b>=0||disc<0)return step;
            float t=(-b-Mathf.Sqrt(disc))/vv;
            return t>=0&&t<=1?new Vector3(step.x*Mathf.Max(0,t-.005f),step.y,step.z*Mathf.Max(0,t-.005f)):step;
        }
        public bool CanPickUp=>false;
        public bool CanPlace=>false;
        public bool CanConclude=>ready&&Stage==ChapterStage.Ready&&story.CanReachSpiritPoint(story.spirit.position,conclusionReach,.1f);
        public bool TryInteract()
        {
            if(!ready||story.ControlsLocked||!CanConclude)return false;
            placementStart=story.spirit.position;Stage=ChapterStage.Placing;clock=0;continueHeld=true;holdArmed=false;
            story.ClearNonblockingRemark();LockPresentation();return true;
        }
        void LockPresentation()
        {
            story.bending.water.Release();story.bending.StopGuided();story.bending.portableWater?.CancelInput();
            story.player.GetComponent<PlayerDefence>()?.CancelDodge();story.player.RequireJumpRelease();story.RefreshCombatPresentation();
        }
        public void Advance(float dt,bool focused=true)
        {
            Initialize();if(!ready||dt<=0)return;
            if(reset!=story.player.ResetVersion){reset=story.player.ResetVersion;ResetChapter();}
            bool safe=Contains(story.player.transform.position);
            mix=Mathf.MoveTowards(mix,safe?1:0,dt/Mathf.Max(.1f,soundTransitionTime));
            if(encounter!=null){if(encounter.soundscape!=null)encounter.soundscape.SanctuaryGain=Mathf.Lerp(1,pursuitSoundGain,mix);if(encounter.atmosphere!=null)encounter.atmosphere.SanctuaryGain=Mathf.Lerp(1,.15f,mix);}
            if(ambience!=null)ambience.volume=Mathf.Lerp(waterVolume*.4f,waterVolume,mix);
            if(!focused||survival!=null&&survival.IsDead){rejuvenation?.SetPaused(true);return;}
            if(!story.PowersShared)return;
            worldClock+=dt;clock+=dt;
            if(Stage==ChapterStage.Travelling&&safe)
            {
                Stage=ChapterStage.Arrival;clock=0;story.ClearNonblockingRemark();encounter?.CompleteAtFountain();
                arrivalSpiritStart=story.spirit.position;
                waitingPoint=RestoredWaitingPosition;
                story.companion?.CancelLead();story.companion?.ClearFocus();story.companion?.FollowPlayer();
                story.ShowCompanionRemark("Water Spirit: We made it... the fountain!",arrivalRestDuration);
            }
            if(Stage==ChapterStage.Arrival)
            {
                story.spirit.position=Vector3.Lerp(arrivalSpiritStart,waitingPoint,Mathf.SmoothStep(0,1,clock/Mathf.Max(.5f,arrivalRestDuration)))+Vector3.up*(Mathf.Sin(clock*7)*.06f);
                story.spirit.localScale=initialScale*(1+.035f*Mathf.Sin(clock*7));
                if(clock>=arrivalRestDuration){Stage=ChapterStage.Ready;clock=0;story.spirit.localScale=initialScale;}
            }
            if(Stage==ChapterStage.Ready)story.spirit.position=waitingPoint+Vector3.up*(Mathf.Sin(worldClock*3)*.045f);
            if(Stage==ChapterStage.Placing)
            {
                story.spirit.position=Vector3.Lerp(placementStart,waterContact.position,Mathf.SmoothStep(0,1,clock/Mathf.Max(.1f,placementDuration)));
                if(clock>=placementDuration){Stage=ChapterStage.Rejuvenating;clock=0;RejuvenationCount++;rejuvenation?.Begin();}
            }
            else if(Stage==ChapterStage.Rejuvenating)
            {
                float duration=rejuvenation!=null?rejuvenation.Duration:4.8f;float t=Mathf.Clamp01(clock/duration);
                story.spirit.position=waterContact.position+Vector3.up*(Mathf.SmoothStep(0,1,t)*1.3f+Mathf.Sin(worldClock*3)*.035f);
                rejuvenation?.Advance(dt,waterContact.position,story.spirit.position+Vector3.up*.4f);
                Appearance(t);EmitSpiral(dt,t);ShowPulse(t);
                if(clock>=duration){Stage=ChapterStage.Gratitude;DialogueIndex=0;clock=0;restoredAt=worldClock;continueHeld=true;holdArmed=false;Appearance(1);}
            }
            else if(Stage==ChapterStage.RestoredWaiting)
            {
                story.spirit.position=Vector3.Lerp(waterContact.position+Vector3.up*1.3f,RestoredWaitingPosition,Mathf.SmoothStep(0,1,clock/Mathf.Max(.2f,restoredMoveDuration)))+Vector3.up*(Mathf.Sin(worldClock*3.3f)*.06f);
                Appearance(1);if(pulse!=null)pulse.enabled=false;
            }
            else if(Stage>=ChapterStage.Gratitude)
            {
                story.spirit.position=Vector3.Lerp(waterContact.position+Vector3.up*1.3f,RestoredWaitingPosition,Mathf.SmoothStep(0,1,(worldClock-restoredAt)/Mathf.Max(.2f,restoredMoveDuration)))+Vector3.up*(Mathf.Sin(worldClock*3.3f)*.06f);
                Appearance(1);if(pulse!=null)pulse.enabled=false;
            }
            if(OwnsSpirit&&!CarryingSpirit)
            {
                Vector3 toward=story.player.transform.position-story.spirit.position;toward.y=0;
                if(toward.sqrMagnitude>.01f)story.spirit.rotation=Quaternion.Slerp(story.spirit.rotation,Quaternion.LookRotation(-toward),1-Mathf.Exp(-4*dt));
            }
            if(Stage==ChapterStage.Quiet&&clock>=restoredRestDuration){Stage=ChapterStage.Farewell;DialogueIndex=0;clock=0;continueHeld=true;holdArmed=false;LockPresentation();}
            if(Stage==ChapterStage.Fading){CompletionOpacity=Mathf.SmoothStep(0,1,clock/Mathf.Max(.2f,completionFadeDuration));if(clock>=completionFadeDuration){Stage=ChapterStage.Complete;CompletionOpacity=1;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}}
            if(sanctuaryLight!=null)sanctuaryLight.intensity=Mathf.Lerp(1.3f,3.8f,Stage==ChapterStage.Rejuvenating?Mathf.Sin(Mathf.PI*Mathf.Clamp01(clock/4.8f)):Stage>=ChapterStage.Gratitude?.65f:0);
            story.RefreshCombatPresentation();
        }
        public void ProcessDialogueInput(bool held,bool focused,float dt)
        {
            if(!focused){continueHeld=true;holdArmed=false;holdClock=0;return;}
            if(!held){continueHeld=false;holdArmed=true;skipConsumed=false;holdClock=0;return;}
            bool pressed=!continueHeld;continueHeld=true;
            if(Stage!=ChapterStage.Gratitude&&Stage!=ChapterStage.Farewell){holdClock=0;return;}
            if(pressed)ContinueDialogue();
            if(holdArmed&&!skipConsumed){holdClock+=Mathf.Max(0,dt);if(holdClock>=story.dialogueSkipHoldTime){SkipDialogue();skipConsumed=true;holdArmed=false;}}
        }
        public bool ContinueDialogue()
        {
            if(Stage==ChapterStage.Gratitude)
            {
                if(DialogueIndex<Gratitude.Length-1){DialogueIndex++;if(DialogueIndex==3)NameRevealed=true;}
                else{Stage=ChapterStage.Quiet;clock=0;story.player.RequireJumpRelease();story.RefreshCombatPresentation();}
                return true;
            }
            if(Stage==ChapterStage.Farewell){if(DialogueIndex<Farewell.Length-1)DialogueIndex++;else{Stage=ChapterStage.Fading;clock=0;}return true;}
            return false;
        }
        public void SkipDialogue()
        {
            if(Stage==ChapterStage.Gratitude){NameRevealed=true;Stage=ChapterStage.Quiet;clock=0;story.player.RequireJumpRelease();story.RefreshCombatPresentation();}
            else if(Stage==ChapterStage.Farewell){Stage=ChapterStage.Fading;clock=0;}
        }
        void Appearance(float amount)
        {
            Color c=Color.Lerp(story.revivedColor,restoredColor,amount);colors.SetColor("_BaseColor",c);colors.SetColor("_Color",c);colors.SetColor("_EmissionColor",c*Mathf.Lerp(.55f,1.8f,amount));
            foreach(var r in story.spiritSurfaces)if(r!=null)r.SetPropertyBlock(colors);
            if(story.eyes!=null)foreach(var e in story.eyes)if(e!=null)e.localScale=new Vector3(.038f,Mathf.Lerp(.04f,.05f,amount),.025f);
            story.spirit.localScale=initialScale*Mathf.Lerp(1,1.12f,amount);
        }
        void EmitSpiral(float dt,float t)
        {
            if(spiral==null)return;emitCredit+=dt*28*(1-t*.5f);int count=Mathf.Min(8,Mathf.FloorToInt(emitCredit));emitCredit-=count;
            for(int i=0;i<count;i++){float angle=worldClock*6+i*2.4f;float h=Mathf.Repeat(worldClock*.8f+i*.21f,2.4f);float r=.65f+h*.16f;
                spiral.Emit(new ParticleSystem.EmitParams{position=waterContact.position+new Vector3(Mathf.Cos(angle)*r,h,Mathf.Sin(angle)*r),velocity=new Vector3(-Mathf.Sin(angle)*.35f,.7f,Mathf.Cos(angle)*.35f),startLifetime=.8f,startSize=.07f,startColor=new Color(.4f,.95f,1,.8f)},1);}
        }
        void ShowPulse(float t)
        {
            if(pulse==null)return;float u=Mathf.InverseLerp(.78f,1,t);pulse.enabled=u>0&&u<1;
            if(!pulse.enabled)return;float radius=Mathf.Lerp(.5f,6,u);pulse.widthMultiplier=.13f*(1-u);
            for(int i=0;i<pulse.positionCount;i++){float a=i*2*Mathf.PI/pulse.positionCount;pulse.SetPosition(i,waterContact.position+new Vector3(Mathf.Cos(a)*radius,.25f,Mathf.Sin(a)*radius));}
        }
        public void ResetChapter()
        {
            Stage=ChapterStage.Travelling;DialogueIndex=RejuvenationCount=0;NameRevealed=false;CompletionOpacity=clock=worldClock=holdClock=mix=emitCredit=restoredAt=0;continueHeld=true;holdArmed=false;
            rejuvenation?.ResetEffect();if(spiral!=null)spiral.Clear();if(pulse!=null)pulse.enabled=false;
            if(encounter!=null){if(encounter.soundscape!=null)encounter.soundscape.SanctuaryGain=1;if(encounter.atmosphere!=null)encounter.atmosphere.SanctuaryGain=1;}
            if(sanctuaryLight!=null)sanctuaryLight.intensity=1.3f;
        }
        public void RestartChapter(){if(Stage!=ChapterStage.Complete)return;SceneManager.LoadScene(gameObject.scene.name);}
        void OnGUI()
        {
            if(!ready)return;var color=GUI.color;int depth=GUI.depth;GUI.depth=-110;
            if(CurrentLine!=null)presentation.Draw(CurrentLine,true,story.subtitleFontSize,"[SPACE] Next | hold 1s: skip dialogue");
            else if(Prompt!=null&&string.IsNullOrEmpty(story.CurrentSubtitle)&&!story.ControlsLocked)MechanicCard.DrawAt(new Rect(Screen.width*.5f-210,Screen.height*.64f,420,58),HasInteractionTarget?"E":"",Prompt,26);
            if(CompletionOpacity>0){GUI.depth=-11000;GUI.color=new Color(0,0,0,CompletionOpacity);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=Color.white;}
            if(Stage==ChapterStage.Complete)
            {
                var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.Clamp(Screen.height/16,28,64),normal={textColor=new Color(.65f,.92f,1)}};
                GUI.Label(new Rect(0,Screen.height*.33f,Screen.width,90),"AQUARIUS",style);style.fontSize=26;GUI.Label(new Rect(0,Screen.height*.48f,Screen.width,50),"Chapter I — Complete",style);
                if(GUI.Button(new Rect(Screen.width*.5f-120,Screen.height*.64f,240,48),"Restart chapter [ENTER]"))RestartChapter();
                Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
            }
            GUI.color=color;GUI.depth=depth;
        }
        static AudioClip MakeWaterAmbience()
        {
            const int rate=22050,n=rate*3;var data=new float[n];var rng=new System.Random(801);float low=0;
            for(int i=0;i<n;i++){float t=i/(float)rate;low=Mathf.Lerp(low,(float)rng.NextDouble()*2-1,.12f);float window=Mathf.Sin(Mathf.PI*i/n);data[i]=(low*.32f+Mathf.Sin(t*2*Mathf.PI*261.63f)*.025f)*window;}
            var c=AudioClip.Create("Fountain - soft ripples and sustained harmony",n,1,rate,false);c.SetData(data,0);return c;
        }
        void OnDisable(){rejuvenation?.SetPaused(true);if(encounter!=null){if(encounter.soundscape!=null)encounter.soundscape.SanctuaryGain=1;if(encounter.atmosphere!=null)encounter.atmosphere.SanctuaryGain=1;}}
        void OnDestroy(){if(generatedAmbience!=null){if(Application.isPlaying)Destroy(generatedAmbience);else DestroyImmediate(generatedAmbience);}}
    }
}
