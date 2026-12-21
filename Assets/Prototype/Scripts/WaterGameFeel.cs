using UnityEngine;
namespace Aquarius.Prototype
{
    // One bounded presentation pool owned by the player. Effects never create gameplay water.
    [DefaultExecutionOrder(460)]
    public sealed class WaterGameFeel : MonoBehaviour
    {
        public enum Impact { Lake, Melt, Steam, Defeat, WaterPush, FreezeAttack, PlayerHurt, Revival, WitheredBreak, WitheredAttack, Shove, Dodge, Soil }
        [Range(.03f,.06f)] public float hitstopDuration=.045f;
        [Min(0)] public float cameraImpulse=.055f;
        [Range(0,1)] public float impactVolume=.65f;
        [Header("Hard liquid impacts — shared crowd limits")]
        [Range(.015f,.06f)] public float hardHitstopDuration=.028f;
        [Range(.05f,.3f)] public float hardFeedbackInterval=.1f;
        [Min(0)] public float hardCameraImpulse=.09f;
        public int HardWaterImpactCount {get;private set;}
        public int HardCameraBurstCount {get;private set;}
        float hardFeedbackGate,hardSplashGate;
        Vector3 hardDirection=Vector3.up;
        bool hardDirectionalImpulse;
        public Material particleMaterial;
        public int ImpactCount { get; private set; }
        public int HitstopCount { get; private set; }
        // Optional capture/feedback observer; no audio is generated or routed by subscribers.
        public event System.Action<AudioClip,float,float> SoundPlayed;
        [Range(.03f,.2f)] public float freezingFeedbackCooldown=.08f;
        public Vector3 CameraOffset {get;private set;}
        public bool StoppingTime=>stopRemaining>0;
        ParticleSystem pool,shards;Texture2D softTexture;Mesh shardMesh;Material shardMaterial;AudioSource sound;AudioClip[] clips;
        LineRenderer[] ripples;bool[] fracture;float[] rippleAge;Vector3[] rippleCentre;
        float stopRemaining,previousScale=1,impulseAge=10,impulseStrength,freezeSoundCooldown,hitstopCooldown;
        PlayerFallDamage fall;FirstPersonMotor motor;int landingVersion,resetVersion;Material ownedMaterial;
        void Awake(){Initialize();}
        public void Initialize()
        {
            if(pool!=null)return;motor=GetComponent<FirstPersonMotor>();fall=GetComponent<PlayerFallDamage>();
            if(fall!=null)landingVersion=fall.LandingCount;if(motor!=null)resetVersion=motor.ResetVersion;
            var go=new GameObject("Bounded water-impact feedback");go.transform.SetParent(transform,false);
            pool=go.AddComponent<ParticleSystem>();pool.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=pool.main;main.playOnAwake=false;main.loop=false;main.maxParticles=256;main.simulationSpace=ParticleSystemSimulationSpace.World;main.useUnscaledTime=true;
            var em=pool.emission;em.enabled=false;var shape=pool.shape;shape.enabled=false;
            var renderer=pool.GetComponent<ParticleSystemRenderer>();renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
            ownedMaterial=particleMaterial!=null?new Material(particleMaterial):new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));ownedMaterial.SetColor("_BaseColor",Color.white);
            softTexture=new Texture2D(32,32,TextureFormat.RGBA32,false);var pixels=new Color[1024];for(int y=0;y<32;y++)for(int x=0;x<32;x++){float r=new Vector2((x-15.5f)/15.5f,(y-15.5f)/15.5f).magnitude;pixels[y*32+x]=new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-r*r),2));}softTexture.SetPixels(pixels);softTexture.Apply(false,true);ownedMaterial.SetTexture("_BaseMap",softTexture);
            ownedMaterial.SetFloat("_Surface",1);ownedMaterial.SetFloat("_SrcBlend",(float)UnityEngine.Rendering.BlendMode.SrcAlpha);ownedMaterial.SetFloat("_DstBlend",(float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);ownedMaterial.SetFloat("_ZWrite",0);ownedMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");ownedMaterial.renderQueue=3000;renderer.sharedMaterial=ownedMaterial;
            var bits=new GameObject("Pooled decorative ice fragments");bits.transform.SetParent(go.transform,false);shards=bits.AddComponent<ParticleSystem>();shards.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var sm=shards.main;sm.playOnAwake=false;sm.loop=false;sm.maxParticles=32;sm.simulationSpace=ParticleSystemSimulationSpace.World;sm.useUnscaledTime=true;sm.gravityModifier=1;var se=shards.emission;se.enabled=false;var ss=shards.shape;ss.enabled=false;
            shardMaterial=new Material(ownedMaterial);shardMaterial.SetTexture("_BaseMap",Texture2D.whiteTexture);shardMesh=WaterDropletRenderer.CreateDroplet(0);var sr=shards.GetComponent<ParticleSystemRenderer>();sr.renderMode=ParticleSystemRenderMode.Mesh;sr.mesh=shardMesh;sr.sharedMaterial=shardMaterial;sr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            sound=go.AddComponent<AudioSource>();sound.playOnAwake=false;sound.spatialBlend=.35f;sound.minDistance=3;sound.maxDistance=30;sound.dopplerLevel=0;
            clips=new AudioClip[13];for(int i=0;i<clips.Length;i++)clips[i]=MakeSound(i);
            ripples=new LineRenderer[3];fracture=new bool[3];rippleAge=new float[3];rippleCentre=new Vector3[3];
            for(int i=0;i<3;i++){var r=new GameObject("Pooled water ripple").AddComponent<LineRenderer>();r.transform.SetParent(go.transform,false);r.sharedMaterial=shardMaterial;r.positionCount=48;r.loop=true;r.widthMultiplier=.08f;r.useWorldSpace=true;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.enabled=false;ripples[i]=r;rippleAge[i]=10;}
        }
        AudioClip MakeSound(int kind)
        {
            const int rate=22050;float duration=kind==0?1.1f:kind==1?.55f:.7f;var data=new float[Mathf.CeilToInt(rate*duration)];var rng=new System.Random(1700+kind);float filtered=0;
            for(int i=0;i<data.Length;i++){float t=i/(float)rate;float noise=(float)rng.NextDouble()*2-1;filtered=Mathf.Lerp(filtered,noise,.12f);float envelope=Mathf.Min(1,t*150)*Mathf.Exp(-t*(kind==0?5:8));float bass=Mathf.Sin(2*Mathf.PI*(kind==1?85:55)*t)*.6f;float crystals=kind==1?Mathf.Sin(t*2900)*Mathf.Exp(-t*15)*.25f:0;float hiss=kind>=2?noise*.45f:filtered*.7f;data[i]=Mathf.Clamp((bass+hiss+crystals)*envelope,-.9f,.9f);}
            if(kind==5)for(int i=0;i<data.Length;i++){float t=i/(float)rate;data[i]=Mathf.Clamp(data[i]+Mathf.Sin(t*4200)*Mathf.Exp(-t*18)*.22f+Mathf.Sin(t*480)*Mathf.Exp(-t*11)*.4f,-.95f,.95f);}
            if(kind>=6)for(int i=0;i<data.Length;i++){float t=i/(float)rate;float n=(float)rng.NextDouble()*2-1;float env=Mathf.Exp(-t*(kind==7?4:12))*Mathf.Min(1,t*120);data[i]=kind==7?(Mathf.Sin(t*1500)+Mathf.Sin(t*1900))*.18f*env:((kind==8?n*.65f:n*.2f)+Mathf.Sin(t*(kind==6?210:kind==8?850:330))*.3f)*env;}
            var clip=AudioClip.Create("Water impact "+kind,data.Length,1,rate,false);clip.SetData(data,0);return clip;
        }
        public void Emit(Impact kind,Vector3 position,float strength=1)
        {
            Initialize();ImpactCount++;sound.transform.position=position;sound.pitch=Random.Range(.92f,1.08f);
            bool freeze=kind==Impact.FreezeAttack;
            if(!freeze||freezeSoundCooldown<=0){float volume=impactVolume*Mathf.Clamp01(strength);sound.PlayOneShot(clips[(int)kind],volume);SoundPlayed?.Invoke(clips[(int)kind],volume,sound.pitch);if(freeze){sound.PlayOneShot(clips[(int)Impact.WitheredBreak],impactVolume*.35f);SoundPlayed?.Invoke(clips[(int)Impact.WitheredBreak],impactVolume*.35f,sound.pitch);freezeSoundCooldown=freezingFeedbackCooldown;}}
            if(kind==Impact.PlayerHurt||kind==Impact.Revival||kind==Impact.WitheredAttack||kind==Impact.Shove||kind==Impact.Dodge){if(kind==Impact.PlayerHurt){hardDirectionalImpulse=false;impulseAge=0;impulseStrength=cameraImpulse*.35f;}return;}
            bool steam=kind==Impact.Steam||kind==Impact.Defeat;int count=kind==Impact.Soil?22:freeze?64:kind==Impact.WitheredBreak?28:kind==Impact.Lake?110:kind==Impact.Defeat?64:kind==Impact.Melt?48:kind==Impact.WaterPush?Mathf.RoundToInt(Mathf.Lerp(10,52,Mathf.Clamp01(strength))):26;
            for(int i=0;i<count;i++){float a=i*2.399963f;var outward=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));var p=new ParticleSystem.EmitParams{position=position+Vector3.up*.12f+outward*Random.Range(0,.35f),velocity=outward*Random.Range(.7f,kind==Impact.Lake?5:2)+Vector3.up*Random.Range(steam?1:1.2f,steam?3:5),startSize=Random.Range(steam?.24f:.06f,steam?.65f:kind==Impact.Lake?.35f:kind==Impact.WaterPush?Mathf.Lerp(.18f,.3f,Mathf.Clamp01(strength)):.18f),startLifetime=Random.Range(.35f,steam?1.5f:.85f),startColor=steam?new Color(.85f,.88f,.9f,.8f):new Color(.25f,.75f,1,.9f)};if(freeze||kind==Impact.WitheredBreak||kind==Impact.Soil){p.startColor=kind==Impact.Soil||i%3==0?new Color(.26f,.19f,.1f):new Color(.6f,.87f,.95f);p.startSize=Random.Range(.06f,.19f);p.startLifetime=Random.Range(.25f,.85f);}pool.Emit(p,1);}
            if(kind==Impact.Lake)for(int i=0;i<3;i++){fracture[i]=false;ripples[i].positionCount=48;ripples[i].loop=true;rippleAge[i]=-i*.12f;rippleCentre[i]=position+Vector3.up*.07f;ripples[i].enabled=true;}
            if(kind==Impact.Melt||freeze)for(int k=0;k<(freeze?14:24);k++){var bit=new ParticleSystem.EmitParams{position=position+Random.insideUnitSphere*.3f,velocity=Random.insideUnitSphere*3+Vector3.up*2,startSize=Random.Range(.06f,.15f),startLifetime=Random.Range(.3f,.7f),startColor=new Color(.4f,.85f,1),rotation3D=Random.insideUnitSphere*180};shards.Emit(bit,1);}
            if(kind==Impact.Melt)for(int i=0;i<3;i++){fracture[i]=true;rippleAge[i]=0;var r=ripples[i];r.positionCount=6;r.loop=false;r.enabled=true;float a=i*2.0944f;var direction=new Vector3(Mathf.Cos(a),.12f,Mathf.Sin(a));var side=Vector3.Cross(Vector3.up,direction);for(int k=0;k<6;k++)r.SetPosition(k,position+direction*k*.35f+side*(k%2==0?-.12f:.12f));}
            if(kind!=Impact.WaterPush){hardDirectionalImpulse=false;impulseAge=0;impulseStrength=cameraImpulse*(kind==Impact.Steam?.3f:freeze?.65f:1)*Mathf.Clamp01(strength);}
            if((kind==Impact.Melt||kind==Impact.Defeat||freeze)&&Application.isPlaying&&Time.timeScale>0&&(!freeze||hitstopCooldown<=0)&&(motor==null||motor.GetComponent<CombatSurvival>()==null||!motor.GetComponent<CombatSurvival>().IsDead))
            {if(stopRemaining<=0)previousScale=Time.timeScale;stopRemaining=Mathf.Clamp(hitstopDuration,.03f,.06f);Time.timeScale=0;HitstopCount++;if(freeze)hitstopCooldown=freezingFeedbackCooldown;}
        }
        [Header("Scored water strike detail — shared existing 256-particle pool")]
        [Range(.02f,.15f)] public float scoredSplashInterval=.05f;
        float scoredSplashClock;
        public int ScoredSplashCount {get;private set;}
        public void WaterStrike(Vector3 point,Vector3 direction,WaterImpactTier tier,WaterImpactTuning tuning){
            Initialize();if(scoredSplashClock>0)return;scoredSplashClock=scoredSplashInterval;ScoredSplashCount++;
            int count=tier==WaterImpactTier.Weak?5:tier==WaterImpactTier.Solid?13:24;
            Color color=tuning!=null?tuning.ColorFor(tier):new Color(.55f,.85f,1);color.a=.8f;
            var axis=direction.sqrMagnitude>.01f?direction.normalized:Vector3.up;
            for(int i=0;i<count;i++){var p=new ParticleSystem.EmitParams{position=point+Random.insideUnitSphere*.1f,velocity=axis*Random.Range(.4f,tier==WaterImpactTier.Powerful?5:2)+Random.insideUnitSphere*(tier==WaterImpactTier.Powerful?3:1.2f),startSize=Random.Range(.045f,tier==WaterImpactTier.Powerful?.17f:.09f),startLifetime=Random.Range(.15f,.4f),startColor=color};pool.Emit(p,1);}
        }
        public void HardWaterImpact(Vector3 point,Vector3 direction,float strength){
            Initialize();HardWaterImpactCount++;
            // Every scored hit gets a local splash. Audio and camera/time impulses coalesce across a crowd.
            if(hardSplashGate<=0){Emit(Impact.WaterPush,point,Mathf.Lerp(.6f,1,Mathf.Clamp01(strength)));hardSplashGate=.025f;}
            else for(int i=0;i<10;i++){var p=new ParticleSystem.EmitParams{position=point+Random.insideUnitSphere*.12f,velocity=Random.insideUnitSphere*2.6f+Vector3.up,startSize=Random.Range(.1f,.25f),startLifetime=Random.Range(.25f,.6f),startColor=new Color(.25f,.75f,1,.9f)};pool.Emit(p,1);}
            if(hardFeedbackGate>0)return;
            hardFeedbackGate=Mathf.Max(.05f,hardFeedbackInterval);HardCameraBurstCount++;
            hardDirection=transform.InverseTransformDirection(direction.normalized);
            hardDirection=Vector3.ClampMagnitude(hardDirection+Vector3.up*.35f,1);
            impulseAge=0;impulseStrength=hardCameraImpulse*Mathf.Lerp(.55f,1,Mathf.Clamp01(strength));hardDirectionalImpulse=true;
            var survival=motor!=null?motor.GetComponent<CombatSurvival>():null;
            if(Application.isPlaying&&Time.timeScale>0&&(survival==null||!survival.IsDead)){
                if(stopRemaining<=0)previousScale=Time.timeScale;
                stopRemaining=Mathf.Clamp(hardHitstopDuration,.015f,.06f);Time.timeScale=0;HitstopCount++;
            }
        }
        float liquidMotionGate;
        // Reuses a quiet existing water clip. No particles, shake, hitstop or gameplay events.
        public void LiquidMotion(Vector3 point,float speed,int quantity,float intensity){
            Initialize();if(Time.time<liquidMotionGate||quantity<=0)return;liquidMotionGate=Time.time+.4f;
            sound.transform.position=point;float volume=.055f*impactVolume*Mathf.Clamp01(speed/12)*Mathf.Sqrt(Mathf.Clamp01(quantity/160f))*intensity;
            sound.PlayOneShot(clips[(int)Impact.WaterPush],volume);
            SoundPlayed?.Invoke(clips[(int)Impact.WaterPush],volume,sound.pitch);
        }
        void LateUpdate(){Simulate(Time.unscaledDeltaTime);}
        public void Simulate(float dt)
        {
            Initialize();scoredSplashClock=Mathf.Max(0,scoredSplashClock-dt);hardFeedbackGate=Mathf.Max(0,hardFeedbackGate-dt);hardSplashGate=Mathf.Max(0,hardSplashGate-dt);freezeSoundCooldown=Mathf.Max(0,freezeSoundCooldown-dt);hitstopCooldown=Mathf.Max(0,hitstopCooldown-dt);if(motor!=null&&resetVersion!=motor.ResetVersion){resetVersion=motor.ResetVersion;ResetFeedback();}
            if(fall!=null&&landingVersion!=fall.LandingCount){landingVersion=fall.LandingCount;if(fall.LastLandingProtected&&fall.LastImpactSpeed>9)Emit(Impact.Lake,fall.LastContactPoint);}
            if(stopRemaining>0){stopRemaining-=Mathf.Max(0,dt);if(stopRemaining<=0&&Time.timeScale==0)Time.timeScale=previousScale;}
            impulseAge+=dt;CameraOffset=impulseAge<.35f?(hardDirectionalImpulse?hardDirection:Vector3.up)*(-Mathf.Cos(impulseAge*28)*Mathf.Exp(-impulseAge*14)*impulseStrength):Vector3.zero;
            for(int j=0;j<3;j++){rippleAge[j]+=dt;float t=rippleAge[j];if(fracture[j]){ripples[j].enabled=t<.22f;ripples[j].widthMultiplier=.06f*Mathf.Clamp01(1-t/.22f);continue;}ripples[j].enabled=t>=0&&t<1.6f;if(!ripples[j].enabled)continue;float radius=.35f+t*4;ripples[j].widthMultiplier=.08f*(1-t/1.6f);for(int i=0;i<48;i++){float a=i*Mathf.PI*2/48;ripples[j].SetPosition(i,rippleCentre[j]+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*radius);}}
        }
        public void ResetFeedback(){liquidMotionGate=0;if(stopRemaining>0&&Time.timeScale==0)Time.timeScale=previousScale;scoredSplashClock=0;stopRemaining=freezeSoundCooldown=hitstopCooldown=hardFeedbackGate=hardSplashGate=0;hardDirectionalImpulse=false;CameraOffset=Vector3.zero;impulseAge=10;if(pool!=null)pool.Clear();if(shards!=null)shards.Clear();if(sound!=null)sound.Stop();if(ripples!=null)for(int i=0;i<3;i++){rippleAge[i]=10;ripples[i].enabled=false;}if(fall!=null)landingVersion=fall.LandingCount;}
        void OnDisable(){ResetFeedback();}
        void OnDestroy(){ResetFeedback();if(clips!=null)foreach(var c in clips)Dispose(c);if(ownedMaterial!=null)Dispose(ownedMaterial);if(shardMaterial!=null)Dispose(shardMaterial);if(shardMesh!=null)Dispose(shardMesh);if(softTexture!=null)Dispose(softTexture);}
        static void Dispose(Object o){if(Application.isPlaying)Destroy(o);else DestroyImmediate(o);}
    }
}
