using UnityEngine;
using UnityEngine.Rendering;

namespace Aquarius.Prototype
{
    // One reusable, bounded effect, advanced by the narrative owner with unscaled time.
    public sealed class SpiritPowerSharing : MonoBehaviour
    {
        public Transform[] motes;
        [Range(3, 5)] public float duration = 4;
        [Min(0)] public float arcHeight = .3f;
        [Range(.6f, .9f)] public float acquisitionFraction = .78f;
        [Range(.15f, .8f)] public float gatheringRadius = .45f;
        [Range(.2f, 1)] public float moteSize = .55f;
        [ColorUsage(false, true)] public Color energyColor = new Color(.3f, 1.1f, 1.4f);
        [Range(0, 36)] public float particlesPerSecond = 24;
        [Range(0, 2)] public float lightIntensity = 1.1f;
        [Range(0, .18f)] public float screenGlow = .09f;
        [Header("Optional authored audio; soft synthesized placeholders otherwise")]
        public AudioClip buildupClip, acquisitionClip;
        [Range(0, .4f)] public float buildupVolume = .14f;
        [Range(0, .6f)] public float acquisitionVolume = .3f;
        public float Duration => Mathf.Max(.5f, duration);
        public float AcquisitionTime => Duration * Mathf.Clamp(acquisitionFraction, .6f, .9f);
        public bool IsActive { get; private set; }
        public bool AcquisitionReached { get; private set; }
        public int BeginCount { get; private set; }
        public int AcquisitionCount { get; private set; }
        public float Progress => Mathf.Clamp01(clock / Duration);
        public ParticleSystem Particles => particles;
        public AudioSource BuildupAudio => buildupAudio;
        public AudioSource AcquisitionAudio => acquisitionAudio;
        float clock, emitRemainder, glow;
        bool played, paused;
        ParticleSystem particles;
        Light energyLight;
        AudioSource buildupAudio, acquisitionAudio;
        AudioClip generatedBuildup, generatedAcquisition;
        GameObject effects;
        Vector3[] baseScales;
        Renderer[] moteRenderers;
        MaterialPropertyBlock energyProperties;

        public void Begin()
        {
            if (played || IsActive) return;
            EnsureResources();
            played = IsActive = true; AcquisitionReached = false; paused = false;
            clock = emitRemainder = glow = 0; BeginCount++;
            SetVisible(true);
            buildupAudio.clip = buildupClip != null ? buildupClip : generatedBuildup;
            acquisitionAudio.clip = acquisitionClip != null ? acquisitionClip : generatedAcquisition;
            buildupAudio.volume = 0; buildupAudio.pitch = .75f; buildupAudio.Play();
            particles.Play();
        }

        public void Advance(float dt, Vector3 from, Vector3 to)
        {
            if (!IsActive || dt <= 0) return;
            SetPaused(false); clock = Mathf.Min(Duration, clock + dt);
            float t = Progress, acquire = Mathf.Clamp(acquisitionFraction, .6f, .9f);
            float flow = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.3f, acquire, t));
            float fade = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(acquire, 1, t));
            float energy = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0, .3f, t)) * fade;
            energyProperties.SetColor("_BaseColor", energyColor * Mathf.Lerp(.7f, 1.2f, energy));
            energyProperties.SetColor("_Color", energyColor * Mathf.Lerp(.7f, 1.2f, energy));
            int count = motes != null ? motes.Length : 0;
            for (int i = 0; i < count; i++) if (motes[i] != null)
            {
                float phase = clock * 4.8f + i * Mathf.PI * 2 / Mathf.Max(1, count);
                float u = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.3f + i * .025f, acquire, t));
                float radius = Mathf.Lerp(gatheringRadius, .08f, u);
                Vector3 orbit = new Vector3(Mathf.Cos(phase) * radius, Mathf.Sin(phase * 1.4f) * radius * .45f, Mathf.Sin(phase) * radius);
                motes[i].position = Vector3.Lerp(from, to, u) + orbit * (1 - u * .8f) + Vector3.up * (Mathf.Sin(u * Mathf.PI) * arcHeight);
                motes[i].localScale = baseScales[i] * Mathf.Lerp(.6f, 1, energy) * moteSize * fade;
                if (moteRenderers[i] != null) moteRenderers[i].SetPropertyBlock(energyProperties);
            }
            emitRemainder += Mathf.Clamp(particlesPerSecond, 0, 36) * dt * fade;
            int emissions = Mathf.Min(8, Mathf.FloorToInt(emitRemainder)); emitRemainder -= emissions;
            for (int i = 0; i < emissions; i++)
            {
                float phase = clock * 13 + i * 2.4f;
                Vector3 origin = count > 0 && motes[i % count] != null ? motes[i % count].position : Vector3.Lerp(from, to, flow);
                var particle = new ParticleSystem.EmitParams {
                    position = origin, velocity = new Vector3(Mathf.Sin(phase), .6f, Mathf.Cos(phase)) * .1f,
                    startSize = .025f + .015f * energy, startLifetime = .55f,
                    startColor = new Color(.3f, .9f, 1, .75f * fade)
                };
                particles.Emit(particle, 1);
            }
            energyLight.transform.position = Vector3.Lerp(from, to, flow);
            energyLight.intensity = lightIntensity * energy;
            buildupAudio.pitch = Mathf.Lerp(.75f, 1.15f, flow);
            buildupAudio.volume = buildupVolume * energy;
            if (!AcquisitionReached && clock >= AcquisitionTime)
            {
                AcquisitionReached = true; AcquisitionCount++;
                acquisitionAudio.volume = acquisitionVolume; acquisitionAudio.Play();
            }
            // One soft pulse at acquisition; no camera displacement, FOV change or post-process dependency.
            glow = screenGlow * Mathf.Max(0, 1 - Mathf.Abs(clock - AcquisitionTime) / .22f);
            if (clock >= Duration) { IsActive = false; ClearVisuals(); }
        }

        public void SetPaused(bool value)
        {
            if (!IsActive || paused == value) return;
            paused = value;
            if (value) { particles.Pause(); buildupAudio.Pause(); acquisitionAudio.Pause(); }
            else { particles.Play(); buildupAudio.UnPause(); acquisitionAudio.UnPause(); }
        }

        // Native introduction skip: mark acquisition once without allocating or playing the cinematic.
        public void CompleteImmediately()
        {
            if(!AcquisitionReached)AcquisitionCount++;
            played=true;IsActive=false;AcquisitionReached=true;paused=false;clock=Duration;
            ClearVisuals();if(acquisitionAudio!=null)acquisitionAudio.Stop();
        }
        public void ResetEffect()
        {
            IsActive = AcquisitionReached = played = paused = false;
            clock = emitRemainder = glow = 0; BeginCount = AcquisitionCount = 0;
            ClearVisuals();
        }

        void EnsureResources()
        {
            if (effects != null) return;
            effects = new GameObject("Power sharing - pooled particles light and audio");
            effects.transform.SetParent(transform, false);
            particles = effects.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.loop = true; main.playOnAwake = false; main.maxParticles = 48;
            main.simulationSpace = ParticleSystemSimulationSpace.World; main.useUnscaledTime = true;
            main.startSpeed = 0; main.startLifetime = .55f; main.startSize = .035f; main.gravityModifier = 0;
            var emission = particles.emission; emission.enabled = false;
            var shape = particles.shape; shape.enabled = false;
            var color = particles.colorOverLifetime; color.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .15f), new GradientAlphaKey(0, 1) });
            color.color = gradient;
            var size = particles.sizeOverLifetime; size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, 1, 1, 0));
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = false;
            bool copiedMaterial = false, copiedMesh = false;
            baseScales = new Vector3[motes != null ? motes.Length : 0];
            moteRenderers = new Renderer[baseScales.Length];energyProperties = new MaterialPropertyBlock();
            for (int i = 0; i < baseScales.Length; i++) if (motes[i] != null)
            {
                baseScales[i] = motes[i].localScale;
                var source = motes[i].GetComponent<Renderer>();moteRenderers[i] = source;
                if (source != null && !copiedMaterial) { renderer.sharedMaterial = source.sharedMaterial; copiedMaterial = true; }
                var mesh = motes[i].GetComponent<MeshFilter>();
                if (mesh != null && mesh.sharedMesh != null && !copiedMesh)
                { renderer.renderMode = ParticleSystemRenderMode.Mesh; renderer.mesh = mesh.sharedMesh; copiedMesh = true; }
            }
            energyProperties.SetColor("_BaseColor", energyColor);energyProperties.SetColor("_Color", energyColor);
            renderer.SetPropertyBlock(energyProperties);
            energyLight = effects.AddComponent<Light>();
            energyLight.type = LightType.Point; energyLight.color = new Color(.25f, .8f, 1);
            energyLight.range = 3; energyLight.intensity = 0; energyLight.shadows = LightShadows.None;
            buildupAudio = NewAudio(); buildupAudio.loop = true;
            acquisitionAudio = NewAudio();
            if (buildupClip == null) generatedBuildup = MakeTone(false);
            if (acquisitionClip == null) generatedAcquisition = MakeTone(true);
        }

        AudioSource NewAudio()
        {
            var source = effects.AddComponent<AudioSource>();
            source.playOnAwake = false; source.spatialBlend = 0; source.dopplerLevel = 0;
            return source;
        }

        static AudioClip MakeTone(bool chime)
        {
            const int rate = 22050;
            var data = new float[Mathf.RoundToInt(rate * (chime ? .65f : 1))];
            for (int i = 0; i < data.Length; i++)
            {
                float t = i / (float)rate;
                float envelope = Mathf.Clamp01(t / .02f) * Mathf.Clamp01((data.Length - 1 - i) / (rate * .03f));
                float fundamental = chime ? 523.25f : 174;
                float tone = Mathf.Sin(2 * Mathf.PI * fundamental * t) * .35f +
                    Mathf.Sin(2 * Mathf.PI * fundamental * 1.5f * t) * .2f + Mathf.Sin(2 * Mathf.PI * fundamental * 2 * t) * .1f;
                data[i] = tone * envelope * (chime ? Mathf.Exp(-5 * t) : 1);
            }
            var clip = AudioClip.Create(chime ? "Spirit acquisition - soft crystalline chord" : "Spirit energy - quiet harmonic loop", data.Length, 1, rate, false);
            clip.SetData(data, 0); return clip;
        }

        void SetVisible(bool value)
        { if (motes != null) foreach (var mote in motes) if (mote != null) mote.gameObject.SetActive(value); }

        void ClearVisuals()
        {
            SetVisible(false); glow = 0;
            if (particles != null) particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (energyLight != null) energyLight.intensity = 0;
            if (buildupAudio != null) buildupAudio.Stop();
            // The short acquisition chord may finish during the fade; reset/disable explicitly stops it.
            if (acquisitionAudio != null && !AcquisitionReached) acquisitionAudio.Stop();
            if (motes != null && baseScales != null)
                for (int i = 0; i < Mathf.Min(motes.Length, baseScales.Length); i++) if (motes[i] != null) motes[i].localScale = baseScales[i];
        }

        void OnGUI()
        {
            if (!IsActive || glow <= 0) return;
            var old = GUI.color; int depth = GUI.depth; GUI.depth = -99;
            GUI.color = new Color(.3f, .85f, 1, glow);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = old; GUI.depth = depth;
        }
        void OnDisable() { ResetEffect(); }
        void OnDestroy()
        {
            if (effects != null) Dispose(effects);
            if (generatedBuildup != null) Dispose(generatedBuildup);
            if (generatedAcquisition != null) Dispose(generatedAcquisition);
        }
        static void Dispose(Object value) { if (Application.isPlaying) Destroy(value); else DestroyImmediate(value); }
    }
}
