using UnityEngine;

namespace Aquarius.Prototype
{
    // Calculates camera offsets and draws a small overlay; FirstPersonHeadBob alone applies camera position.
    [DefaultExecutionOrder(450)]
    [RequireComponent(typeof(FirstPersonMotor),typeof(PlayerFallDamage))]
    public sealed class PlayerFallPresentation : MonoBehaviour
    {
        [Header("Falling speed lines")]
        public bool showSpeedLines = true;
        [Min(0)] public float speedLinesStartSpeed = 8;
        [Min(.1f)] public float speedLinesFullSpeed = 25;
        [Range(0,1)] public float maximumLineOpacity = .65f;
        [Range(16,64)] public int lineCount = 48;
        [Range(4,32)] public int minimumLineCount = 14;
        [Range(.5f,.85f)] public float centreClearFraction = .65f;
        [Range(.03f,.4f)] public float maximumLineLength = .28f;
        [Range(.5f,6)] public float maximumLineThickness = 3.5f;
        [Min(.1f)] public float turbulenceFrequency = 4;
        [Min(.1f)] public float fadeSpeed = 8;
        public Color lineColor = new Color(.7f,.88f,1,1);
        [Header("Falling camera translation - no aiming rotation")]
        public bool enableFallingShake = true;
        [Tooltip("Keep an ordinary jump calm; shake may begin once the player falls below its takeoff height.")]
        public bool keepOrdinaryJumpsCalm = true;
        [Min(0)] public float shakeStartSpeed = 10;
        [Min(.1f)] public float shakeFullSpeed = 25;
        [Min(0)] public float shakeAmplitude = .026f;
        [Min(.1f)] public float shakeFrequency = 5.5f;
        [Header("Landing body compression")]
        public bool enableLandingImpact = true;
        [Min(0)] public float minimumImpactOffset = .04f;
        [Min(0)] public float maximumImpactOffset = .16f;
        [Min(.06f)] public float impactDuration = .32f;
        [HideInInspector] public float impactAttackFraction = .12f; // Legacy serialized data; contact jolt replaces the slow attack.
        [Min(.034f)] public float impactContactHold = .035f;
        [Min(1)] public float impactRecoveryDamping = 4f;
        [Range(.5f,2f)] public float impactRecoveryOscillations = 1f;
        [Range(0,1)] public float bendingImpactMultiplier = .55f;
        [Range(0,1)] public float safeWaterImpactMultiplier = .3f;
        [Range(0,1)] public float bendingCameraMultiplier = .25f;
        public float SpeedLineStrength { get; private set; }
        public float ShakeStrength { get; private set; }
        public Vector3 CameraOffset { get; private set; }
        public float ImpactOffset { get; private set; }
        FirstPersonMotor motor;PlayerFallDamage landing;CharacterController capsule;StreamManipulator bending;
        int lastLanding,lastReset;
        int lastJump;
        float previousHeight,jumpLaunchHeight;
        bool ordinaryJump;
        float clock,impactAge=float.PositiveInfinity,impactAmplitude;
        void Awake() { Initialize(); }
        public void Initialize()
        {
            if(motor!=null)return;
            motor=GetComponent<FirstPersonMotor>();landing=GetComponent<PlayerFallDamage>();capsule=GetComponent<CharacterController>();bending=GetComponent<StreamManipulator>();
            lastLanding=landing.LandingCount;lastReset=motor.ResetVersion;
            lastJump=motor.JumpCount;previousHeight=transform.position.y;
        }
        void Update() { Simulate(Time.unscaledDeltaTime,Cursor.lockState==CursorLockMode.Locked && Application.isFocused); }
        public void Simulate(float dt,bool captured)
        {
            Initialize();if(dt<=0)return;
            if(lastReset!=motor.ResetVersion){ResetEffects();return;}
            clock+=dt;
            bool newJump=lastJump!=motor.JumpCount;
            if(newJump)
            {lastJump=motor.JumpCount;jumpLaunchHeight=capsule.isGrounded?transform.position.y:previousHeight;ordinaryJump=true;}
            // A buffered jump can be accepted on a grounded contact before its upward move next frame.
            if((capsule.isGrounded&&!newJump)||motor.IsClimbing||transform.position.y<jumpLaunchHeight-.1f)ordinaryJump=false;
            previousHeight=transform.position.y;
            bool freeFall=captured && !capsule.isGrounded && !motor.IsClimbing;
            float lineTarget=showSpeedLines && freeFall?Mathf.InverseLerp(speedLinesStartSpeed,Mathf.Max(speedLinesStartSpeed+.1f,speedLinesFullSpeed),motor.DownwardSpeed):0;
            float shakeTarget=enableFallingShake && freeFall && !(keepOrdinaryJumpsCalm&&ordinaryJump)?Mathf.InverseLerp(shakeStartSpeed,Mathf.Max(shakeStartSpeed+.1f,shakeFullSpeed),motor.DownwardSpeed):0;
            float blend=1-Mathf.Exp(-Mathf.Max(.1f,fadeSpeed)*dt);
            SpeedLineStrength=Mathf.Lerp(SpeedLineStrength,lineTarget,blend);ShakeStrength=Mathf.Lerp(ShakeStrength,shakeTarget,blend);
            if(lastLanding!=landing.LandingCount)
            {
                lastLanding=landing.LandingCount;
                if(enableLandingImpact && captured && landing.LastImpactSpeed>landing.safeImpactSpeed)
                {
                    impactAge=0;
                    impactAmplitude=Mathf.Lerp(minimumImpactOffset,Mathf.Max(minimumImpactOffset,maximumImpactOffset),landing.LastLandingSeverity);
                    if(landing.LastLandingProtected)impactAmplitude*=safeWaterImpactMultiplier;
                    ShakeStrength=0; // Separate the single contact jolt from lingering falling turbulence.
                }
            }
            if(!captured || motor.IsClimbing || !enableLandingImpact){impactAge=float.PositiveInfinity;impactAmplitude=0;}
            impactAge+=dt;
            float duration=Mathf.Max(.06f,impactDuration),hold=Mathf.Clamp(impactContactHold,.034f,duration*.6f);
            float recovery=Mathf.Clamp01((impactAge-hold)/Mathf.Max(.001f,duration-hold));
            float pulse=impactAge<=hold?1:Mathf.Exp(-Mathf.Max(1,impactRecoveryDamping)*recovery)*(1-recovery)*
                Mathf.Cos(recovery*Mathf.PI*2*impactRecoveryOscillations);
            ImpactOffset=impactAge>=duration?0:impactAmplitude*pulse;
            float t=clock*Mathf.Max(.1f,shakeFrequency);
            Vector3 shake=Vector3.zero;
            if(enableFallingShake && ShakeStrength>.0001f)
            {
                Vector3 noise=new Vector3(Mathf.PerlinNoise(t,3.7f)*2-1,(Mathf.PerlinNoise(17.1f,t)*2-1)*.7f,(Mathf.PerlinNoise(t,31.3f)*2-1)*.35f);
                shake=noise*(shakeAmplitude*ShakeStrength);
            }
            float weight=bending!=null && bending.water!=null && bending.water.IsHeld?bendingCameraMultiplier:1;
            float impactWeight=bending!=null&&bending.water!=null&&bending.water.IsHeld?bendingImpactMultiplier:1;
            CameraOffset=shake*weight-Vector3.up*ImpactOffset*impactWeight;
        }
        public void ResetEffects()
        {
            SpeedLineStrength=ShakeStrength=ImpactOffset=0;CameraOffset=Vector3.zero;clock=impactAmplitude=0;impactAge=float.PositiveInfinity;
            if(motor!=null){lastReset=motor.ResetVersion;lastLanding=landing.LandingCount;}
            if(motor!=null){lastJump=motor.JumpCount;previousHeight=transform.position.y;ordinaryJump=false;}
        }
        void OnGUI()
        {
            if(!showSpeedLines || SpeedLineStrength<=.005f || Event.current.type!=EventType.Repaint)return;
            Color colorBefore=GUI.color;Matrix4x4 matrixBefore=GUI.matrix;
            Vector2 centre=new Vector2(Screen.width,Screen.height)*.5f;
            int count=Mathf.Clamp(lineCount,16,64);float density=Mathf.Lerp(Mathf.Min(minimumLineCount,count),count,SpeedLineStrength);
            float turbulence=clock*Mathf.Max(.1f,turbulenceFrequency);
            for(int i=0;i<count;i++)
            {
                // Stable low-discrepancy ranks and coherent noise avoid new objects or random frame jitter.
                float rank=Mathf.Repeat(i*.6180339f,1)*count;float activation=Mathf.Clamp01(density-rank);
                if(activation<=0)continue;
                float noise=Mathf.PerlinNoise(i*.73f,turbulence);
                float angle=(i+.35f+.22f*Mathf.Sin(i*2.39f))*Mathf.PI*2/count+(noise-.5f)*.18f*SpeedLineStrength;
                Vector2 direction=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                float edge=Mathf.Min(centre.x/Mathf.Max(.01f,Mathf.Abs(direction.x)),centre.y/Mathf.Max(.01f,Mathf.Abs(direction.y)));
                float phase=Mathf.Repeat(clock*(.9f+SpeedLineStrength*1.7f)+i*.618f,1);
                Vector2 start=centre+direction*edge*Mathf.Lerp(centreClearFraction,.97f,phase);
                float length=edge*Mathf.Lerp(.07f,maximumLineLength,SpeedLineStrength)*Mathf.Lerp(.6f,1.4f,noise);
                float thickness=Mathf.Max(1,Screen.height/900f*Mathf.Lerp(.8f,maximumLineThickness,SpeedLineStrength)*Mathf.Lerp(.65f,1.3f,noise));
                GUI.matrix=matrixBefore;GUIUtility.RotateAroundPivot(angle*Mathf.Rad2Deg,start);
                Color color=lineColor;color.a*=maximumLineOpacity*SpeedLineStrength*activation*Mathf.Sin(phase*Mathf.PI)*Mathf.Lerp(.45f,1,noise);GUI.color=color;
                GUI.DrawTexture(new Rect(start.x,start.y,length,thickness),Texture2D.whiteTexture);
            }
            GUI.color=colorBefore;GUI.matrix=matrixBefore;
        }
        void OnDisable() { ResetEffects(); }
    }
}
