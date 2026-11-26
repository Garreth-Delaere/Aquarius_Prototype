using UnityEngine;

namespace Aquarius.Prototype
{
    // A rectangular supply with a per-source draw allowance; released water remains reusable.
    public sealed class WaterSource : MonoBehaviour
    {
        [Tooltip("Fallback selection size when no water surface mesh is available.")]
        public Vector2 surfaceSize = new Vector2(1.8f, 22f);
        [Tooltip("Number of separate draws available before this source is exhausted.")]
        [Min(0)] public int drawLimit = 2;
        [Tooltip("Enable basin depletion. Off means endless water, regardless of old scene settings.")]
        public bool limitDraws = false;
        // Keep the existing code-facing API; legacy serialized infiniteSupply fields no longer impose limits.
        public bool infiniteSupply { get => !limitDraws; set => limitDraws = !value; }
        public bool ellipticalSurface = false;
        [Tooltip("Loose water resting on this surface disappears cosmetically without replenishing draw stock.")]
        public bool acceptReturnedWater = true;
        [Header("Water stock colors")]
        [Tooltip("Only the water surface renderer, not the surrounding stone. Auto-detects a child named Surface if unset.")]
        public Renderer waterSurfaceRenderer;
        public Color fullColor = new Color(0.025f, 0.38f, 0.57f, 1f);
        public Color lowColor = new Color(0.015f, 0.09f, 0.25f, 1f);
        public Color emptyColor = new Color(0.32f, 0.34f, 0.36f, 1f);
        MaterialPropertyBlock stockProperties;
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");
        int drawsUsed;
        void OnEnable() { RefreshStockColor(); }
        void Start() { RefreshStockColor(); }
        void OnValidate() { RefreshStockColor(); }
        void RefreshStockColor()
        {
            FindSurfaceRenderer();
            if (waterSurfaceRenderer == null) return;
            Color color = infiniteSupply ? fullColor : DrawsRemaining == 0 ? emptyColor :
                DrawsRemaining / (float)Mathf.Max(1, drawLimit) <= 0.5f ? lowColor : fullColor;
            if (stockProperties == null) stockProperties = new MaterialPropertyBlock();
            waterSurfaceRenderer.GetPropertyBlock(stockProperties);
            stockProperties.SetColor(BaseColorId, color);
            stockProperties.SetColor(ColorId, color);
            waterSurfaceRenderer.SetPropertyBlock(stockProperties);
        }
        void FindSurfaceRenderer()
        {
            if (waterSurfaceRenderer != null) return;
            foreach (var candidate in GetComponentsInChildren<Renderer>(true))
                if (candidate.name.IndexOf("surface", System.StringComparison.OrdinalIgnoreCase) >= 0)
                { waterSurfaceRenderer = candidate; break; }
        }
        public int DrawsRemaining => infiniteSupply ? int.MaxValue : Mathf.Max(0, drawLimit - drawsUsed);
        public bool TryBeginDraw(WaterStream water, Vector3 position)
        {
            if (!isActiveAndEnabled || DrawsRemaining == 0 || water == null || water.IsHeld || water.BudgetFull) return false;
            water.BeginSource(position);
            if (!water.IsHeld) return false;
            if (!infiniteSupply) drawsUsed++;
            RefreshStockColor();
            return true;
        }
        // Full sandbox reset only; player respawns and component toggles do not refill sources.
        public void ResetDraws() { drawsUsed = 0; RefreshStockColor(); }
        public bool ContainsReturnedWater(Vector3 position)
        {
            if (!isActiveAndEnabled || !acceptReturnedWater) return false;
            FindSurfaceRenderer();
            Transform surface = waterSurfaceRenderer != null ? waterSurfaceRenderer.transform : transform;
            Vector3 normal = surface.worldToLocalMatrix.transpose.MultiplyVector(Vector3.up).normalized;
            // Reuse the actual visible footprint and its scaled/moved selection plane.
            return normal.sqrMagnitude > 0.0001f && TryPick(new Ray(position + normal * 0.15f, -normal), 0.3f, out _);
        }
        public bool TryPick(Ray ray, float reach, out float distance)
        {
            distance = 0;
            FindSurfaceRenderer();
            Transform surface = transform;
            Vector3 centre = Vector3.zero;
            Vector2 size = surfaceSize;
            if (waterSurfaceRenderer != null && waterSurfaceRenderer.TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh != null)
            {
                // Use mesh-local bounds, then transform the ray hit back into that same space.
                // This follows child edits as well as parent scale, offset, tilt and rotation.
                Bounds bounds = filter.sharedMesh.bounds;
                surface = filter.transform;
                centre = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
                size = new Vector2(bounds.size.x, bounds.size.z);
            }
            if (size.x <= 0 || size.y <= 0) return false;
            Vector3 normal = surface.worldToLocalMatrix.transpose.MultiplyVector(Vector3.up).normalized;
            if (normal.sqrMagnitude < 0.0001f) return false;
            var plane = new Plane(normal, surface.TransformPoint(centre));
            if (!plane.Raycast(ray, out distance) || distance > reach) return false;
            Vector3 local = surface.InverseTransformPoint(ray.GetPoint(distance)) - centre;
            float x = local.x / (size.x * 0.5f), z = local.z / (size.y * 0.5f);
            return Mathf.Abs(x) <= 1 && Mathf.Abs(z) <= 1 && (!ellipticalSurface || x * x + z * z <= 1);
        }
    }
}
