using UnityEngine;
namespace Aquarius.Prototype
{
    // Shared, bounded spatial voices and decorative debris. No per-creature clip allocation.
    public sealed class WitheredSoundscape : MonoBehaviour
    {
        public enum Sound { Moan,Breath,Cry,Twig,Fracture,Freezing,Lethal,Rattle,Stone,Scrape }
        [Range(2,12)] public int maximumVoices=8;
        [Range(0,1)] public float volume=.55f;
        [Range(0,1)] public float lowImpactBlend=.55f;
        [Range(45,120)] public float impactBassFrequency=72;
        public Material dustMaterial,branchMaterial;
        public int PlayedCount {get;private set;}
        public int ActiveVoices {get{int n=0;if(voices!=null)foreach(var v in voices)if(v.isPlaying)n++;return n;}}
        AudioSource[] voices;float[] ends;int[] priorities;AudioClip[,] clips;float clock,ambientGate;
        public float SanctuaryGain {get;set;}=1;
        float[] voiceLevels;
        ParticleSystem dust,bits;Material ownedDust;Mesh chipMesh;bool ready;int variant;
        void Awake(){Initialize();}
        public void Initialize(){
            if(ready)return;ready=true;voices=new AudioSource[Mathf.Clamp(maximumVoices,2,12)];ends=new float[voices.Length];priorities=new int[voices.Length];clips=new AudioClip[10,3];
            for(int i=0;i<voices.Length;i++){var go=new GameObject("Pooled Withered spatial voice "+i);go.transform.SetParent(transform,false);var v=go.AddComponent<AudioSource>();v.playOnAwake=false;v.spatialBlend=1;v.dopplerLevel=0;v.minDistance=2;v.maxDistance=36;v.rolloffMode=AudioRolloffMode.Linear;voices[i]=v;}
            for(int kind=0;kind<10;kind++)for(int take=0;take<3;take++)clips[kind,take]=Make((Sound)kind,take);
            ownedDust=dustMaterial!=null?new Material(dustMaterial):new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            ownedDust.SetColor("_BaseColor",Color.white);ownedDust.SetFloat("_Surface",1);ownedDust.SetFloat("_SrcBlend",5);ownedDust.SetFloat("_DstBlend",10);ownedDust.SetFloat("_ZWrite",0);ownedDust.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");ownedDust.renderQueue=3000;
            dust=Particles("Bounded dry dust",128);dust.GetComponent<ParticleSystemRenderer>().sharedMaterial=ownedDust;
            bits=Particles("Bounded wood/stone chips",48);var r=bits.GetComponent<ParticleSystemRenderer>();r.renderMode=ParticleSystemRenderMode.Mesh;chipMesh=WaterDropletRenderer.CreateDroplet(0);r.mesh=chipMesh;r.sharedMaterial=branchMaterial!=null?branchMaterial:ownedDust;
        }
        ParticleSystem Particles(string name,int max){var go=new GameObject(name);go.transform.SetParent(transform,false);var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var m=ps.main;m.playOnAwake=false;m.loop=false;m.maxParticles=max;m.simulationSpace=ParticleSystemSimulationSpace.World;m.gravityModifier=.8f;var em=ps.emission;em.enabled=false;var sh=ps.shape;sh.enabled=false;var r=ps.GetComponent<ParticleSystemRenderer>();r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;return ps;}
        void Update(){Simulate(Time.deltaTime);}
        public void Simulate(float dt){clock+=Mathf.Max(0,dt);ambientGate=Mathf.Max(0,ambientGate-dt);if(voices!=null&&voiceLevels!=null)for(int i=0;i<voices.Length;i++)voices[i].volume=voiceLevels[i]*Mathf.Clamp01(SanctuaryGain);}
        public bool Play(Sound kind,Vector3 position,float strength=1,float pitchScale=1){
            Initialize();int priority=kind<=Sound.Cry?0:kind==Sound.Lethal?3:2;
            if(priority==0&&ambientGate>0)return false;
            int free=-1;float oldest=float.MaxValue;for(int i=0;i<voices.Length;i++){if(ends[i]<=clock){free=i;break;}if(priority>priorities[i]&&ends[i]<oldest){oldest=ends[i];free=i;}}
            if(free<0)return false;var source=voices[free];source.Stop();source.transform.position=position;source.clip=clips[(int)kind,variant++%3];source.pitch=Mathf.Clamp(pitchScale,.5f,1.5f)*Random.Range(.92f,1.08f);if(voiceLevels==null)voiceLevels=new float[voices.Length];voiceLevels[free]=volume*Mathf.Clamp01(strength)*(priority==0?.62f:1);source.volume=voiceLevels[free]*Mathf.Clamp01(SanctuaryGain);source.Play();ends[free]=clock+source.clip.length/source.pitch;priorities[free]=priority;PlayedCount++;if(priority==0)ambientGate=.28f;return true;
        }
        public void Debris(Vector3 at,float strength=1,bool stone=false){Initialize();int count=Mathf.RoundToInt(Mathf.Lerp(7,18,Mathf.Clamp01(strength)));for(int i=0;i<count;i++){var p=new ParticleSystem.EmitParams{position=at+Vector3.up*.1f+Random.insideUnitSphere*.18f,velocity=Random.insideUnitSphere*1.6f+Vector3.up*1.2f,startSize=Random.Range(.09f,.22f),startLifetime=Random.Range(.25f,.65f),startColor=stone?new Color(.44f,.38f,.3f,.55f):new Color(.32f,.24f,.13f,.5f)};dust.Emit(p,1);if(i<7){p.startSize3D=new Vector3(.045f,Random.Range(.12f,.25f),.045f);p.startColor=new Color(.27f,.225f,.16f);p.startLifetime=.7f;bits.Emit(p,1);}}}
        AudioClip Make(Sound kind,int take){const int rate=22050;bool vocal=kind<=Sound.Cry;float duration=vocal?(kind==Sound.Cry?1.6f:1.9f):kind==Sound.Freezing?1.15f:kind==Sound.Lethal?1.0f:.55f;var data=new float[Mathf.CeilToInt(rate*duration)];var rng=new System.Random(3503+(int)kind*17+take*97);float low=0,phase=0;
            for(int i=0;i<data.Length;i++){float t=i/(float)rate;float n=(float)rng.NextDouble()*2-1;low=Mathf.Lerp(low,n,.045f);float u=t/duration;float sample;
                if(vocal){float f=(kind==Sound.Cry?155:kind==Sound.Breath?74:92)+take*7+Mathf.Sin(t*5)*8-35*u;phase+=2*Mathf.PI*f/rate;float throat=Mathf.Sin(phase)+.35f*Mathf.Sin(phase*2)+.18f*Mathf.Sin(phase*3);float vowel=Mathf.Sin(t*(kind==Sound.Cry?1800:1100))*.12f+Mathf.Sin(t*3200)*.05f;sample=(throat*.27f+vowel+low*.7f+n*(kind==Sound.Breath?.2f:.035f))*Mathf.Pow(Mathf.Sin(Mathf.PI*u),1.4f)*(1+.12f*Mathf.Sin(t*19));}
                else {float decay=kind==Sound.Lethal?5:kind==Sound.Freezing?3:kind==Sound.Fracture?8:15;float impact=Mathf.Exp(-t*decay)*Mathf.Min(1,t*250);float cracks=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*(kind==Sound.Freezing?38:63)+take)),16);float bass=Mathf.Sin(t*(kind==Sound.Twig?1800:kind==Sound.Stone?190:430));sample=(n*(.22f+cracks*.8f)+bass*.23f+low*.5f)*impact;if(kind==Sound.Freezing)sample+=(Mathf.Sin(t*(1300+t*450))*.12f+n*cracks*.4f)*(.2f+.8f*u)*Mathf.Min(1,(1-u)*12);if(kind==Sound.Rattle)sample=(n*.3f+Mathf.Sin(t*1100)*.2f)*cracks*(1-u);if(kind==Sound.Scrape)sample=low*(1-u)*.7f;}
                data[i]=Mathf.Clamp(sample,-.9f,.9f);}
            if(!vocal&&kind!=Sound.Scrape)AddMassLayer(data,rate,kind,take);
            var clip=AudioClip.Create("Withered "+kind+" variation "+take,data.Length,1,rate,false);clip.SetData(data,0);return clip;}
        void AddMassLayer(float[] samples,int rate,Sound kind,int take)
        {
            if(lowImpactBlend<=0)return;
            double before=0,after=0;float peak=0;
            float weight=kind==Sound.Stone?1:kind==Sound.Lethal?.9f:kind==Sound.Fracture?.75f:kind==Sound.Freezing?.45f:kind==Sound.Twig?.3f:.15f;
            float fundamental=impactBassFrequency+(kind==Sound.Twig?28:0)+take*3;
            for(int i=0;i<samples.Length;i++)
            {
                float t=i/(float)rate;float dry=samples[i];before+=dry*dry;
                // Short downward-pitched body pulse with audible harmonics; no long muddy bass tail.
                float phase=2*Mathf.PI*(fundamental*t+35*(1-Mathf.Exp(-24*t))/24);
                float envelope=(1-Mathf.Exp(-t*450))*Mathf.Exp(-t*14);
                float body=(Mathf.Sin(phase)+.28f*Mathf.Sin(phase*2)+.1f*Mathf.Sin(phase*3))*envelope;
                samples[i]=dry+body*lowImpactBlend*weight;
                after+=samples[i]*samples[i];peak=Mathf.Max(peak,Mathf.Abs(samples[i]));
            }
            // Hold the original clip RMS and leave peak headroom instead of turning up the mix.
            float gain=after>0?Mathf.Sqrt((float)(before/after)):1;
            gain=Mathf.Min(gain,.89f/Mathf.Max(.001f,peak));
            for(int i=0;i<samples.Length;i++)samples[i]*=gain;
        }
        public void ResetSounds(){if(!ready)return;foreach(var v in voices)v.Stop();for(int i=0;i<ends.Length;i++)ends[i]=0;ambientGate=0;dust.Clear();bits.Clear();}
        void OnDestroy(){if(clips!=null)foreach(var c in clips)Dispose(c);Dispose(ownedDust);Dispose(chipMesh);}
        static void Dispose(Object o){if(o==null)return;if(Application.isPlaying)Destroy(o);else DestroyImmediate(o);}
    }
}
