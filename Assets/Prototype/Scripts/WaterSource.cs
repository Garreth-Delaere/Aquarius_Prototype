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
        public Collider visualPickingProxy; // Optional waterfall selection; never solid gameplay geometry.
        [Tooltip("Use actual triangles for a terrain-fitted water surface. Other sources retain the fast plane test.")]
        public bool useSurfaceMeshPicking = false;
        Mesh cachedPickMesh;
        Vector3[] pickVertices;
        int[] pickTriangles;
        Vector2[] pickMinimumXZ,pickMaximumXZ;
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
        public bool CanBeginDraw(WaterStream water)=>isActiveAndEnabled&&DrawsRemaining>0&&water!=null&&!water.IsHeld&&!water.BudgetFull;
        public bool TryBeginDraw(WaterStream water, Vector3 position)
        {
            if (!CanBeginDraw(water)) return false;
            water.BeginSource(position);
            if (!water.IsHeld) return false;
            if (!infiniteSupply) drawsUsed++;
            RefreshStockColor();
            return true;
        }
        // One finite-source allowance authorizes at most one standard draw's units for direct storage.
        public bool TryAuthorizeStorageRefill()
        {
            if(!isActiveAndEnabled||DrawsRemaining==0)return false;
            if(!infiniteSupply)drawsUsed++;
            RefreshStockColor();return true;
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
            return normal.sqrMagnitude > 0.0001f && TryPickInternal(new Ray(position + normal * 0.15f, -normal), 0.3f, false, out _);
        }
        public bool TryPick(Ray ray, float reach, out float distance)=>TryPickInternal(ray,reach,true,out distance);
        internal bool TryPickSurface(Ray ray, float reach, out float distance) => TryPickInternal(ray, reach, false, out distance);
        bool TryPickInternal(Ray ray,float reach,bool includeProxy,out float distance)
        {
            distance = 0;
            if(includeProxy&&visualPickingProxy!=null&&visualPickingProxy.Raycast(ray,out var proxyHit,reach)){distance=proxyHit.distance;return true;}
            FindSurfaceRenderer();
            Transform surface = transform;
            Vector3 centre = Vector3.zero;
            Vector2 size = surfaceSize;
            if (waterSurfaceRenderer != null && waterSurfaceRenderer.TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh != null)
            {
                // Use mesh-local bounds, then transform the ray hit back into that same space.
                // This follows child edits as well as parent scale, offset, tilt and rotation.
                if(useSurfaceMeshPicking)return PickSurfaceMesh(ray,reach,filter.transform,filter.sharedMesh,out distance);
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
        bool PickSurfaceMesh(Ray ray,float reach,Transform surface,Mesh mesh,out float distance)
        {
            distance=0;
            Vector3 origin=surface.InverseTransformPoint(ray.origin),direction=surface.InverseTransformVector(ray.direction);
            if(!mesh.bounds.IntersectRay(new Ray(origin,direction)))return false;
            if(cachedPickMesh!=mesh)
            {
                cachedPickMesh=mesh;pickVertices=mesh.vertices;pickTriangles=mesh.triangles;
                int count=pickTriangles.Length/3;pickMinimumXZ=new Vector2[count];pickMaximumXZ=new Vector2[count];
                for(int i=0;i<count;i++)
                {
                    Vector3 a=pickVertices[pickTriangles[i*3]],b=pickVertices[pickTriangles[i*3+1]],c=pickVertices[pickTriangles[i*3+2]];
                    pickMinimumXZ[i]=new Vector2(Mathf.Min(a.x,Mathf.Min(b.x,c.x)),Mathf.Min(a.z,Mathf.Min(b.z,c.z)));
                    pickMaximumXZ[i]=new Vector2(Mathf.Max(a.x,Mathf.Max(b.x,c.x)),Mathf.Max(a.z,Mathf.Max(b.z,c.z)));
                }
            }
            // Basin-return checks use a vertical ray for each settled drop. Reject most triangles
            // with cached footprint bounds before doing full ray/triangle math.
            bool vertical=Mathf.Abs(direction.x)<.000001f && Mathf.Abs(direction.z)<.000001f;
            float nearest=float.PositiveInfinity;
            for(int i=0;i<pickTriangles.Length;i+=3)
            {
                if(vertical)
                {
                    int index=i/3;Vector2 min=pickMinimumXZ[index],max=pickMaximumXZ[index];
                    if(origin.x<min.x-.000001f||origin.x>max.x+.000001f||origin.z<min.y-.000001f||origin.z>max.y+.000001f)continue;
                }
                Vector3 a=pickVertices[pickTriangles[i]],edge1=pickVertices[pickTriangles[i+1]]-a,edge2=pickVertices[pickTriangles[i+2]]-a;
                Vector3 cross=Vector3.Cross(direction,edge2);float determinant=Vector3.Dot(edge1,cross);
                if(Mathf.Abs(determinant)<.00000001f)continue;
                Vector3 relative=origin-a;float u=Vector3.Dot(relative,cross)/determinant;if(u<0||u>1)continue;
                Vector3 q=Vector3.Cross(relative,edge1);float v=Vector3.Dot(direction,q)/determinant;if(v<0||u+v>1)continue;
                float t=Vector3.Dot(edge2,q)/determinant;
                if(t>=0&&t<=reach&&t<nearest)nearest=t;
            }
            if(float.IsPositiveInfinity(nearest))return false;distance=nearest;return true;
        }
    }
}
