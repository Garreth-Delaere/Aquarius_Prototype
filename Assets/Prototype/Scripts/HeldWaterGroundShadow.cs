using UnityEngine;
using UnityEngine.Rendering;

namespace Aquarius.Prototype
{
    [DefaultExecutionOrder(205)]
    [RequireComponent(typeof(WaterStream))]
    public sealed class HeldWaterGroundShadow : MonoBehaviour
    {
        [SerializeField] Shader shadowShader;
        [SerializeField, Range(0, .4f)] float opacity = .22f;
        [SerializeField, Min(.1f)] float radius = .43f;
        [SerializeField, Min(1f)] float fadeHeight = 7f;

        // A fixed sample budget at the head, middle and tail.
        static readonly float[] SampleFractions = { 0f, .5f, 1f };
        readonly RaycastHit[] hits = new RaycastHit[12];
        readonly Vector3[] vertices = new Vector3[12];
        readonly Color[] colors = new Color[12];
        readonly Vector3[] stampCenters = new Vector3[3];
        Mesh mesh;
        Material material;
        MeshRenderer shadowRenderer;
        WaterStream water;

        void Awake()
        {
            water = GetComponent<WaterStream>();
            if (shadowShader == null || !shadowShader.isSupported) return;

            var visual = new GameObject("Held water ground shadow");
            visual.transform.SetParent(transform, false);
            shadowRenderer = visual.AddComponent<MeshRenderer>();
            shadowRenderer.shadowCastingMode = ShadowCastingMode.Off;
            shadowRenderer.receiveShadows = false;
            shadowRenderer.lightProbeUsage = LightProbeUsage.Off;
            shadowRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            material = new Material(shadowShader);
            shadowRenderer.sharedMaterial = material;
            shadowRenderer.enabled = false;

            mesh = new Mesh { name = "Held water shadow stamps" };
            mesh.MarkDynamic();
            mesh.vertices = vertices;
            var uv = new Vector2[12];
            var triangles = new int[18];
            for (int i = 0; i < SampleFractions.Length; i++)
            {
                int v = i * 4;
                uv[v] = Vector2.zero;
                uv[v + 1] = Vector2.right;
                uv[v + 2] = Vector2.one;
                uv[v + 3] = Vector2.up;
                int t = i * 6;
                triangles[t] = v;
                triangles[t + 1] = v + 1;
                triangles[t + 2] = v + 2;
                triangles[t + 3] = v;
                triangles[t + 4] = v + 2;
                triangles[t + 5] = v + 3;
            }
            mesh.uv = uv;
            mesh.triangles = triangles;
            visual.AddComponent<MeshFilter>().sharedMesh = mesh;
        }

        void LateUpdate()
        {
            if (shadowRenderer == null) return;
            shadowRenderer.enabled = false;
            if (!water.isActiveAndEnabled || !water.IsHeld || water.SelectedCount == 0) return;

            int stamps = 0;
            foreach (float fraction in SampleFractions)
            {
                var point = water.ControlledCentre(fraction);
                if (!TryFindGround(point, out var hit)) continue;
                float height = Mathf.Clamp01((point.y - hit.point.y) / fadeHeight);
                float alpha = opacity * (1f - height) * (1f - height);
                if (alpha < .005f) continue;
                float spread = radius * Mathf.Lerp(1f, 2.2f, height);
                if (OverlapsExistingStamp(hit.point, spread, stamps)) continue;

                stampCenters[stamps] = hit.point;
                var center = hit.point + hit.normal * .025f;
                var right = Vector3.ProjectOnPlane(Vector3.right, hit.normal).normalized * spread;
                var forward = Vector3.Cross(right, hit.normal) * spread;
                int v = stamps++ * 4;
                vertices[v] = transform.InverseTransformPoint(center - right - forward);
                vertices[v + 1] = transform.InverseTransformPoint(center + right - forward);
                vertices[v + 2] = transform.InverseTransformPoint(center + right + forward);
                vertices[v + 3] = transform.InverseTransformPoint(center - right + forward);
                for (int i = v; i < v + 4; i++) colors[i] = new Color(0f, 0f, height, alpha);
            }

            if (stamps == 0) return;
            // Collapse unused quads so they cannot affect mesh bounds or overdraw.
            for (int i = stamps * 4; i < vertices.Length; i++)
            {
                vertices[i] = vertices[0];
                colors[i] = Color.clear;
            }
            mesh.vertices = vertices;
            mesh.colors = colors;
            mesh.RecalculateBounds();
            shadowRenderer.enabled = true;
        }

        bool OverlapsExistingStamp(Vector3 point, float spread, int stamps)
        {
            for (int i = 0; i < stamps; i++)
                if ((stampCenters[i] - point).sqrMagnitude < spread * spread) return true;
            return false;
        }

        bool TryFindGround(Vector3 point, out RaycastHit ground)
        {
            ground = default;
            int count = Physics.RaycastNonAlloc(point + Vector3.up * .05f, Vector3.down,
                hits, fadeHeight + .05f, water.environmentMask, QueryTriggerInteraction.Ignore);
            if (count == hits.Length) return false;
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                var hit = hits[i];
                if (hit.distance >= nearest || hit.normal.y < .45f) continue;
                if (water.ignoredPlayer != null && hit.transform.IsChildOf(water.ignoredPlayer)) continue;
                if (hit.collider.GetComponentInParent<FireGhoul>() != null) continue;
                nearest = hit.distance;
                ground = hit;
            }
            return ground.collider != null;
        }

        void OnDisable()
        {
            if (shadowRenderer != null) shadowRenderer.enabled = false;
        }

        void OnDestroy()
        {
            if (shadowRenderer != null) Destroy(shadowRenderer.gameObject);
            if (mesh != null) Destroy(mesh);
            if (material != null) Destroy(material);
        }
    }
}
