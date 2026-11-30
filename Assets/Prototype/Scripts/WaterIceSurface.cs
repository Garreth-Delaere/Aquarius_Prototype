using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aquarius.Prototype
{
    // Topology is built on freeze; bounded melting steps update the same rendered/collision mesh.
    // Closed ribbons keep distant runs separate: no hull across unrelated puddles.
    public sealed class WaterIceSurface : MonoBehaviour
    {
        public Material iceMaterial;
        [Range(1, 8)] public int dropletsPerSection = 5;
        [Min(0.05f)] public float surfacePadding = 0.10f;
        [Min(0.05f)] public float thickness = 0.18f;
        [Min(0.1f)] public float maximumConnectionGap = 0.8f;
        [Range(0, 2)] public int smoothingPasses = 2;
        [Range(0.01f, 0.25f)] public float edgeBevel = 0.15f;
        [Header("Forgiving walkable cross-section")]
        [Min(.3f)] public float minimumPlatformWidth = 1.6f;
        [Min(.3f)] public float maximumPlatformWidth = 2.4f;
        [Tooltip("Positive flares the bottom outward; negative narrows it. Top remains broadly walkable.")]
        [Range(-.35f,.35f)] public float sideFlare = .18f;
        [Header("Safe freezing beneath player")]
        public bool allowUnderfootFreezing = true;
        [Range(0f, 0.5f)] public float maximumUnderfootLift = .35f;
        [Min(0.005f)] public float underfootClearance = .035f;
        [Header("Magic ice hover")]
        [Range(0f, 0.1f)] public float hoverAmplitude = 0.06f;
        [Min(0f)] public float hoverFrequency = 0.35f;
        [Tooltip("Surface contact tolerance in metres. Floors, walls and grounded ice connections stop hover.")]
        [Range(0.001f, 0.05f)] public float anchorContactTolerance = 0.02f;
        GameObject iceObject;
        Mesh mesh;
        MeshCollider collision;
        Material fallbackMaterial;
        MeshRenderer iceRenderer;
        MeshRenderer targetRenderer;MeshFilter targetFilter;MaterialPropertyBlock targetProperties;
        public bool IsTargetHighlighted=>targetRenderer!=null&&targetRenderer.enabled;
        public void SetTargetHighlight(bool show,Material sharedMaterial)
        {
            if(!show||!IsSolid||sharedMaterial==null){if(targetRenderer!=null)targetRenderer.enabled=false;return;}
            if(targetRenderer==null)
            {
                var obj=new GameObject("Melt target - shared marine rim");obj.transform.SetParent(iceObject.transform,false);
                targetFilter=obj.AddComponent<MeshFilter>();targetRenderer=obj.AddComponent<MeshRenderer>();
                targetRenderer.shadowCastingMode=ShadowCastingMode.Off;targetRenderer.receiveShadows=false;
            }
            targetFilter.sharedMesh=mesh;targetRenderer.sharedMaterial=sharedMaterial;targetRenderer.enabled=true;
            if(targetProperties==null)targetProperties=new MaterialPropertyBlock();
            targetProperties.SetFloat("_OutlineWidth",sharedMaterial.GetFloat("_OutlineWidth")*Mathf.Max(.15f,1-AppliedMeltFraction));targetRenderer.SetPropertyBlock(targetProperties);
        }
        MaterialPropertyBlock warningProperties;
        Color originalColor;
        bool wasWarning;
        Vector3[] originalVertices,currentVertices;
        Vector3[] sectionCentres,sectionBases;
        readonly List<Vector3> buildCentres=new List<Vector3>(),buildBases=new List<Vector3>();
        public Vector3[] ContactVertices => currentVertices;
        public float AppliedMeltFraction { get; private set; }
        public float RemainingVolumeFraction => (1-AppliedMeltFraction)*(1-AppliedMeltFraction);
        public int MeltUpdateCount { get; private set; }
        static int budgetFrame=-1,budgetUsed;
        public static int ColliderUpdatesThisFrame => budgetFrame==Time.frameCount?budgetUsed:0;
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");
        public MeshCollider Collision => collision;
        public bool IsSolid => collision != null && collision.enabled && collision.sharedMesh != null;
        struct Section { public Vector3 centre; public float width; }

        public bool Build(WaterStream water, out string reason) => Build(water.Droplets, water.dropletRadius, water.ignoredPlayer, out reason);

        public void CopySettingsFrom(WaterIceSurface template)
        {
            allowUnderfootFreezing = template.allowUnderfootFreezing; maximumUnderfootLift = template.maximumUnderfootLift; underfootClearance = template.underfootClearance;
            hoverAmplitude = template.hoverAmplitude; hoverFrequency = template.hoverFrequency; anchorContactTolerance = template.anchorContactTolerance;
            minimumPlatformWidth=template.minimumPlatformWidth;maximumPlatformWidth=template.maximumPlatformWidth;sideFlare=template.sideFlare;
            iceMaterial = template.iceMaterial; dropletsPerSection = template.dropletsPerSection;
            surfacePadding = template.surfacePadding; thickness = template.thickness;
            maximumConnectionGap = template.maximumConnectionGap; smoothingPasses = template.smoothingPasses; edgeBevel = template.edgeBevel;
        }

        public bool Build(IReadOnlyList<WaterStream.Droplet> drops, float radius, Transform ignoredPlayer, out string reason)
        {
            Clear(); reason = null;
            if (drops.Count == 0) { reason = "Draw some water before freezing."; return false; }
            var groups = new Dictionary<int, List<Vector3>>();
            foreach (var drop in drops)
            {
                if (!groups.TryGetValue(drop.shapeId, out var group)) { group = new List<Vector3>(); groups.Add(drop.shapeId, group); }
                group.Add(drop.position);
            }
            buildCentres.Clear();buildBases.Clear();
            var vertices = new List<Vector3>(); var triangles = new List<int>();
            foreach (var group in groups.Values)
            {
                var run = new List<Section>();
                for (int start = 0; start < group.Count;)
                {
                    Vector3 centre = Vector3.zero;
                    int count = 0;
                    // Never average a distant droplet into a section: preserve disconnected water.
                    while (start + count < group.Count && count < Mathf.Max(1, dropletsPerSection) &&
                        (count == 0 || Vector3.Distance(group[start + count], group[start]) < maximumConnectionGap))
                    { centre += group[start + count]; count++; }
                    centre /= count;
                    float spread = 0;
                    for (int j = 0; j < count; j++) spread = Mathf.Max(spread, Vector3.ProjectOnPlane(group[start + j] - centre, Vector3.up).magnitude);
                    var section = new Section { centre = centre, width = Mathf.Clamp(spread + radius + surfacePadding, Mathf.Max(.15f,minimumPlatformWidth*.5f), Mathf.Max(minimumPlatformWidth,maximumPlatformWidth)*.5f) };
                    if (run.Count > 0)
                    {
                        float distance = Vector3.Distance(run[run.Count - 1].centre, centre);
                        if (distance > maximumConnectionGap) { AddRun(run, vertices, triangles); run.Clear(); }
                        else if (distance < 0.04f)
                        {
                            Section previous = run[run.Count - 1]; previous.width = Mathf.Max(previous.width, section.width);
                            run[run.Count - 1] = previous; start += count; continue;
                        }
                    }
                    run.Add(section); start += count;
                }
                AddRun(run, vertices, triangles);
            }
            if (iceObject == null)
            {
                iceObject = new GameObject("Frozen water - surface and collision");
                iceObject.transform.SetParent(transform, false);
                iceObject.AddComponent<MeshFilter>(); iceObject.AddComponent<MeshRenderer>();
                collision = iceObject.AddComponent<MeshCollider>();
            }
            mesh = new Mesh { name = "Frozen water surface", indexFormat = IndexFormat.UInt32 };
            mesh.MarkDynamic();mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            originalVertices=vertices.ToArray();currentVertices=(Vector3[])originalVertices.Clone();
            sectionCentres=buildCentres.ToArray();sectionBases=buildBases.ToArray();AppliedMeltFraction=0;MeltUpdateCount=0;
            buildCentres.Clear();buildBases.Clear();
            iceObject.GetComponent<MeshFilter>().sharedMesh = mesh;
            if (iceMaterial == null && fallbackMaterial == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                if (shader != null) fallbackMaterial = new Material(shader) { color = new Color(0.65f, 0.9f, 1f) };
            }
            var renderer = iceObject.GetComponent<MeshRenderer>(); renderer.sharedMaterial = iceMaterial != null ? iceMaterial : fallbackMaterial;
            iceRenderer = renderer;
            originalColor = renderer.sharedMaterial != null && renderer.sharedMaterial.HasProperty(BaseColorId) ? renderer.sharedMaterial.GetColor(BaseColorId) : new Color(.65f,.9f,1);
            wasWarning = false; renderer.SetPropertyBlock(null);
            renderer.enabled = true; collision.convex = false; collision.sharedMesh = mesh; collision.enabled = true;
            Physics.SyncTransforms();
            var player = ignoredPlayer != null ? ignoredPlayer.GetComponent<CharacterController>() : null;
            if (!IcePlayerSupport.Resolve(player, collision, allowUnderfootFreezing, maximumUnderfootLift, underfootClearance, out reason))
            { Clear(); return false; }
            return true;
        }
        // Join cross-section rings; remove the internal caps instead of stacking coplanar decks.
        // Old vertex positions remain immutable. Validate the complete resulting collider before commit.
        internal bool AppendValidated(WaterIceSurface candidate,Transform player,bool connected,out string reason)
        {
            int offset=originalVertices.Length,first=0;
            Vector3 end=sectionCentres[sectionCentres.Length-1];
            Vector3 direction=candidate.sectionCentres[candidate.sectionCentres.Length-1]-end;
            if(connected&&direction.sqrMagnitude>.0001f)
            {
                direction.Normalize();
                while(first<candidate.sectionCentres.Length-1&&Vector3.Dot(candidate.sectionCentres[first]-end,direction)<=.015f)first++;
            }
            int skip=first*8;
            var vertices=new Vector3[offset+candidate.originalVertices.Length-skip];
            System.Array.Copy(originalVertices,vertices,offset);
            System.Array.Copy(candidate.originalVertices,skip,vertices,offset,candidate.originalVertices.Length-skip);
            var indices=new List<int>();var previousIndices=mesh.triangles;
            for(int i=0;i<previousIndices.Length;i+=3)
            {
                int a=previousIndices[i],b=previousIndices[i+1],c=previousIndices[i+2];
                if(connected&&a>=offset-8&&b>=offset-8&&c>=offset-8)continue; // Old end cap.
                Triangle(indices,a,b,c);
            }
            var nextIndices=candidate.mesh.triangles;
            for(int i=0;i<nextIndices.Length;i+=3)
            {
                int a=nextIndices[i],b=nextIndices[i+1],c=nextIndices[i+2];
                if(a<skip||b<skip||c<skip)continue;
                if(connected&&a<skip+8&&b<skip+8&&c<skip+8)continue; // New start cap.
                Triangle(indices,offset+a-skip,offset+b-skip,offset+c-skip);
            }
            if(connected)for(int j=0;j<8;j++)
            {int k=(j+1)%8;Triangle(indices,offset-8+j,offset-8+k,offset+j);Triangle(indices,offset-8+k,offset+k,offset+j);}
            var centres=new List<Vector3>(sectionCentres);var bases=new List<Vector3>(sectionBases);
            for(int i=first;i<candidate.sectionCentres.Length;i++){centres.Add(candidate.sectionCentres[i]);bases.Add(candidate.sectionBases[i]);}
            var combined=new Mesh{name="Growing frozen water",indexFormat=IndexFormat.UInt32};
            combined.MarkDynamic();combined.vertices=vertices;combined.SetTriangles(indices,0);combined.RecalculateNormals();combined.RecalculateBounds();
            candidate.collision.sharedMesh=null;candidate.collision.sharedMesh=combined;Physics.SyncTransforms();
            var capsule=player!=null?player.GetComponent<CharacterController>():null;
            if(!IcePlayerSupport.Resolve(capsule,candidate.collision,allowUnderfootFreezing,maximumUnderfootLift,underfootClearance,out reason))
            {candidate.collision.sharedMesh=null;Dispose(combined);return false;}
            var previous=mesh;mesh=combined;originalVertices=vertices;currentVertices=(Vector3[])vertices.Clone();
            sectionCentres=centres.ToArray();sectionBases=bases.ToArray();
            iceObject.GetComponent<MeshFilter>().sharedMesh=mesh;
            if(targetFilter!=null)targetFilter.sharedMesh=mesh;
            collision.sharedMesh=null;collision.sharedMesh=mesh;candidate.collision.sharedMesh=null;Dispose(previous);
            return true;
        }
        void AddRun(List<Section> run, List<Vector3> vertices, List<int> triangles)
        {
            if (run.Count == 0) return;
            if (run.Count == 1)
            {
                Section a = run[0], b = a; a.centre -= Vector3.forward * a.width * 0.6f; b.centre += Vector3.forward * b.width * 0.6f;
                run = new List<Section> { a, b };
            }
            // Include the end droplets in the envelope rather than ending at their averaged centre.
            Section startSection = run[0], endSection = run[run.Count - 1];
            startSection.centre += (run[0].centre - run[1].centre).normalized * surfacePadding;
            endSection.centre += (run[run.Count - 1].centre - run[run.Count - 2].centre).normalized * surfacePadding;
            run[0] = startSection; run[run.Count - 1] = endSection;
            // Endpoint-preserving corner cutting smooths the centreline and width.
            // Separate runs remain separate; refinement happens only on freezing.
            for (int pass = 0; pass < Mathf.Clamp(smoothingPasses, 0, 2); pass++)
            {
                var refined = new List<Section>(run.Count * 2);
                refined.Add(run[0]);
                for (int i = 0; i < run.Count - 1; i++)
                {
                    refined.Add(Blend(run[i], run[i + 1], 0.25f));
                    refined.Add(Blend(run[i], run[i + 1], 0.75f));
                }
                refined.Add(run[run.Count - 1]); run = refined;
            }
            const int sides = 8;
            int first = vertices.Count;
            Vector3 previousSide = Vector3.right;
            for (int i = 0; i < run.Count; i++)
            {
                Vector3 tangent = run[Mathf.Min(i + 1, run.Count - 1)].centre - run[Mathf.Max(0, i - 1)].centre;
                Vector3 side = Vector3.Cross(Vector3.up, tangent).normalized;
                if (side.sqrMagnitude < 0.01f) side = previousSide;
                if (Vector3.Dot(side, previousSide) < 0 && i > 0) side = -side;
                previousSide = side;
                float width = run[i].width;
                float top = thickness * 0.3f, bottom = -thickness * 0.7f;
                float bottomWidth=width*(1+sideFlare);
                float bevel = Mathf.Max(0.001f, Mathf.Min(width * edgeBevel, thickness * 0.25f));
                // Keep a flat walking surface, with small bevels along the sides.
                Vector2[] ring = {
                    new Vector2(-bottomWidth + bevel, bottom), new Vector2(bottomWidth - bevel, bottom),
                    new Vector2(bottomWidth, bottom + bevel), new Vector2(width, top - bevel),
                    new Vector2(width - bevel, top), new Vector2(-width + bevel, top),
                    new Vector2(-width, top - bevel), new Vector2(-bottomWidth, bottom + bevel)
                };
                Vector3 anchor=transform.InverseTransformPoint(run[i].centre+Vector3.up*bottom);
                buildCentres.Add(transform.InverseTransformPoint(run[i].centre));buildBases.Add(anchor);
                foreach (var point in ring)
                {
                    vertices.Add(transform.InverseTransformPoint(run[i].centre + side * point.x + Vector3.up * point.y));
                }
                if (i == 0) continue;
                int a = first + (i - 1) * sides, b = a + sides;
                for (int j = 0; j < sides; j++)
                {
                    int k = (j + 1) % sides;
                    Triangle(triangles, a + j, a + k, b + j); Triangle(triangles, a + k, b + k, b + j);
                }
            }
            int end = vertices.Count - sides;
            for (int j = 1; j < sides - 1; j++)
            {
                Triangle(triangles, first, first + j + 1, first + j);
                Triangle(triangles, end, end + j, end + j + 1);
            }
        }
        static Section Blend(Section a, Section b, float t) => new Section
        { centre = Vector3.Lerp(a.centre, b.centre, t), width = Mathf.Lerp(a.width, b.width, t) };
        static void Triangle(List<int> triangles, int a, int b, int c) { triangles.Add(a); triangles.Add(b); triangles.Add(c); }
        // Shared vertices keep rendering and collision identical. No rebuild of runs/topology/materials.
        public bool ApplyMeltStage(float fraction,int maximumUpdates)
        {
            if(!IsSolid || originalVertices==null)return false;
            fraction=Mathf.Clamp(fraction,0,.999f);
            if(fraction<=AppliedMeltFraction+.000001f)return true;
            if(Application.isPlaying)
            {
                if(budgetFrame!=Time.frameCount){budgetFrame=Time.frameCount;budgetUsed=0;}
                if(budgetUsed>=Mathf.Clamp(maximumUpdates,1,8))return false;
                budgetUsed++;
            }
            float scale=1-fraction;
            for(int i=0;i<currentVertices.Length;i++){Vector3 anchor=sectionBases[i/8];currentVertices[i]=anchor+(originalVertices[i]-anchor)*scale;}
            collision.sharedMesh=null;
            mesh.vertices=currentVertices;mesh.RecalculateNormals();mesh.RecalculateBounds();collision.sharedMesh=mesh;
            AppliedMeltFraction=fraction;MeltUpdateCount++;SetMeltWarning(fraction,0);return true;
        }
        public Vector3 MapMeltedPoint(Vector3 originalWorldPoint)
        {
            if(AppliedMeltFraction<=0 || sectionCentres==null || sectionCentres.Length==0)return originalWorldPoint;
            Vector3 point=transform.InverseTransformPoint(originalWorldPoint);int nearest=0;float distance=float.PositiveInfinity;
            for(int i=0;i<sectionCentres.Length;i++){float d=(point-sectionCentres[i]).sqrMagnitude;if(d<distance){distance=d;nearest=i;}}
            // Displacement about each local cross-section, never about the level or object origin.
            Vector3 result=transform.TransformPoint(sectionBases[nearest]+(point-sectionBases[nearest])*(1-AppliedMeltFraction));
            // Preserve a valid liquid-centre height when a thin anchored sheet melts into its floor.
            // The small thawed droplets then settle normally rather than spawning buried in terrain.
            result.y=Mathf.Max(result.y,originalWorldPoint.y);return result;
        }
        // Cool opaque tint supports physical volume loss; no red/orange countdown or invisible support.
        public void SetMeltWarning(float fraction,float age)
        {
            if(iceRenderer==null || (!wasWarning && fraction<=0))return;
            if(fraction<=0){iceRenderer.SetPropertyBlock(null);wasWarning=false;return;}
            if(warningProperties==null)warningProperties=new MaterialPropertyBlock();
            Color color=Color.Lerp(originalColor,new Color(.3f,.67f,.8f,originalColor.a),Mathf.Clamp01(fraction)*.65f);color.a=originalColor.a;
            warningProperties.SetColor(BaseColorId,color);warningProperties.SetColor(ColorId,color);iceRenderer.SetPropertyBlock(warningProperties);wasWarning=true;
        }
        public void Clear()
        {
            if(targetRenderer!=null)targetRenderer.enabled=false;
            if(targetFilter!=null)targetFilter.sharedMesh=null;
            if (collision != null) { collision.enabled = false; collision.sharedMesh = null; }
            if (iceObject != null) { iceObject.GetComponent<MeshRenderer>().enabled = false; iceObject.GetComponent<MeshFilter>().sharedMesh = null; }
            Dispose(mesh); mesh = null;
            originalVertices=currentVertices=sectionCentres=sectionBases=null;
            buildCentres.Clear();buildBases.Clear();
        }
        static void Dispose(Object obj) { if (obj == null) return; if (Application.isPlaying) Destroy(obj); else DestroyImmediate(obj); }
        void OnDestroy() { Clear(); Dispose(fallbackMaterial); }
    }
}



