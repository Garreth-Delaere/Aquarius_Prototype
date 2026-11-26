using UnityEngine;

namespace Aquarius.Prototype
{
    // Creation-time safety check only. Does not change mesh topology or grant a movement ability.
    internal static class IcePlayerSupport
    {
        static readonly Collider[] overlaps = new Collider[48];
        static readonly RaycastHit[] hits = new RaycastHit[48];
        static readonly Vector2[] probes = { Vector2.zero, Vector2.right, Vector2.left, Vector2.up, Vector2.down };
        public static bool Resolve(CharacterController player, MeshCollider ice, bool allowSupport, float maxLift, float clearance, out string reason)
        {
            reason = null;
            if (player == null || !player.enabled) return true;
            Vector3 before = player.transform.position;
            Capsule(player, before, out var a, out var b);
            int count = Physics.OverlapCapsuleNonAlloc(a, b, player.radius + .015f, overlaps, ~0, QueryTriggerInteraction.Ignore);
            if (count == overlaps.Length) { reason = "Too little clear space to freeze safely."; return false; }
            bool intersects = false;
            for (int i = 0; i < count; i++) intersects |= overlaps[i] == ice;
            if (!intersects) return true;
            if (!allowSupport) { reason = "Step clear of the water before freezing it."; return false; }
            maxLift = Mathf.Clamp(maxLift, 0, .5f);
            clearance = Mathf.Max(player.skinWidth + .005f, clearance);
            float feet = player.transform.TransformPoint(player.center).y - player.height * .5f;
            float highest = float.NegativeInfinity;
            Vector3 centre = player.transform.TransformPoint(player.center);
            foreach (var probe in probes)
            {
                Vector3 origin = new Vector3(centre.x + probe.x * player.radius * .65f, feet + maxLift + .02f,
                    centre.z + probe.y * player.radius * .65f);
                if (ice.Raycast(new Ray(origin, Vector3.down), out RaycastHit top, maxLift + .15f) &&
                    Vector3.Angle(top.normal, Vector3.up) <= player.slopeLimit)
                    highest = Mathf.Max(highest, top.point.y);
            }
            float lift = highest + clearance - feet;
            if (float.IsNegativeInfinity(highest) || lift < 0 || lift > maxLift)
            { reason = "Water intersects your body. Keep supporting ice close beneath your feet."; return false; }
            Vector3 candidate = before + Vector3.up * lift;
            if (!ClearAt(player, candidate) || !ClearUpwardPath(player, ice, before, lift))
            { reason = "Not enough headroom or clear space for ice beneath your feet."; return false; }
            // Temporarily exclude only the new overlapping ice while moving out of its top.
            // Existing walls, floors and ceilings retain collision throughout the bounded movement.
            ice.enabled = false;
            player.Move(Vector3.up * lift);
            ice.enabled = true; Physics.SyncTransforms();
            if (Vector3.Distance(player.transform.position, candidate) > .025f || !ClearAt(player, player.transform.position))
            {
                ice.enabled = false; player.Move(before - player.transform.position); ice.enabled = true; Physics.SyncTransforms();
                reason = "The supporting position is obstructed."; return false;
            }
            player.GetComponent<FirstPersonMotor>()?.OnNewIceSupport();
            return true;
        }
        static void Capsule(CharacterController player, Vector3 at, out Vector3 a, out Vector3 b)
        {
            Vector3 centre = player.transform.TransformPoint(player.center) + at - player.transform.position;
            // Keep the capsule's original segment, varying only the query radius.
            float half = Mathf.Max(0, player.height * .5f - player.radius);
            a = centre + Vector3.up * half; b = centre - Vector3.up * half;
        }
        static bool ClearAt(CharacterController player, Vector3 at)
        {
            float radius = Mathf.Max(.01f, player.radius - .005f);
            Capsule(player, at, out var a, out var b);
            int count = Physics.OverlapCapsuleNonAlloc(a, b, radius, overlaps, ~0, QueryTriggerInteraction.Ignore);
            if (count == overlaps.Length) return false;
            for (int i = 0; i < count; i++) if (!overlaps[i].transform.IsChildOf(player.transform)) return false;
            return true;
        }
        static bool ClearUpwardPath(CharacterController player, MeshCollider ice, Vector3 from, float lift)
        {
            if (lift < .0001f) return true;
            float radius = Mathf.Max(.01f, player.radius - .005f);
            Capsule(player, from, out var a, out var b);
            int count = Physics.CapsuleCastNonAlloc(a, b, radius, Vector3.up, hits, lift, ~0, QueryTriggerInteraction.Ignore);
            if (count == hits.Length) return false;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].collider == ice || hits[i].transform.IsChildOf(player.transform)) continue;
                // Existing grounded skin contact is harmless while moving away upward.
                if (hits[i].distance < .001f && hits[i].normal.y > .5f) continue;
                return false;
            }
            return true;
        }
    }
}
