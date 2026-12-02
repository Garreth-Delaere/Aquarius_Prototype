using System.Collections.Generic;
using UnityEngine;

namespace Aquarius.Prototype
{
    // Presentation only. Reads the approved motor/contact/bob state; never moves player or camera.
    [DefaultExecutionOrder(500)]
    [RequireComponent(typeof(FirstPersonMotor),typeof(PlayerFallDamage))]
    public sealed class PlayerSensoryFeedback : MonoBehaviour
    {
        public bool enableWind=true,enableFootsteps=true,enableLandingParticles=true;
        [Header("Progressive ice crackling")]
        public bool enableFreezingAudio=true;
        [Range(0,1)] public float freezingVolume=.20f;
        [Min(.01f)] public float freezingFade=.06f;
        public AudioClip freezingClip;
        public float FreezingVolume=>crackle!=null?crackle.volume:0;
        AudioSource crackle;StreamManipulator bending;int lastFreezeUpdates;float freezeHang,crackleClock;
        [Range(0,1)] public float maximumWindVolume=.50f;
        [Min(0)] public float windStartSpeed=6,windFullSpeed=24;
        [Min(.01f)] public float windAttack=.18f,windRelease=.035f;
        [Range(0,1)] public float footstepVolume=.12f;
        [Min(.1f)] public float fallbackStride=1.8f;
        [Range(0,1)] public float footstepVariation=.12f;
        [Range(0,64)] public int minimumLandingParticles=10,maximumLandingParticles=40;
        [Min(0)] public float landingParticleThreshold=11;
        public AudioClip windClip,rockStep,grassStep,dirtStep,waterStep;
        public Material landingParticleMaterial;
        public enum SurfaceKind { Rock,Grass,Dirt,Water }
        public SurfaceKind defaultSurface=SurfaceKind.Dirt;
        public SurfaceKind LastSurface { get; private set; }
        public int FootstepCount { get; private set; }
        public int LandingBurstCount { get; private set; }
        public float WindVolume=>wind!=null?wind.volume:0;
        FirstPersonMotor motor;PlayerFallDamage landing;FirstPersonHeadBob bob;PlayerFallPresentation falling;
        CharacterController body;AudioSource wind,steps;ParticleSystem particles;Material particleMaterial;
        readonly List<AudioClip> generated=new List<AudioClip>();
        readonly Dictionary<Collider,SurfaceKind> surfaces=new Dictionary<Collider,SurfaceKind>();
        Vector3 previous;float distance;int lastReset,lastLanding,lastStep;bool initialized;
        void Awake(){Initialize();}
        public void Initialize()
        {
            if(initialized)return;initialized=true;
            motor=GetComponent<FirstPersonMotor>();landing=GetComponent<PlayerFallDamage>();body=GetComponent<CharacterController>();
            bob=GetComponent<FirstPersonHeadBob>();falling=GetComponent<PlayerFallPresentation>();
            wind=NewSource("Falling wind");steps=NewSource("Surface footsteps");
            bending=GetComponent<StreamManipulator>();crackle=NewSource("Travelling freezing crackle");crackle.loop=true;crackle.volume=0;
            crackle.spatialBlend=.65f;crackle.minDistance=2;crackle.maxDistance=24;
            crackle.clip=freezingClip!=null?freezingClip:CreateCrackle();
            wind.loop=true;wind.clip=windClip!=null?windClip:Noise("Placeholder wind",3,0);wind.volume=0;
            if(rockStep==null)rockStep=Noise("Rock step",.11f,1);
            if(grassStep==null)grassStep=Noise("Grass step",.14f,2);
            if(dirtStep==null)dirtStep=Noise("Dirt step",.12f,3);
            if(waterStep==null)waterStep=Noise("Water step",.19f,4);
            var obj=new GameObject("Pooled landing burst");obj.transform.SetParent(transform,false);
            particles=obj.AddComponent<ParticleSystem>();particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=particles.main;main.playOnAwake=false;main.loop=false;main.maxParticles=96;main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.gravityModifier=.7f;main.startLifetime=.4f;var emission=particles.emission;emission.enabled=false;
            var shape=particles.shape;shape.enabled=false;
            var renderer=particles.GetComponent<ParticleSystemRenderer>();renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
            var shader=Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if(shader==null)shader=Shader.Find("Universal Render Pipeline/Unlit");
            if(landingParticleMaterial!=null)renderer.sharedMaterial=landingParticleMaterial;
            else if(shader!=null){particleMaterial=new Material(shader);renderer.sharedMaterial=particleMaterial;}
            ResetFeedback();
        }
        AudioSource NewSource(string name)
        {var obj=new GameObject(name);obj.transform.SetParent(transform,false);var audio=obj.AddComponent<AudioSource>();audio.playOnAwake=false;audio.spatialBlend=0;audio.dopplerLevel=0;return audio;}
        AudioClip Noise(string name,float seconds,int kind)
        {
            const int rate=16000;int count=Mathf.CeilToInt(seconds*rate);var samples=new float[count];var random=new System.Random(7301+kind);float filtered=0;
            for(int i=0;i<count;i++)
            {
                float n=(float)random.NextDouble()*2-1;filtered=Mathf.Lerp(filtered,n,kind==2?.65f:.16f);
                float t=i/(float)(count-1);float envelope=kind==0?1:Mathf.Min(1,t*40)*Mathf.Exp(-t*(kind==4?4:8))*(1-t);
                float tone=kind==1?Mathf.Sin(i*.12f)*Mathf.Exp(-t*12)*.25f:kind==4?Mathf.Sin(i*(.04f+.03f*t))*.15f:0;
                samples[i]=(filtered+tone)*envelope*.7f;
            }
            // Very short zero-ended loop fades avoid a waveform discontinuity/click.
            if(kind==0)for(int i=0;i<160;i++){float gain=Mathf.Sin(i/159f*Mathf.PI*.5f);samples[i]*=gain;samples[count-1-i]*=gain;}
            var clip=AudioClip.Create(name,count,1,rate,false);clip.SetData(samples,0);generated.Add(clip);return clip;
        }
        AudioClip CreateCrackle()
        {
            const int rate=16000;var samples=new float[rate*2];var random=new System.Random(9417);
            for(int eventIndex=0;eventIndex<70;eventIndex++)
            {
                int start=random.Next(160,samples.Length-1500);float frequency=900+(float)random.NextDouble()*2900;
                float strength=.10f+(float)random.NextDouble()*.26f;
                for(int i=0;i<1200;i++)
                {
                    float t=i/(float)rate,envelope=Mathf.Exp(-t*95)*Mathf.Min(1,i/12f);
                    samples[start+i]+=((float)random.NextDouble()*2-1+Mathf.Sin(t*frequency*Mathf.PI*2)*.6f)*envelope*strength;
                }
            }
            for(int i=0;i<samples.Length;i++)samples[i]=Mathf.Clamp(samples[i],-.7f,.7f);
            var clip=AudioClip.Create("Placeholder crystalline crackle",samples.Length,1,rate,false);clip.SetData(samples,0);generated.Add(clip);return clip;
        }
        void LateUpdate(){Simulate(Time.deltaTime,Application.isFocused&&Cursor.lockState==CursorLockMode.Locked);}
        public void Simulate(float dt,bool captured)
        {
            Initialize();if(dt<=0)return;
            Vector3 displacement=transform.position-previous;previous=transform.position;
            if(lastReset!=motor.ResetVersion||displacement.sqrMagnitude>16){ResetFeedback();return;}
            crackleClock+=dt;freezeHang=Mathf.Max(0,freezeHang-dt);
            var water=bending!=null?bending.water:null;
            if(water!=null&&water.ProgressiveGeometryUpdates!=lastFreezeUpdates)
            {lastFreezeUpdates=water.ProgressiveGeometryUpdates;freezeHang=.13f;crackle.transform.position=water.LastFreezeFront;}
            bool transforming=captured&&enableFreezingAudio&&bending!=null&&water!=null&&((bending.IsFreezingInputHeld&&water.IsHeld)||(bending.IsGuidedInputHeld&&bending.GuidedFrontAvailable))&&freezeHang>0;
            if(transforming&&!crackle.isPlaying)crackle.Play();
            crackle.volume=Mathf.Lerp(crackle.volume,transforming?freezingVolume:0,1-Mathf.Exp(-dt/Mathf.Max(.01f,freezingFade)));
            crackle.pitch=1+Mathf.Sin(crackleClock*1.73f)*.035f;
            if(!transforming&&crackle.volume<.001f){crackle.volume=0;crackle.Stop();}
            bool ground=body.enabled&&body.isGrounded&&!motor.IsClimbing;
            float speed=Vector3.ProjectOnPlane(displacement,Vector3.up).magnitude/dt;
            float target=enableWind&&captured&&!ground&&!motor.IsClimbing?Mathf.InverseLerp(windStartSpeed,Mathf.Max(windStartSpeed+.1f,windFullSpeed),motor.DownwardSpeed):0;
            // Reuse ordinary/buffered jump suppression from the existing falling presentation.
            if(falling!=null)target*=Mathf.Clamp01(falling.ShakeStrength*4);
            if(enableWind&&captured&&!wind.isPlaying)wind.Play();
            wind.volume=Mathf.Lerp(wind.volume,target*maximumWindVolume,1-Mathf.Exp(-dt/Mathf.Max(.01f,target>0?windAttack:windRelease)));
            if(!captured){wind.volume=0;wind.Stop();}
            if(landing.LandingCount!=lastLanding)
            {
                lastLanding=landing.LandingCount;
                if(captured&&enableLandingParticles&&landing.LastImpactSpeed>landingParticleThreshold)
                    Burst(landing.LastContactPoint,landing.LastLandingSeverity,landing.LastLandingProtected?SurfaceKind.Water:ContactSurface());
            }
            int step=bob!=null?bob.StepCount:lastStep;
            if(captured&&enableFootsteps&&ground&&!motor.IsSliding&&speed>.1f&&displacement.y/dt<.5f)
            {
                distance+=Vector3.ProjectOnPlane(displacement,Vector3.up).magnitude;
                bool tick=bob!=null&&bob.enableHeadBob?step!=lastStep:distance>=fallbackStride;
                if(tick){distance=0;PlayFootstep(ContactSurface());}
            }
            else distance=0;
            lastStep=step;
        }
        SurfaceKind ContactSurface()
        {
            Vector3 feet=body.bounds.center;feet.y=body.bounds.min.y;
            return Physics.Raycast(feet+Vector3.up*.15f,Vector3.down,out var hit,.55f,~0,QueryTriggerInteraction.Ignore)?ClassifyHit(hit):defaultSurface;
        }
        public SurfaceKind ClassifyHit(RaycastHit hit)
        {
            var mesh=hit.collider as MeshCollider;var renderer=hit.collider.GetComponent<Renderer>();
            if(mesh!=null&&mesh.sharedMesh!=null&&renderer!=null&&hit.triangleIndex>=0)
            {
                var materials=renderer.sharedMaterials;int triangle=hit.triangleIndex;
                // Submeshes are contiguous in the collider's triangle stream. Only queried on a step/landing.
                if(materials.Length>1)for(int i=0;i<mesh.sharedMesh.subMeshCount;i++)
                {
                    int count=(int)mesh.sharedMesh.GetIndexCount(i)/3;
                    if(triangle<count)
                    {if(i<materials.Length&&materials[i]!=null)return ClassifyLabel(materials[i].name.ToLowerInvariant(),Classify(hit.collider));break;}
                    triangle-=count;
                }
            }
            return Classify(hit.collider);
        }
        static SurfaceKind ClassifyLabel(string label,SurfaceKind fallback)
        {
            if(label.Contains("grass")||label.Contains("grounddetail"))return SurfaceKind.Grass;
            if(label.Contains("rock")||label.Contains("stone"))return SurfaceKind.Rock;
            if(label.Contains("water")||label.Contains("pond")||label.Contains("puddle"))return SurfaceKind.Water;
            if(label.Contains("dirt")||label.Contains("soil")||label.Contains("sand"))return SurfaceKind.Dirt;
            return fallback;
        }
        public SurfaceKind Classify(Collider collider)
        {
            if(collider==null)return defaultSurface;if(surfaces.TryGetValue(collider,out var cached))return cached;
            string label=collider.name.ToLowerInvariant();var renderer=collider.GetComponent<Renderer>();
            if(renderer!=null&&renderer.sharedMaterial!=null)label+=" "+renderer.sharedMaterial.name.ToLowerInvariant();
            SurfaceKind kind=defaultSurface;
            if(collider.GetComponentInParent<FrozenWaterStructure>()!=null)kind=SurfaceKind.Rock;
            else if(collider.GetComponentInParent<WaterSource>()!=null||label.Contains("pond")||label.Contains("puddle")||label.Contains("water"))kind=SurfaceKind.Water;
            else if(collider.GetComponentInParent<FrozenWaterStructure>()!=null||label.Contains("rock")||label.Contains("stone")||label.Contains("cave")||label.Contains("mesa"))kind=SurfaceKind.Rock;
            else if(label.Contains("grass"))kind=SurfaceKind.Grass;
            else if(label.Contains("dirt")||label.Contains("soil")||label.Contains("sand"))kind=SurfaceKind.Dirt;
            kind=ClassifyLabel(label,kind);
            if(collider.GetComponentInParent<FrozenWaterStructure>()!=null)kind=SurfaceKind.Rock;
            // Keep runtime ice/pool destruction out of the cache; static scene surfaces are stable.
            if(collider.GetComponentInParent<FrozenWaterStructure>()==null&&surfaces.Count<512)surfaces[collider]=kind;
            return kind;
        }
        void PlayFootstep(SurfaceKind kind)
        {
            LastSurface=kind;FootstepCount++;steps.pitch=Random.Range(1-footstepVariation,1+footstepVariation);
            var clip=kind==SurfaceKind.Rock?rockStep:kind==SurfaceKind.Grass?grassStep:kind==SurfaceKind.Water?waterStep:dirtStep;
            steps.PlayOneShot(clip,footstepVolume*Random.Range(.85f,1));
        }
        public void Burst(Vector3 point,float severity,SurfaceKind kind)
        {
            if(!enableLandingParticles)return;Initialize();LastSurface=kind;LandingBurstCount++;
            int count=Mathf.RoundToInt(Mathf.Lerp(minimumLandingParticles,maximumLandingParticles,Mathf.Clamp01(severity)));
            Color color=kind==SurfaceKind.Water?new Color(.4f,.8f,1,.7f):kind==SurfaceKind.Grass?new Color(.35f,.38f,.18f,.75f):new Color(.45f,.36f,.25f,.75f);
            for(int i=0;i<count;i++)
            {
                float angle=i*2.399963f;var outward=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                var emit=new ParticleSystem.EmitParams{position=point+Vector3.up*.07f+outward*.2f,velocity=outward*Random.Range(.8f,2.2f)+Vector3.up*Random.Range(.6f,1.8f),startLifetime=Random.Range(.2f,.55f),startSize=Random.Range(.025f,.09f),startColor=color};
                particles.Emit(emit,1);
            }
        }
        public void ResetFeedback()
        {
            previous=transform.position;distance=0;lastReset=motor.ResetVersion;lastLanding=landing.LandingCount;lastStep=bob!=null?bob.StepCount:0;
            if(crackle!=null){crackle.volume=0;crackle.Stop();}freezeHang=0;lastFreezeUpdates=bending!=null&&bending.water!=null?bending.water.ProgressiveGeometryUpdates:0;
            if(wind!=null){wind.volume=0;wind.Stop();}if(steps!=null)steps.Stop();if(particles!=null)particles.Clear();
        }
        void OnDisable(){if(initialized)ResetFeedback();}
        static void Dispose(Object obj){if(Application.isPlaying)Destroy(obj);else DestroyImmediate(obj);}
        void OnDestroy(){foreach(var clip in generated)Dispose(clip);if(particleMaterial!=null)Dispose(particleMaterial);}
    }
}
