using UnityEngine;

namespace Aquarius.Prototype
{
    // Optional motor extension: input remains in FirstPersonMotor. No animation or teleport.
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerLedgeClimb : MonoBehaviour
    {
        public bool assistanceEnabled = true;
        [Min(0.1f)] public float forwardReach = 0.7f;
        [Min(0.05f)] public float minimumRise = 0.1f;
        [Min(0.1f)] public float maximumRise = 1.05f;
        [Min(0.01f)] public float landingInset = 0.18f;
        [Min(0.01f)] public float surfaceClearance = 0.045f;
        [Min(0.1f)] public float climbSpeed = 6f;
        [Min(0.1f)] public float jumpCatchWindow = 0.9f;
        public LayerMask ledgeMask = ~0;
        public bool IsClimbing { get; private set; }
        public int ClimbCount { get; private set; }
        public Vector3 LandingPosition { get; private set; }
        CharacterController capsule;
        Vector3 raisedPosition;
        Collider support;
        bool rising;
        readonly RaycastHit[] hits = new RaycastHit[24];
        readonly Collider[] overlaps = new Collider[24];
        void Awake() { capsule = GetComponent<CharacterController>(); }
        public void Cancel() { IsClimbing = false; support = null; }

        public bool TryBegin(Vector2 movement, float verticalSpeed, float timeSinceJump)
        {
            if (!assistanceEnabled || IsClimbing || movement.y < 0.25f || verticalSpeed > 2f ||
                timeSinceJump > jumpCatchWindow) return false;
            if (capsule == null) capsule = GetComponent<CharacterController>();
            if (capsule.isGrounded) return false;
            Vector3 feet = transform.position;
            Vector3 forward = transform.forward;
            // A near-vertical face in front, followed by a downward top probe just inside it.
            if (!FindFace(feet, forward, out RaycastHit face)) return false;
            Vector3 inside = face.point + forward * (capsule.radius + landingInset);
            Vector3 probe = new Vector3(inside.x, feet.y + maximumRise + surfaceClearance, inside.z);
            if (!Nearest(probe, Vector3.down, maximumRise + surfaceClearance - minimumRise, out RaycastHit top) ||
                top.collider != face.collider || Vector3.Angle(top.normal, Vector3.up) > capsule.slopeLimit) return false;
            float rise = top.point.y - feet.y;
            if (rise < minimumRise || rise > maximumRise) return false;
            LandingPosition = new Vector3(inside.x, top.point.y + surfaceClearance, inside.z);
            raisedPosition = new Vector3(feet.x, LandingPosition.y, feet.z);
            // Verify destination, headroom, and both legs of the L-shaped route with the full capsule.
            if (!ClearAt(LandingPosition) || !ClearAt(raisedPosition) ||
                !ClearPath(feet, raisedPosition) || !ClearPath(raisedPosition, LandingPosition)) return false;
            support = top.collider; rising = true; IsClimbing = true;
            return true;
        }
        public bool Advance(float dt)
        {
            if (!IsClimbing) return false;
            if (support == null || !support.enabled || !support.gameObject.activeInHierarchy) { Cancel(); return false; }
            Vector3 target = rising ? raisedPosition : LandingPosition;
            Vector3 next = Vector3.MoveTowards(transform.position, target, climbSpeed * dt);
            if (!ClearAt(next) || !ClearPath(transform.position, next)) { Cancel(); return false; }
            Vector3 before = transform.position;
            capsule.Move(next - before);
            if (Vector3.Distance(transform.position, next) > 0.06f) { Cancel(); return false; }
            if (Vector3.Distance(transform.position, target) < 0.02f)
            {
                if (rising) rising = false;
                else { ClimbCount++; Cancel(); }
            }
            return true;
        }
        bool FindFace(Vector3 feet, Vector3 forward, out RaycastHit face)
        {
            // Thin frozen ribbons may have empty space below their vertical edge.
            for (int i = 0; i < 6; i++)
                if (Nearest(feet + Vector3.up * Mathf.Lerp(minimumRise, maximumRise, i / 5f), forward, forwardReach, out face) &&
                    Mathf.Abs(face.normal.y) <= 0.35f && Vector3.Dot(face.normal, -forward) >= 0.5f) return true;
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
        void OnDisable() { Cancel(); }
    }
}
