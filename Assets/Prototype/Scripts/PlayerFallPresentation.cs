using UnityEngine;

namespace Aquarius.Prototype
{
    // Small reusable screen-space overlay: no postprocessing, camera rotation, meshes or collision queries.
    [DefaultExecutionOrder(450)]
    [RequireComponent(typeof(FirstPersonMotor),typeof(PlayerFallDamage))]
    public sealed class PlayerFallPresentation : MonoBehaviour
    {
        public bool showSpeedLines = true;
        [Min(0)] public float speedLinesStartSpeed = 8;
        [Min(.1f)] public float speedLinesFullSpeed = 25;
        [Range(0,1)] public float maximumLineOpacity = .28f;
        [Range(8,32)] public int lineCount = 16;
        [Min(.1f)] public float fadeSpeed = 8;
        public Color lineColor = new Color(.7f,.88f,1,1);
        public bool showDamageFeedback = true;
        [Min(.1f)] public float damageFeedbackDuration = 3;
        [Range(16,32)] public int feedbackFontSize = 22;
        [Range(0,.6f)] public float damageFlashOpacity = .22f;
        public float SpeedLineStrength { get; private set; }
        FirstPersonMotor motor; PlayerFallDamage damage;
        int lastDamage, lastReset;
        float messageTime, flashTime;
        string message;
        GUIStyle label;
        void Awake() { Initialize(); }
        public void Initialize()
        {
            if(motor!=null)return;
            motor=GetComponent<FirstPersonMotor>();damage=GetComponent<PlayerFallDamage>();lastDamage=damage.DamageCount;lastReset=motor.ResetVersion;
        }
        void Update() { Simulate(Time.unscaledDeltaTime,Cursor.lockState==CursorLockMode.Locked && Application.isFocused); }
        public void Simulate(float dt,bool captured)
        {
            Initialize();if(dt<=0)return;
            bool reset=lastReset!=motor.ResetVersion;
            if(reset){SpeedLineStrength=0;lastReset=motor.ResetVersion;if(lastDamage==damage.DamageCount){messageTime=flashTime=0;}}
            float target=showSpeedLines && captured && !motor.IsClimbing && !reset?
                Mathf.InverseLerp(speedLinesStartSpeed,Mathf.Max(speedLinesStartSpeed+.1f,speedLinesFullSpeed),motor.DownwardSpeed):0;
            SpeedLineStrength=Mathf.Lerp(SpeedLineStrength,target,1-Mathf.Exp(-Mathf.Max(.1f,fadeSpeed)*dt));
            messageTime=Mathf.Max(0,messageTime-dt);flashTime=Mathf.Max(0,flashTime-dt);
            if(lastDamage!=damage.DamageCount)
            {
                lastDamage=damage.DamageCount;messageTime=damageFeedbackDuration;flashTime=.5f;
                message=damage.LastWasFatal?"Hard landing — returned to the start":
                    "Hard landing  −"+damage.LastDamage.ToString("0")+"   |   Health "+damage.Health.ToString("0")+" / "+damage.maximumHealth.ToString("0");
            }
        }
        void OnGUI()
        {
            Color previousColor=GUI.color;Matrix4x4 previousMatrix=GUI.matrix;
            if(showSpeedLines && SpeedLineStrength>.005f && Event.current.type==EventType.Repaint)
            {
                Vector2 centre=new Vector2(Screen.width,Screen.height)*.5f;
                for(int i=0;i<lineCount;i++)
                {
                    float angle=(i+.35f)*Mathf.PI*2/lineCount;
                    Vector2 direction=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                    float edge=Mathf.Min(centre.x/Mathf.Max(.01f,Mathf.Abs(direction.x)),centre.y/Mathf.Max(.01f,Mathf.Abs(direction.y)));
                    float phase=Mathf.Repeat(Time.unscaledTime*(.7f+SpeedLineStrength)+i*.618f,1);
                    Vector2 start=centre+direction*edge*(.78f+.16f*phase);
                    float length=edge*(.06f+.1f*SpeedLineStrength)*(1-.35f*phase);
                    GUI.matrix=previousMatrix;GUIUtility.RotateAroundPivot(angle*Mathf.Rad2Deg,start);
                    Color color=lineColor;color.a*=maximumLineOpacity*SpeedLineStrength*Mathf.Sin(phase*Mathf.PI);GUI.color=color;
                    GUI.DrawTexture(new Rect(start.x,start.y,length,Mathf.Max(1,Screen.height*.0015f)),Texture2D.whiteTexture);
                }
                GUI.matrix=previousMatrix;
            }
            if(showDamageFeedback && flashTime>0)
            {
                GUI.color=new Color(.8f,.12f,.08f,damageFlashOpacity*Mathf.Clamp01(flashTime/.5f));float border=Screen.height*.055f;
                GUI.DrawTexture(new Rect(0,0,Screen.width,border),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(0,Screen.height-border,Screen.width,border),Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(0,border,border,Screen.height-2*border),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(Screen.width-border,border,border,Screen.height-2*border),Texture2D.whiteTexture);
            }
            if(showDamageFeedback && messageTime>0)
            {
                if(label==null)label=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=true};
                label.fontSize=feedbackFontSize;GUI.color=new Color(1,1,1,Mathf.Clamp01(messageTime/.35f));
                float width=Mathf.Min(720,Screen.width-32);GUI.Label(new Rect((Screen.width-width)*.5f,Screen.height*.15f,width,70),message,label);
            }
            GUI.color=previousColor;GUI.matrix=previousMatrix;
        }
        void OnDisable() { SpeedLineStrength=0;messageTime=flashTime=0; }
    }
}
