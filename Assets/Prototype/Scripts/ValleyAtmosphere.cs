using UnityEngine;
using UnityEngine.Rendering;
namespace Aquarius.Prototype
{
    // Presentation and the ordinary-lake boundary. No spirit-water properties or fluid simulation.
    public sealed class ValleyAtmosphere : MonoBehaviour
    {
        public WaterSource lake;
        public Light sun;
        public Transform player;
        public ValleyNightGuidance nightGuidance;
        [Range(.01f,.5f)] public float nightSkyExposure=.055f;
        [Min(0)] public float departureMargin=4;
        [Range(0,1)] public float duskSunIntensity=.55f;
        public Color duskAmbient=new Color(.38f,.43f,.53f);
        [Range(0,.5f)] public float ambientVolume=.2f;
        public float Dusk {get;private set;}
        public float SanctuaryGain {get;set;}=1;
        void Update(){if(unease!=null)unease.volume=ambientVolume*Dusk*Mathf.Clamp01(SanctuaryGain);}
        bool ready;Quaternion dayRotation;Color sunColor,skyColor,equatorColor,groundColor,fogColor,skyTint;float sunIntensity,ambientIntensity,dayExposure=1;
        AmbientMode mode;Material originalSky,runtimeSky;AudioSource peace,unease;AudioClip calmClip,duskClip;
        public void Initialize()
        {
            if(ready)return;ready=true;if(sun==null)sun=RenderSettings.sun;
            if(sun!=null){dayRotation=sun.transform.rotation;sunIntensity=sun.intensity;sunColor=sun.color;}
            mode=RenderSettings.ambientMode;skyColor=RenderSettings.ambientSkyColor;equatorColor=RenderSettings.ambientEquatorColor;groundColor=RenderSettings.ambientGroundColor;ambientIntensity=RenderSettings.ambientIntensity;fogColor=RenderSettings.fogColor;
            originalSky=RenderSettings.skybox;if(originalSky!=null){runtimeSky=new Material(originalSky);if(runtimeSky.HasProperty("_Exposure"))dayExposure=runtimeSky.GetFloat("_Exposure");if(runtimeSky.HasProperty("_SkyTint"))skyTint=runtimeSky.GetColor("_SkyTint");RenderSettings.skybox=runtimeSky;}
            if(Application.isPlaying){calmClip=Ambience(false);duskClip=Ambience(true);var lakeVoice=new GameObject("Local ordinary-lake ambience");lakeVoice.transform.SetParent(transform,false);lakeVoice.transform.position=lake.waterSurfaceRenderer.bounds.center;peace=lakeVoice.AddComponent<AudioSource>();unease=gameObject.AddComponent<AudioSource>();peace.clip=calmClip;unease.clip=duskClip;peace.loop=unease.loop=true;peace.spatialBlend=1;peace.rolloffMode=AudioRolloffMode.Linear;peace.minDistance=10;peace.maxDistance=60;unease.spatialBlend=0;peace.volume=ambientVolume;unease.volume=0;peace.Play();unease.Play();}
        }
        void Awake(){Initialize();}
        public bool Contains(Vector3 point,float margin=0)
        {
            if(lake==null||lake.waterSurfaceRenderer==null)return false;
            var b=lake.waterSurfaceRenderer.bounds;var size=b.extents;float x=(point.x-b.center.x)/Mathf.Max(.1f,size.x+margin),z=(point.z-b.center.z)/Mathf.Max(.1f,size.z+margin);
            if(x*x+z*z>1||point.y>b.max.y+1||point.y<b.min.y-5)return false;
            return margin>0||lake.TryPick(new Ray(new Vector3(point.x,b.max.y+2,point.z),Vector3.down),8,out _);
        }
        public Vector3 DryShore(Vector3 from)
        {
            var b=lake.waterSurfaceRenderer.bounds;var delta=Vector3.ProjectOnPlane(from-b.center,Vector3.up);if(delta.sqrMagnitude<.01f)delta=Vector3.right;delta.Normalize();return new Vector3(b.center.x+delta.x*(b.extents.x+2),from.y,b.center.z+delta.z*(b.extents.z+2));
        }
        public void Apply(float t)
        {
            Initialize();Dusk=Mathf.Clamp01(t);float v=Mathf.SmoothStep(0,1,Dusk);
            if(sun!=null){sun.transform.rotation=Quaternion.Slerp(dayRotation,Quaternion.Euler(9,-28,0),v);sun.color=Color.Lerp(sunColor,new Color(.57f,.68f,.9f),v);sun.intensity=Mathf.Lerp(sunIntensity,duskSunIntensity,v);}
            if(v==0){RenderSettings.ambientMode=mode;RenderSettings.ambientSkyColor=skyColor;RenderSettings.ambientEquatorColor=equatorColor;RenderSettings.ambientGroundColor=groundColor;}
            else{RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=Color.Lerp(skyColor,duskAmbient,v);RenderSettings.ambientEquatorColor=Color.Lerp(equatorColor,duskAmbient*.78f,v);RenderSettings.ambientGroundColor=Color.Lerp(groundColor,duskAmbient*.55f,v);}
            RenderSettings.fogColor=Color.Lerp(fogColor,new Color(.075f,.11f,.19f),v);
            if(runtimeSky!=null&&runtimeSky.HasProperty("_SkyTint"))runtimeSky.SetColor("_SkyTint",Color.Lerp(skyTint,new Color(.025f,.045f,.1f),v));
            if(runtimeSky!=null&&runtimeSky.HasProperty("_Exposure"))runtimeSky.SetFloat("_Exposure",Mathf.Lerp(dayExposure,nightSkyExposure,v));
            nightGuidance?.Apply(v);
            if(peace!=null){peace.volume=ambientVolume*Mathf.Lerp(1,.4f,v);unease.volume=ambientVolume*v;}
        }
        AudioClip Ambience(bool dark)
        {
            const int rate=22050,n=rate*3;var data=new float[n];var rng=new System.Random(dark?572:123);float low=0;
            for(int i=0;i<n;i++){float t=i/(float)rate;low=Mathf.Lerp(low,(float)rng.NextDouble()*2-1,dark?.015f:.06f);float window=Mathf.Sin(Mathf.PI*i/n);data[i]=(low*(dark?.6f:.5f)+Mathf.Sin(t*(dark?150:950))*.012f)*window;}
            var c=AudioClip.Create(dark?"Dry valley wind":"Quiet ordinary lake ripples",n,1,rate,false);c.SetData(data,0);return c;
        }
        void OnDestroy(){if(!ready)return;if(sun!=null){sun.transform.rotation=dayRotation;sun.intensity=sunIntensity;sun.color=sunColor;}RenderSettings.skybox=originalSky;RenderSettings.ambientMode=mode;RenderSettings.ambientSkyColor=skyColor;RenderSettings.ambientEquatorColor=equatorColor;RenderSettings.ambientGroundColor=groundColor;RenderSettings.ambientIntensity=ambientIntensity;RenderSettings.fogColor=fogColor;
            foreach(var o in new Object[]{runtimeSky,calmClip,duskClip})if(o!=null){if(Application.isPlaying)Destroy(o);else DestroyImmediate(o);}}
    }
}
