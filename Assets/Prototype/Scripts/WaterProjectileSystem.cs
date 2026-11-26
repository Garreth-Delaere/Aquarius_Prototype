using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Aquarius.Prototype
{
    // One update loop owns lightweight visuals and swept queries; balls have no Rigidbody or collider.
    [DefaultExecutionOrder(150)]
    public sealed class WaterProjectileSystem : MonoBehaviour
    {
        [Min(1)] public int waterCost = 40;
        [Min(.1f)] public float speed = 22f;
        [Range(.03f, .6f)] public float radius = .18f;
        [Min(0)] public float gravity = 0f;
        [Min(.05f)] public float lifetime = 4f;
        [Min(1)] public float aimDistance = 80f;
        [Range(1, 64)] public int maximumActiveProjectiles = 16;
        [Header("Brief impact burst")]
        [Min(.05f)] public float splashLifetime = .3f;
        [Min(.05f)] public float splashRadius = .55f;
        [Range(1, 32)] public int maximumActiveSplashes = 12;
        public bool splashOnAbsorbingSurfaces = false;
        public int ActiveCount => balls.Count;
        public int SplashCount => splashes.Count;
        public int ShotsFired { get; private set; }
        public int ResetVersion { get; private set; }
        public int InFlightWaterQuantity { get { int total = 0; foreach (var ball in balls) total += ball.quantity; return total; } }
        public Vector3 LastShotOrigin { get; private set; }
        public Vector3 LastAimPoint { get; private set; }
        public string Feedback { get; private set; }
        struct Ball
        {
            public GameObject visual;
            public Vector3 position, velocity;
            public int quantity;
            public float age, life, radius, gravity;
        }
        struct Splash { public GameObject visual; public float age, life, size; }
        readonly List<Ball> balls = new List<Ball>(16);
        readonly List<Splash> splashes = new List<Splash>(12);
        RaycastHit[] hits = new RaycastHit[32];
        Collider[] overlaps = new Collider[32];
        WaterStream water;
        FirstPersonMotor player;
        int playerReset;
        float feedbackTime;
        Mesh ballMesh, splashMesh;
        public void Bind(WaterStream owner)
        {
            if (water == owner) return;
            water = owner;
            player = owner.ignoredPlayer != null ? owner.ignoredPlayer.GetComponent<FirstPersonMotor>() : null;
            playerReset = player != null ? player.ResetVersion : 0;
        }
        void Update() { SimulateStep(Time.deltaTime); }
        bool Fail(string message) { Feedback = message; feedbackTime = 2.5f; return false; }
        public bool TryShoot(Ray aim)
        {
            if (!isActiveAndEnabled) return false;
            int cost = Mathf.Max(1, waterCost);
            if (water == null || !water.TryGetControlledWaterOrigin(cost, out Vector3 origin))
                return Fail("Not enough controlled water for a shot.");
            if (balls.Count >= Mathf.Clamp(maximumActiveProjectiles, 1, 64)) return Fail("Wait for an earlier water ball to finish.");
            if (!ClearSpawn(origin, radius)) return Fail("Water is blocked. Guide it into clear space before shooting.");
            Vector3 direction = aim.direction.normalized;
            if (direction.sqrMagnitude < .5f) return Fail("Aim into the world to shoot.");
            Vector3 aimPoint = aim.origin + direction * Mathf.Max(1, aimDistance);
            int count = RayHits(aim, Mathf.Max(1, aimDistance));
            if (count < 0) return Fail("Too much nearby geometry to shoot safely.");
            float nearest = Mathf.Max(1, aimDistance);
            for (int i = 0; i < count; i++) if (Valid(hits[i].collider) && hits[i].distance < nearest)
            { nearest = hits[i].distance; aimPoint = hits[i].point; }
            Vector3 velocity = aimPoint - origin;
            if (velocity.sqrMagnitude < .0001f) return Fail("Guide the water clear of the aimed surface.");
            EnsureMeshes();
            // Check all spawn/aim conditions before charging any water.
            if (!water.ConsumeControlledWater(cost)) return Fail("Not enough controlled water for a shot.");
            var visual = Visual("Water ball (temporary)", ballMesh);
            visual.transform.SetPositionAndRotation(origin, Quaternion.identity);
            visual.transform.localScale = Vector3.one * (Mathf.Max(.03f, radius) * 2);
            balls.Add(new Ball { visual = visual, position = origin, velocity = velocity.normalized * Mathf.Max(.1f, speed),
                quantity = cost, life = Mathf.Max(.05f, lifetime), radius = Mathf.Max(.03f, radius), gravity = Mathf.Max(0, gravity) });
            LastShotOrigin = origin; LastAimPoint = aimPoint; ShotsFired++; Feedback = null; feedbackTime = 0;
            return true;
        }
        public void SimulateStep(float dt)
        {
            if (player != null && player.ResetVersion != playerReset)
            { playerReset = player.ResetVersion; Clear(); return; }
            if (dt <= 0) return;
            feedbackTime -= dt; if (feedbackTime <= 0) Feedback = null;
            for (int i = splashes.Count - 1; i >= 0; i--)
            {
                Splash splash = splashes[i]; splash.age += dt;
                if (splash.age >= splash.life) { DestroyVisual(splash.visual); splashes.RemoveAt(i); continue; }
                float t = splash.age / splash.life;
                float scale = splash.size * 2 * (.4f + 1.5f * t) * (1 - t);
                if (splash.visual != null) splash.visual.transform.localScale = new Vector3(scale, 1, scale);
                splashes[i] = splash;
            }
            for (int i = balls.Count - 1; i >= 0; i--)
            {
                if (i >= balls.Count) continue; // An impact receiver is allowed to reset the sandbox.
                Ball ball = balls[i];
                // Ice or another solid can form around a ball between frames. A sweep alone misses an initial overlap.
                int overlapCount = OverlapsAt(ball.position, ball.radius);
                Collider embedded = null;
                if (overlapCount >= 0) for (int j = 0; j < overlapCount; j++) if (Valid(overlaps[j])) { embedded = overlaps[j]; break; }
                if (overlapCount < 0 || embedded != null)
                {
                    balls.RemoveAt(i); DestroyVisual(ball.visual);
                    if (embedded != null)
                    {
                        Vector3 point = embedded.ClosestPoint(ball.position);
                        Vector3 normal = ball.position - point;
                        if (normal.sqrMagnitude < .0001f) normal = ball.velocity.sqrMagnitude > .0001f ? -ball.velocity.normalized : Vector3.up;
                        ResolveImpact(ball.quantity, point, normal.normalized, ball.velocity,
                            embedded.GetComponentInParent<WaterImpactReceiver>(), IsAbsorbing(point));
                    }
                    continue;
                }
                float remaining = Mathf.Min(dt, ball.life - ball.age); bool removed = false;
                while (remaining > .00001f)
                {
                    float step = Mathf.Min(.02f, remaining);
                    Vector3 delta = ball.velocity * step + Vector3.down * (ball.gravity * step * step * .5f);
                    Vector3 nextVelocity = ball.velocity + Vector3.down * (ball.gravity * step);
                    bool collided = Sweep(ball.position, delta, ball.radius, out RaycastHit hit, out bool overflow);
                    if (overflow)
                    { balls.RemoveAt(i); DestroyVisual(ball.visual); removed = true; break; }
                    if (AbsorbAlong(ball.position, delta, ball.radius, out WaterSource source, out Vector3 point, out float absorptionDistance) &&
                        (!collided || absorptionDistance < hit.distance))
                    {
                        balls.RemoveAt(i); DestroyVisual(ball.visual);
                        Transform surface = source.waterSurfaceRenderer != null ? source.waterSurfaceRenderer.transform : source.transform;
                        Vector3 normal = surface.worldToLocalMatrix.transpose.MultiplyVector(Vector3.up).normalized;
                        ResolveImpact(ball.quantity, point, normal, nextVelocity, source.GetComponentInParent<WaterImpactReceiver>(), true);
                        removed = true; break;
                    }
                    if (collided)
                    {
                        balls.RemoveAt(i); DestroyVisual(ball.visual);
                        bool absorbed = IsAbsorbing(hit.point);
                        ResolveImpact(ball.quantity, hit.point, hit.normal, nextVelocity,
                            hit.collider.GetComponentInParent<WaterImpactReceiver>(), absorbed);
                        removed = true; break;
                    }
                    ball.position += delta; ball.velocity = nextVelocity; ball.age += step; remaining -= step;
                }
                if (removed) continue;
                if (ball.age >= ball.life - .00001f) { balls.RemoveAt(i); DestroyVisual(ball.visual); }
                else { if (ball.visual != null) ball.visual.transform.position = ball.position; balls[i] = ball; }
            }
        }
        // All impact water is consumed here. A future return-water policy can be added in this one place.
        void ResolveImpact(int quantity, Vector3 point, Vector3 normal, Vector3 velocity, WaterImpactReceiver receiver, bool absorbed)
        {
            if (!absorbed || splashOnAbsorbingSurfaces) SpawnSplash(point, normal);
            if (receiver != null) receiver.ReceiveWaterImpact(new WaterImpact(quantity, point, normal, velocity, water, absorbed));
        }
        bool Valid(Collider collider) => collider != null && !collider.transform.IsChildOf(transform) &&
            (water.ignoredPlayer == null || !collider.transform.IsChildOf(water.ignoredPlayer));
        int OverlapsAt(Vector3 point, float size)
        {
            while (true)
            {
                int count = Physics.OverlapSphereNonAlloc(point, Mathf.Max(.03f, size), overlaps, water.environmentMask, QueryTriggerInteraction.Ignore);
                if (count < overlaps.Length) return count;
                if (overlaps.Length >= 512) return -1;
                System.Array.Resize(ref overlaps, overlaps.Length * 2);
            }
        }
        bool ClearSpawn(Vector3 point, float size)
        {
            int count = OverlapsAt(point, Mathf.Max(.03f, size) + .003f);
            if (count < 0) return false;
            for (int i = 0; i < count; i++) if (Valid(overlaps[i])) return false;
            return true;
        }
        int RayHits(Ray ray, float length)
        {
            while (true)
            {
                int count = Physics.RaycastNonAlloc(ray, hits, length, water.environmentMask, QueryTriggerInteraction.Ignore);
                if (count < hits.Length) return count;
                if (hits.Length >= 512) return -1;
                System.Array.Resize(ref hits, hits.Length * 2);
            }
        }
        bool Sweep(Vector3 point, Vector3 delta, float size, out RaycastHit closest, out bool overflow)
        {
            closest = default; overflow = false; float length = delta.magnitude;
            if (length < .00001f) return false;
            int count;
            while (true)
            {
                count = Physics.SphereCastNonAlloc(point, size, delta / length, hits, length, water.environmentMask, QueryTriggerInteraction.Ignore);
                if (count < hits.Length) break;
                if (hits.Length >= 512) { overflow = true; return false; }
                System.Array.Resize(ref hits, hits.Length * 2);
            }
            float distance = float.PositiveInfinity;
            for (int i = 0; i < count; i++) if (Valid(hits[i].collider) && hits[i].distance < distance)
            { closest = hits[i]; distance = hits[i].distance; }
            return distance < float.PositiveInfinity;
        }
        bool IsAbsorbing(Vector3 point)
        {
            var sources = water.ReturnSources;
            if (sources == null) return false;
            for (int i = 0; i < sources.Count; i++) if (sources[i] != null && sources[i].ContainsReturnedWater(point)) return true;
            return false;
        }
        bool AbsorbAlong(Vector3 from, Vector3 delta, float size, out WaterSource found, out Vector3 point, out float distanceAlong)
        {
            found = null; point = default; distanceAlong = 0; float length = delta.magnitude;
            if (length < .00001f || water.ReturnSources == null) return false;
            var ray = new Ray(from, delta / length); float nearest = length;
            var sweptBounds = new Bounds(from + delta * .5f, new Vector3(Mathf.Abs(delta.x), Mathf.Abs(delta.y), Mathf.Abs(delta.z)) + Vector3.one * (size * 2));
            var sources = water.ReturnSources;
            for (int i = 0; i < sources.Count; i++)
            {
                var source = sources[i];
                if (source == null || !source.isActiveAndEnabled || !source.acceptReturnedWater) continue;
                if (source.waterSurfaceRenderer != null && !source.waterSurfaceRenderer.bounds.Intersects(sweptBounds)) continue;
                if (source.TryPick(ray, length, out float distance) && distance <= nearest)
                { found = source; nearest = distance; }
            }
            if (found == null) return false;
            distanceAlong = nearest; point = ray.GetPoint(nearest); return true;
        }
        void EnsureMeshes()
        {
            if (ballMesh == null) ballMesh = WaterDropletRenderer.CreateDroplet(1);
            if (splashMesh != null) return;
            var vertices = new Vector3[17]; var normals = new Vector3[17]; var triangles = new int[48]; normals[0] = Vector3.up;
            for (int i = 0; i < 16; i++)
            {
                float angle = i * Mathf.PI * 2 / 16; float distance = i % 2 == 0 ? .5f : .23f;
                vertices[i + 1] = new Vector3(Mathf.Sin(angle), 0, Mathf.Cos(angle)) * distance; normals[i + 1] = Vector3.up;
                triangles[i * 3] = 0; triangles[i * 3 + 1] = i + 1; triangles[i * 3 + 2] = (i + 1) % 16 + 1;
            }
            splashMesh = new Mesh { name = "Shared water impact burst (16 triangles)" };
            splashMesh.vertices = vertices; splashMesh.normals = normals; splashMesh.triangles = triangles; splashMesh.RecalculateBounds();
        }
        GameObject Visual(string name, Mesh mesh)
        {
            var visual = new GameObject(name); SceneManager.MoveGameObjectToScene(visual, gameObject.scene); visual.transform.SetParent(transform, false);
            visual.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = visual.AddComponent<MeshRenderer>(); renderer.sharedMaterial = water.GetComponent<WaterDropletRenderer>().material;
            renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = false;
            return visual;
        }
        void SpawnSplash(Vector3 point, Vector3 normal)
        {
            EnsureMeshes();
            if (splashes.Count >= Mathf.Clamp(maximumActiveSplashes, 1, 32)) { DestroyVisual(splashes[0].visual); splashes.RemoveAt(0); }
            var visual = Visual("Water splash (temporary)", splashMesh);
            visual.transform.SetPositionAndRotation(point + normal * .04f, Quaternion.FromToRotation(Vector3.up, normal));
            visual.transform.localScale = Vector3.one * (splashRadius * .8f);
            splashes.Add(new Splash { visual = visual, life = Mathf.Max(.05f, splashLifetime), size = Mathf.Max(.05f, splashRadius) });
        }
        public void Clear()
        {
            foreach (var ball in balls) DestroyVisual(ball.visual);
            foreach (var splash in splashes) DestroyVisual(splash.visual);
            playerReset = player != null ? player.ResetVersion : 0;
            balls.Clear(); splashes.Clear(); Feedback = null; feedbackTime = 0; ResetVersion++;
        }
        static void DestroyVisual(GameObject visual) { if (visual != null) { visual.SetActive(false); Dispose(visual); } }
        static void Dispose(Object obj) { if (obj != null) { if (Application.isPlaying) Destroy(obj); else DestroyImmediate(obj); } }
        void OnDisable() { Clear(); }
        void OnDestroy() { Clear(); Dispose(ballMesh); Dispose(splashMesh); }
    }
}
