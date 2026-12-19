using System.Collections.Generic;
using UnityEngine;
namespace Aquarius.Prototype
{
    // Shared presentation materials only. No added simulation or shadow-casting lights.
    public sealed class ValleyNightGuidance : MonoBehaviour
    {
        public Renderer celestialSky;
        public Renderer[] crystals, enemyBodies;
        public Light[] waterLights;
        public Light[] trailLights;
        [Range(0,8)] public float trailLightIntensity=3;
        [Range(0,3)] public float waterLightIntensity=.9f;
        [Tooltip("Zero keeps the original Combat02 body materials and lighting response unchanged.")]
        [Range(0,1)] public float bodyEmission=0;
        public Light[] environmentFillLights;
        [Range(0,20)] public float environmentFillIntensity=16;
        [Tooltip("Warm fill preserves the established dried-brown body colour at night.")]
        public Color bodyFillTint=new Color(.65f,.45f,.25f);
        public Color dormantCrystal=new Color(.16f,.25f,.28f), glowingCrystal=new Color(.18f,.8f,1);
        public float Night {get;private set;}
        readonly Dictionary<Material,Material> copies=new Dictionary<Material,Material>();
        readonly Dictionary<Material,Color> bodyColors=new Dictionary<Material,Color>();
        Material sky, crystal;bool ready;float previous=-1;
        Material Copy(Material source){if(source==null)return null;if(!copies.TryGetValue(source,out var copy)){copy=new Material(source);copies.Add(source,copy);}return copy;}
        public void Initialize(){
            if(ready)return;ready=true;
            if(celestialSky!=null){sky=Copy(celestialSky.sharedMaterial);celestialSky.sharedMaterial=sky;}
            if(crystals!=null)foreach(var r in crystals)if(r!=null){crystal=Copy(r.sharedMaterial);crystal.EnableKeyword("_EMISSION");r.sharedMaterial=crystal;}
            if(bodyEmission>0&&enemyBodies!=null)foreach(var r in enemyBodies)if(r!=null){var mats=r.sharedMaterials;for(int i=0;i<mats.Length;i++){
                var m=Copy(mats[i]);if(m==null)continue;m.EnableKeyword("_EMISSION");mats[i]=m;
                if(!bodyColors.ContainsKey(m))bodyColors.Add(m,m.HasProperty("_EmissionColor")?m.GetColor("_EmissionColor"):Color.black);
            }r.sharedMaterials=mats;}
        }
        public void Apply(float t){
            Initialize();Night=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.15f,.95f,t));if(Mathf.Approximately(previous,Night))return;previous=Night;
            if(sky!=null)sky.SetFloat("_Visibility",Night);
            if(crystal!=null){crystal.SetColor("_BaseColor",Color.Lerp(dormantCrystal,glowingCrystal,Night));crystal.SetColor("_EmissionColor",glowingCrystal*Night*1.1f);}
            if(waterLights!=null)foreach(var l in waterLights)if(l!=null){l.enabled=Night>.01f;l.intensity=waterLightIntensity*Night;}
            if(trailLights!=null)foreach(var l in trailLights)if(l!=null){l.enabled=Night>.01f;l.intensity=trailLightIntensity*Night;}
            if(environmentFillLights!=null)foreach(var l in environmentFillLights)if(l!=null){l.enabled=Night>.01f;l.intensity=environmentFillIntensity*Night;}
            foreach(var pair in bodyColors)pair.Key.SetColor("_EmissionColor",pair.Value+bodyFillTint*bodyEmission*Night);
        }
        void OnDestroy(){foreach(var m in copies.Values)if(m!=null){if(Application.isPlaying)Destroy(m);else DestroyImmediate(m);}}
    }
}
