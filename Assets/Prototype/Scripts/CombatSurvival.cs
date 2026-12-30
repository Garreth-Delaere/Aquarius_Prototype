using UnityEngine;

namespace Aquarius.Prototype
{
    // Unscaled faint/retry presentation. Narrative and resource state are never reset here.
    [DefaultExecutionOrder(850)]
    public sealed class CombatSurvival : MonoBehaviour
    {
        public FirstPersonMotor player;
        public CavernRescueOnboarding story;
        public WitheredEncounter encounter;
        public Transform revivalPoint;
        [Min(1)] public float maximumHealth=100;
        [Min(.1f)] public float protectionDuration=1.1f;
        [HideInInspector] public float revivalDelay=1.5f;
        [Range(0,4)] public float hitKnockback=2.3f;
        [Header("Fainting — unscaled seconds")]
        [Min(.2f)] public float faintFadeOutDuration=1.1f;
        [Min(0)] public float blackoutHoldDuration=.15f;
        [Min(.2f)] public float awakeningDuration=1.2f;
        [Range(.02f,1)] public float faintTimeScale=.15f;
        [Range(0,1)] public float faintAudioLevel=.06f;
        public enum FaintStage { None,FadingOut,Blackout,Awakening }
        public FaintStage CurrentFaintStage {get;private set;}
        public float FadeOpacity {get;private set;}
        public float FaintSequenceDuration=>faintFadeOutDuration+blackoutHoldDuration+awakeningDuration;
        public float Health {get;private set;}
        public bool IsDead {get;private set;}
        public int DamageCount {get;private set;}
        public int RevivalCount {get;private set;}
        public bool Protected=>protection>0;
        public bool RetryRelocated=>relocated;
        float protection,deathClock,hurt,savedTimeScale=1,savedAudioLevel=1;
        int reset;
        bool initialized,ownsPresentation,relocated;
        GUIStyle label;
        WaterGameFeel feedback;
        void Awake(){Initialize();}
        public void Initialize()
        {
            if(initialized)return;
            if(player==null)player=GetComponent<FirstPersonMotor>();
            feedback=GetComponent<WaterGameFeel>();Health=maximumHealth;reset=player.ResetVersion;initialized=true;
        }
        void Update(){Simulate(Time.unscaledDeltaTime);}
        public void Simulate(float dt)
        {
            Initialize();dt=Mathf.Max(0,dt);
            if(player.ResetVersion!=reset)
            {
                reset=player.ResetVersion;CancelFainting();Health=maximumHealth;
                protection=hurt=0;encounter?.ResetEncounter();
            }
            protection=Mathf.Max(0,protection-dt);hurt=Mathf.Max(0,hurt-dt);
            if(!IsDead)return;
            deathClock+=dt;
            float blackAt=Mathf.Max(.2f,faintFadeOutDuration);
            float relocateAt=blackAt+Mathf.Max(0,blackoutHoldDuration);
            bool relocatedThisStep=false;
            if(!relocated&&deathClock>=relocateAt){RelocateForRetry();relocatedThisStep=relocated;}
            if(!IsDead)return;
            ApplyFaintPresentation(blackAt,relocateAt);
            if(relocatedThisStep)FadeOpacity=1; // Even a long frame cannot expose the relocation.
            if(relocated&&!relocatedThisStep&&deathClock>=relocateAt+Mathf.Max(.2f,awakeningDuration))FinishFainting();
        }
        public bool TryDamage(float amount,Vector3 from)
        {
            Initialize();
            if(IsDead||Protected||amount<=0||story==null||!story.PowersShared||story.ControlsLocked||encounter==null||!encounter.Running||encounter.fountain!=null&&encounter.fountain.Contains(player.transform.position))return false;
            Health=Mathf.Max(0,Health-amount);protection=protectionDuration;hurt=.35f;DamageCount++;
            player.ReceiveCombatImpulse((player.transform.position-from).normalized*hitKnockback);
            feedback?.Emit(WaterGameFeel.Impact.PlayerHurt,player.transform.position,.7f);
            if(Health<=0)BeginFainting();
            return true;
        }
        void BeginFainting()
        {
            if(IsDead)return;
            feedback?.ResetFeedback(); // Relinquish a previous hit-stop before taking time ownership.
            savedTimeScale=Time.timeScale;savedAudioLevel=AudioListener.volume;ownsPresentation=true;
            IsDead=true;relocated=false;deathClock=0;CurrentFaintStage=FaintStage.FadingOut;FadeOpacity=0;
            encounter?.SuspendForFainting();story.ClearNonblockingRemark();
            story.bending.water.Release();story.bending.portableWater?.CancelInput();story.bending.StopGuided();
            GetComponent<PlayerDefence>()?.CancelDodge();player.RequireJumpRelease();story.RefreshCombatPresentation();
        }
        void ApplyFaintPresentation(float blackAt,float relocateAt)
        {
            float fade=Mathf.SmoothStep(0,1,Mathf.Clamp01(deathClock/blackAt));
            CurrentFaintStage=deathClock<blackAt?FaintStage.FadingOut:relocated?FaintStage.Awakening:FaintStage.Blackout;
            float rise=relocated?Mathf.SmoothStep(0,1,Mathf.Clamp01((deathClock-relocateAt)/Mathf.Max(.2f,awakeningDuration))):0;
            FadeOpacity=relocated?1-rise:fade;
            float recovery=relocated?rise:1-fade;
            Time.timeScale=savedTimeScale*Mathf.Lerp(faintTimeScale,1,recovery);
            AudioListener.volume=savedAudioLevel*Mathf.Lerp(faintAudioLevel,1,recovery);
            if(story.cameraOwner!=null)
            {
                float drop=relocated?1-rise:fade*.15f;
                // Reuse the opening's camera-drop amount and smooth rise through the camera owner.
                story.cameraOwner.CombatCameraOffset=Vector3.down*story.awakeningCameraDrop*drop;
            }
        }
        void RelocateForRetry()
        {
            if(relocated)return;
            if(revivalPoint==null){Debug.LogError("Combat retry point is missing.",this);CancelFainting();return;}
            player.ReviveAt(revivalPoint);encounter?.ResetEncounter(true);
            relocated=true;Health=maximumHealth;RevivalCount++;
            story.companion?.CancelLead();story.companion?.FollowPlayer();
            if(story.spirit!=null)story.spirit.position=player.transform.position+player.transform.forward*2+Vector3.up*1.3f;
            feedback?.ResetFeedback();feedback?.Emit(WaterGameFeel.Impact.Revival,player.transform.position,.6f);
        }
        // Historical editor entry retains the new awakening rather than unlocking on relocation.
        public void Revive()
        {
            if(!IsDead||relocated)return;
            deathClock=Mathf.Max(deathClock,faintFadeOutDuration+blackoutHoldDuration);
            RelocateForRetry();if(IsDead)ApplyFaintPresentation(faintFadeOutDuration,faintFadeOutDuration+blackoutHoldDuration);
        }
        void FinishFainting()
        {
            RestoreOwnedPresentation();IsDead=false;CurrentFaintStage=FaintStage.None;FadeOpacity=0;
            protection=protectionDuration;deathClock=0;player.RequireJumpRelease();story.RefreshCombatPresentation();
        }
        void RestoreOwnedPresentation()
        {
            if(ownsPresentation){Time.timeScale=savedTimeScale;AudioListener.volume=savedAudioLevel;ownsPresentation=false;}
            if(story!=null&&story.cameraOwner!=null)story.cameraOwner.CombatCameraOffset=Vector3.zero;
        }
        public void CancelFainting()
        {
            bool wasFainting=IsDead;
            RestoreOwnedPresentation();IsDead=false;relocated=false;deathClock=0;FadeOpacity=0;CurrentFaintStage=FaintStage.None;
            if(wasFainting)Health=maximumHealth;
            if(story!=null)story.RefreshCombatPresentation();
        }
        void OnDisable(){CancelFainting();}
        void OnDestroy(){RestoreOwnedPresentation();}
        void OnGUI()
        {
            if(story==null||!story.PowersShared||encounter==null)return;
            var old=GUI.color;int depth=GUI.depth;
            if(!IsDead&&encounter.HasBegun)
            {
                if(label==null)label=new GUIStyle(GUI.skin.label){fontSize=18,alignment=TextAnchor.MiddleCenter,normal={textColor=new Color(.9f,.95f,1)}};
                GUI.color=new Color(.025f,.045f,.055f,.85f);GUI.DrawTexture(new Rect(Screen.width-232,28,210,48),Texture2D.whiteTexture);
                GUI.color=new Color(.3f,.75f,.8f);GUI.DrawTexture(new Rect(Screen.width-222,62,190*Mathf.Clamp01(Health/Mathf.Max(1,maximumHealth)),5),Texture2D.whiteTexture);
                GUI.color=Color.white;GUI.Label(new Rect(Screen.width-232,28,210,30),"Vitality  "+Mathf.CeilToInt(Health)+" / "+maximumHealth,label);
            }
            if(hurt>0&&!IsDead){GUI.color=new Color(.45f,.12f,.09f,hurt*.35f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);}
            if(FadeOpacity>0){GUI.depth=-10000;GUI.color=new Color(0,0,0,FadeOpacity);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);}
            GUI.color=old;GUI.depth=depth;
        }
    }
}
