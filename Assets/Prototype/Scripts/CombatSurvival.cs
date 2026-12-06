using UnityEngine;

namespace Aquarius.Prototype
{
    // Combat HP is separate from the deliberately disabled fall-damage experiment.
    [DefaultExecutionOrder(850)]
    public sealed class CombatSurvival : MonoBehaviour
    {
        public FirstPersonMotor player;
        public CavernRescueOnboarding story;
        public WitheredEncounter encounter;
        public Transform revivalPoint;
        [Min(1)] public float maximumHealth=100;
        [Min(.1f)] public float protectionDuration=1.1f;
        [Range(.5f,3)] public float revivalDelay=1.5f;
        [Range(0,4)] public float hitKnockback=2.3f;
        public float Health {get;private set;}
        public bool IsDead {get;private set;}
        public int DamageCount {get;private set;}
        public int RevivalCount {get;private set;}
        public bool Protected=>protection>0;
        float protection,deathClock,hurt;int reset;bool initialized;
        GUIStyle label,deathLabel;
        WaterGameFeel feedback;
        void Awake(){Initialize();}
        public void Initialize(){if(initialized)return;if(player==null)player=GetComponent<FirstPersonMotor>();feedback=GetComponent<WaterGameFeel>();Health=maximumHealth;reset=player.ResetVersion;initialized=true;}
        void Update(){Simulate(Time.unscaledDeltaTime);}
        public void Simulate(float dt)
        {
            Initialize();if(player.ResetVersion!=reset){reset=player.ResetVersion;Health=maximumHealth;IsDead=false;protection=deathClock=hurt=0;encounter?.ResetEncounter();}
            protection=Mathf.Max(0,protection-dt);hurt=Mathf.Max(0,hurt-dt);
            if(!IsDead)return;
            deathClock+=dt;
            if(deathClock>=revivalDelay)Revive();
        }
        public bool TryDamage(float amount,Vector3 from)
        {
            Initialize();if(IsDead||Protected||amount<=0||story==null||!story.PowersShared||story.ControlsLocked||encounter==null||!encounter.Running)return false;
            Health=Mathf.Max(0,Health-amount);protection=protectionDuration;hurt=.35f;DamageCount++;
            player.ReceiveCombatImpulse((player.transform.position-from).normalized*hitKnockback);
            feedback?.Emit(WaterGameFeel.Impact.PlayerHurt,player.transform.position,.7f);
            if(Health<=0){IsDead=true;deathClock=0;story.bending.water.Release();story.bending.portableWater?.CancelInput();player.RequireJumpRelease();}
            return true;
        }
        public void Revive()
        {
            if(!IsDead||revivalPoint==null)return;
            // No ResetPlayer, inventory top-up, source reset, or water cloning.
            player.ReviveAt(revivalPoint);encounter?.ResetEncounter(true);
            Health=maximumHealth;IsDead=false;protection=protectionDuration;deathClock=0;RevivalCount++;
            story.companion.CancelLead();story.companion.FollowPlayer();
            story.spirit.position=player.transform.position+player.transform.forward*2+Vector3.up*1.3f;
            GetComponent<PlayerDefence>()?.CancelDodge();feedback?.ResetFeedback();feedback?.Emit(WaterGameFeel.Impact.Revival,player.transform.position,.6f);
        }
        void OnGUI()
        {
            if(story==null||!story.PowersShared||encounter==null||(!encounter.HasBegun&&!IsDead))return;
            if(label==null){label=new GUIStyle(GUI.skin.label){fontSize=18,alignment=TextAnchor.MiddleCenter};label.normal.textColor=new Color(.9f,.95f,1);deathLabel=new GUIStyle(label){fontSize=28};}
            var old=GUI.color;GUI.color=new Color(.025f,.045f,.055f,.85f);GUI.DrawTexture(new Rect(Screen.width-232,28,210,48),Texture2D.whiteTexture);
            GUI.color=new Color(.3f,.75f,.8f);GUI.DrawTexture(new Rect(Screen.width-222,62,190*Mathf.Clamp01(Health/Mathf.Max(1,maximumHealth)),5),Texture2D.whiteTexture);GUI.color=Color.white;GUI.Label(new Rect(Screen.width-232,28,210,30),"Vitality  "+Mathf.CeilToInt(Health)+" / "+maximumHealth,label);
            if(hurt>0){GUI.color=new Color(.45f,.12f,.09f,hurt*.35f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);}
            if(IsDead){GUI.color=new Color(.015f,.03f,.05f,.7f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=new Color(.65f,.92f,1);GUI.Label(new Rect(0,Screen.height*.43f,Screen.width,90),"The water spirit draws you back...",deathLabel);}
            GUI.color=old;
        }
    }
}
