using UnityEngine;
using UnityEngine.Rendering;

namespace Aquarius.Prototype
{
    [DefaultExecutionOrder(206)]
    [RequireComponent(typeof(WaterStream))]
    public sealed class HeldWaterGroundRing : MonoBehaviour
    {
        const float OriginClearance = .35f;
        const float MaximumAboveHead = .12f;
        const float ReceiverTolerance = .30f;
        [SerializeField] Shader ringShader;
        [SerializeField, Min(.1f)] float radius = .60f;
        [SerializeField, Min(.005f)] float lineThickness = .065f;
        [SerializeField] Color color = new Color(.49f, .84f, 1f);
        [SerializeField, Range(0, 1)] float opacity = .92f;
        [SerializeField, Min(1)] float projectionRange = 35f;

        readonly RaycastHit[] groundHits = new RaycastHit[24];
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly int RingId = Shader.PropertyToID("_Ring");
        static readonly int ReceiverId = Shader.PropertyToID("_Receiver");
        static readonly int TopId = Shader.PropertyToID("_Top");
        WaterSource[] waterSurfaces;
        WaterStream water;
        Mesh mesh;
        Material material;
        MeshRenderer visual;

        void Awake()
        {
            water = GetComponent<WaterStream>();
            if (ringShader == null || !ringShader.isSupported) return;

            var host = new GameObject("Held water ground ring projection");
            host.transform.SetParent(transform, false);
            visual = host.AddComponent<MeshRenderer>();
            visual.enabled = false;
            visual.allowOcclusionWhenDynamic = false;
            visual.shadowCastingMode = ShadowCastingMode.Off;
            visual.receiveShadows = false;
            visual.lightProbeUsage = LightProbeUsage.Off;
            visual.reflectionProbeUsage = ReflectionProbeUsage.Off;
            material = new Material(ringShader);
            visual.sharedMaterial = material;
            mesh = CreateProjectionBox();
            host.AddComponent<MeshFilter>().sharedMesh = mesh;
        }

        void Start()
        {
            waterSurfaces = FindObjectsByType<WaterSource>(FindObjectsSortMode.None);
        }

        void LateUpdate()
        {
            if (visual == null) return;
            visual.enabled = false;
            if (!TryGetHead(water, out var head) || !TryReceiver(head, out var center, out var normal)) return;

            float halfWidth = Mathf.Min(lineThickness * .5f, radius * .9f);
            float horizontalExtent = radius + halfWidth + .04f;
            float verticalExtent = horizontalExtent / Mathf.Max(.45f, normal.y) + ReceiverTolerance;
            visual.transform.position = center;
            visual.transform.localScale = new Vector3(horizontalExtent, verticalExtent, horizontalExtent) * 2f;
            material.SetColor(ColorId, new Color(color.r, color.g, color.b, opacity));
            material.SetVector(RingId, new Vector4(center.x, center.y, center.z, radius));
            material.SetVector(ReceiverId, new Vector4(normal.x, normal.y, normal.z, ReceiverTolerance));
            material.SetVector(TopId, new Vector4(head.y + MaximumAboveHead, halfWidth, 0f, 0f));
            visual.enabled = true;
        }

        bool TryReceiver(Vector3 point, out Vector3 center, out Vector3 normal)
        {
            center = normal = default;
            var ray = new Ray(point + Vector3.up * OriginClearance, Vector3.down);
            float nearest = projectionRange + OriginClearance;
            int count = Physics.RaycastNonAlloc(ray, groundHits, nearest, water.environmentMask, QueryTriggerInteraction.Ignore);
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                var hit = groundHits[i];
                if (hit.distance >= nearest || hit.normal.y < .45f || hit.point.y > point.y + MaximumAboveHead) continue;
                if (water.ignoredPlayer != null && hit.transform.IsChildOf(water.ignoredPlayer)) continue;
                if (hit.collider.GetComponentInParent<FireGhoul>() != null) continue;
                nearest = hit.distance;
                center = hit.point;
                normal = hit.normal;
                found = true;
            }

            // Pond surfaces can be rendered above the collider they use as a bed.
            foreach (var source in waterSurfaces)
            {
                if (source == null || !source.isActiveAndEnabled) continue;
                var surface = source.waterSurfaceRenderer;
                if (surface == null || !surface.enabled || !surface.gameObject.activeInHierarchy ||
                    (water.environmentMask.value & (1 << surface.gameObject.layer)) == 0) continue;
                if (!surface.bounds.IntersectRay(ray, out float boundsDistance) || boundsDistance >= nearest ||
                    !source.TryPickSurface(ray, nearest, out float distance)) continue;
                var surfacePoint = ray.GetPoint(distance);
                if (surfacePoint.y > point.y + MaximumAboveHead || surface.transform.up.y < .45f) continue;
                nearest = distance;
                center = surfacePoint;
                normal = surface.transform.up;
                found = true;
            }
            return found;
        }

        static Mesh CreateProjectionBox()
        {
            const float edge = .5f;
            var mesh = new Mesh { name = "Held water ground projection bounds" };
            mesh.vertices = new[]
            {
                new Vector3(-edge,-edge,-edge), new Vector3(edge,-edge,-edge),
                new Vector3(edge,-edge,edge), new Vector3(-edge,-edge,edge),
                new Vector3(-edge,edge,-edge), new Vector3(edge,edge,-edge),
                new Vector3(edge,edge,edge), new Vector3(-edge,edge,edge)
            };
            mesh.triangles = new[]
            {
                0,1,2, 0,2,3, 4,6,5, 4,7,6,
                0,4,5, 0,5,1, 1,5,6, 1,6,2,
                2,6,7, 2,7,3, 3,7,4, 3,4,0
            };
            return mesh;
        }

        internal static bool TryGetHead(WaterStream stream, out Vector3 head)
        {
            head = default;
            if (stream == null || !stream.isActiveAndEnabled || !stream.IsHeld || stream.SelectedCount == 0) return false;
            if (!stream.LeadingMotion(out head, out _, out _)) head = stream.ControlledCentre(0);
            return true;
        }

        void OnDisable()
        {
            if (visual != null) visual.enabled = false;
        }

        void OnDestroy()
        {
            if (visual != null) Destroy(visual.gameObject);
            if (mesh != null) Destroy(mesh);
            if (material != null) Destroy(material);
        }
    }
}
