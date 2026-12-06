using UnityEngine;

namespace Aquarius.Prototype
{
    // Reveals decorative crystals on power acquisition; never activates or moves traversal geometry.
    [DefaultExecutionOrder(420)]
    public sealed class CaveCrystalGuidance : MonoBehaviour
    {
        public CavernRescueOnboarding story;
        public Renderer[] routeCrystals;
        public Light[] routeLights;
        [Range(.1f, 3)] public float illuminationTime = .8f;
        [Range(.1f, 3)] public float lightIntensity = 1.15f;
        [HideInInspector] public Color dormantColor = new Color(.035f, .075f, .09f);
        public Color awakenedColor = new Color(.22f, .83f, 1);
        [Range(0,.3f)] public float appearanceOvershoot=.14f;
        public float Illumination { get; private set; }
        MaterialPropertyBlock block;
        float previous = -1;
        Vector3[] baseScales;
        static readonly int ColorId = Shader.PropertyToID("_BaseColor");
        void LateUpdate() { Evaluate(Time.deltaTime); }
        public void Evaluate(float dt)
        {
            bool powered = story != null && story.PowersShared;
            if(routeCrystals!=null&&(baseScales==null||baseScales.Length!=routeCrystals.Length))
            {baseScales=new Vector3[routeCrystals.Length];for(int i=0;i<baseScales.Length;i++)if(routeCrystals[i]!=null)baseScales[i]=routeCrystals[i].transform.localScale;}
            // A reset darkens the route immediately; acquisition lights it gently.
            Illumination = powered ? Mathf.MoveTowards(Illumination, 1, Mathf.Max(0, dt) / Mathf.Max(.1f, illuminationTime)) : 0;
            if (Mathf.Approximately(previous, Illumination)) return;
            previous = Illumination;
            if (block == null) block = new MaterialPropertyBlock();
            block.SetColor(ColorId, awakenedColor*Mathf.Lerp(.6f,1,Illumination));
            if (routeCrystals != null) for(int i=0;i<routeCrystals.Length;i++)if(routeCrystals[i]!=null)
            {
                var renderer=routeCrystals[i];renderer.enabled=powered;
                float t=Mathf.SmoothStep(0,1,Illumination);
                renderer.transform.localScale=powered?baseScales[i]*(Mathf.Lerp(.12f,1,t)+Mathf.Sin(t*Mathf.PI)*appearanceOvershoot):baseScales[i];
                renderer.SetPropertyBlock(block);
            }
            if (routeLights != null) foreach (var light in routeLights) if (light != null)
            { light.enabled = Illumination > .001f; light.intensity = lightIntensity * Illumination; }
        }
    }
}
