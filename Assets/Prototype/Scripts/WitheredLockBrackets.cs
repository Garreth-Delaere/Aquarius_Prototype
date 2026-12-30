using UnityEngine;
using UnityEngine.Rendering;

namespace Aquarius.Prototype
{
    [DefaultExecutionOrder(495)]
    [RequireComponent(typeof(FirstPersonLook), typeof(WaterAimReticle))]
    public sealed class WitheredLockBrackets : MonoBehaviour
    {
        [SerializeField] Shader bracketShader;
        [SerializeField] Color color = new Color(.61f, .87f, 1f);
        [SerializeField, Range(0f, 1f)] float opacity = .85f;
        [SerializeField, Min(8f)] float size = 76f;
        [SerializeField, Min(0f)] float acquisitionDuration = .18f;
        [SerializeField, Min(0f)] float releaseDuration = .16f;
        [SerializeField, Min(.1f)] float breathingPeriod = 2.8f;
        [SerializeField, Range(0f, .06f)] float breathingAmount = .012f;

        const int SegmentsPerCorner = 10;
        static readonly int ColorId = Shader.PropertyToID("_Color");
        FirstPersonLook look;
        WaterAimReticle aim;
        Camera view;
        FireGhoul previousTarget;
        MeshRenderer visual, outgoingVisual;
        Mesh mesh;
        Material material;
        MaterialPropertyBlock tint;
        Vector3 anchor;
        float age, fadeAge, lastAlpha, lastScale;
        bool fading, hasAnchor, successionAcquisition;
        Transform outgoingTarget;
        Vector3 outgoingAnchor;
        float outgoingAge, outgoingAlpha, outgoingScale;
        bool outgoingFading;

        void Awake()
        {
            look = GetComponent<FirstPersonLook>();
            aim = GetComponent<WaterAimReticle>();
            if (look.cameraPivot != null) view = look.cameraPivot.GetComponent<Camera>();
            if (view == null || bracketShader == null || !bracketShader.isSupported) return;

            material = new Material(bracketShader);
            mesh = BuildBrackets();
            tint = new MaterialPropertyBlock();
            visual = CreateVisual("Withered lock brackets");
            outgoingVisual = CreateVisual("Withered lock brackets — outgoing");
        }

        MeshRenderer CreateVisual(string objectName)
        {
            var host = new GameObject(objectName);
            host.transform.SetParent(transform, false);
            var renderer = host.AddComponent<MeshRenderer>();
            renderer.enabled = false;
            renderer.allowOcclusionWhenDynamic = false;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.sharedMaterial = material;
            host.AddComponent<MeshFilter>().sharedMesh = mesh;
            return renderer;
        }

        void LateUpdate()
        {
            if (visual == null) return;
            visual.enabled = false;
            outgoingVisual.enabled = false;
            if (look.ExternalInputBlocked || look.ExternalCursorReleased || !view.isActiveAndEnabled)
            {
                Clear();
                return;
            }

            var target = look.ActiveLockTarget;
            float dt = Time.unscaledDeltaTime;
            if (target != null)
            {
                if (previousTarget != target || fading)
                {
                    successionAcquisition = hasAnchor && previousTarget != null && previousTarget != target && !fading;
                    if (successionAcquisition)
                    {
                        outgoingTarget = previousTarget.transform;
                        outgoingAnchor = anchor;
                        outgoingScale = lastScale;
                        outgoingAlpha = lastAlpha;
                        outgoingAge = 0f;
                        outgoingFading = releaseDuration > 0f;
                    }
                    age = 0f;
                }
                previousTarget = target;
                hasAnchor = true;
                fading = false;
                age += dt;
                anchor = WaterAimReticle.TorsoPoint(target);
                float settle = acquisitionDuration > 0f ? Mathf.SmoothStep(0f, 1f, age / acquisitionDuration) : 1f;
                float phase = Mathf.Max(0f, age - acquisitionDuration) / Mathf.Max(.1f, breathingPeriod);
                float pulse = 1f + Mathf.Sin(phase * 2f * Mathf.PI) * breathingAmount * settle;
                lastScale = Mathf.Lerp(1.34f, 1f, settle) * pulse;
                lastAlpha = Mathf.Lerp(successionAcquisition ? 0f : .25f, 1f, settle);
                DrawOutgoing(dt);
                Draw(visual, anchor, target.transform, lastScale, lastAlpha);
                return;
            }

            DrawOutgoing(dt);
            if (!hasAnchor || releaseDuration <= 0f) { Clear(); return; }
            if (!fading) { fading = true; fadeAge = 0f; }
            fadeAge += dt;
            if (fadeAge >= releaseDuration) { Clear(); return; }
            if (previousTarget != null && previousTarget.isActiveAndEnabled) anchor = WaterAimReticle.TorsoPoint(previousTarget);
            float fade = 1f - Mathf.SmoothStep(0f, 1f, fadeAge / releaseDuration);
            Draw(visual, anchor, previousTarget != null ? previousTarget.transform : null, lastScale, lastAlpha * fade);
        }

        void DrawOutgoing(float dt)
        {
            if (!outgoingFading) return;
            outgoingAge += dt;
            if (outgoingAge >= releaseDuration)
            {
                outgoingFading = false;
                outgoingTarget = null;
                return;
            }
            float fade = 1f - Mathf.SmoothStep(0f, 1f, outgoingAge / releaseDuration);
            Draw(outgoingVisual, outgoingAnchor, outgoingTarget, outgoingScale, outgoingAlpha * fade);
        }

        void Draw(MeshRenderer renderer, Vector3 point, Transform target, float scale, float alpha)
        {
            Vector3 viewport = view.WorldToViewportPoint(point);
            if (viewport.z <= view.nearClipPlane || viewport.x < 0f || viewport.x > 1f ||
                viewport.y < 0f || viewport.y > 1f || !aim.CanSeeLockAnchor(point, target)) return;

            float depth = Mathf.Max(view.nearClipPlane + .01f, viewport.z - .12f);
            float pixels = size * Mathf.Clamp(Mathf.Sqrt(7f / viewport.z), .72f, 1.4f) * scale;
            float worldSize = 2f * depth * Mathf.Tan(view.fieldOfView * .5f * Mathf.Deg2Rad) * pixels / Mathf.Max(1f, view.pixelHeight);
            renderer.transform.SetPositionAndRotation(view.ViewportToWorldPoint(new Vector3(viewport.x, viewport.y, depth)),
                view.transform.rotation);
            renderer.transform.localScale = Vector3.one * worldSize;
            tint.SetColor(ColorId, new Color(color.r, color.g, color.b, color.a * opacity * alpha));
            renderer.SetPropertyBlock(tint);
            renderer.enabled = true;
        }

        static Mesh BuildBrackets()
        {
            const int cornerVertices = (SegmentsPerCorner + 1) * 2;
            var vertices = new Vector3[cornerVertices * 4];
            var triangles = new int[SegmentsPerCorner * 6 * 4];

            for (int corner = 0; corner < 4; corner++)
            {
                float sideX = (corner & 1) == 0 ? -1f : 1f;
                float sideY = (corner & 2) == 0 ? -1f : 1f;
                for (int i = 0; i <= SegmentsPerCorner; i++)
                {
                    float t = i / (float)SegmentsPerCorner;
                    float angle = Mathf.Lerp(8f, 82f, t) * Mathf.Deg2Rad;
                    float cap = Mathf.Clamp01(Mathf.Min(t, 1f - t) * 9f);
                    float halfWidth = Mathf.Lerp(.002f, .0105f, cap);
                    var radial = new Vector3(sideX * Mathf.Cos(angle), sideY * Mathf.Sin(angle), 0f);
                    var center = new Vector3(.14f * sideX, .14f * sideY, 0f);
                    int vertex = corner * cornerVertices + i * 2;
                    vertices[vertex] = center + radial * (.34f - halfWidth);
                    vertices[vertex + 1] = center + radial * (.34f + halfWidth);
                    if (i == SegmentsPerCorner) continue;
                    int index = (corner * SegmentsPerCorner + i) * 6;
                    triangles[index] = vertex;
                    triangles[index + 1] = vertex + 2;
                    triangles[index + 2] = vertex + 1;
                    triangles[index + 3] = vertex + 1;
                    triangles[index + 4] = vertex + 2;
                    triangles[index + 5] = vertex + 3;
                }
            }

            var result = new Mesh { name = "Four curved lock brackets" };
            result.vertices = vertices;
            result.triangles = triangles;
            return result;
        }

        void Clear()
        {
            previousTarget = null;
            fading = hasAnchor = successionAcquisition = outgoingFading = false;
            outgoingTarget = null;
        }

        void OnDisable()
        {
            Clear();
            if (visual != null) visual.enabled = false;
            if (outgoingVisual != null) outgoingVisual.enabled = false;
        }

        void OnDestroy()
        {
            if (visual != null) Destroy(visual.gameObject);
            if (outgoingVisual != null) Destroy(outgoingVisual.gameObject);
            if (mesh != null) Destroy(mesh);
            if (material != null) Destroy(material);
        }
    }
}
