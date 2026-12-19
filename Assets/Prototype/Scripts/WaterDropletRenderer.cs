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
        [Range(.3f,1)] public float tailVisualScale=.45f;
        [Range(.5f,1)] public float neckVisualScale=.78f;
        [Range(.1f,1)] public float headVolumeShare=.85f;
        [Header("Flowing water ribbon — fixed small mesh")]
        public bool smoothLeadingSurface=true;
        [HideInInspector] public float neckBodyFraction=.3f,neckLengthInHeadRadii=2.5f,surfaceTaper=1.1f;
        [Range(.8f,1.6f)] public float ribbonLeadingThickness=1.2f;
        [Range(.6f,1.2f)] public float ribbonTailThickness=.95f;
        [Range(1,2.5f)] public float ribbonWidth=1.8f;
        [Range(.5f,1.5f)] public float ribbonDepth=.85f;
        public float LeadingVisualRadius {get;private set;}
        public bool LeadingSurfaceVisible=>surface!=null&&surface.Visible;
        public int LeadingSurfaceTriangles=>surface!=null?surface.TriangleCount:0;
        LeadingSurface surface;
        public WaterImpactTuning impactTuning;
        [Range(.5f,.95f)] public float leadingDetailScale=.72f;
        [Range(0,.5f)] public float leadingStretch=.24f;
        [Range(16,128)] public int secondaryCapacity=64;
        [Range(0,48)] public float secondaryRate=24;
        public WaterImpactTier LeadingTier {get;private set;}
        public int SecondaryCount=>spray!=null?spray.particleCount:0;
        public float LeadingSpeed {get;private set;}
        ParticleSystem spray;
        Mesh sprayMesh;
        Vector3 lastLeadingVelocity;
        float sprayCredit,turnGate;
        [Header("Liquid surface experiment")]
        public bool useMetaballSurface = false;
        WaterMetaballSurface metaballs;
        ParticleSystemRenderer particleRenderer;
        bool particlesPopulated;
        ParticleSystem particles;
        ParticleSystem.Particle[] buffer;
        Mesh dropletMesh;
        public void Initialize(int capacity)
        {
            if (particles != null) return;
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
            dropletMesh = CreateDroplet(meshDetail); renderer.mesh = dropletMesh;
            particles.Play();
            var detail=new GameObject("Pooled cosmetic water spray - no resource units");detail.transform.SetParent(transform,false);spray=detail.AddComponent<ParticleSystem>();spray.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var sm=spray.main;sm.playOnAwake=false;sm.loop=false;sm.maxParticles=Mathf.Clamp(secondaryCapacity,16,128);sm.simulationSpace=ParticleSystemSimulationSpace.World;sm.gravityModifier=.65f;var em=spray.emission;em.enabled=false;var sh=spray.shape;sh.enabled=false;
            var sr=detail.GetComponent<ParticleSystemRenderer>();sr.renderMode=ParticleSystemRenderMode.Mesh;sprayMesh=CreateDroplet(0);sr.mesh=sprayMesh;sr.sharedMaterial=material;sr.shadowCastingMode=ShadowCastingMode.Off;spray.Play();
        }
        public void Show(WaterStream stream)
        {
            if (particles == null) Initialize(stream.dropletBudget);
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
            if (useMetaballSurface)
            {
                if (metaballs == null) metaballs = GetComponent<WaterMetaballSurface>();
                if (metaballs == null) metaballs = gameObject.AddComponent<WaterMetaballSurface>();
                if (metaballs.Show(stream, material))
                {
                    particleRenderer.enabled = false;surface?.Hide();LeadingVisualRadius=0;
                    if (particlesPopulated) { particles.Clear(); particlesPopulated = false; }
                    return;
                }
                particleRenderer.enabled = true;
            }
            else
            {
                if (metaballs != null) metaballs.Hide();
                particleRenderer.enabled = true;
            }
            bool leading=stream.LeadingMotion(out var leadingCentre,out var leadingVelocity,out var leadingCount)&&showLeadingMass&&leadingCount>=2;
            // Definite assignment also covers the feature-disabled path.
            if(!showLeadingMass){leadingCentre=leadingVelocity=Vector3.zero;leadingCount=0;}
            LeadingSpeed=leading?leadingVelocity.magnitude:0;LeadingTier=impactTuning!=null?impactTuning.Classify(LeadingSpeed):WaterImpactTuning.Classify(LeadingSpeed,6,8.5f);
            float momentum=impactTuning!=null?impactTuning.Momentum(LeadingSpeed):Mathf.Clamp01(LeadingSpeed/8.5f);
            float heldMass=Mathf.Sqrt(Mathf.Clamp01(stream.SelectedCount/(float)Mathf.Max(1,stream.dropletsPerDraw)));
            float heldScale=Mathf.Lerp(smallBodyScale,gatheredBodyScale,heldMass);
            int controlledSlot=0;float redistributedVolume=0;
            for (int i = 0; i < count; i++)
            {
                var drop = stream.Droplets[i];
                float returning = Mathf.Clamp01(drop.basinReturn);
                float diameter = stream.dropletRadius * 2f * visualSizeMultiplier * stream.DropletVisibility(drop);
                if(stream.IsControlledDrop(i)){
                    diameter*=heldScale;float phase=1-controlledSlot++/(float)Mathf.Max(1,stream.SelectedCount-1);
                    if(leading&&!drop.grounded){float original=diameter;float taper=Mathf.Lerp(tailVisualScale,neckVisualScale,Mathf.SmoothStep(0,1,phase));if(stream.IsLeadingDrop(i))taper*=leadingDetailScale;diameter*=taper;redistributedVolume+=original*original*original-diameter*diameter*diameter;}
                }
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
            int displayed=count;
            if(leading&&leadingCount>=2){
                float diameter=Mathf.Pow(Mathf.Max(.000001f,redistributedVolume*headVolumeShare),1f/3);
                float stretch=1+leadingStretch*momentum;float across=diameter/Mathf.Sqrt(stretch);
                LeadingVisualRadius=diameter*.5f*(1+leadingStretch*momentum);
                if(smoothLeadingSurface){
                    if(surface==null)surface=new LeadingSurface(transform,material);
                    float radius=stream.dropletRadius*visualSizeMultiplier*heldScale;
                    LeadingVisualRadius=radius*Mathf.Max(2.2f,ribbonWidth*ribbonLeadingThickness);
                    surface.Show(stream,leadingCentre,leadingVelocity,radius,ribbonLeadingThickness,ribbonTailThickness,ribbonWidth,ribbonDepth);
                    int write=0;for(int read=0;read<count;read++){
                        if(stream.IsControlledDrop(read)&&!stream.Droplets[read].grounded)continue;buffer[write++]=buffer[read];}displayed=write;
                }else{surface?.Hide();
                    buffer[displayed++]=new ParticleSystem.Particle{position=leadingCentre,velocity=Vector3.zero,startLifetime=10000,remainingLifetime=10000,startColor=Color.white,startSize3D=new Vector3(across,diameter*stretch,across),rotation3D=leadingVelocity.sqrMagnitude>.01f?Quaternion.FromToRotation(Vector3.up,leadingVelocity.normalized).eulerAngles:Vector3.zero,randomSeed=4294967294u};
                }
                UpdateSpray(leadingCentre,leadingVelocity,momentum);
            }else{surface?.Hide();LeadingVisualRadius=0;lastLeadingVelocity=Vector3.zero;sprayCredit=0;if(count==0&&spray!=null)spray.Clear();}
            particles.SetParticles(buffer, displayed);
            particlesPopulated = count > 0;
        }
        void UpdateSpray(Vector3 at,Vector3 velocity,float momentum){
            if(spray==null||!showSecondaryDroplets)return;
            float dt=Mathf.Clamp(Time.deltaTime,0,.05f);turnGate=Mathf.Max(0,turnGate-dt);
            sprayCredit+=secondaryRate*momentum*dt;int count=Mathf.Min(3,Mathf.FloorToInt(sprayCredit));sprayCredit-=count;
            bool turn=turnGate<=0&&velocity.sqrMagnitude>4&&lastLeadingVelocity.sqrMagnitude>4&&Vector3.Dot(velocity.normalized,lastLeadingVelocity.normalized)<.55f;
            if(turn){count+=6;turnGate=.12f;}lastLeadingVelocity=velocity;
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
        public bool Visible=>renderer!=null&&renderer.enabled;
        public int TriangleCount=>768;
        public LeadingSurface(Transform parent,Material material){
            var go=new GameObject("Pooled flowing water ribbon - visual only");go.transform.SetParent(parent,false);owner=go.transform;
            mesh=new Mesh{name="Continuous water ribbon - 768 triangles"};mesh.MarkDynamic();go.AddComponent<MeshFilter>().sharedMesh=mesh;renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            var indices=new int[((Rings-1)*Sides*2+Sides*2)*3];int n=0;
            for(int k=0;k<Rings-1;k++)for(int j=0;j<Sides;j++){int a=k*Sides+j,b=(k+1)*Sides+j,c=(k+1)*Sides+(j+1)%Sides,d=k*Sides+(j+1)%Sides;indices[n++]=a;indices[n++]=c;indices[n++]=b;indices[n++]=a;indices[n++]=d;indices[n++]=c;}
            for(int j=0;j<Sides;j++){indices[n++]=Rings*Sides;indices[n++]=(j+1)%Sides;indices[n++]=j;indices[n++]=Rings*Sides+1;indices[n++]=(Rings-1)*Sides+j;indices[n++]=(Rings-1)*Sides+(j+1)%Sides;}
            var uv=new Vector2[vertices.Length];for(int k=0;k<Rings;k++)for(int j=0;j<Sides;j++)uv[k*Sides+j]=new Vector2(j/(float)Sides,k/(float)(Rings-1));
            mesh.vertices=vertices;mesh.normals=normals;mesh.uv=uv;mesh.triangles=indices;
        }
        public void Show(WaterStream stream,Vector3 centre,Vector3 velocity,float radius,float leading,float tail,float width,float depth){
            // Same small mesh and material, extended across the held body rather than inflating one head.
            float length=0;var previous=stream.ControlledCentre(0);
            for(int k=1;k<16;k++){var p=stream.ControlledCentre(k/15f);length+=Vector3.Distance(previous,p);previous=p;}
            var forward=stream.ControlledCentre(0)-stream.ControlledCentre(.15f);
            if(forward.sqrMagnitude<.0001f)forward=velocity.sqrMagnitude>.01f?velocity:Vector3.forward;forward.Normalize();
            float blend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(radius*2,radius*5,length));
            float compactRadius=radius*2.2f;
            for(int k=0;k<Rings;k++){
                float angle=k/(float)(Rings-1)*Mathf.PI;
                var roundCentre=centre+forward*(compactRadius*Mathf.Cos(angle));float roundRadius=compactRadius*Mathf.Sin(angle);
                Vector3 path;float r;
                if(k<3){float a=k/3f*Mathf.PI*.5f;path=stream.ControlledCentre(0)+forward*(radius*leading*Mathf.Cos(a));r=radius*leading*Mathf.Sin(a);}
                else if(k>Rings-4){float a=(k-(Rings-4))/3f*Mathf.PI*.5f;var direction=stream.ControlledCentre(.9f)-stream.ControlledCentre(1);if(direction.sqrMagnitude<.00001f)direction=forward;direction.Normalize();path=stream.ControlledCentre(1)-direction*(radius*tail*Mathf.Sin(a));r=radius*tail*Mathf.Cos(a);}
                else {float t=(k-3)/(float)(Rings-7);path=stream.ControlledCentre(t);r=radius*Mathf.Lerp(leading,tail,Mathf.SmoothStep(0,1,t));r*=1+.04f*Mathf.Sin(t*9+Time.time*2);}
                centres[k]=Vector3.Lerp(roundCentre,path,blend);radii[k]=Mathf.Max(.001f,Mathf.Lerp(roundRadius,r,blend));
            }
            var lastSide=Vector3.zero;float across=Mathf.Lerp(1,width,blend),vertical=Mathf.Lerp(1,depth,blend);
            for(int k=0;k<Rings;k++){
                int a=Mathf.Max(0,k-1),b=Mathf.Min(Rings-1,k+1);var tangent=centres[b]-centres[a];if(tangent.sqrMagnitude<.000001f)tangent=-forward;tangent.Normalize();
                var side=Vector3.ProjectOnPlane(lastSide,tangent);if(side.sqrMagnitude<.001f)side=Vector3.Cross(Mathf.Abs(tangent.y)>.94f?Vector3.right:Vector3.up,tangent);side.Normalize();lastSide=side;var up=Vector3.Cross(tangent,side);
                float slope=(radii[b]-radii[a])/Mathf.Max(.001f,Vector3.Distance(centres[b],centres[a]));
                for(int j=0;j<Sides;j++){float angle=j*Mathf.PI*2/Sides;float c=Mathf.Cos(angle),q=Mathf.Sin(angle);var radial=side*(c*across)+up*(q*vertical);int index=k*Sides+j;vertices[index]=owner.InverseTransformPoint(centres[k]+radial*radii[k]);normals[index]=owner.InverseTransformDirection((side*(c/across)+up*(q/vertical)-tangent*slope).normalized);}
            }
            vertices[Rings*Sides]=owner.InverseTransformPoint(centres[0]);vertices[Rings*Sides+1]=owner.InverseTransformPoint(centres[Rings-1]);normals[Rings*Sides]=owner.InverseTransformDirection(forward);normals[Rings*Sides+1]=owner.InverseTransformDirection(-forward);
            mesh.vertices=vertices;mesh.normals=normals;mesh.RecalculateBounds();renderer.enabled=true;
        }
        public void Hide(){if(renderer!=null)renderer.enabled=false;}
        public void Dispose(){if(mesh==null)return;if(Application.isPlaying)UnityEngine.Object.Destroy(mesh);else UnityEngine.Object.DestroyImmediate(mesh);}
    }

}



