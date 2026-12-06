using System.Collections.Generic;
using UnityEngine;

namespace Aquarius.Prototype
{
    // Owns one committed mass, its snapshot, and its independent collision geometry.
    public sealed class FrozenWaterStructure : MonoBehaviour
    {
        readonly List<WaterStream.Droplet> snapshot = new List<WaterStream.Droplet>();
        public WaterStream Owner { get; private set; }
        public bool IsProgressive { get; internal set; }
        public WaterIceSurface Surface { get; private set; }
        public IReadOnlyList<WaterStream.Droplet> Snapshot => snapshot;
        Vector3 restPosition, hoverCentre;
        WaterIceSurface growthCandidate;
        float hoverTime, contactTimer;
        Vector3[] contactVertices;
        Collider[] touching = new Collider[8];
        Collider[] candidates = new Collider[16];
        readonly HashSet<FrozenWaterStructure> visited = new HashSet<FrozenWaterStructure>();
        public float Age { get; private set; }
        public float Lifetime { get; private set; }
        public float RemainingLifetime => Mathf.Max(0, Lifetime - Age);
        public float WarningFraction { get; private set; }
        public float StableDuration { get; private set; }
        public float MeltingDuration { get; private set; }
        public bool UsesGradualMelting { get; private set; }
        public float MeltProgress => UsesGradualMelting?Mathf.Clamp01((Age-StableDuration)/Mathf.Max(.001f,MeltingDuration)):0;
        public int GeometryVersion => Surface!=null?Surface.MeltUpdateCount:0;
        public int RecoverableWaterCount => Owner!=null && Owner.expireFrozenWater && Age>=Lifetime?0:
            Mathf.Clamp(Mathf.FloorToInt(snapshot.Count*(Surface!=null?Surface.RemainingVolumeFraction:0)+.00001f),0,snapshot.Count);
        public bool IsAnchored { get; private set; }
        public Vector3 Displacement => transform.position - restPosition;
        public bool IsSolid => Surface != null && Surface.IsSolid;

        public bool Build(WaterStream owner,List<WaterStream.Droplet> drops,WaterIceSurface template,out string reason)
            =>Build(owner,drops,template,out reason,false,null);
        internal bool Build(WaterStream owner, List<WaterStream.Droplet> drops, WaterIceSurface template, out string reason,bool guided,GuidedIceLoft.Frame? guidedSeed=null,List<WaterStream.Droplet> guidedGeometry=null)
        {
            Owner = owner; snapshot.AddRange(drops);
            Surface = gameObject.AddComponent<WaterIceSurface>(); Surface.CopySettingsFrom(template);
            if (!(guided?Surface.BuildGuided(guidedGeometry??snapshot,owner.dropletRadius,owner.ignoredPlayer,out reason,guidedSeed):Surface.Build(snapshot, owner.dropletRadius, owner.ignoredPlayer, out reason))) return false;
            restPosition = hoverCentre = transform.position; hoverTime = 0;
            Age = 0; Lifetime = owner.GetFrozenLifetime(Surface.Collision.bounds.center);
            UsesGradualMelting=owner.gradualIceMelting;MeltingDuration=owner.GetFrozenMeltingDuration(Surface.Collision.bounds.center);StableDuration=Lifetime-MeltingDuration;
            contactVertices = Surface.ContactVertices;
            CheckAnchoring();
            return true;
        }
        internal bool AppendFrozen(List<WaterStream.Droplet> drops,bool connected,out string reason,bool guided=false,List<WaterStream.Droplet> guidedGeometry=null)
        {
            reason=null;
            if(!IsSolid||Surface.AppliedMeltFraction>0){reason="This ice has started melting";return false;}
            var joined=new List<WaterStream.Droplet>();
            // An overlapping fixed boundary closes each new segment without moving the old one.
            int boundary=0;
            if(connected&&!guided)for(int i=snapshot.Count-1;i>=0&&boundary<Mathf.Clamp(Surface.dropletsPerSection*4,5,32);i--)
            {
                if(boundary>0&&Vector3.Distance(snapshot[i].position,snapshot[i+1].position)>Surface.ConnectionGap)break;
                boundary++;
            }
            for(int i=snapshot.Count-boundary;i<snapshot.Count;i++)
            {var d=snapshot[i];d.position+=Displacement;joined.Add(d);}
            joined.AddRange(drops);
            for(int i=0;i<joined.Count;i++){var d=joined[i];d.shapeId=snapshot[0].shapeId;joined[i]=d;}
            if(growthCandidate==null)
            {
                var obj=new GameObject("Ice growth scratch - reused");obj.transform.SetParent(transform,false);
                growthCandidate=obj.AddComponent<WaterIceSurface>();
            }
            var candidate=growthCandidate;candidate.CopySettingsFrom(Surface);
            try
            {
                if(!(guided?candidate.BuildGuidedCandidate(guidedGeometry??drops,Owner.dropletRadius,Surface.GuidedWorldFrame,out reason):candidate.BuildCandidate(joined,Owner.dropletRadius,out reason)))return false;
                if(!Surface.AppendValidated(candidate,Owner.ignoredPlayer,connected,out reason,boundary,guided))return false;
                foreach(var value in drops){var d=value;d.position-=Displacement;snapshot.Add(d);}
                contactVertices=Surface.ContactVertices;contactTimer=0;
                return true;
            }
            finally{candidate.Clear();}
        }
        void Update() { AdvanceLifetime(Time.deltaTime); }
        void FixedUpdate() { SimulateHover(Time.fixedDeltaTime); }
        // Deterministic equivalent of both update paths for editor validation.
        public void SimulateStep(float dt) { if (AdvanceLifetime(dt)) SimulateHover(dt); }
        public bool AdvanceLifetime(float dt)
        {
            if (!IsSolid || Owner == null || dt <= 0) return IsSolid;
            if (!Owner.expireFrozenWater)return true;
            Age += dt;
            if (Age >= Lifetime) { Owner.Expire(this); return false; }
            WarningFraction=MeltProgress;
            if(UsesGradualMelting)
            {
                int stages=Mathf.Clamp(Owner.iceMeltStages,4,32);
                int stage=Mathf.Min(stages-1,Mathf.FloorToInt(MeltProgress*stages));
                Surface.ApplyMeltStage(stage/(float)stages,Owner.maximumIceColliderUpdatesPerFrame);
            }
            else Surface.SetMeltWarning(0,Age);
            return true;
        }
        public void SimulateHover(float dt)
        {
            if (!IsSolid || dt <= 0) return;
            contactTimer -= dt;
            if (contactTimer <= 0) { CheckAnchoring(); contactTimer = 0.2f; }
            if (IsAnchored) return;
            hoverTime += dt;
            float offset = Mathf.Sin(hoverTime * Mathf.Max(0, Surface.hoverFrequency) * Mathf.PI * 2f) * Surface.hoverAmplitude;
            // Move the original closed mesh and its collider together; never recook the mesh.
            transform.position = hoverCentre + Vector3.up * offset;
        }
        public void CheckAnchoring()
        {
            if (!IsSolid) return;
            visited.Clear(); bool connected = TouchesEnvironment(visited);
            if (connected != IsAnchored)
            {
                // Stop exactly where contact occurred; resume from that same place if support is removed.
                hoverCentre = transform.position; hoverTime = 0;
            }
            IsAnchored = connected;
        }
        bool TouchesEnvironment(HashSet<FrozenWaterStructure> chain)
        {
            if (!IsSolid || !chain.Add(this)) return false;
            Bounds bounds = Surface.Collision.bounds;
            float tolerance = Mathf.Max(0.001f, Surface.anchorContactTolerance);
            int count;
            while (true)
            {
                count = Physics.OverlapBoxNonAlloc(bounds.center, bounds.extents + Vector3.one * tolerance,
                    candidates, Quaternion.identity, Owner.environmentMask, QueryTriggerInteraction.Ignore);
                if (count < candidates.Length) break;
                System.Array.Resize(ref candidates, candidates.Length * 2);
            }
            for (int i = 0; i < count; i++)
            {
                Collider other = candidates[i];
                if (other == null || other.transform.IsChildOf(transform) || other is CharacterController ||
                    (Owner.ignoredPlayer != null && other.transform.IsChildOf(Owner.ignoredPlayer))) continue;
                var neighbour = other.GetComponentInParent<FrozenWaterStructure>();
                if (neighbour != null && (neighbour == this || chain.Contains(neighbour))) continue;
                if (neighbour == null && other.attachedRigidbody != null && !other.attachedRigidbody.isKinematic) continue;
                if (!SurfaceTouches(other, tolerance)) continue;
                if (neighbour == null || neighbour.TouchesEnvironment(chain)) return true;
            }
            return false;
        }
        bool SurfaceTouches(Collider other, float tolerance)
        {
            // Use the actual frozen mesh against primitives/convex colliders first.
            bool convex = other is BoxCollider || other is SphereCollider || other is CapsuleCollider ||
                (other is MeshCollider meshCollider && meshCollider.convex);
            if (convex && Physics.ComputePenetration(Surface.Collision, Surface.Collision.transform.position,
                Surface.Collision.transform.rotation, other, other.transform.position, other.transform.rotation, out _, out _)) return true;
            // Vertex probes also handle flush contact, terrain and non-convex ice neighbours.
            // A broad-phase AABB alone would incorrectly anchor curved bridges across empty space.
            foreach (Vector3 vertex in contactVertices)
            {
                int count;
                while (true)
                {
                    count = Physics.OverlapSphereNonAlloc(Surface.Collision.transform.TransformPoint(vertex), tolerance,
                        touching, Owner.environmentMask, QueryTriggerInteraction.Ignore);
                    if (count < touching.Length) break;
                    System.Array.Resize(ref touching, touching.Length * 2);
                }
                for (int i = 0; i < count; i++) if (touching[i] == other) return true;
            }
            return false;
        }
        public void DisableCollision() { if (Surface != null) Surface.Clear(); }
        public void ReleaseResources()
        {
            enabled = false;
            ReleaseGrowthCandidate();DisableCollision(); snapshot.Clear(); contactVertices = null; visited.Clear();
        }
        void ReleaseGrowthCandidate()
        {
            if(growthCandidate==null)return;var obj=growthCandidate.gameObject;growthCandidate.Clear();growthCandidate=null;
            if(Application.isPlaying)Destroy(obj);else DestroyImmediate(obj);
        }
        void OnDestroy(){ReleaseGrowthCandidate();}
        public bool Melt() => Owner != null && Owner.Melt(this);
    }
}
