using UnityEngine;
using UnityEngine.Rendering;

namespace Aquarius.Prototype
{
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class WaterDropletRenderer : MonoBehaviour
    {
        public Material material;
        [Range(.5f,2)] public float visualSizeMultiplier=1.55f;
        [Range(0, 1)] public int meshDetail = 1;
        [Header("Visual mass only — no collision or quantity changes")]
        [Range(.5f,1.5f)] public float smallBodyScale=.85f,gatheredBodyScale=1.15f;
        [Range(.2f,1.5f)] public float maximumVisualStretch=.95f;
        [Range(0,.3f)] public float velocityVisualStretch=.12f;
        [Range(0,.5f)] public float contactSpread=.22f;
        [Header("Leading mass and motion details — cosmetic only")]
        public bool showLeadingMass=true,showSecondaryDroplets=true;
        [Header("Head / tail silhouette; visual volume redistributed, not added")]
        [HideInInspector] [Range(.3f,1)] public float tailVisualScale=.45f;
        [HideInInspector] [Range(.5f,1)] public float neckVisualScale=.78f;
        [HideInInspector] [Range(.1f,1)] public float headVolumeShare=.85f;
        [Header("Flowing water ribbon — fixed small mesh")]
        [HideInInspector] public bool smoothLeadingSurface=true;
        [HideInInspector] public float neckBodyFraction=.3f,neckLengthInHeadRadii=2.5f,surfaceTaper=1.1f;
        [Range(.8f,1.6f)] public float ribbonLeadingThickness=1.2f;
        [HideInInspector] [Range(.6f,1.2f)] public float ribbonTailThickness=.95f;
        [Range(1,2.5f)] public float ribbonWidth=1.8f;
        [HideInInspector] [Range(.5f,1.5f)] public float ribbonDepth=.85f;
        public float LeadingVisualRadius {get;private set;}
        public bool LeadingSurfaceVisible=>surface!=null&&surface.Visible;
        public int LeadingSurfaceTriangles=>surface!=null?surface.TriangleCount:0;
        LeadingSurface surface;
        [Min(.25f)] public float maximumSurfaceConnection=1.2f;
        public int SurfaceWaterCount {get;private set;}
        public WaterImpactTuning impactTuning;
        [HideInInspector] [Range(.5f,.95f)] public float leadingDetailScale=.72f;
        [HideInInspector] [Range(0,.5f)] public float leadingStretch=.24f;
        [Range(16,128)] public int secondaryCapacity=64;
        [Range(0,48)] public float secondaryRate=24;
        public WaterImpactTier LeadingTier {get;private set;}
        public int SecondaryCount=>spray!=null?spray.particleCount:0;
        public float LeadingSpeed {get;private set;}
        WaterAppearanceProfile research;
        public int DisplayedDroplets {get;private set;}
        ParticleSystem spray;
        Mesh sprayMesh;
        Vector3 lastLeadingVelocity;
        float sprayCredit,turnGate;
        [HideInInspector] public bool useMetaballSurface; // Legacy serialized data; no rendering branch.
        WaterMetaballSurface metaballs;
        ParticleSystemRenderer particleRenderer;
        bool particlesPopulated;
        ParticleSystem particles;
        ParticleSystem.Particle[] buffer;
        Mesh dropletMesh;
        public void Initialize(int capacity)
        {
            if (particles != null&&buffer!=null&&spray!=null&&dropletMesh!=null) return;
            research=GetComponent<WaterAppearanceProfile>();if(research==null)research=gameObject.AddComponent<WaterAppearanceProfile>();
            particles = GetComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = capacity+1; main.startSpeed = 0; main.gravityModifier = 0; main.simulationSpeed = 0;
            var emission = particles.emission; emission.enabled = false;
            var shape = particles.shape; shape.enabled = false;
            buffer = new ParticleSystem.Particle[capacity+1];
            var renderer = GetComponent<ParticleSystemRenderer>(); particleRenderer = renderer;
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.sharedMaterial = material;
            dropletMesh = renderer.mesh!=null?renderer.mesh:CreateDroplet(meshDetail); renderer.mesh = dropletMesh;
            particles.Play();
            var existing=transform.Find("Pooled cosmetic water spray - no resource units");var detail=existing!=null?existing.gameObject:new GameObject("Pooled cosmetic water spray - no resource units");detail.transform.SetParent(transform,false);spray=detail.GetComponent<ParticleSystem>();if(spray==null)spray=detail.AddComponent<ParticleSystem>();spray.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var sm=spray.main;sm.playOnAwake=false;sm.loop=false;sm.maxParticles=Mathf.Clamp(secondaryCapacity,16,128);sm.simulationSpace=ParticleSystemSimulationSpace.World;sm.gravityModifier=.65f;var em=spray.emission;em.enabled=false;var sh=spray.shape;sh.enabled=false;
            var sr=detail.GetComponent<ParticleSystemRenderer>();sr.renderMode=ParticleSystemRenderMode.Mesh;sprayMesh=sr.mesh!=null?sr.mesh:CreateDroplet(0);sr.mesh=sprayMesh;sr.sharedMaterial=material;sr.shadowCastingMode=ShadowCastingMode.Off;spray.Play();
        }
        public void Show(WaterStream stream)
        {
            if (particles == null||buffer==null||spray==null||dropletMesh==null) Initialize(stream.dropletBudget);
            // Recover the new cache after a script reload during Play Mode.
            if (particleRenderer == null)
            { particleRenderer = GetComponent<ParticleSystemRenderer>(); particlesPopulated = particles.particleCount > 0; }
            int count = stream.Droplets.Count;
            // Melting always returns the saved water, even above the source-emission budget.
            if (count+1 > buffer.Length)
            {
                int capacity = Mathf.NextPowerOfTwo(count);
                buffer = new ParticleSystem.Particle[capacity+1];
                var main = particles.main; main.maxParticles = capacity+1;
            }
            if(metaballs!=null)metaballs.Hide();particleRenderer.enabled=true;
            bool leading=stream.LeadingMotion(out var leadingCentre,out var leadingVelocity,out var leadingCount)&&showLeadingMass&&leadingCount>=2;
            // Definite assignment also covers the feature-disabled path.
            if(!showLeadingMass){leadingCentre=leadingVelocity=Vector3.zero;leadingCount=0;}
            LeadingSpeed=leading?leadingVelocity.magnitude:0;LeadingTier=impactTuning!=null?impactTuning.Classify(LeadingSpeed):WaterImpactTuning.Classify(LeadingSpeed,6,8.5f);
            float momentum=impactTuning!=null?impactTuning.Momentum(LeadingSpeed):Mathf.Clamp01(LeadingSpeed/8.5f);
            float heldMass=Mathf.Sqrt(Mathf.Clamp01(stream.SelectedCount/(float)Mathf.Max(1,stream.dropletsPerDraw)));
            float heldScale=Mathf.Lerp(smallBodyScale,gatheredBodyScale,heldMass);
            
            for (int i = 0; i < count; i++)
            {
                var drop = stream.Droplets[i];
                float returning = Mathf.Clamp01(drop.basinReturn);
                float diameter = stream.dropletRadius * 2f * visualSizeMultiplier * stream.DropletVisibility(drop);
                float speed = drop.velocity.magnitude;
                float compression=drop.incomingVelocity.magnitude>4&&speed<drop.incomingVelocity.magnitude*.6f?contactSpread:0;
                Vector3 visualMotion=compression>0?drop.incomingVelocity:drop.velocity;
                var liquidSize=new Vector3(diameter*(1+compression),diameter*(1f+Mathf.Min(speed*velocityVisualStretch,maximumVisualStretch))*(1-compression),diameter*(1+compression));
                buffer[i] = new ParticleSystem.Particle
                {
                    position = drop.position - Vector3.up * (returning * stream.dropletRadius), velocity = Vector3.zero,
                    startLifetime = 10000, remainingLifetime = 10000,
                    startColor = Color.white,
                    startSize3D = drop.grounded ? new Vector3(diameter * 1.8f, diameter * 0.35f, diameter * 1.8f) :
                        liquidSize,
                    rotation3D = drop.grounded || visualMotion.sqrMagnitude < 0.01f ? Vector3.zero : Quaternion.FromToRotation(Vector3.up, visualMotion.normalized).eulerAngles,
                    randomSeed = (uint)(i + 1)
                };
            }
            int displayed=count;SurfaceWaterCount=0;
            if(stream.SelectedCount>=4){SurfaceWaterCount=1;stream.TryGetControlledDroplet(0,out var prior);for(int slot=1;slot<stream.SelectedCount;slot++){stream.TryGetControlledDroplet(slot,out var d);if(d.grounded||(d.position-prior.position).sqrMagnitude>maximumSurfaceConnection*maximumSurfaceConnection)break;SurfaceWaterCount++;prior=d;}}

            if(leading&&leadingCount>=2&&SurfaceWaterCount>=4){
                if(surface==null)surface=new LeadingSurface(transform,material);
                float radius=stream.dropletRadius*visualSizeMultiplier*heldScale;
                LeadingVisualRadius=radius*Mathf.Max(2.2f,ribbonWidth*ribbonLeadingThickness);
                surface.ShowResearch(stream,leadingCentre,leadingVelocity,radius,research.tailTaper,research.visualSmoothing,1,SurfaceWaterCount);
                int write=0,slot=0;for(int read=0;read<count;read++){
                    bool held=stream.IsControlledDrop(read);bool covered=held&&slot<SurfaceWaterCount;if(held)slot++;if(covered&&!stream.Droplets[read].grounded)continue;
                    buffer[write++]=buffer[read];
                }displayed=write;
                UpdateSpray(leadingCentre,leadingVelocity,momentum);
            }else{surface?.Hide();LeadingVisualRadius=0;if(leading)UpdateSpray(leadingCentre,leadingVelocity,momentum);else{lastLeadingVelocity=Vector3.zero;sprayCredit=0;}if(count==0&&spray!=null)spray.Clear();}
            if(leading)research.MotionFeedback(leadingCentre,leadingVelocity,stream.SelectedCount);
            DisplayedDroplets=displayed;
            particles.SetParticles(buffer, displayed);
            particlesPopulated = count > 0;
        }
        void UpdateSpray(Vector3 at,Vector3 velocity,float momentum){
            if(spray==null||!showSecondaryDroplets)return;
            float dt=Mathf.Clamp(Time.deltaTime,0,.05f);turnGate=Mathf.Max(0,turnGate-dt);
            float intensity=research.secondaryIntensity;
            if(velocity.sqrMagnitude<6.25f)momentum=0;
            sprayCredit+=secondaryRate*momentum*intensity*dt;int count=Mathf.Min(3,Mathf.FloorToInt(sprayCredit));sprayCredit-=count;
            bool turn=turnGate<=0&&velocity.sqrMagnitude>4&&lastLeadingVelocity.sqrMagnitude>4&&Vector3.Dot(velocity.normalized,lastLeadingVelocity.normalized)<.55f;
            if(turn){count+=Mathf.RoundToInt(6*intensity);turnGate=.12f;}lastLeadingVelocity=velocity;
            for(int i=0;i<count;i++){var p=new ParticleSystem.EmitParams{position=at+Random.insideUnitSphere*.16f,velocity=-velocity*.12f+Random.insideUnitSphere*(turn?2:1),startSize=Random.Range(.035f,.09f),startLifetime=Random.Range(.18f,.38f),startColor=new Color(.65f,.9f,1)};spray.Emit(p,1);}
        }
        internal static Mesh CreateDroplet(int detail)
        {
            Vector3[] corners = { Vector3.up * 0.5f, Vector3.down * 0.5f, Vector3.right * 0.5f, Vector3.forward * 0.5f, Vector3.left * 0.5f, Vector3.back * 0.5f };
            int[] faces = { 0,3,2, 0,4,3, 0,5,4, 0,2,5, 1,2,3, 1,3,4, 1,4,5, 1,5,2 };
            var vertices = new System.Collections.Generic.List<Vector3>(96);
            for (int i = 0; i < faces.Length; i += 3)
            {
                Vector3 a = corners[faces[i]], b = corners[faces[i + 1]], c = corners[faces[i + 2]];
                if (detail <= 0) { vertices.Add(a); vertices.Add(b); vertices.Add(c); continue; }
                Vector3 ab = (a + b).normalized * 0.5f, bc = (b + c).normalized * 0.5f, ca = (c + a).normalized * 0.5f;
                vertices.AddRange(new[] { a, ab, ca, ab, b, bc, ca, bc, c, ab, bc, ca });
            }
            var indices = new int[vertices.Count]; var normals = new Vector3[vertices.Count];
            for (int i = 0; i < vertices.Count; i++) { indices[i] = i; normals[i] = vertices[i].normalized; }
            var mesh = new Mesh { name = detail > 0 ? "Rounded water droplet (32 triangles)" : "Water droplet (8 triangles)" };
            mesh.SetVertices(vertices); mesh.triangles = indices; mesh.normals = normals; mesh.RecalculateBounds(); return mesh;
        }        void OnDestroy()
        {
            surface?.Dispose();
            if(sprayMesh!=null){if(Application.isPlaying)Destroy(sprayMesh);else DestroyImmediate(sprayMesh);}
            if (dropletMesh == null) return;
            if (Application.isPlaying) Destroy(dropletMesh); else DestroyImmediate(dropletMesh);
        }
    }
    internal sealed class LeadingSurface {
        const int Rings=32,Sides=12;
        readonly Transform owner;
        readonly Mesh mesh;readonly MeshRenderer renderer;
        readonly Vector3[] vertices=new Vector3[Rings*Sides+2],normals=new Vector3[Rings*Sides+2],centres=new Vector3[Rings];
        readonly float[] radii=new float[Rings];
        readonly Vector3[] ringSides=new Vector3[Rings],ringTangents=new Vector3[Rings];bool ringReady;
        public bool Visible=>renderer!=null&&renderer.enabled;
        Vector3 frameSide,frameForward=Vector3.forward,frameTail=Vector3.forward;bool frameReady,tailReady;
        public int TriangleCount=>768;
        public LeadingSurface(Transform parent,Material material){
            var old=parent.Find("Pooled flowing water ribbon - visual only");if(old!=null){old.gameObject.SetActive(false);var oldMesh=old.GetComponent<MeshFilter>().sharedMesh;if(Application.isPlaying){UnityEngine.Object.Destroy(oldMesh);UnityEngine.Object.Destroy(old.gameObject);}else{UnityEngine.Object.DestroyImmediate(oldMesh);UnityEngine.Object.DestroyImmediate(old.gameObject);}}
            var go=new GameObject("Pooled flowing water ribbon - visual only");go.transform.SetParent(parent,false);owner=go.transform;
            mesh=new Mesh{name="Continuous water ribbon - 768 triangles"};mesh.MarkDynamic();go.AddComponent<MeshFilter>().sharedMesh=mesh;renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            var indices=new int[((Rings-1)*Sides*2+Sides*2)*3];int n=0;
            for(int k=0;k<Rings-1;k++)for(int j=0;j<Sides;j++){int a=k*Sides+j,b=(k+1)*Sides+j,c=(k+1)*Sides+(j+1)%Sides,d=k*Sides+(j+1)%Sides;indices[n++]=a;indices[n++]=c;indices[n++]=b;indices[n++]=a;indices[n++]=d;indices[n++]=c;}
            for(int j=0;j<Sides;j++){indices[n++]=Rings*Sides;indices[n++]=(j+1)%Sides;indices[n++]=j;indices[n++]=Rings*Sides+1;indices[n++]=(Rings-1)*Sides+j;indices[n++]=(Rings-1)*Sides+(j+1)%Sides;}
            var uv=new Vector2[vertices.Length];for(int k=0;k<Rings;k++)for(int j=0;j<Sides;j++)uv[k*Sides+j]=new Vector2(j/(float)Sides,k/(float)(Rings-1));
            mesh.vertices=vertices;mesh.normals=normals;mesh.uv=uv;mesh.triangles=indices;
        }
        public void ShowResearch(WaterStream stream,Vector3 centre,Vector3 velocity,float unitRadius,float taper,float smoothing,float volumeFraction,int count=-1){
            if(count<0)count=stream.SelectedCount;
            // Rounded cross sections follow the real water positions, without a separate spherical head.
            float length=0;
            for(int k=0;k<Rings;k++){
                float t=k/(float)(Rings-1);var raw=stream.ControlledCentre(t,count);
                var rounded=(stream.ControlledCentre(Mathf.Max(0,t-.025f),count)+raw*2+stream.ControlledCentre(Mathf.Min(1,t+.025f),count))*.25f;
                centres[k]=Vector3.Lerp(raw,rounded,smoothing);if(k>0)length+=Vector3.Distance(centres[k-1],centres[k]);
                // Smooth rounded end caps and a broad, continuously tapering front half.
                float ends=Mathf.Min(Mathf.Sin(Mathf.Min(1,t/.09f)*Mathf.PI*.5f),Mathf.Sin(Mathf.Min(1,(1-t)/.09f)*Mathf.PI*.5f));
                radii[k]=Mathf.Max(.001f,Mathf.Lerp(1,taper,Mathf.SmoothStep(0,1,t))*ends);
            }
            float volume=count*(4*Mathf.PI/3)*Mathf.Pow(unitRadius*.65f,3)*volumeFraction;
            float roundRadius=Mathf.Pow(Mathf.Max(.000001f,volume)*3/(4*Mathf.PI),1f/3);
            float blend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(roundRadius*1.5f,roundRadius*4,length));
            var forward=stream.ControlledCentre(0,count)-stream.ControlledCentre(.15f,count);if(forward.sqrMagnitude<.00001f)forward=velocity.sqrMagnitude>.01f?velocity:Vector3.forward;forward.Normalize();
            float frameDt=Application.isPlaying?Mathf.Max(0,Time.deltaTime):1f/60;
            if(frameReady)forward=Vector3.RotateTowards(frameForward,forward,40*blend*frameDt,0);frameForward=forward;frameReady=true;
            float integral=0;for(int k=1;k<Rings;k++)integral+=Vector3.Distance(centres[k-1],centres[k])*Mathf.PI*(radii[k-1]*radii[k-1]+radii[k]*radii[k])*.5f;
            float scale=Mathf.Sqrt(volume/Mathf.Max(.00001f,integral));
            for(int k=0;k<Rings;k++)radii[k]*=scale;
            // Rank sampling can place the first few units almost together. Give both ends
            // longitudinal round caps rather than inflating coincident rings into flat discs.
            float nose=radii[3],tip=radii[Rings-4];var noseCentre=centres[3];var tailCentre=centres[Rings-4];
            var tailDirection=centres[Rings-5]-tailCentre;if(tailDirection.sqrMagnitude<.000001f)tailDirection=forward;tailDirection.Normalize();
            if(tailReady)tailDirection=Vector3.RotateTowards(frameTail,tailDirection,40*blend*frameDt,0);frameTail=tailDirection;tailReady=true;
            for(int k=0;k<3;k++){float a=k/3f*Mathf.PI*.5f;centres[k]=noseCentre+forward*(nose*Mathf.Cos(a));radii[k]=nose*Mathf.Sin(a);int j=Rings-1-k;centres[j]=tailCentre-tailDirection*(tip*Mathf.Cos(a));radii[j]=tip*Mathf.Sin(a);}
            for(int k=0;k<Rings;k++){float a=k/(float)(Rings-1)*Mathf.PI;centres[k]=Vector3.Lerp(centre+forward*(roundRadius*Mathf.Cos(a)),centres[k],blend);radii[k]=Mathf.Max(.001f,Mathf.Lerp(roundRadius*Mathf.Sin(a),radii[k],blend));}
            var lastSide=frameSide;Vector3 priorTangent=Vector3.zero;
            for(int k=0;k<Rings;k++){
                int a=Mathf.Max(0,k-1),b=Mathf.Min(Rings-1,k+1);var tangent=centres[b]-centres[a];if(tangent.sqrMagnitude<.000001f)tangent=-forward;tangent.Normalize();
                Vector3 side;
                if(k>0){side=(Vector3.Dot(priorTangent,tangent)<-.999f?Quaternion.AngleAxis(180,lastSide):Quaternion.FromToRotation(priorTangent,tangent))*lastSide;}
                else side=Vector3.ProjectOnPlane(lastSide,tangent);
                side=Vector3.ProjectOnPlane(side,tangent);if(side.sqrMagnitude<.001f)side=Vector3.Cross(Mathf.Abs(tangent.y)>.94f?Vector3.right:Vector3.up,tangent);side.Normalize();
                ringSides[k]=side;ringTangents[k]=tangent;if(k==0)frameSide=side;lastSide=side;priorTangent=tangent;var up=Vector3.Cross(tangent,side);
                float slope=(radii[b]-radii[a])/Mathf.Max(.001f,Vector3.Distance(centres[b],centres[a]));
                for(int j=0;j<Sides;j++){float angle=j*Mathf.PI*2/Sides;var radial=side*Mathf.Cos(angle)+up*Mathf.Sin(angle);int i=k*Sides+j;vertices[i]=owner.InverseTransformPoint(centres[k]+radial*radii[k]);normals[i]=owner.InverseTransformDirection((radial-tangent*slope).normalized);}
            }
            vertices[Rings*Sides]=owner.InverseTransformPoint(centres[0]);vertices[Rings*Sides+1]=owner.InverseTransformPoint(centres[Rings-1]);normals[Rings*Sides]=owner.InverseTransformDirection(forward);normals[Rings*Sides+1]=owner.InverseTransformDirection(-forward);
            ringReady=true;mesh.vertices=vertices;mesh.normals=normals;mesh.RecalculateBounds();renderer.enabled=true;
        }
        public void Hide(){if(renderer!=null)renderer.enabled=false;}
        public void Dispose(){if(mesh==null)return;if(Application.isPlaying)UnityEngine.Object.Destroy(mesh);else UnityEngine.Object.DestroyImmediate(mesh);}
    }

}



