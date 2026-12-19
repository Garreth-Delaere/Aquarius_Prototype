using UnityEngine;

namespace Aquarius.Prototype
{
    // Optional motor extension: input remains in FirstPersonMotor. No animation or teleport.
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerLedgeClimb : MonoBehaviour
    {
        public bool assistanceEnabled = true;
        [Min(0.1f)] public float forwardReach = 1f;
        [Min(0.05f)] public float minimumRise = 0.1f;
        [Min(0.1f)] public float maximumRise = 1.45f;
        [Min(0.01f)] public float landingInset = 0.18f;
        [Min(0.01f)] public float surfaceClearance = 0.045f;
        [Min(0.1f)] public float climbSpeed = 6f;
        [Min(0.1f)] public float jumpCatchWindow = 1.3f;
        [Min(0f)] public float maximumUpwardCatchSpeed = 5f;
        [Range(20f, 85f)] public float minimumFaceAngle = 40f;
        public LayerMask ledgeMask = ~0;
        [Header("Interrupted-climb safety")]
        [Range(.02f, .15f)] public float landingContactTolerance = .08f;
        [Min(.05f)] public float noProgressTimeout = .18f;
        [Min(.1f)] public float climbTimeSlack = .5f;
        [Min(0)] public float failedClimbCooldown = .25f;
        [Header("Editor diagnostics (no extra physics queries)")]
        public bool drawClimbDebug = false;
        public enum EndReason { None, Completed, Cancelled, CandidateObstructed, Obstructed, SupportLost, NoProgress, TimedOut, Disabled }
        public EndReason LastEndReason { get; private set; }
        public float ElapsedClimbTime => elapsed;
        public float StalledTime => stalledTime;
        public float RetryTimeRemaining => retryTime;
        float elapsed, stalledTime, retryTime, allowedTime;
        Vector3 attemptStart;
        bool hasCandidate;
        public bool IsClimbing { get; private set; }
        public int ClimbCount { get; private set; }
        public Vector3 LandingPosition { get; private set; }
        CharacterController capsule;
        FirstPersonMotor motor;int caughtJump=-1;
        Vector3 raisedPosition;
        Collider support;
        FrozenWaterStructure supportIce;
        int supportGeometryVersion;
        bool rising;
        readonly RaycastHit[] hits = new RaycastHit[24];
        readonly Collider[] overlaps = new Collider[24];
        void Awake() { capsule = GetComponent<CharacterController>(); }
        public void Cancel()
        {
            End(EndReason.Cancelled); retryTime = elapsed = stalledTime = 0; hasCandidate = false;
            caughtJump=-1;
        }
        public void TickCooldown(float dt) { retryTime = Mathf.Max(0, retryTime - Mathf.Max(0, dt)); }
        void End(EndReason reason) { IsClimbing = false; support = null; supportIce=null; LastEndReason = reason; }
        bool Abort(EndReason reason)
        {
            End(reason); retryTime = Mathf.Max(0, failedClimbCooldown); return false;
        }

        public bool TryBegin(Vector2 movement, float verticalSpeed, float timeSinceJump)
        {
            if (!assistanceEnabled || IsClimbing || retryTime > 0 || movement.y < 0.1f || verticalSpeed > maximumUpwardCatchSpeed ||
                timeSinceJump > jumpCatchWindow) return false;
            if (capsule == null) capsule = GetComponent<CharacterController>();
            if (motor == null) motor = GetComponent<FirstPersonMotor>();
            if (motor != null && caughtJump == motor.JumpCount) return false;
            if (capsule.isGrounded) return false;
            Vector3 feet = transform.position;
            Vector3 forward = transform.forward;
            // Catch steep faces from a forgiving angle; the top still has to support ordinary walking.
            if (!FindFace(feet, forward, out RaycastHit face)) return false;
            Vector3 inside = face.point + forward * (capsule.radius + landingInset);
            Vector3 probe = new Vector3(inside.x, feet.y + maximumRise + surfaceClearance, inside.z);
            if (!Nearest(probe, Vector3.down, maximumRise + surfaceClearance - minimumRise, out RaycastHit top) ||
                top.collider != face.collider || Vector3.Angle(top.normal, Vector3.up) > capsule.slopeLimit) return false;
            float rise = top.point.y - feet.y;
            if (rise < minimumRise || rise > maximumRise) return false;
            // Rounded feet need extra vertical clearance on an incline, even when its top is walkable.
            float slopeClearance = capsule.radius * (1f / Mathf.Max(.2f, top.normal.y) - 1f);
            LandingPosition = new Vector3(inside.x, top.point.y + surfaceClearance + slopeClearance, inside.z);
            if (motor != null && !motor.HasLandingSupport(LandingPosition,out _)) return false;
            raisedPosition = new Vector3(feet.x, LandingPosition.y, feet.z);
            attemptStart = feet; hasCandidate = true;
            // Verify destination, headroom, and both legs of the L-shaped route with the full capsule.
            if (!ClearAt(LandingPosition) || !ClearAt(raisedPosition) ||
                !ClearPath(feet, raisedPosition) || !ClearPath(raisedPosition, LandingPosition))
            { LastEndReason = EndReason.CandidateObstructed; return false; }
            support = top.collider;supportIce=support.GetComponentInParent<FrozenWaterStructure>();
            supportGeometryVersion=supportIce!=null?supportIce.GeometryVersion:0;
            caughtJump=motor!=null?motor.JumpCount:-1;
            rising = true; IsClimbing = true;
            elapsed = stalledTime = 0; LastEndReason = EndReason.None;
            allowedTime = (Vector3.Distance(feet, raisedPosition) + Vector3.Distance(raisedPosition, LandingPosition)) /
                Mathf.Max(.1f, climbSpeed) + Mathf.Max(.1f, climbTimeSlack);
            return true;
        }
        public bool Advance(float dt)
        {
            if (!IsClimbing) return false;
            if (!assistanceEnabled || capsule == null || !capsule.enabled) return Abort(EndReason.Disabled);
            if (support == null || !support.enabled || !support.gameObject.activeInHierarchy) return Abort(EndReason.SupportLost);
            if(supportIce!=null && supportIce.GeometryVersion!=supportGeometryVersion)
            {
                supportGeometryVersion=supportIce.GeometryVersion;
                var probe=new Vector3(LandingPosition.x,Mathf.Max(LandingPosition.y,attemptStart.y+maximumRise)+.2f,LandingPosition.z);
                if(!support.Raycast(new Ray(probe,Vector3.down),out var top,maximumRise+.5f) || Vector3.Angle(top.normal,Vector3.up)>capsule.slopeLimit)
                    return Abort(EndReason.SupportLost);
                float clearance=capsule.radius*(1f/Mathf.Max(.2f,top.normal.y)-1f);
                var remaining=new Vector3(LandingPosition.x,top.point.y+surfaceClearance+clearance,LandingPosition.z);
                if(remaining.y-attemptStart.y>maximumRise+surfaceClearance+clearance || !ClearAt(remaining))return Abort(EndReason.Obstructed);
                LandingPosition=remaining;
                if(rising)raisedPosition.y=Mathf.Max(transform.position.y,remaining.y);
            }
            if (dt <= 0) return true;
            elapsed += dt;
            if (elapsed > allowedTime) return Abort(EndReason.TimedOut);
            Vector3 target = rising ? raisedPosition : LandingPosition;
            Vector3 before = transform.position;
            float distanceBefore = Vector3.Distance(before, target);
            Vector3 next = Vector3.MoveTowards(before, target, Mathf.Max(0, climbSpeed) * dt);
            if (!ClearAt(next) || !ClearPath(before, next)) return Abort(EndReason.Obstructed);
            CollisionFlags flags = capsule.Move(next - before);
            Vector3 now = transform.position;
            // Native capsule skin/irregular rock contact may stop safely above the single-ray landing.
            // Finish at the real supported pose; never push/teleport it down to match a point.
            Vector3 landingDelta = now - LandingPosition;
            if (!rising && (capsule.isGrounded || (flags & CollisionFlags.Below) != 0) &&
                Vector3.ProjectOnPlane(landingDelta, Vector3.up).sqrMagnitude <= .04f * .04f &&
                landingDelta.y >= -.02f && landingDelta.y <= Mathf.Clamp(landingContactTolerance, .02f, .15f) && ClearAt(now))
            { ClimbCount++; End(EndReason.Completed); return true; }
            if (Vector3.Distance(now, next) > .06f) return Abort(EndReason.Obstructed);
            float distanceAfter = Vector3.Distance(now, target);
            if (distanceAfter < .02f)
            {
                stalledTime = 0;
                if (rising) rising = false;
                else { ClimbCount++; End(EndReason.Completed); }
                return true;
            }
            float expected = Vector3.Distance(before, next);
            float minimumProgress = Mathf.Max(.0001f, expected * .05f);
            stalledTime = distanceBefore - distanceAfter > minimumProgress ? 0 : stalledTime + dt;
            if (stalledTime >= Mathf.Max(.05f, noProgressTimeout)) return Abort(EndReason.NoProgress);
            return true;
        }
        bool FindFace(Vector3 feet, Vector3 forward, out RaycastHit face)
        {
            // Keep thin-ice coverage as the height range grows; work is bounded to 16 probes.
            float highestFaceNormal = Mathf.Cos(minimumFaceAngle * Mathf.Deg2Rad);
            for (int i = 0; i < 16; i++)
                if (Nearest(feet + Vector3.up * Mathf.Lerp(minimumRise, maximumRise, i / 15f), forward, forwardReach, out face) &&
                    face.normal.y >= -.1f && face.normal.y <= highestFaceNormal && Vector3.Dot(face.normal, -forward) >= 0.25f) return true;
            face = default; return false;
        }
        void Endpoints(Vector3 at, out Vector3 a, out Vector3 b, out float radius)
        {
            radius = Mathf.Max(0.05f, capsule.radius - 0.012f);
            Vector3 centre = at + transform.rotation * capsule.center;
            float half = Mathf.Max(0, capsule.height * 0.5f - capsule.radius);
            a = centre + Vector3.up * half; b = centre - Vector3.up * half;
        }
        bool ClearAt(Vector3 at)
        {
            Endpoints(at, out var a, out var b, out float radius);
            int count = Physics.OverlapCapsuleNonAlloc(a, b, radius, overlaps, ledgeMask, QueryTriggerInteraction.Ignore);
            if (count == overlaps.Length) return false; // Fail closed in a crowded space.
            for (int i = 0; i < count; i++) if (!overlaps[i].transform.IsChildOf(transform)) return false;
            return true;
        }
        bool ClearPath(Vector3 from, Vector3 to)
        {
            Vector3 delta = to - from; float distance = delta.magnitude;
            if (distance < 0.0001f) return true;
            Endpoints(from, out var a, out var b, out float radius);
            int count = Physics.CapsuleCastNonAlloc(a, b, radius, delta / distance, hits, distance,
                ledgeMask, QueryTriggerInteraction.Ignore);
            if (count == hits.Length) return false;
            for (int i = 0; i < count; i++) if (!hits[i].transform.IsChildOf(transform)) return false;
            return true;
        }
        bool Nearest(Vector3 origin, Vector3 direction, float distance, out RaycastHit nearest)
        {
            int count = Physics.RaycastNonAlloc(origin, direction, hits, distance, ledgeMask, QueryTriggerInteraction.Ignore);
            nearest = default; float best = float.PositiveInfinity;
            if (count == hits.Length) return false;
            for (int i = 0; i < count; i++)
                if (!hits[i].transform.IsChildOf(transform) && hits[i].distance < best)
                { nearest = hits[i]; best = nearest.distance; }
            return best < float.PositiveInfinity;
        }
#if UNITY_EDITOR
        void OnDrawGizmosSelected()
        {
            if (!drawClimbDebug) return;
            var body = GetComponent<CharacterController>(); if (body == null) return;
            Vector3 centre = transform.TransformPoint(body.center);
            float half = Mathf.Max(0, body.height * .5f - body.radius);
            Vector3 a = centre + Vector3.up * half, b = centre - Vector3.up * half;
            Gizmos.color = Color.white; Gizmos.DrawWireSphere(a, body.radius); Gizmos.DrawWireSphere(b, body.radius);
            foreach (var side in new[] { transform.right, -transform.right, transform.forward, -transform.forward })
                Gizmos.DrawLine(a + side * body.radius, b + side * body.radius);
            if (hasCandidate)
            {
                Gizmos.color = IsClimbing ? Color.yellow : LastEndReason == EndReason.Completed ? Color.green : Color.red;
                Gizmos.DrawLine(attemptStart, raisedPosition); Gizmos.DrawLine(raisedPosition, LandingPosition);
                Gizmos.DrawWireSphere(raisedPosition, .06f); Gizmos.DrawWireSphere(LandingPosition, .08f);
            }
            var motor = GetComponent<FirstPersonMotor>();
            if (motor != null && motor.HasGroundProbe) { Gizmos.color = Color.cyan; Gizmos.DrawRay(transform.position, motor.LastGroundNormal * .7f); }
            UnityEditor.Handles.Label(transform.position + Vector3.up * (body.height + .2f),
                $"Climb: {IsClimbing} / {LastEndReason}\nGrounded: {body.isGrounded}; last ground probe: {motor != null && motor.HasGroundProbe}\nStall: {stalledTime:F2}s; elapsed: {elapsed:F2}s; retry: {retryTime:F2}s");
        }
#endif
        void OnDisable() { Cancel(); }
    }
}
