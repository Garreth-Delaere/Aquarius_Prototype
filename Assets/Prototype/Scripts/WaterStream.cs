using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aquarius.Prototype
{
    // Controlled droplets, not a fluid solver. Only held water follows a guide;
    // release removes all guide forces and leaves ordinary gravity/contact motion.
    [DefaultExecutionOrder(200)]
    [RequireComponent(typeof(WaterDropletRenderer))]
    public sealed class WaterStream : MonoBehaviour
    {
        [Range(24, 300)] public int dropletsPerDraw = 160;
        [Range(256, 8192)] public int dropletBudget = 4096;
        [Min(1)] public float emissionRate = 100f;
        [Min(0.02f)] public float dropletRadius = 0.075f;
        [Min(1)] public float maximumStreamLength = 14f;
        [HideInInspector] public float tailFollowFraction = 0.2f; // Legacy scene data; superseded by timed catch-up.
        [Header("Active extension and fast passive recollection")]
        public bool deliberateSculpting=true;
        [Tooltip("Continuous physical-speed equilibrium. Disable before Play for the previous stationary-gated comparison.")] public bool speedDependentExtension=true;
        [Tooltip("Measured leading-water speed reaching the existing maximum stream length (metres/second).")] [Min(1)] public float fullExtensionSpeed=12;
        [Tooltip("Higher values keep the stream compact until the leading water approaches full extension speed.")]
        [Min(1)] public float extensionSpeedExponent = 1f;
        [Tooltip("Response per second of measured movement and excess-length catch-up.")] [Min(.1f)] public float extensionResponse=8;
        public float ExtensionMovementSpeed {get;private set;}
        public float DesiredExtensionLength {get;private set;}
        [Min(.01f)] public float minimumExtensionSpeed=.08f;
        [Range(0,.5f)] public float activeTailTravelFraction=.08f;
        [Range(0,1.5f)] public float extensionGrace=.65f;
        [Min(1)] public float recollectionSpeed=14;
        [Range(1,4)] public float recollectionResponse=2.2f;
        [Min(.5f)] public float rapidReturnSpeed=2.5f;
        [Header("Ctrl fast-gesture response — ordinary and slow shaping retain their settings")]
        [Range(1,4)] public float precisionGuideMultiplier=2.2f;
        [Range(1,3)] public float precisionHeadAcceleration=1.6f;
        [Range(1,2)] public float precisionSpeedMultiplier=1.5f;
        [Min(0)] public float precisionReversalBraking=16;
        WaterAppearanceProfile research;
        bool precisionControl;
        public bool PrecisionControlActive=>precisionControl&&IsHeld;
        public void SetPrecisionControl(bool active){precisionControl=active&&IsHeld;}
        public bool MaintainingExtension {get;private set;}
        public float SculptedLength=>guideLength;
        Vector3 lastRequestedTarget;bool guideInputReady;float extensionCredit,recollectWeight;
        [Header("Gesture stretching")]
        [Tooltip("Tail travel along the curve in metres/second while guiding. Head motion must outrun this to stretch the stream.")]
        [Min(0f)] public float tailCatchUpSpeed = 5.25f;
        [Tooltip("Tail travel in metres/second once the guided head comes to rest.")]
        [Min(0f)] public float gatheringSpeed = 3.75f;
        [Tooltip("Short resting trail, in metres. Particle size stays unchanged.")]
        [Min(0.1f)] public float compactTrailLength = 0.25f;
        [Tooltip("Radius of the gathered droplet cloud, not individual particle size.")]
        [Min(0f)] public float restingRadius = 0.22f;
        [Min(0.1f)] public float pickupRadius = 1.8f;   
        [Header("Magnetic gathering")]
        public bool magneticGathering = true;
        [Min(0.1f)] public float magnetRadius = 0.5f;
        [Range(0.05f, 0.5f)] public float magnetScanInterval = 0.1f;
        [Min(0)] public float gravity = 9.81f;
        [Min(1)] public float gentleResponse = 17f;
        [Min(1)] public float fastResponse = 39f;
        [Min(1)] public float heldDrag = 7f;
        [Header("Close-range sculpting (medium/far unchanged)")]
        public bool closeRangeSculpting = true;
        [Min(.5f)] public float closeRangeFullDistance = 2f;
        [Min(.6f)] public float closeRangeFadeDistance = 3f;
        [Range(.05f,1f)] public float closeRangeTailMultiplier = .2f;
        [Range(.08f,.4f)] public float closeRangeHistorySpacing = .14f;
        float manipulationDistance = float.PositiveInfinity;
        [Header("Held water motion")]
        [Min(0.1f)] public float followResponsiveness = 4.5f;
        [Min(0.1f)] public float maximumFollowSpeed = 9f;
        [Tooltip("Base speed limit for held droplets before fast-follow and precision multipliers.")]
        [Min(.1f)] public float maximumHeldFollowerSpeed = 12f;
        [Min(0f)] public float wobbleAmplitude = 0.22f;
        [Min(0f)] public float wobbleSpeed = 0.6f;
        [Range(0.25f, 2f)] public float wobbleCycles = 1.1f;
        [Tooltip("Bounded internal particle motion in metres; fades during fast gestures. Zero disables it.")]
        [Min(0f)] public float internalMotionAmplitude = .055f;
        [Min(0f)] public float internalMotionSpeed = 1.3f;
        [Tooltip("Angular speed of the existing gathered-water swirl, in radians/second.")]
        [Min(0f)] public float restingSwirlSpeed = 1.25f;
        [Tooltip("Fast-gesture head tracking boost. 1 restores the earlier follow response; the tail keeps its original resistance.")]
        [Range(1f, 4f)] public float fastFollowBoost = 3f;
        [Tooltip("Leading-section response toward the cursor. Zero restores the earlier head feel; tail forces are unchanged.")]
        [Range(0f, 30f)] public float headResponsiveness = 0f;
        [Header("Phase A — simple cursor guidance")]
        public WaterCursorMotion cursorMotion=new WaterCursorMotion();
        bool cursorFollowing=true,cursorCirculation=true,cursorIntentExplicit,cursorIntent;
        Vector3 lastCursorRequest;bool cursorRequestReady;
        public void SetCursorFollowing(bool enabled,bool allowCirculation,bool moving){
            if(enabled&&!cursorFollowing){if(LeadingMotion(out var p,out var v,out _)){cursorMotion.Reset(p,v);guidedTarget=p;followVelocity=v;}else cursorMotion.Clear();}
            cursorFollowing=enabled;cursorCirculation=allowCirculation;cursorIntent=moving;cursorIntentExplicit=true;
        }
        public Vector3 SmoothedTarget => guidedTarget;
        [Header("Continuous tail-to-tip freezing")]
        public bool enableProgressiveFreezing = true;
        [Range(1,24)] public int maximumPartialStructures = 8;
        [Min(1)] public float progressiveFreezeRate=200;
        [Range(.04f,.2f)] public float progressiveGeometryInterval=.067f;
        [Range(160,640)] public int maximumGrowingIceQuantity=320;
        FrozenWaterStructure growingIce;
        float freezeCredit,freezeGeometryClock;
        public int ProgressiveGeometryUpdates { get; private set; }
        public int ProgressiveDetachedSections { get; private set; }
        public Vector3 LastFreezeFront { get; private set; }
        // Serialized compatibility for the historical discrete editor fixtures; no native key binding.
        [HideInInspector] public int partialFreezeQuantity = 40;
        [HideInInspector] public int minimumPartialFreezeQuantity = 20;
        [HideInInspector] public int minimumLiquidRemainder = 20;
        [HideInInspector] public float partialFreezeInterval = .25f;
        public int PartialStructureCount { get; private set; }
        public string PartialFreezeMessage { get; private set; }
        float nextPartialFreezeTime;
        [Header("Stranded-water recovery")]
        [Min(.25f)] public float strandedDistance=1.2f;
        [Min(.1f)] public float strandedDelay=.65f;
        [Min(0)] public float detachedRejoinDelay=.5f;
        [Header("World collision")]
        public LayerMask environmentMask = ~0;
        public Transform ignoredPlayer;

        [Header("Loose water lifetime")]
        public bool expireLooseWater = true;
        [Min(0.1f)] public float looseWaterLifetime = 15f;
        [Min(0f)] public float looseWaterFadeDuration = 3f;
        [Header("Frozen water lifetime")]
        public bool expireFrozenWater = true;
        [Min(0.1f)] public float frozenWaterLifetime = 30f;
        [HideInInspector] public float iceWarningDuration = 5f; // Legacy compatibility; physical melting replaces red warning.
        [Header("Gradual ice melting")]
        public bool gradualIceMelting = true;
        [Min(.1f)] public float iceMeltingDuration = 25f;
        [Min(.1f)] public float tutorialIceMeltingDuration = 50f;
        [Range(4,32)] public int iceMeltStages = 16;
        [Range(1,8)] public int maximumIceColliderUpdatesPerFrame = 2;
        [Tooltip("Legacy early-expiration reclaim opt-in. Fully melted ice has zero remaining units; natural melting creates no persistent water.")]
        public bool reclaimAutomaticallyExpiredIce = false;
        [Header("Forgiving tutorial lifetimes (optional region)")]
        public bool useTutorialLifetimes = true;
        public Transform tutorialLifetimeSpace;
        public Bounds tutorialLifetimeRegion = new Bounds(new Vector3(0, 2, 0), new Vector3(15, 8, 15));
        [Min(0.1f)] public float tutorialLooseWaterLifetime = 30f;
        [Min(0.1f)] public float tutorialFrozenWaterLifetime = 60f;
        [Header("Returning water to basins")]
        [Min(0.05f)] public float basinReturnDuration = 0.35f;
        public struct Droplet
        {
            internal Vector3 laneSide;
            internal float strandedAge,rejoinDelay;internal bool obstructed;
            public Vector3 position, velocity;
            internal uint impactId; // Stable through list compaction, freezing and melting; not physical quantity.
            // Read-only contact history: preserve incoming motion before collision projects it away.
            public Vector3 incomingVelocity;
            public float incomingAge;
            internal LiquidSweepHistory liquidSweep;
            internal uint partialSeparationMask;
            public bool grounded;
            internal bool manuallyRecovered; // Lesson provenance only; never used by simulation forces.
            public int shapeId;
            public float basinReturn;
            public float looseAge, looseLifetime;
        }
        // Eight fixed samples bound the work and cover the recent 90 Hz motion window.
        internal struct LiquidSweepHistory
        {
            public const float MaxAge = .08f;
            public float EndTime, StepDuration;
            public int Count;
            int next;
            int straightSteps;
            Vector3 a, b, c, d, e, f, g, h;

            public void Record(Vector3 from, float endTime, float dt, bool straight)
            {
                if (Mathf.Abs(EndTime - (endTime - dt)) > .0001f ||
                    Mathf.Abs(StepDuration - dt) > .0001f) Count = next = 0;
                switch (next)
                {
                    case 0: a = from; break;
                    case 1: b = from; break;
                    case 2: c = from; break;
                    case 3: d = from; break;
                    case 4: e = from; break;
                    case 5: f = from; break;
                    case 6: g = from; break;
                    default: h = from; break;
                }
                int bit = 1 << next;
                straightSteps = straight ? straightSteps | bit : straightSteps & ~bit;
                next = (next + 1) & 7;
                Count = Mathf.Min(8, Count + 1);
                EndTime = endTime;
                StepDuration = dt;
            }

            public Vector3 Previous(int offset) => ((next - 1 - offset) & 7) switch
            {
                0 => a, 1 => b, 2 => c, 3 => d, 4 => e, 5 => f, 6 => g, _ => h
            };
            public bool IsStraight(int offset) => (straightSteps & (1 << ((next - 1 - offset) & 7))) != 0;
        }

        internal float LiquidSimulationTime => elapsed;
        uint nextImpactId; // Never reset while this stream exists.
        readonly List<Droplet> droplets = new List<Droplet>();
        readonly List<int> selected = new List<int>();
        readonly List<Vector3> guide = new List<Vector3>();
        readonly List<float> distances = new List<float>();
        readonly RaycastHit[] hits = new RaycastHit[32];
        RaycastHit[] gatheringHits = new RaycastHit[8];
        readonly Vector3[] gatheringAnchors = new Vector3[9];
        float magnetTimer;
        int gatherCursor;
        WaterSource[] returnSources;
        readonly List<int> returnSelection = new List<int>();
        float returnScanTimer;
        readonly HashSet<int> selectedSet = new HashSet<int>();
        // One bit per bounded active partial collider. No particle colliders or overlap queries.
        readonly Collider[] separationColliders=new Collider[24];
        readonly Bounds[] separationBounds=new Bounds[24];
        readonly Dictionary<Collider,uint> separationBits=new Dictionary<Collider,uint>();
        Vector3 sourcePosition, target, guidedTarget, followVelocity;
        float emission, swipe, elapsed, accumulator, guideLength;
        int emitted, nextShapeId, currentShapeId;
        bool drawing;
        WaterDropletRenderer display;
        WaterIceSurface ice;
        readonly List<FrozenWaterStructure> frozen = new List<FrozenWaterStructure>();
        public IReadOnlyList<FrozenWaterStructure> FrozenStructures => frozen;
        public int FrozenCount => frozen.Count;
        public string FreezeMessage { get; private set; }
        public IReadOnlyList<Droplet> Droplets => droplets;
        public WaterProjectileSystem Projectiles { get; private set; }
        public bool IsHeld { get; private set; }
        public int SelectedCount => selected.Count;
        public bool IsControlledDrop(int index)=>IsHeld&&selectedSet.Contains(index);
        // Read-only copy for bounded whole-body momentum sampling; never exposes the selected list.
        public bool TryGetControlledDroplet(int slot,out Droplet drop){drop=default;if(!IsHeld||slot<0||slot>=selected.Count)return false;drop=droplets[selected[slot]];return true;}

        // Read-only leading cluster sample for presentation. Never alters droplets or freeze snapshots.
        public bool LeadingMotion(out Vector3 centre,out Vector3 motion,out int count,int maximum=12){
            centre=motion=Vector3.zero;count=0;if(!IsHeld||selected.Count==0)return false;
            var head=droplets[selected[0]].position;
            for(int i=0;i<Mathf.Min(maximum,selected.Count);i++){var d=droplets[selected[i]];if(d.grounded||Vector3.Distance(d.position,head)>dropletRadius*4)continue;centre+=d.position;motion+=d.velocity;count++;}
            if(count==0)return false;centre/=count;motion/=count;return true;
        }
        public bool IsLeadingDrop(int index){
            if(!IsHeld||selected.Count==0)return false;
            for(int i=0;i<Mathf.Min(12,selected.Count);i++)if(selected[i]==index)return !droplets[index].grounded&&(droplets[index].position-droplets[selected[0]].position).sqrMagnitude<=dropletRadius*dropletRadius*16;
            return false;
        }
        // A small local average for the cosmetic leading surface; no simulation state changes.
        public Vector3 ControlledCentre(float fraction)=>ControlledCentre(fraction,selected.Count);
        internal Vector3 ControlledCentre(float fraction,int count){
            if(selected.Count==0)return guidedTarget;float index=Mathf.Clamp01(fraction)*(count-1);int lower=Mathf.FloorToInt(index);float t=index-lower;Vector3 point=Vector3.zero;
            for(int j=-2;j<=2;j++){int a=Mathf.Clamp(lower+j,0,count-1),b=Mathf.Clamp(lower+j+1,0,count-1);point+=Vector3.Lerp(droplets[selected[a]].position,droplets[selected[b]].position,t);}return point/5;
        }
        public int ReclaimedAcquisitionCount {get;private set;}
        public int ManualMeltRecoveredTotal {get;private set;}
        // Only successful progressive commits publish combat contact. Pressing LMB, old ice,
        // melting and rejected geometry never emit this event. Existing snapshot allocation is reused.
        public event System.Action<IReadOnlyList<Droplet>,Vector3?> FreezingAdvanced;

        // One arithmetic scan per enemy sample, independent of droplet count/contact density.
        // No water is consumed and no per-droplet physics query or impact is generated.
        public bool TryGetLiquidMotion(Vector3 capsuleBottom,Vector3 capsuleTop,float radius,float sweptTime,
            out Vector3 position,out Vector3 velocity,out int contacts,WaterImpactAccumulator impact=null,WaterContactCapsule[] compound=null,Vector3 heldLocomotion=default,float actualSweepSince=float.NaN,
            Transform glanceReceiver=null,float glanceTolerance=0f,float glanceMinimumSpeed=0f,bool allowHeldOffense=true)
        {
            position=velocity=Vector3.zero;contacts=0;
            bool glancing = glanceReceiver != null && glanceTolerance > 0f;
            float r=Mathf.Max(.01f,radius)+dropletRadius+(glancing ? glanceTolerance : 0f);
            var minimum=Vector3.Min(capsuleBottom,capsuleTop)-Vector3.one*r;
            var maximum=Vector3.Max(capsuleBottom,capsuleTop)+Vector3.one*r;
            if(compound!=null&&compound.Length>0){minimum=Vector3.one*float.PositiveInfinity;maximum=Vector3.one*float.NegativeInfinity;foreach(var c in compound){float cr=c.Radius+dropletRadius;minimum=Vector3.Min(minimum,Vector3.Min(c.Bottom,c.Top)-Vector3.one*cr);maximum=Vector3.Max(maximum,Vector3.Max(c.Bottom,c.Top)+Vector3.one*cr);}}

            bool measuredSweep = !float.IsNaN(actualSweepSince) && (compound == null || compound.Length == 0);
            float minimumSweepSpeed = impact != null ? impact.MinimumIncomingSpeed : 0f;
            if (glancing) minimumSweepSpeed = Mathf.Max(minimumSweepSpeed, glanceMinimumSpeed);
            int remainingObstructionChecks = 16;
            for(int i=0;i<droplets.Count;i++)
            {
                var d=droplets[i];
                Vector3 motion=d.incomingVelocity.sqrMagnitude>.000001f?d.incomingVelocity:d.velocity;
                Vector3 from = measuredSweep ? d.position : d.position - motion * Mathf.Clamp(sweptTime, 0, .08f);
                Vector3 point;
                if (measuredSweep && TryRecentLiquidSweep(d, actualSweepSince, minimum, maximum, capsuleBottom, capsuleTop, r*r, minimumSweepSpeed, out point, out var sweptMotion))
                    motion = sweptMotion;
                else
                {
                    if (glancing) continue; // Forgiveness requires measured travel.
                    if (!OverlapsLiquidBounds(from, d.position, minimum, maximum)) continue;
                    if(compound!=null&&compound.Length>0){bool accepted=false;point=default;foreach(var c in compound){float cr=c.Radius+dropletRadius;if(SegmentDistanceSquared(from,d.position,c.Bottom,c.Top,out point)<=cr*cr){accepted=true;break;}}if(!accepted)continue;}
                    else if(SegmentDistanceSquared(from,d.position,capsuleBottom,capsuleTop,out point)>r*r)continue;
                }
                bool controlled = impact != null && IsControlledDrop(i);
                if(impact!=null && (allowHeldOffense || !controlled))
                {
                    Vector3 strikeMotion = controlled ? DiscountHeldLocomotion(motion, heldLocomotion) : motion;
                    if (glancing)
                    {
                        if (strikeMotion.sqrMagnitude < minimumSweepSpeed * minimumSweepSpeed) continue;
                        if (remainingObstructionChecks-- <= 0) break;
                        var axis = capsuleTop - capsuleBottom;
                        float t = Mathf.Clamp01(Vector3.Dot(point - capsuleBottom, axis) / Mathf.Max(.000001f, axis.sqrMagnitude));
                        if (!ClearGlancePath(point, capsuleBottom + axis * t, glanceReceiver)) continue;
                    }
                    if(d.impactId==0){d.impactId=++nextImpactId;if(d.impactId==0)d.impactId=++nextImpactId;droplets[i]=d;}
                    impact.Contact(d.impactId,strikeMotion,glancing);
                }
                else if (glancing && controlled) continue;
                contacts++;position+=point;velocity+=motion;
            }
            if(contacts==0)return false;
            position/=contacts;velocity/=contacts;return true;
        }

        internal static Vector3 DiscountHeldLocomotion(Vector3 motion, Vector3 locomotion)
        {
            if (locomotion.sqrMagnitude <= 0f) return motion;
            Vector3 direction = motion.normalized;
            return motion - direction * Mathf.Clamp(Vector3.Dot(locomotion, direction), 0f, motion.magnitude);
        }

        bool ClearGlancePath(Vector3 from, Vector3 to, Transform receiver)
        {
            var delta = to - from;
            float distance = delta.magnitude;
            if (distance < .001f) return true;
            int count = Physics.RaycastNonAlloc(from, delta / distance, hits, distance,
                environmentMask, QueryTriggerInteraction.Ignore);
            if (count == hits.Length) return false;
            for (int i = 0; i < count; i++)
                if (Valid(hits[i].collider) && !hits[i].transform.IsChildOf(receiver)) return false;
            return true;
        }

        static bool OverlapsLiquidBounds(Vector3 from, Vector3 to, Vector3 minimum, Vector3 maximum) =>
            Mathf.Min(from.x,to.x)<=maximum.x && Mathf.Max(from.x,to.x)>=minimum.x &&
            Mathf.Min(from.y,to.y)<=maximum.y && Mathf.Max(from.y,to.y)>=minimum.y &&
            Mathf.Min(from.z,to.z)<=maximum.z && Mathf.Max(from.z,to.z)>=minimum.z;

        bool TryRecentLiquidSweep(Droplet drop, float since, Vector3 minimum, Vector3 maximum,
            Vector3 bottom, Vector3 top, float radiusSquared, float minimumSpeed, out Vector3 point, out Vector3 velocity)
        {
            point = velocity = default;
            var history = drop.liquidSweep;
            float cutoff = Mathf.Max(since, elapsed - LiquidSweepHistory.MaxAge);
            float minimumTravel = minimumSpeed * history.StepDuration;
            Vector3 to = drop.position;
            bool found = false;
            for (int i = 0; i < history.Count && history.EndTime - i * history.StepDuration > cutoff + .00001f; i++)
            {
                var from = history.Previous(i);
                if (history.IsStraight(i) && (to - from).sqrMagnitude >= minimumTravel * minimumTravel &&
                    OverlapsLiquidBounds(from, to, minimum, maximum) &&
                    SegmentDistanceSquared(from, to, bottom, top, out var contact) <= radiusSquared)
                {
                    point = contact;
                    velocity = (to - from) / history.StepDuration;
                    found = true; // Keep the earliest qualifying contact in this sample.
                }
                to = from;
            }
            return found;
        }
        public static float SegmentDistanceSquared(Vector3 a,Vector3 b,Vector3 c,Vector3 d,out Vector3 onWater)
        {
            Vector3 u=b-a,v=d-c,w=a-c;float aa=Vector3.Dot(u,u),ee=Vector3.Dot(v,v),ff=Vector3.Dot(v,w),s,t;
            const float epsilon=.000001f;
            if(aa<=epsilon&&ee<=epsilon){onWater=a;return (a-c).sqrMagnitude;}
            if(aa<=epsilon){s=0;t=Mathf.Clamp01(ff/ee);}
            else
            {
                float cc=Vector3.Dot(u,w);
                if(ee<=epsilon){t=0;s=Mathf.Clamp01(-cc/aa);}
                else
                {
                    float bb=Vector3.Dot(u,v),denominator=aa*ee-bb*bb;
                    s=denominator>epsilon?Mathf.Clamp01((bb*ff-cc*ee)/denominator):0;
                    t=(bb*s+ff)/ee;
                    if(t<0){t=0;s=Mathf.Clamp01(-cc/aa);}else if(t>1){t=1;s=Mathf.Clamp01((bb-cc)/aa);}
                }
            }
            onWater=a+u*s;return (onWater-(c+v*t)).sqrMagnitude;
        }
        public bool BudgetFull => droplets.Count >= dropletBudget;
        public bool AtLengthLimit { get; private set; }

        void Awake() { Initialize(); }
        public void Initialize()
        {
            returnSources = FindObjectsByType<WaterSource>(FindObjectsSortMode.None);
            Projectiles = GetComponent<WaterProjectileSystem>();
            if (Projectiles == null) Projectiles = gameObject.AddComponent<WaterProjectileSystem>();
            Projectiles.Bind(this);
            research = GetComponent<WaterAppearanceProfile>();if(research==null)research=gameObject.AddComponent<WaterAppearanceProfile>();
            display = GetComponent<WaterDropletRenderer>();
            display.Initialize(dropletBudget);
            ice = GetComponent<WaterIceSurface>();
            if (ice == null) ice = gameObject.AddComponent<WaterIceSurface>();
        }
        public void BeginSource(Vector3 position)
        {
            Release();
            if (BudgetFull) return;
            FreezeMessage = null;
            currentShapeId = nextShapeId++;
            IsHeld = drawing = true; sourcePosition = target = position + Vector3.up * (dropletRadius + 0.03f);
            guidedTarget = target; followVelocity = Vector3.zero;
            guide.Add(sourcePosition); guide.Add(sourcePosition); emitted = 0; emission = 1;
        }
        public bool BeginPickup(int index)
        {
            Release();
            if (index < 0 || index >= droplets.Count) return false;
            FreezeMessage = null;
            currentShapeId = nextShapeId++;
            target = droplets[index].position;
            for (int i = 0; i < droplets.Count; i++)
                if ((droplets[i].position - target).sqrMagnitude <= pickupRadius * pickupRadius && ClearGatherPath(droplets[i].position, target))
                { selected.Add(i); selectedSet.Add(i); var drop = droplets[i]; drop.shapeId = currentShapeId; drop.basinReturn = 0; drop.looseAge = drop.looseLifetime = 0; droplets[i] = drop; }
            // Start exactly where the selected water is; no source-position reset.
            sourcePosition = guidedTarget = target; followVelocity = Vector3.zero;
            guide.Add(target); guide.Add(target);
            IsHeld = selected.Count > 0;
            if(IsHeld)foreach(int picked in selected)if(droplets[picked].manuallyRecovered){ReclaimedAcquisitionCount++;break;}
            return IsHeld;
        }
        internal IReadOnlyList<WaterSource> ReturnSources => returnSources;
        internal bool TryGetControlledWaterOrigin(int quantity, out Vector3 origin)
        {
            origin = Vector3.zero;
            if (!IsHeld || quantity <= 0 || selected.Count < quantity) return false;
            // The first selected lanes form the leading end of the existing guide.
            for (int i = 0; i < quantity; i++) origin += droplets[selected[i]].position;
            origin /= quantity; return true;
        }
        internal bool ConsumeControlledWater(int quantity)
        {
            if (!TryGetControlledWaterOrigin(quantity, out _)) return false;
            returnSelection.Clear(); int write = 0, spent = 0;
            for (int read = 0; read < droplets.Count; read++)
            {
                if (spent < quantity && read == selected[spent]) { spent++; continue; }
                droplets[write] = droplets[read];
                if (selectedSet.Contains(read)) returnSelection.Add(write);
                write++;
            }
            droplets.RemoveRange(write, droplets.Count - write);
            selected.Clear(); selected.AddRange(returnSelection);
            selectedSet.Clear(); foreach (int index in selected) selectedSet.Add(index);
            // A source may finish supplying its already-authorized 160-droplet draw.
            if (selected.Count == 0 && (!drawing || emitted >= dropletsPerDraw)) Release();
            if (display != null) display.Show(this);
            return true;
        }
        // Enemy contact spends only held units actually inside the interaction volume.
        public int ConsumeControlledContact(Vector3 centre,float radius,int requested,out Vector3 contact)
        {
            contact=Vector3.zero;if(!IsHeld||requested<=0)return 0;
            HashSet<int> spend=null;float r2=radius*radius;
            foreach(int i in selected)if((droplets[i].position-centre).sqrMagnitude<=r2)
            {if(spend==null)spend=new HashSet<int>();spend.Add(i);contact+=droplets[i].position;if(spend.Count>=requested)break;}
            if(spend==null)return 0;contact/=spend.Count;StopSourceEmission();returnSelection.Clear();int write=0;
            for(int read=0;read<droplets.Count;read++){if(spend.Contains(read))continue;droplets[write]=droplets[read];if(selectedSet.Contains(read))returnSelection.Add(write);write++;}
            droplets.RemoveRange(write,droplets.Count-write);selected.Clear();selected.AddRange(returnSelection);selectedSet.Clear();foreach(int i in selected)selectedSet.Add(i);
            if(selected.Count==0)Release();if(display!=null)display.Show(this);return spend.Count;
        }
        float directedFollowResponse,directedFollowGoal;
        public void SetDirectedFollowResponse(float response){directedFollowGoal=Mathf.Max(0,response);}
        public void SetTarget(Vector3 position, float speed, float guideDistance = float.PositiveInfinity)
        { target = position; swipe = Mathf.Clamp01(speed); manipulationDistance = guideDistance; }
        float CloseRangeWeight => !closeRangeSculpting || float.IsInfinity(manipulationDistance) ? 0 :
            1f-Mathf.SmoothStep(0,1,Mathf.InverseLerp(Mathf.Max(.5f,closeRangeFullDistance),
                Mathf.Max(closeRangeFullDistance+.1f,closeRangeFadeDistance),manipulationDistance));
        // Storage transfers committed units only; this path never authorizes environmental emission.
        public int AddControlledWater(int requested,Vector3 origin)
        {
            int quantity=Mathf.Min(Mathf.Max(0,requested),Mathf.Max(0,dropletBudget-droplets.Count));
            if(quantity==0)return 0;
            if(!IsHeld)
            {
                Release();currentShapeId=nextShapeId++;IsHeld=true;
                sourcePosition=target=guidedTarget=origin;followVelocity=Vector3.zero;
                guide.Add(origin);guide.Add(origin);FreezeMessage=null;
            }
            // Appended selection entries are the tail. Join there without resetting an existing guide/head.
            Vector3 position=selected.Count>0?droplets[selected[selected.Count-1]].position:origin;
            Vector3 velocity=selected.Count>0?droplets[selected[selected.Count-1]].velocity:Vector3.zero;
            uint separation=selected.Count>0?droplets[selected[selected.Count-1]].partialSeparationMask:0;
            for(int i=0;i<quantity;i++)
            {
                float angle=(droplets.Count+i)*2.399963f;
                Vector3 offset=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle*.73f),Mathf.Sin(angle))*dropletRadius*.35f;
                droplets.Add(new Droplet{position=position+offset,velocity=velocity,shapeId=currentShapeId,partialSeparationMask=separation});
                selected.Add(droplets.Count-1);selectedSet.Add(droplets.Count-1);
            }
            if(display!=null)display.Show(this);
            return quantity;
        }
        public void StopSourceEmission() { drawing=false;emission=0; }
        public void Release()
        {
            cursorMotion.Clear();cursorIntentExplicit=cursorRequestReady=false;precisionControl=false;directedFollowResponse=directedFollowGoal=0;StopProgressiveFreezing();growingIce=null;
            // Only the held selection gets a new clock. Repeated idle Release calls do not prolong loose water.
            foreach (int index in selected)
                if (index >= 0 && index < droplets.Count)
                {
                    var drop = droplets[index]; drop.looseAge = 0;
                    drop.looseLifetime = GetLooseLifetime(drop.position); droplets[index] = drop;
                }
            magnetTimer = 0; gatherCursor = 0;
            IsHeld = drawing = false; selected.Clear(); selectedSet.Clear(); guide.Clear(); distances.Clear();
            guideInputReady=false;extensionCredit=recollectWeight=0;ExtensionMovementSpeed=DesiredExtensionLength=0;MaintainingExtension=false;emission = 0; swipe = 0; followVelocity = Vector3.zero; manipulationDistance = float.PositiveInfinity; AtLengthLimit = false;
        }
        public void ResetWater()
        {
            if (Projectiles != null) Projectiles.Clear();
            LastProgressiveStructure=null;Release(); ClearStructures(); droplets.Clear(); nextShapeId = 0; accumulator = 0; FreezeMessage = null;
            if (display != null) display.Show(this);
            nextPartialFreezeTime=elapsed;PartialFreezeMessage=null;ProgressiveGeometryUpdates=ProgressiveDetachedSections=0;
        }
        public bool FreezeHeld()
        {
            if (!IsHeld || selected.Count == 0)
            { FreezeMessage = "Hold water to freeze it, or aim at ice and press F to melt that structure."; return false; }
            if (ice == null) Initialize();
            var snapshot = new List<Droplet>(selected.Count);
            foreach (int index in selected) snapshot.Add(droplets[index]);
            if(!BuildFrozenSnapshot(snapshot,false,out _))return false;
            // Selection indices are ascending; remove backwards to preserve other liquid.
            for (int i = selected.Count - 1; i >= 0; i--) droplets.RemoveAt(selected[i]);
            selected.Clear(); selectedSet.Clear(); // Committed drops are no longer a loose-water release.
            Release(); FreezeMessage = null;
            if (display != null) display.Show(this);
            return true;
        }
        FrozenWaterStructure guidedIce;
        bool guidedPaused;float guidedWaterCredit;
        public bool GuidedReuseWaiting {get;private set;}
        public Vector3 GuidedGeometryFront=>guidedIce!=null&&guidedIce.Surface.UsesGuidedLoft?guidedIce.Surface.GuidedWorldFrame.centre:LastFreezeFront;
        public bool TryGuidedSection(Vector3 from,Vector3 to,int quantity,PortableWaterStorage reserve,out string reason,Vector3? heading=null,float waterPerMetre=0)
        {
            GuidedReuseWaiting=false;reason=null;
            int held=IsHeld?SelectedCount:0,stored=reserve!=null&&reserve.Available&&!reserve.AwaitingAcquisitionInputRelease?reserve.StoredQuantity:0;
            bool metered=waterPerMetre>0;
            if((!metered&&(quantity<1||held+stored<quantity))||(metered&&held+stored<1)){reason="No water available";return false;}
            if(ice==null)Initialize();
            if(guidedIce!=null&&(!frozen.Contains(guidedIce)||!guidedIce.IsSolid||guidedIce.Surface.AppliedMeltFraction>0))guidedIce=null;
            if(guidedIce!=null&&(!guidedIce.Surface.UsesGuidedLoft||
                (guidedPaused&&(Vector3.Distance(from,guidedIce.Surface.GuidedWorldFrame.centre)>4.8f||Vector3.Distance(to,guidedIce.Surface.GuidedWorldFrame.centre)>3.5f))))guidedIce=null;
            if(guidedIce==null){guidedWaterCredit=0;if(PartialStructureCount>=maximumPartialStructures){reason="Ice structure limit";return false;}}
            Vector3 start=guidedIce!=null?guidedIce.Surface.GuidedWorldFrame.centre:from;
            Vector3 tangent=guidedIce!=null?guidedIce.Surface.GuidedWorldFrame.tangent:(to-start).normalized;
            if(guidedIce!=null&&heading.HasValue)
            {
                Vector3 aim=heading.Value.normalized;float flat=Vector3.ProjectOnPlane(aim,Vector3.up).magnitude;
                Vector3 flatDelta=Vector3.ProjectOnPlane(to-start,Vector3.up),flatTangent=Vector3.ProjectOnPlane(tangent,Vector3.up);
                if(flatDelta.sqrMagnitude>.0001f&&flatTangent.sqrMagnitude>.01f&&Vector3.Dot(flatDelta,flatTangent)<-.01f)
                {GuidedReuseWaiting=true;reason="Following existing ice - guide the turn gradually";return false;}
                float integrated=start.y+aim.y/Mathf.Max(.08f,flat)*flatDelta.magnitude;
                to.y=Mathf.Clamp(integrated,to.y-.3f,to.y+.3f);
            }
            Vector3 delta=to-start;
            if(guidedIce!=null&&(delta.magnitude<.12f||Vector3.Dot(delta.normalized,tangent)<.05f))
            {GuidedReuseWaiting=true;reason="Following existing ice - guide the turn gradually";return false;}
            // Geometry density is independent of paid water units; cheap paths keep identical width/detail.
            var geometry=GuidedIceLoft.Curve(start,to,tangent,12);
            float length=0;for(int i=1;i<geometry.Count;i++)length+=Vector3.Distance(geometry[i-1].position,geometry[i].position);
            float exact=metered?length*waterPerMetre-guidedWaterCredit:quantity;
            int paid=metered?Mathf.CeilToInt(exact-.00001f):quantity;
            if(paid<1){GuidedReuseWaiting=guidedIce!=null;reason="Following existing ice";return false;}
            if(held+stored<paid){reason="No water available";return false;}
            GuidedIceLoft.Frame? continuation=null;FrozenWaterStructure continuationOwner=null;
            if(guidedIce!=null&&(guidedIce.Snapshot.Count+paid>maximumGrowingIceQuantity||
                guidedIce.Surface.GuidedRingCount+Mathf.CeilToInt(length/Mathf.Max(.1f,guidedIce.Surface.guidedRingSpacing))+2>guidedIce.Surface.maximumRingsPerRun))
            {
                if(PartialStructureCount>=maximumPartialStructures){reason="Ice structure limit";return false;}
                continuation=guidedIce.Surface.GuidedWorldFrame;continuationOwner=guidedIce;guidedIce=null;
            }
            var drops=new List<Droplet>(paid);
            for(int i=0;i<paid;i++)
            {
                float sample=(paid==1?.5f:i/(float)(paid-1))*(geometry.Count-1);int lo=Mathf.FloorToInt(sample),hi=Mathf.Min(lo+1,geometry.Count-1);
                drops.Add(new Droplet{position=Vector3.Lerp(geometry[lo].position,geometry[hi].position,sample-lo),shapeId=currentShapeId});
            }
            bool accepted=guidedIce==null?BuildFrozenSnapshot(drops,true,out guidedIce,true,continuation,geometry):guidedIce.AppendFrozen(drops,true,out reason,true,geometry);
            if(!accepted)
            {
                reason=reason??FreezeMessage;if(continuationOwner!=null)guidedIce=continuationOwner;
                else if(guidedIce!=null&&!frozen.Contains(guidedIce))guidedIce=null;
                GuidedReuseWaiting=guidedIce!=null&&reason==GuidedIceLoft.TightTurn;return false;
            }
            int take=Mathf.Min(held,paid);StopSourceEmission();if(take>0)ConsumeControlledWater(take);
            if(paid>take)reserve.SpendForConstruction(paid-take);
            guidedWaterCredit=metered?Mathf.Clamp(paid-exact,0,.99999f):0;
            guidedPaused=false;guidedIce.name="Guided traversal ice";LastFreezeFront=GuidedGeometryFront;ProgressiveGeometryUpdates++;return true;
        }
        public void EndGuidedConstruction(){guidedPaused=true;GuidedReuseWaiting=false;}
        bool BuildFrozenSnapshot(List<Droplet> snapshot,bool progressive,out FrozenWaterStructure structure,bool guided=false,GuidedIceLoft.Frame? guidedSeed=null,List<Droplet> guidedGeometry=null)
        {
            if(ice==null)Initialize();
            var obj = new GameObject(progressive?"Partial ice - tail section":"Ice structure " + (currentShapeId + 1));
            // Siblings, not children of liquid: liquid collision must see earlier ice.
            SceneManager.MoveGameObjectToScene(obj, gameObject.scene);
            structure = obj.AddComponent<FrozenWaterStructure>();
            if (!structure.Build(this, snapshot, ice, out string reason,guided,guidedSeed,guidedGeometry))
            { FreezeMessage = reason; Dispose(obj); return false; }
            frozen.Add(structure);
            structure.IsProgressive=progressive;if(progressive)PartialStructureCount++;
            return true;
        }
        // Damage identity spans every geometry section of one uninterrupted freeze action.
        public int ProgressiveFreezeActionId {get;private set;}
        public FrozenWaterStructure LastProgressiveStructure {get;private set;}
        bool progressiveFreezeActionActive;
        public void StopProgressiveFreezing(){freezeCredit=freezeGeometryClock=0;progressiveFreezeActionActive=false;}
        // Real time controls the front. At most one mesh transaction per bounded interval;
        // no catch-up loop or hidden commits after LMB is released.
        public int AdvanceProgressiveFreeze(bool held,float dt)
        {
            if(!held||!enableProgressiveFreezing||!IsHeld||selected.Count==0)
            {StopProgressiveFreezing();return 0;}
            // A paused frame is not a second attack when the same held action resumes.
            if(dt<=0){freezeCredit=freezeGeometryClock=0;return 0;}
            if(!progressiveFreezeActionActive)
            {
                unchecked { ProgressiveFreezeActionId++; }
                progressiveFreezeActionActive=true;
            }
            StopSourceEmission(); // Freezing never silently finishes an environmental draw.
            freezeCredit+=Mathf.Max(1,progressiveFreezeRate)*dt;
            freezeGeometryClock+=dt;
            if(freezeGeometryClock+0.00001f<Mathf.Clamp(progressiveGeometryInterval,.04f,.2f))return 0;
            int quantity=Mathf.Min(selected.Count,Mathf.FloorToInt(freezeCredit+.0001f));
            if(quantity==0)return 0;
            freezeGeometryClock=0;
            if(growingIce!=null&&(!frozen.Contains(growingIce)||!growingIce.IsSolid||growingIce.Surface.AppliedMeltFraction>0||
                growingIce.Snapshot.Count>=Mathf.Clamp(maximumGrowingIceQuantity,160,640)))growingIce=null;
            if(growingIce==null&&PartialStructureCount>=Mathf.Clamp(maximumPartialStructures,1,24))
            {PartialFreezeMessage="Ice limit - aim at an earlier structure and press F to melt it";freezeCredit=0;return 0;}
            float gap=ice.ConnectionGap;
            int coherent=1;
            for(int i=selected.Count-2;i>=selected.Count-quantity;i--)
            {if(Vector3.Distance(droplets[selected[i+1]].position,droplets[selected[i]].position)>gap)break;coherent++;}
            quantity=Mathf.Min(quantity,coherent);
            bool connected=true;
            if(growingIce!=null)
            {
                var end=growingIce.Snapshot[growingIce.Snapshot.Count-1].position+growingIce.Displacement;
                connected=Vector3.Distance(end,droplets[selected[selected.Count-1]].position)<=gap;
                quantity=Mathf.Min(quantity,Mathf.Clamp(maximumGrowingIceQuantity,160,640)-growingIce.Snapshot.Count);
            }
            var snapshot=new List<Droplet>(quantity);
            for(int i=0;i<quantity;i++)snapshot.Add(droplets[selected[selected.Count-1-i]]);
            Vector3? previousFront=connected&&growingIce!=null?
                growingIce.Snapshot[growingIce.Snapshot.Count-1].position+growingIce.Displacement:(Vector3?)null;
            bool accepted;
            if(growingIce==null)accepted=BuildFrozenSnapshot(snapshot,true,out growingIce);
            else {accepted=growingIce.AppendFrozen(snapshot,connected,out string reason);FreezeMessage=reason;}
            if(!accepted){PartialFreezeMessage=FreezeMessage;freezeCredit=0;return 0;}
            growingIce.name="Growing ice - tail to tip";LastFreezeFront=snapshot[snapshot.Count-1].position;
            ProgressiveGeometryUpdates++;if(!connected)ProgressiveDetachedSections++;
            float removeLength=guideLength*quantity/Mathf.Max(1,selected.Count-1);
            // The guide defines selected[0] as the leading lane (phase 1). Consume its trailing
            // suffix backwards so the leading liquid and its control target remain untouched.
            int start=selected.Count-quantity;
            for(int i=selected.Count-1;i>=start;i--)droplets.RemoveAt(selected[i]);
            selected.RemoveRange(start,quantity);selectedSet.Clear();foreach(int index in selected)selectedSet.Add(index);
            LastProgressiveStructure=growingIce;
            if(selected.Count==0)Release();
            if(IsHeld)
            {
                TrimFrozenGuideTail(removeLength);
                AllowPartialSeparation(growingIce.Surface.Collision);
            }
            freezeCredit=Mathf.Max(0,freezeCredit-quantity);
            PartialFreezeMessage=IsHeld?"Freezing tail to tip":"Water fully frozen";
            FreezingAdvanced?.Invoke(snapshot,previousFront);
            if(display!=null)display.Show(this);
            return quantity;
        }
        void TrimFrozenGuideHead(float distance)
        {
            while(distance>.0001f&&guide.Count>=2)
            {
                int end=guide.Count-1;float length=Vector3.Distance(guide[end],guide[end-1]);
                if(guide.Count>2&&length<=distance){guide.RemoveAt(end);distance-=length;continue;}
                guide[end]=Vector3.MoveTowards(guide[end],guide[end-1],distance);break;
            }
            distances.Clear();distances.Add(0);guideLength=0;
            for(int i=1;i<guide.Count;i++){guideLength+=Vector3.Distance(guide[i-1],guide[i]);distances.Add(guideLength);}
        }
        public bool FreezeTail()
        {
            bool Fail(string message){PartialFreezeMessage=message;return false;}
            if(!enableProgressiveFreezing)return Fail("Partial freezing disabled");
            if(!IsHeld)return Fail("Hold RMB or Q to freeze the tail");
            if(elapsed<nextPartialFreezeTime)return Fail("Tail freeze cooling down");
            if(PartialStructureCount>=Mathf.Clamp(maximumPartialStructures,1,24))return Fail("Partial ice limit - melt a section or use F");
            int minimum=Mathf.Max(8,minimumPartialFreezeQuantity);
            int quantity=Mathf.Min(Mathf.Clamp(partialFreezeQuantity,minimum,Mathf.Max(minimum,dropletsPerDraw)),selected.Count-Mathf.Max(1,minimumLiquidRemainder));
            if(quantity<minimum)return Fail("More liquid needed - F still freezes the whole mass");
            // Indices encode ordered guide lanes. Stop at a spatial gap rather than freezing scattered pickups.
            float gap=ice!=null?ice.ConnectionGap:1.6f;int coherent=1;
            for(int i=selected.Count-2;i>=selected.Count-quantity;i--)
            {
                if(Vector3.Distance(droplets[selected[i]].position,droplets[selected[i+1]].position)>gap)break;
                coherent++;
            }
            quantity=Mathf.Min(quantity,coherent);
            if(quantity<minimum)return Fail("Tail scattered - gather or stretch it before C");
            int oldCount=selected.Count,start=oldCount-quantity;var snapshot=new List<Droplet>(quantity);
            for(int i=start;i<oldCount;i++)snapshot.Add(droplets[selected[i]]);
            if(!BuildFrozenSnapshot(snapshot,true,out var structure))return Fail(FreezeMessage);
            // All surviving selected indices are below the removed suffix, so none needs reindexing.
            for(int i=oldCount-1;i>=start;i--)droplets.RemoveAt(selected[i]);
            selected.RemoveRange(start,quantity);selectedSet.Clear();foreach(int index in selected)selectedSet.Add(index);
            LastProgressiveStructure=growingIce;
            AllowPartialSeparation(structure.Surface.Collision);
            TrimFrozenGuideTail(guideLength*quantity/Mathf.Max(1,oldCount-1));
            // Pending source emission would silently replace frozen water: require an explicit new draw instead.
            StopSourceEmission();nextPartialFreezeTime=elapsed+Mathf.Max(.1f,partialFreezeInterval);
            FreezeMessage=null;PartialFreezeMessage="Tail frozen - keep guiding the liquid";
            if(display!=null)display.Show(this);
            return true;
        }
        void TrimFrozenGuideTail(float distance)
        {
            while(distance>.0001f&&guide.Count>=2)
            {
                float length=Vector3.Distance(guide[0],guide[1]);
                if(guide.Count>2&&length<=distance){guide.RemoveAt(0);distance-=length;continue;}
                if(length>.00001f)guide[0]=Vector3.MoveTowards(guide[0],guide[1],distance);
                break;
            }
            distances.Clear();distances.Add(0);guideLength=0;
            for(int i=1;i<guide.Count;i++){guideLength+=Vector3.Distance(guide[i-1],guide[i]);distances.Add(guideLength);}
            if(guide.Count>0)sourcePosition=guide[0];
        }
        Bounds SeparationBounds(Collider collider)
        {
            Bounds bounds=collider.bounds;
            bounds.Expand(2*(dropletRadius+.01f+(ice!=null?ice.hoverAmplitude:.06f)));
            return bounds;
        }
        void AllowPartialSeparation(Collider collider)
        {
            int slot=0;
            uint bit;
            if(separationBits.TryGetValue(collider,out bit))
            {while(slot<separationColliders.Length&&separationColliders[slot]!=collider)slot++;}
            else
            {while(slot<separationColliders.Length&&separationColliders[slot]!=null)slot++;bit=1u<<slot;}
            if(slot==separationColliders.Length)return;
            Bounds bounds=SeparationBounds(collider);bool any=false;
            foreach(int index in selected)
            {
                var drop=droplets[index];if(!bounds.Contains(drop.position))continue;
                drop.partialSeparationMask|=bit;drop.grounded=false;droplets[index]=drop;any=true;
            }
            if(any){separationColliders[slot]=collider;separationBounds[slot]=bounds;separationBits[collider]=bit;}
        }
        uint RemoveSeparationCollider(Collider collider)
        {
            if(collider==null||!separationBits.TryGetValue(collider,out uint bit))return 0;
            separationBits.Remove(collider);
            for(int i=0;i<separationColliders.Length;i++)if(separationColliders[i]==collider){separationColliders[i]=null;break;}
            return bit;
        }
        uint UpdatedSeparationMask(Vector3 point,uint mask)
        {
            for(int i=0;i<separationColliders.Length&&mask!=0;i++)
            {
                uint bit=1u<<i;if((mask&bit)==0)continue;
                var collider=separationColliders[i];
                if(collider==null||!collider.enabled||!separationBounds[i].Contains(point))mask&=~bit;
            }
            return mask;
        }
        bool ValidForDrop(Collider collider,uint mask)=>Valid(collider)&&
            (mask==0||!separationBits.TryGetValue(collider,out uint bit)||(mask&bit)==0);
        public bool Melt(FrozenWaterStructure structure) => RemoveStructure(structure, true, true);
        public bool Expire(FrozenWaterStructure structure) => RemoveStructure(structure, reclaimAutomaticallyExpiredIce);
        bool RemoveStructure(FrozenWaterStructure structure, bool reclaimWater, bool manual=false)
        {
            if (structure == null || structure.Owner != this || !frozen.Contains(structure)) return false;
            int remaining=reclaimWater?structure.RecoverableWaterCount:0;
            if(remaining>Mathf.Max(0,dropletBudget-droplets.Count))
            {FreezeMessage="Not enough active-water capacity to melt this structure";return false;}
            frozen.Remove(structure);
            uint removedSeparation=RemoveSeparationCollider(structure.Surface.Collision);
            if(structure.IsProgressive)PartialStructureCount=Mathf.Max(0,PartialStructureCount-1);
            // Reclaimed positions are read before releasing the deformation cache below.
            int restoredShape = nextShapeId++;
            if(manual)ManualMeltRecoveredTotal+=remaining;
            for(int k=0;k<remaining;k++)
            {
                // Spread remaining units across the original mass instead of returning only its head.
                int index=Mathf.Min(structure.Snapshot.Count-1,Mathf.FloorToInt((k+.5f)*structure.Snapshot.Count/remaining));
                var drop = structure.Snapshot[index]; if(manual)drop.manuallyRecovered=true; drop.partialSeparationMask=0;drop.position = structure.Surface.MapMeltedPoint(drop.position+structure.Displacement); drop.velocity = drop.incomingVelocity = Vector3.zero; drop.grounded = false; drop.shapeId = restoredShape; drop.basinReturn = 0; drop.looseAge = 0; drop.looseLifetime = GetLooseLifetime(drop.position);
                drop.liquidSweep = default;
                droplets.Add(drop);
            }
            // Puddles that were sleeping on this structure must fall too.
            for (int i = 0; i < droplets.Count; i++)
            { var drop = droplets[i]; drop.partialSeparationMask&=~removedSeparation;drop.grounded = false; droplets[i] = drop; }
            structure.ReleaseResources();
            FreezeMessage = null; Dispose(structure.gameObject);
            if (display != null) display.Show(this);
            return true;
        }
        void ClearStructures()
        {
            foreach (var structure in frozen)
                if (structure != null) { structure.ReleaseResources(); Dispose(structure.gameObject); }
            frozen.Clear();
            PartialStructureCount=0;
            separationBits.Clear();System.Array.Clear(separationColliders,0,separationColliders.Length);
        }
        static void Dispose(Object obj) { if (Application.isPlaying) Destroy(obj); else DestroyImmediate(obj); }
        void OnDisable() { Release(); if (Projectiles != null) Projectiles.Clear(); }
        void OnDestroy() { ClearStructures(); }
        void LateUpdate()
        {
            const float step = 1f / 90f;
            accumulator += Mathf.Min(Time.deltaTime, 0.06f);
            while (accumulator >= step) { SimulateFluidStep(step); accumulator -= step; }
            // Lifetimes use frame time, not the fluid catch-up cap: low FPS must not prolong water.
            UpdateBasinReturns(Time.deltaTime);
            if (display != null) display.Show(this);
        }
        // Also used by editor validation to exercise the actual simulation deterministically.
        public void SimulateStep(float dt)
        {
            if (dt <= 0) return;
            SimulateFluidStep(dt); UpdateBasinReturns(dt);
        }
        void SimulateFluidStep(float dt)
        {
            elapsed += dt;
            bool experiment=research!=null;
            float precision=PrecisionControlActive?Mathf.SmoothStep(0,1,swipe):0;
            if(droplets.Count>0&&separationBits.Count>0)
                for(int i=0;i<separationColliders.Length;i++)if(separationColliders[i]!=null)separationBounds[i]=SeparationBounds(separationColliders[i]);
            if (IsHeld)
            {
                if(cursorFollowing){
                    if(!cursorMotion.Ready)cursorMotion.Reset(guidedTarget,followVelocity);
                    bool moving=cursorIntentExplicit?cursorIntent:cursorRequestReady&&(target-lastCursorRequest).sqrMagnitude>1e-8f;
                    lastCursorRequest=target;cursorRequestReady=true;
                    guidedTarget=cursorMotion.Step(target,dt,Mathf.Max(.1f,maximumFollowSpeed)*Mathf.Max(1,fastFollowBoost),moving,cursorCirculation&&!progressiveFreezeActionActive);
                    followVelocity=cursorMotion.Velocity;
                }else{
                    // Recovered enemy-directed foundation is parked here until Phase B.
                    float response=Mathf.Max(.1f,followResponsiveness)*Mathf.Lerp(1,1.35f*Mathf.Max(1,fastFollowBoost),swipe);
                    directedFollowResponse=Mathf.Lerp(directedFollowResponse,directedFollowGoal,1-Mathf.Exp(-18*dt));response=Mathf.Max(response,directedFollowResponse);
                    guidedTarget=Vector3.SmoothDamp(guidedTarget,target,ref followVelocity,1/response,Mathf.Max(.1f,maximumFollowSpeed)*Mathf.Lerp(1,Mathf.Max(1,fastFollowBoost),swipe),dt);
                }
                UpdateGuide(dt);
                sourcePosition = guide[0]; // New droplets join the moving tail, never a permanent source tether.
                if (drawing)
                {
                    emission += dt * emissionRate;
                    while (emission >= 1 && emitted < dropletsPerDraw && !BudgetFull)
                    {
                        emission -= 1;
                        float angle = emitted * 2.399963f;
                        Vector3 spread = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * (dropletRadius * 1.5f);
                        droplets.Add(new Droplet { position = sourcePosition + spread, shapeId = currentShapeId });
                        selected.Add(droplets.Count - 1); selectedSet.Add(droplets.Count - 1); emitted++;
                    }
                    emission = Mathf.Min(emission, 1f);
                }
            }
            if (IsHeld && magneticGathering)
            {
                magnetTimer -= dt;
                if (magnetTimer <= 0)
                { GatherNearbyWater(); magnetTimer = Mathf.Max(0.05f, magnetScanInterval); }
            }
            int slot = 0;
            for (int i = 0; i < droplets.Count; i++)
            {
                Droplet drop = droplets[i];drop.rejoinDelay=Mathf.Max(0,drop.rejoinDelay-dt);
                bool held = IsHeld && selectedSet.Contains(i);
                if (!held && drop.basinReturn > 0) continue;
                if (!held && drop.grounded && drop.velocity.sqrMagnitude < 0.0009f)
                {if(drop.incomingVelocity.sqrMagnitude>0){drop.incomingAge+=dt;if(drop.incomingAge>.08f)drop.incomingVelocity=Vector3.zero;droplets[i]=drop;}droplets[i]=drop;continue;}
                Vector3 acceleration = Vector3.down * gravity;
                float headFollow = 0,cursorWeight=0;Vector3 cursorDesired=Vector3.zero;
                if (held)
                {
                    // Distributed moving lanes retain a readable stream while particles flow within it.
                    int count = Mathf.Max(1, selected.Count);
                    float phase = count == 1 ? 1f : 1f - slot / (float)(count - 1);
                    if(experiment)phase=1-Mathf.Pow(1-phase,research.leadingConcentration);
                    float headWeight = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.65f, 1f, phase));
                    headFollow = headWeight * swipe;cursorWeight=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.6f,.9f,phase));
                    float ripple = Mathf.Sin(elapsed * (3f + swipe * 4f) - phase * 15f) * 0.025f;
                    Vector3 along;
                    Vector3 desired = SampleGuide(Mathf.Clamp01(phase + ripple), out along);
                    Vector3 side=Vector3.ProjectOnPlane(drop.laneSide,along);
                    if(side.sqrMagnitude<.0001f)side=Vector3.Cross(Mathf.Abs(along.y)>.94f?Vector3.right:Vector3.up,along);
                    if(side.sqrMagnitude<.0001f)side=Vector3.right;side.Normalize();drop.laneSide=side;
                    float lane = (slot % 5 - 2) * dropletRadius * 1.1f;
                    if(experiment)lane*=Mathf.Lerp(.6f,1.2f,phase);
                    desired += side * lane + Vector3.up * (Mathf.Sin(slot * 2.4f + elapsed * 4f) * dropletRadius * 0.55f);
                    float roundness = restingRadius <= 0 ? 0 : 1f - Mathf.SmoothStep(0, 1,
                        Mathf.InverseLerp(compactTrailLength, Mathf.Max(compactTrailLength + 0.01f, restingRadius * 4f), guideLength));
                    if (roundness > 0)
                    {
                        Vector3 centre = SampleGuide(0.5f, out Vector3 axis);
                        if (axis.sqrMagnitude < 0.01f) axis = Vector3.forward;
                        Vector3 across = Vector3.Cross(Vector3.up, axis).normalized;
                        if (across.sqrMagnitude < 0.01f) across = Vector3.right;
                        Vector3 normal = Vector3.Cross(axis, across).normalized;
                        float u = phase * 2f - 1f;
                        float ring = Mathf.Sqrt(Mathf.Max(0, 1f - u * u)) * restingRadius;
                        float angle = slot * 2.399963f + elapsed * restingSwirlSpeed;
                        Vector3 sphere = centre + axis * (u * restingRadius) +
                            (across * Mathf.Cos(angle) + normal * Mathf.Sin(angle)) * ring;
                        desired = Vector3.Lerp(desired, sphere, roundness);
                    }
                    // Per-particle phases keep the cloud lively without moving its guide or growing its trail.
                    // Each offset is bounded; active swipes reduce it so precision remains the priority.
                    if(internalMotionAmplitude>0)
                    {
                        float internalPhase=slot*2.399963f+elapsed*Mathf.Max(0,internalMotionSpeed)*Mathf.PI*2;
                        float internalAmplitude=internalMotionAmplitude*Mathf.Lerp(1f,.2f,swipe)*.57735f;
                        desired+=new Vector3(Mathf.Sin(internalPhase),Mathf.Sin(internalPhase*1.37f),Mathf.Cos(internalPhase*.83f))*internalAmplitude;
                    }
                    // A coherent travelling wave moves the centreline, not just individual lanes.
                    // Its wavelength spans many freeze sections, so averaging does not erase it.
                    float wavePhase = Mathf.Lerp(phase, 0.5f, roundness);
                    float wave = elapsed * wobbleSpeed * Mathf.PI * 2f - wavePhase * wobbleCycles * Mathf.PI * 2f;
                    float envelope = 0.15f + 0.85f * Mathf.Sin(Mathf.PI * phase);
                    float amplitude = Mathf.Max(0, wobbleAmplitude) * Mathf.Lerp(envelope, 0.5f, roundness);
                    desired += side * (Mathf.Sin(wave) * amplitude) + Vector3.up * (Mathf.Cos(wave * 0.83f + wavePhase * 1.7f) * amplitude * 0.5f);
                    cursorDesired=desired;
                    // Counter gravity only while held. No tether survives release.
                    // Let the leading drops inherit some guide velocity during fast gestures.
                    // The tail retains its original lag, so improved aiming does not erase the snake.
                    Vector3 leadingVelocity = followVelocity * headFollow * (1f - 1f / Mathf.Max(1f, fastFollowBoost));
                    acceleration = (desired - drop.position) * Mathf.Lerp(gentleResponse, fastResponse, swipe) - (drop.velocity - leadingVelocity) * heldDrag;
                    if (headResponsiveness > 0 && headWeight > 0)
                    {
                        // Bypass the guide's positional lag only at the leading end.
                        // A damped spring with guide-velocity feed-forward keeps it responsive
                        // without teleporting; all existing collision sweeps still apply.
                        Vector3 headDesired = desired + (target - guidedTarget);
                        float response = headResponsiveness;
                        Vector3 headAcceleration = (headDesired - drop.position) * (response * response)
                            - (drop.velocity - followVelocity) * (2f * response);
                        acceleration = Vector3.Lerp(acceleration, headAcceleration, headWeight);
                    }
                    if(deliberateSculpting&&recollectWeight>0){float factor=Mathf.Lerp(1,recollectionResponse,recollectWeight);acceleration=(desired-drop.position)*Mathf.Lerp(gentleResponse,fastResponse,swipe)*factor-(drop.velocity-leadingVelocity)*heldDrag*Mathf.Sqrt(factor);}
                    if(experiment){
                        acceleration*=Mathf.Lerp(1,research.fastHeadResponse,headWeight*swipe);
                        var heading=desired-drop.position;
                        if(heading.sqrMagnitude>.000001f){heading.Normalize();float opposing=Vector3.Dot(drop.velocity,heading);if(opposing<0)drop.velocity-=heading*opposing*(1-Mathf.Exp(-research.reversalBraking*headWeight*swipe*dt));}
                    }
                    slot++;
                }
                if(held&&precision>0&&headFollow>0){
                    acceleration*=Mathf.Lerp(1,precisionHeadAcceleration,precision*headFollow);
                    var intent=target-drop.position;float distance=intent.magnitude;
                    if(distance>.001f){var direction=intent/distance;float away=Vector3.Dot(drop.velocity,direction);if(away<0)drop.velocity-=direction*(away*(1-Mathf.Exp(-precisionReversalBraking*precision*headFollow*dt)));}
                }
                float velocityLimit=held?Mathf.Max(.1f,maximumHeldFollowerSpeed)*Mathf.Lerp(1,Mathf.Max(1,fastFollowBoost),headFollow)*Mathf.Lerp(1,precisionSpeedMultiplier,precision*headFollow):22;
                var integrated=drop.velocity+acceleration*dt;
                if(held&&cursorFollowing){
                    // One positional path drives the leading body; there is no second head spring.
                    var controlled=Vector3.ClampMagnitude((cursorDesired-drop.position)/dt,Mathf.Max(.1f,maximumFollowSpeed)*Mathf.Max(1,fastFollowBoost));
                    integrated=Vector3.Lerp(integrated,controlled,cursorWeight);
                    velocityLimit=Mathf.Lerp(velocityLimit,Mathf.Max(.1f,maximumFollowSpeed)*Mathf.Max(1,fastFollowBoost),cursorWeight);
                }
                drop.velocity=Vector3.ClampMagnitude(integrated,velocityLimit);
                if (!held) drop.velocity *= Mathf.Exp(-0.15f * dt);
                drop.incomingAge+=dt;if(drop.incomingAge>.08f)drop.incomingVelocity=Vector3.zero;
                var before = drop.position;
                var expectedTravel = drop.velocity * dt;
                MoveWithCollision(ref drop, dt, held);
                // A chord across a collision deflection or support snap could cross solid rock.
                bool straightTravel = !drop.obstructed &&
                    ((drop.position - before) - expectedTravel).sqrMagnitude < .000001f;
                drop.liquidSweep.Record(before, elapsed, dt, straightTravel);
                var error=cursorDesired-before;
                bool stranded=held&&!progressiveFreezeActionActive&&drop.obstructed&&error.sqrMagnitude>strandedDistance*strandedDistance&&Vector3.Dot(drop.position-before,error.normalized)<dt*.15f;
                drop.strandedAge=stranded?drop.strandedAge+dt:Mathf.Max(0,drop.strandedAge-dt*2);
                droplets[i] = drop;
            }
            if(IsHeld){for(int k=selected.Count-1;k>=0;k--){int i=selected[k];var d=droplets[i];if(d.strandedAge<strandedDelay)continue;
                selected.RemoveAt(k);selectedSet.Remove(i);d.strandedAge=0;d.rejoinDelay=detachedRejoinDelay;d.shapeId=nextShapeId++;d.looseAge=0;d.looseLifetime=GetLooseLifetime(d.position);droplets[i]=d;
            }if(selected.Count==0)Release();}
            if(IsHeld&&cursorFollowing){
                bool blocked=false;for(int i=0;i<Mathf.Min(12,selected.Count);i++){var d=droplets[selected[i]];if(d.incomingAge<=dt*1.1f&&d.incomingVelocity.sqrMagnitude>.09f){blocked=true;break;}}
                if(blocked&&LeadingMotion(out var actual,out var velocity,out _)&&Vector3.Distance(actual,guidedTarget)>Mathf.Max(.15f,restingRadius*1.5f)){cursorMotion.Obstructed(actual,velocity);guidedTarget=actual;followVelocity=velocity;}
            }
        }
        bool InTutorialLifetimeRegion(Vector3 position) => useTutorialLifetimes && tutorialLifetimeSpace != null &&
            tutorialLifetimeRegion.Contains(tutorialLifetimeSpace.InverseTransformPoint(position));
        public float GetFrozenMeltingDuration(Vector3 position) => Mathf.Min(GetFrozenLifetime(position),Mathf.Max(.1f,InTutorialLifetimeRegion(position)?tutorialIceMeltingDuration:iceMeltingDuration));
        public float GetFrozenLifetime(Vector3 position) => Mathf.Max(0.1f, InTutorialLifetimeRegion(position) ? tutorialFrozenWaterLifetime : frozenWaterLifetime);
        float GetLooseLifetime(Vector3 position) => Mathf.Max(0.1f, InTutorialLifetimeRegion(position) ? tutorialLooseWaterLifetime : looseWaterLifetime);
        public float DropletVisibility(Droplet drop)
        {
            float visible = 1f - Mathf.Clamp01(drop.basinReturn);
            if (expireLooseWater && drop.looseLifetime > 0 && looseWaterFadeDuration > 0)
                visible *= Mathf.Clamp01((drop.looseLifetime - drop.looseAge) / Mathf.Min(drop.looseLifetime, looseWaterFadeDuration));
            return visible;
        }
        void UpdateBasinReturns(float dt)
        {
            returnScanTimer -= dt;
            bool scan = returnScanTimer <= 0;
            if (scan) returnScanTimer = 0.1f;
            bool remove = false;
            for (int i = 0; i < droplets.Count; i++)
            {
                var drop = droplets[i];
                if (IsHeld && selectedSet.Contains(i))
                { drop.basinReturn = drop.looseAge = drop.looseLifetime = 0; droplets[i] = drop; continue; }
                if (expireLooseWater)
                {
                    if (drop.looseLifetime <= 0) drop.looseLifetime = GetLooseLifetime(drop.position);
                    drop.looseAge += dt;
                    remove |= drop.looseAge >= drop.looseLifetime;
                }
                if (scan && drop.grounded && drop.basinReturn == 0 && returnSources != null)
                    foreach (var source in returnSources)
                        if (source != null && source.gameObject.scene == gameObject.scene && source.ContainsReturnedWater(drop.position))
                        { drop.basinReturn = 0.0001f; break; }
                if (drop.basinReturn > 0)
                { drop.basinReturn += dt / Mathf.Max(0.05f, basinReturnDuration); remove |= drop.basinReturn >= 1; }
                droplets[i] = drop;
            }
            if (!remove) return;
            // One stable compaction handles both expirations and basin returns, remapping the held selection.
            returnSelection.Clear(); int write = 0;
            for (int read = 0; read < droplets.Count; read++)
            {
                var drop = droplets[read];
                if (drop.basinReturn >= 1 || (expireLooseWater && drop.looseLifetime > 0 && drop.looseAge >= drop.looseLifetime)) continue;
                droplets[write] = drop;
                if (selectedSet.Contains(read)) returnSelection.Add(write);
                write++;
            }
            droplets.RemoveRange(write, droplets.Count - write);
            selected.Clear(); selected.AddRange(returnSelection);
            selectedSet.Clear(); foreach (int index in selected) selectedSet.Add(index);
            gatherCursor = droplets.Count == 0 ? 0 : gatherCursor % droplets.Count;
        }
        void GatherNearbyWater()
        {
            if (selected.Count == 0) return;
            gatheringAnchors[0] = guidedTarget;
            int samples = Mathf.Min(8, selected.Count);
            for (int i = 0; i < samples; i++)
                gatheringAnchors[i + 1] = droplets[selected[samples == 1 ? 0 : i * (selected.Count - 1) / (samples - 1)]].position;
            float radiusSquared = magnetRadius * magnetRadius;
            bool changed = false,recovered=false;
            // Sample the held mass, not every droplet pair; newly recruited water cannot
            // extend this scan's reach until a later scan, avoiding instant chain pickup.
            int scanned = 0, checks = 0;
            const int maxVisibilityChecks = 64;
            while (scanned < droplets.Count && checks < maxVisibilityChecks)
            {
                int i = (gatherCursor + scanned) % droplets.Count; scanned++;
                if (selectedSet.Contains(i)) continue;
                var drop = droplets[i];if(drop.rejoinDelay>0)continue;
                int nearest = -1; float nearestSquared = radiusSquared;
                for (int anchor = 0; anchor <= samples; anchor++)
                {
                    float squared = (drop.position - gatheringAnchors[anchor]).sqrMagnitude;
                    if (squared <= nearestSquared) { nearestSquared = squared; nearest = anchor; }
                }
                if (nearest < 0) continue;
                checks++;
                if (!ClearGatherPath(drop.position, gatheringAnchors[nearest])) continue;
                drop.shapeId = currentShapeId; drop.grounded = false; drop.basinReturn = 0; drop.looseAge = drop.looseLifetime = 0;
                recovered|=drop.manuallyRecovered;droplets[i] = drop; selected.Add(i); selectedSet.Add(i); changed = true;
            }
            // Bound physics work and rotate the starting index so blocked water cannot
            // starve other puddles when many droplets are within range.
            gatherCursor = (gatherCursor + scanned) % droplets.Count;
            // Freeze removes indices backwards; sculpting also expects stable droplet order.
            if (changed) selected.Sort();
            if(recovered)ReclaimedAcquisitionCount++;
        }
        bool ClearGatherPath(Vector3 position, Vector3 destination)
        {
            Vector3 delta = destination - position;
            float distance = delta.magnitude;
            if (distance < 0.001f) return true;
            int count;
            while (true)
            {
                count = Physics.RaycastNonAlloc(position, delta / distance, gatheringHits, distance, environmentMask, QueryTriggerInteraction.Ignore);
                if (count < gatheringHits.Length) break;
                System.Array.Resize(ref gatheringHits, gatheringHits.Length * 2);
            }
            for (int i = 0; i < count; i++) if (Valid(gatheringHits[i].collider)) return false;
            return true;
        }
        void UpdateGuide(float dt)
        {
            int last = guide.Count - 1;
            float headSpeed = Vector3.Distance(guidedTarget, guide[last]) / Mathf.Max(dt, 0.00001f);
            // The head records its actual smoothed trajectory. The tail travels along that
            // same curve every second, so only sufficiently fast motion can leave a long wake.
            guide[last] = guidedTarget;
            float close = CloseRangeWeight;
            float historySpacing = Mathf.Lerp(.4f,Mathf.Clamp(closeRangeHistorySpacing,.08f,.4f),close);
            if (Vector3.Distance(guide[last - 1], guide[last]) > historySpacing && guide.Count < 100)
                guide.Add(guidedTarget);

            guideLength = 0;
            for (int i = 1; i < guide.Count; i++) guideLength += Vector3.Distance(guide[i - 1], guide[i]);
            float maximum = Mathf.Max(1f, maximumStreamLength);
            float restingLength = Mathf.Clamp(compactTrailLength, 0.1f, maximum);
            float catchUp = Mathf.Lerp(Mathf.Max(0, gatheringSpeed), Mathf.Max(0, tailCatchUpSpeed),
                Mathf.InverseLerp(0.1f, 0.75f, headSpeed));
            // Angular gestures sweep fewer metres near the camera. Preserve more of that
            // trajectory while moving, without changing stationary gathering or spring forces.
            catchUp *= Mathf.Lerp(1,Mathf.Clamp(closeRangeTailMultiplier,.05f,1),
                close*Mathf.InverseLerp(.15f,.6f,headSpeed));
            if(deliberateSculpting){
                if(speedDependentExtension){
                    // Observe the actual simulated leading body, not raw pointer motion or a retained peak.
                    float measured=LeadingMotion(out _,out var velocity,out _)?velocity.magnitude:0;
                    // Bound stale particle velocity by the current deliberate guide motion.
                    // This lets a continuously slow gesture recollect instead of preserving
                    // the peak speed from an earlier sweep.
                    measured=Mathf.Min(measured,Mathf.Max(0,headSpeed)*1.5f);
                    ExtensionMovementSpeed=Mathf.Lerp(ExtensionMovementSpeed,measured,1-Mathf.Exp(-Mathf.Max(.1f,extensionResponse)*dt));
                    float speedFraction = Mathf.Clamp01(ExtensionMovementSpeed / Mathf.Max(1, fullExtensionSpeed));
                    float intensity = Mathf.SmoothStep(0, 1, Mathf.Pow(speedFraction, Mathf.Max(1, extensionSpeedExponent)));
                    DesiredExtensionLength=Mathf.Lerp(restingLength,maximum,intensity);
                    float error=guideLength-DesiredExtensionLength;
                    float advection=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-Mathf.Max(restingLength,DesiredExtensionLength*.25f),0,error));
                    float limit=recollectionSpeed*(research!=null?research.recollectionMultiplier:1);
                    float shorten=Mathf.Min(limit,Mathf.Max(0,error)*Mathf.Max(.1f,extensionResponse));
                    // Match newly recorded travel at equilibrium; catch up faster only when the old path is too long.
                    // This is a soft length target. Existing spring/drag and swept collision move every actual drop.
                    catchUp=Mathf.Lerp(headSpeed*activeTailTravelFraction,headSpeed,advection)+shorten;
                    float gathering=Mathf.Clamp01(Mathf.Max(0,error)/Mathf.Max(restingLength,DesiredExtensionLength));
                    recollectWeight=Mathf.MoveTowards(recollectWeight,gathering,dt*10);
                    MaintainingExtension=intensity>.001f; // Diagnostic only; never gates recollection.
                    if(progressiveFreezeActionActive){catchUp=0;recollectWeight=0;MaintainingExtension=true;}
                }else{
                if(!guideInputReady){lastRequestedTarget=target;guideInputReady=true;}
                var request=(target-lastRequestedTarget)/Mathf.Max(.0001f,dt);lastRequestedTarget=target;
                var away=target-guide[0];bool rapidReturn=swipe>.35f&&request.magnitude>rapidReturnSpeed&&away.sqrMagnitude>.25f&&Vector3.Dot(request.normalized,away.normalized)<-.4f;
                bool extending=request.magnitude>=minimumExtensionSpeed&&!rapidReturn;
                bool experiment=research!=null;
                if(extending)extensionCredit=experiment?research.stopGrace:extensionGrace;else extensionCredit=Mathf.Max(0,extensionCredit-dt);
                if(rapidReturn)extensionCredit=0;
                MaintainingExtension=extending||extensionCredit>0||progressiveFreezeActionActive;
                recollectWeight=Mathf.MoveTowards(recollectWeight,MaintainingExtension?0:1,dt*10);
                float activeCatchUp=headSpeed*activeTailTravelFraction;
                if(experiment&&swipe>.35f)activeCatchUp=Mathf.Max(activeCatchUp,research.movingTailFollow*swipe);
                catchUp=progressiveFreezeActionActive?0:Mathf.Lerp(activeCatchUp,recollectionSpeed*(experiment?research.recollectionMultiplier:1),recollectWeight);
                }
            }else{MaintainingExtension=false;recollectWeight=0;}
            float excess = Mathf.Max(Mathf.Max(0, guideLength - maximum),
                Mathf.Min(catchUp * dt, Mathf.Max(0, guideLength - restingLength)));
            AtLengthLimit = guideLength > maximum;
            // Remove distance from the oldest end, including while stationary. Curves retract
            // along their history rather than being straightened or teleported toward the head.
            while (excess > 0.0001f && guide.Count >= 2)
            {
                float length = Vector3.Distance(guide[0], guide[1]);
                if (guide.Count > 2 && length <= excess)
                { guide.RemoveAt(0); excess -= length; continue; }
                if (length > 0.00001f) guide[0] = Vector3.MoveTowards(guide[0], guide[1], excess);
                break;
            }
            distances.Clear(); distances.Add(0); guideLength = 0;
            for (int i = 1; i < guide.Count; i++)
            { guideLength += Vector3.Distance(guide[i - 1], guide[i]); distances.Add(guideLength); }
        }
        Vector3 SampleGuide(float t, out Vector3 tangent)
        {
            tangent = Vector3.forward;
            float distance = t * guideLength;
            for (int i = 1; i < guide.Count; i++)
            {
                float length = distances[i] - distances[i - 1];
                if (distance > distances[i] && i < guide.Count - 1) continue;
                var direction=(guide[i]-guide[i-1]).normalized;
                var before=i>1?(guide[i-1]-guide[i-2]).normalized:direction;
                var after=i+1<guide.Count?(guide[i+1]-guide[i]).normalized:direction;
                var start=(before+direction).normalized;var end=(direction+after).normalized;
                if(start.sqrMagnitude<.001f)start=direction;if(end.sqrMagnitude<.001f)end=direction;
                float u=length>.0001f?Mathf.Clamp01((distance-distances[i-1])/length):0;
                tangent=Vector3.Slerp(start,end,Mathf.SmoothStep(0,1,u));
                return Vector3.Lerp(guide[i - 1], guide[i], u);
            }
            return sourcePosition;
        }
        void MoveWithCollision(ref Droplet drop, float dt, bool held)
        {
            drop.obstructed=false;drop.partialSeparationMask=UpdatedSeparationMask(drop.position,drop.partialSeparationMask);
            drop.grounded = false;
            float radius = dropletRadius * 0.6f;
            Vector3 delta = drop.velocity * dt;
            // Consume tangential motion after a hit rather than pinning water to ice.
            // A few sweeps handle a corner without adding a full rigid-body simulation.
            for (int sweep = 0; sweep < 3 && delta.sqrMagnitude > 0.000001f; sweep++)
            {
                float length = delta.magnitude;
                int count = Physics.SphereCastNonAlloc(drop.position, radius, delta / length, hits, length + 0.003f, environmentMask, QueryTriggerInteraction.Ignore);
                float nearest = length + 0.003f; int hit = -1;
                for (int j = 0; j < count; j++)
                    if (ValidForDrop(hits[j].collider,drop.partialSeparationMask) && hits[j].distance < nearest) { nearest = hits[j].distance; hit = j; }
                if (hit < 0) { drop.position += delta; break; }
                Vector3 normal = hits[hit].normal;drop.obstructed=true;
                Vector3 travelled = delta / length * Mathf.Clamp(nearest - 0.003f, 0, length);
                drop.position += travelled;
                delta = Vector3.ProjectOnPlane(delta - travelled, normal);
                if(Vector3.Dot(drop.velocity,normal)<-.3f){drop.incomingVelocity=drop.velocity;drop.incomingAge=0;}
                drop.velocity = Vector3.ProjectOnPlane(drop.velocity, normal);
                drop.grounded |= normal.y > 0.45f;
            }
            // A short support probe keeps settled drops stable and lets them fall off edges.
            if (drop.velocity.y <= 0.1f)
            {
                int count = Physics.RaycastNonAlloc(drop.position + Vector3.up * 0.06f, Vector3.down, hits, radius + 0.075f, environmentMask, QueryTriggerInteraction.Ignore);
                float top = float.NegativeInfinity;
                for (int j = 0; j < count; j++)
                    if (ValidForDrop(hits[j].collider,drop.partialSeparationMask) && hits[j].normal.y > 0.45f) top = Mathf.Max(top, hits[j].point.y);
                if (drop.position.y <= top + radius + 0.015f)
                {
                    drop.position.y = top + radius + 0.002f; drop.grounded = true;
                    drop.velocity.y = Mathf.Max(0, drop.velocity.y);
                }
            }
            if (drop.grounded && !held) drop.velocity *= Mathf.Exp(-12f * dt);
        }
        bool Valid(Collider collider) => collider != null && !collider.transform.IsChildOf(transform) &&
            (ignoredPlayer == null || !collider.transform.IsChildOf(ignoredPlayer));
        public bool TryPick(Ray ray, float reach, out int index, out float distance)
        {
            index = -1; distance = reach;
            for (int i = 0; i < droplets.Count; i++)
            {
                Vector3 delta = droplets[i].position - ray.origin;
                float projected = Vector3.Dot(delta, ray.direction);
                float radius = dropletRadius * (droplets[i].grounded ? 2.2f : 1.6f);
                float perpendicular = delta.sqrMagnitude - projected * projected;
                if (perpendicular > radius * radius) continue;
                float hit = projected - Mathf.Sqrt(Mathf.Max(0, radius * radius - perpendicular));
                if (hit > 0 && hit < distance) { distance = hit; index = i; }
            }
            return index >= 0;
        }
    }
}
