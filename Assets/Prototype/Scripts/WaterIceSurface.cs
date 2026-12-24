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
        [Range(.1f,2.5f)] public float maximumConnectionGap = 1.6f;
        public float ConnectionGap => Mathf.Clamp(maximumConnectionGap,.1f,2.5f);
        [Header("Continuous construction")]
        [Range(.08f,.5f)] public float minimumRingSpacing=.2f;
        [Range(16,512)] public int maximumRingsPerRun=256;
        [Min(.05f)] public float joinBlendDistance=.65f;
        [Range(0, 2)] public int smoothingPasses = 2;
        [Range(0.01f, 0.25f)] public float edgeBevel = 0.15f;
        [Header("Path orientation")]
        public bool orientToPath=true;
        [Tooltip("Bank degrees per unit of signed path curvature. Straight paths remain neutral; zero disables banking.")]
        [Range(0,30)] public float curveBankStrength=18;
        [Range(0,30)] public float maximumBankAngle=20;
        [Tooltip("Arc-length window used to distinguish deliberate turns from small particle noise.")]
        [Range(.3f,2)] public float bankSampleDistance=.65f;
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
        [Tooltip("Strength of the cool tint applied as the physical ice volume melts.")]
        [Range(.35f,1f)] public float meltReadability=.85f;
        [Tooltip("Surface contact tolerance in metres. Floors, walls and grounded ice connections stop hover.")]
        [Range(0.001f, 0.05f)] public float anchorContactTolerance = 0.02f;
        [Header("Guided ribbon continuity")]
        [Range(.1f,.3f)] public float guidedRingSpacing=.18f;
        [Range(0,90)] public float guidedBankStrength=45;
        [Range(0,30)] public float guidedMaximumBankAngle=20;
        [Range(1,60)] public float guidedBankChangePerMetre=18;
        [Range(0,.2f)] public float guidedWidthVariation=.08f;
        [Range(0,.1f)] public float guidedEdgeIrregularity=.035f;
        bool guidedLoft;
        GuidedIceLoft.Frame guidedFrame;
        Vector3[] guidedDecoration,guidedDeckNormals;
        Mesh guidedVisual;
        public bool UsesGuidedLoft=>guidedLoft;
        public int GuidedRingCount=>sectionCentres!=null?sectionCentres.Length:0;
        internal GuidedIceLoft.Frame GuidedWorldFrame
        {
            get{var f=guidedFrame;f.centre=transform.TransformPoint(f.centre);f.tangent=transform.TransformDirection(f.tangent);f.side=transform.TransformDirection(f.side);return f;}
        }
        void StoreGuidedFrame(GuidedIceLoft.Frame f){f.centre=transform.InverseTransformPoint(f.centre);f.tangent=transform.InverseTransformDirection(f.tangent);f.side=transform.InverseTransformDirection(f.side);guidedFrame=f;}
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
        readonly List<float> buildSampleProgress=new List<float>();
        float[] sampleProgress; // Candidate-only ordering metadata; avoids spatial shortcuts on curls.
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
        struct Section { public Vector3 centre; public float width, progress; }

        public bool Build(WaterStream water, out string reason) => Build(water.Droplets, water.dropletRadius, water.ignoredPlayer, out reason);

        public void CopySettingsFrom(WaterIceSurface template)
        {
            guidedRingSpacing=template.guidedRingSpacing;guidedBankStrength=template.guidedBankStrength;guidedMaximumBankAngle=template.guidedMaximumBankAngle;guidedBankChangePerMetre=template.guidedBankChangePerMetre;
            guidedWidthVariation=template.guidedWidthVariation;guidedEdgeIrregularity=template.guidedEdgeIrregularity;
            allowUnderfootFreezing = template.allowUnderfootFreezing; maximumUnderfootLift = template.maximumUnderfootLift; underfootClearance = template.underfootClearance;
            hoverAmplitude = template.hoverAmplitude; hoverFrequency = template.hoverFrequency; meltReadability=template.meltReadability; anchorContactTolerance = template.anchorContactTolerance;
            minimumPlatformWidth=template.minimumPlatformWidth;maximumPlatformWidth=template.maximumPlatformWidth;sideFlare=template.sideFlare;
            iceMaterial = template.iceMaterial; dropletsPerSection = template.dropletsPerSection;
            surfacePadding = template.surfacePadding; thickness = template.thickness;
            orientToPath=template.orientToPath;curveBankStrength=template.curveBankStrength;maximumBankAngle=template.maximumBankAngle;bankSampleDistance=template.bankSampleDistance;
            minimumRingSpacing=template.minimumRingSpacing;maximumRingsPerRun=template.maximumRingsPerRun;joinBlendDistance=template.joinBlendDistance;
            maximumConnectionGap = template.maximumConnectionGap; smoothingPasses = template.smoothingPasses; edgeBevel = template.edgeBevel;
        }

        public bool Build(IReadOnlyList<WaterStream.Droplet> drops, float radius, Transform ignoredPlayer, out string reason)
            => BuildGeometry(drops,radius,ignoredPlayer,false,out reason);
        internal bool BuildCandidate(IReadOnlyList<WaterStream.Droplet> drops,float radius,out string reason)
            => BuildGeometry(drops,radius,null,true,out reason);
        internal bool BuildGuided(IReadOnlyList<WaterStream.Droplet> drops,float radius,Transform player,out string reason,GuidedIceLoft.Frame? seed=null)
            =>BuildGeometry(drops,radius,player,false,out reason,true,seed);
        internal bool BuildGuidedCandidate(IReadOnlyList<WaterStream.Droplet> drops,float radius,GuidedIceLoft.Frame seed,out string reason)
            =>BuildGeometry(drops,radius,null,true,out reason,true,seed);
        bool BuildGeometry(IReadOnlyList<WaterStream.Droplet> drops,float radius,Transform ignoredPlayer,bool preview,out string reason,bool guided=false,GuidedIceLoft.Frame? seed=null)
        {
            Clear(); reason = null;
            if (drops.Count == 0) { reason = "Draw some water before freezing."; return false; }
            var groups = new Dictionary<int, List<Vector3>>();
            foreach (var drop in drops)
            {
                if (!groups.TryGetValue(drop.shapeId, out var group)) { group = new List<Vector3>(); groups.Add(drop.shapeId, group); }
                group.Add(drop.position);
            }
            buildCentres.Clear();buildBases.Clear();buildSampleProgress.Clear();
            var vertices = new List<Vector3>(); var triangles = new List<int>();
            guidedLoft=guided;
            if(guided)
            {
                var loft=GuidedIceLoft.Build(drops,this,seed);
                if(!loft.safe){reason=GuidedIceLoft.TightTurn;return false;}
                if(loft.centres.Count<2){reason="Guide farther before extending ice.";return false;}
                foreach(var v in loft.vertices)vertices.Add(transform.InverseTransformPoint(v));triangles.AddRange(loft.triangles);
                foreach(var c in loft.centres)buildCentres.Add(transform.InverseTransformPoint(c));
                foreach(var b in loft.bases)buildBases.Add(transform.InverseTransformPoint(b));
                buildSampleProgress.AddRange(loft.progress);guidedDecoration=new Vector3[loft.decoration.Count];
                guidedDeckNormals=new Vector3[loft.normals.Count];
                for(int i=0;i<guidedDecoration.Length;i++){guidedDecoration[i]=transform.InverseTransformVector(loft.decoration[i]);guidedDeckNormals[i]=transform.InverseTransformDirection(loft.normals[i]);}StoreGuidedFrame(loft.end);
            }
            else foreach (var group in groups.Values)
            {
                var run = new List<Section>();
                for (int start = 0; start < group.Count;)
                {
                    Vector3 centre = Vector3.zero;
                    int count = 0;
                    // Never average a distant droplet into a section: preserve disconnected water.
                    while (start + count < group.Count && count < Mathf.Max(1, dropletsPerSection) &&
                        (count == 0 || Vector3.Distance(group[start + count], group[start]) < ConnectionGap))
                    { centre += group[start + count]; count++; }
                    centre /= count;
                    float spread = 0;
                    Vector3 axis=group[Mathf.Min(group.Count-1,start+count)]-group[Mathf.Max(0,start-1)];
                    if(axis.sqrMagnitude<.0001f)axis=Vector3.up;
                    for (int j = 0; j < count; j++) spread = Mathf.Max(spread, Vector3.ProjectOnPlane(group[start + j] - centre, axis).magnitude);
                    var section = new Section { centre = centre, progress=start+(count-1)*.5f, width = Mathf.Clamp(spread + radius + surfacePadding, Mathf.Max(.15f,minimumPlatformWidth*.5f), Mathf.Max(minimumPlatformWidth,maximumPlatformWidth)*.5f) };
                    if (run.Count > 0)
                    {
                        float distance = Vector3.Distance(run[run.Count - 1].centre, centre);
                        if (start>0 && Vector3.Distance(group[start],group[start-1]) > ConnectionGap) { AddRun(run, vertices, triangles); run.Clear(); }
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
            sectionCentres=buildCentres.ToArray();sectionBases=buildBases.ToArray();sampleProgress=buildSampleProgress.ToArray();AppliedMeltFraction=0;MeltUpdateCount=0;
            buildCentres.Clear();buildBases.Clear();buildSampleProgress.Clear();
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
            renderer.enabled = !preview; collision.convex = false;
            if(preview){collision.enabled=false;return true;} // Geometry only: cook once for complete-collider validation below.
            collision.sharedMesh = mesh; collision.enabled = true;
            Physics.SyncTransforms();
            var player = ignoredPlayer != null ? ignoredPlayer.GetComponent<CharacterController>() : null;
            if (!IcePlayerSupport.Resolve(player, collision, allowUnderfootFreezing, maximumUnderfootLift, underfootClearance, out reason))
            { Clear(); return false; }
            if(guided)RefreshGuidedVisual();
            return true;
        }
        // Join cross-section rings; remove the internal caps instead of stacking coplanar decks.
        // Old vertex positions remain immutable. Validate the complete resulting collider before commit.
        internal bool AppendValidated(WaterIceSurface candidate,Transform player,bool connected,out string reason,int contextSamples=0,bool guided=false)
        {
            int offset=originalVertices.Length,first=0;
            Vector3 end=sectionCentres[sectionCentres.Length-1];
            Vector3 direction=candidate.sectionCentres[candidate.sectionCentres.Length-1]-end;
            if(guided)first=1;
            else if(connected&&(contextSamples>0||direction.sqrMagnitude>.0001f))
            {
                direction.Normalize();
                while(first<candidate.sectionCentres.Length-1&&
                      ((contextSamples>0&&candidate.sampleProgress[first]<=contextSamples-1+.001f)||
                       Vector3.Dot(candidate.sectionCentres[first]-end,direction)<=.015f))first++;
            }
            int skip=first*8;
            var vertices=new Vector3[offset+candidate.originalVertices.Length-skip];
            System.Array.Copy(originalVertices,vertices,offset);
            System.Array.Copy(candidate.originalVertices,skip,vertices,offset,candidate.originalVertices.Length-skip);
            // Blend only the new cross-sections toward the fixed old end frame/width.
            // Already committed vertices are copied exactly and never smoothed retroactively.
            if(connected&&!guided)
            {
                float distance=0;Vector3 last=end;
                for(int ring=first;ring<candidate.sectionCentres.Length;ring++)
                {
                    var centre=candidate.sectionCentres[ring];distance+=Vector3.Distance(last,centre);last=centre;
                    float blend=Mathf.SmoothStep(0,1,Mathf.Clamp01(distance/Mathf.Max(.05f,joinBlendDistance)));
                    for(int j=0;j<8;j++){int at=offset+(ring-first)*8+j;vertices[at]=centre+Vector3.Lerp(originalVertices[offset-8+j]-end,vertices[at]-centre,blend);}
                }
            }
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
            float travelled=0;Vector3 lastCentre=end;
            for(int i=first;i<candidate.sectionCentres.Length;i++)
            {
                var centre=candidate.sectionCentres[i];travelled+=Vector3.Distance(lastCentre,centre);lastCentre=centre;centres.Add(centre);
                float blend=connected&&!guided?Mathf.SmoothStep(0,1,Mathf.Clamp01(travelled/Mathf.Max(.05f,joinBlendDistance))):1;
                bases.Add(centre+Vector3.Lerp(sectionBases[sectionBases.Length-1]-end,candidate.sectionBases[i]-centre,blend));
            }
            var combined=new Mesh{name="Growing frozen water",indexFormat=IndexFormat.UInt32};
            combined.MarkDynamic();combined.vertices=vertices;combined.SetTriangles(indices,0);combined.RecalculateNormals();combined.RecalculateBounds();
            candidate.collision.sharedMesh=null;candidate.collision.sharedMesh=combined;candidate.collision.enabled=true;Physics.SyncTransforms();
            var capsule=player!=null?player.GetComponent<CharacterController>():null;
            if(!IcePlayerSupport.Resolve(capsule,candidate.collision,allowUnderfootFreezing,maximumUnderfootLift,underfootClearance,out reason))
            {candidate.collision.enabled=false;candidate.collision.sharedMesh=null;Dispose(combined);return false;}
            var previous=mesh;mesh=combined;originalVertices=vertices;currentVertices=(Vector3[])vertices.Clone();
            sectionCentres=centres.ToArray();sectionBases=bases.ToArray();
            if(guided)
            {
                var decoration=new Vector3[vertices.Length];
                if(guidedDecoration!=null)System.Array.Copy(guidedDecoration,decoration,offset);
                System.Array.Copy(candidate.guidedDecoration,skip,decoration,offset,candidate.guidedDecoration.Length-skip);
                guidedDecoration=decoration;
                var normals=new Vector3[vertices.Length];
                if(guidedDeckNormals!=null)System.Array.Copy(guidedDeckNormals,normals,offset);
                System.Array.Copy(candidate.guidedDeckNormals,skip,normals,offset,candidate.guidedDeckNormals.Length-skip);
                guidedDeckNormals=normals;StoreGuidedFrame(candidate.GuidedWorldFrame);guidedLoft=true;
            }
            iceObject.GetComponent<MeshFilter>().sharedMesh=mesh;
            if(targetFilter!=null)targetFilter.sharedMesh=mesh;
            collision.sharedMesh=null;collision.sharedMesh=mesh;candidate.collision.enabled=false;candidate.collision.sharedMesh=null;Dispose(previous);
            if(guided)RefreshGuidedVisual();
            return true;
        }
        void RefreshGuidedVisual()
        {
            if(!guidedLoft||mesh==null||guidedDecoration==null)return;
            if(guidedVisual==null)guidedVisual=new Mesh{name="Guided frozen stream - decorative underside",indexFormat=IndexFormat.UInt32};
            var visual=new Vector3[currentVertices.Length];float scale=1-AppliedMeltFraction;
            for(int i=0;i<visual.Length;i++)visual[i]=currentVertices[i]+guidedDecoration[i]*scale;
            guidedVisual.Clear();guidedVisual.vertices=visual;guidedVisual.triangles=mesh.triangles;guidedVisual.RecalculateNormals();guidedVisual.RecalculateBounds();
            // End caps must not create artificial shading ridges across an otherwise continuous deck.
            var normals=guidedVisual.normals;
            for(int i=0;i<normals.Length;i++)if(i%8==4||i%8==5)normals[i]=guidedDeckNormals[i];
            guidedVisual.normals=normals;
            iceObject.GetComponent<MeshFilter>().sharedMesh=guidedVisual;
            if(targetFilter!=null)targetFilter.sharedMesh=guidedVisual;
        }
        // Traction uses the committed path grade, not a steep bevel at the edge of a banked ribbon.
        // Collision/support still use the real mesh. Only the currently supporting ice is sampled.
        public bool TryGetPathNormal(Vector3 worldPoint,out Vector3 normal)
        {
            normal=Vector3.up;
            if(iceObject==null||sectionCentres==null||sectionCentres.Length<2)return false;
            Vector3 local=iceObject.transform.InverseTransformPoint(worldPoint),tangent=Vector3.zero;
            float best=float.PositiveInfinity;
            for(int i=1;i<sectionCentres.Length;i++)
            {
                Vector3 a=sectionCentres[i-1],delta=sectionCentres[i]-a;float length=delta.sqrMagnitude;
                if(length<.00001f||length>ConnectionGap*ConnectionGap)continue;
                float t=Mathf.Clamp01(Vector3.Dot(local-a,delta)/length);
                float distance=(local-a-delta*t).sqrMagnitude;
                if(distance<best){best=distance;tangent=delta;}
            }
            tangent=iceObject.transform.TransformVector(tangent).normalized;
            Vector3 side=Vector3.Cross(Vector3.up,tangent);
            if(side.sqrMagnitude<.0001f)return false;
            normal=Vector3.Cross(tangent,side).normalized;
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
            // Retain actual corners, but discard redundant smoothing subdivisions on straight runs.
            var spaced=new List<Section>{run[0]};
            for(int i=1;i<run.Count-1;i++)
            {
                Vector3 delta=run[i].centre-spaced[spaced.Count-1].centre;
                if(delta.magnitude>=Mathf.Clamp(minimumRingSpacing,.08f,.5f)||
                   Vector3.Angle(delta,run[i+1].centre-run[i].centre)>12)spaced.Add(run[i]);
            }
            spaced.Add(run[run.Count-1]);run=spaced;
            int limit=Mathf.Clamp(maximumRingsPerRun,16,512);
            if(run.Count>limit){var bounded=new List<Section>(limit);for(int i=0;i<limit;i++)bounded.Add(run[Mathf.RoundToInt(i*(run.Count-1f)/(limit-1))]);run=bounded;}
            var arc=new float[run.Count];for(int i=1;i<run.Count;i++)arc[i]=arc[i-1]+Vector3.Distance(run[i-1].centre,run[i].centre);
            const int sides = 8;
            int first = vertices.Count;
            Vector3 previousSide = Vector3.right;
            for (int i = 0; i < run.Count; i++)
            {
                Vector3 tangent = run[Mathf.Min(i + 1, run.Count - 1)].centre - run[Mathf.Max(0, i - 1)].centre;
                Vector3 side = Vector3.Cross(Vector3.up, tangent).normalized;
                if (side.sqrMagnitude < 0.01f) side=Vector3.ProjectOnPlane(previousSide,tangent.normalized).normalized;
                if(side.sqrMagnitude<.01f)side=Vector3.right;
                if (!orientToPath && Vector3.Dot(side, previousSide) < 0 && i > 0) side = -side;
                previousSide = side;
                Vector3 up=orientToPath?Vector3.Cross(tangent.normalized,side).normalized:Vector3.up;
                if(up.sqrMagnitude<.01f)up=Vector3.up;
                if(orientToPath)
                {
                    float bank=BankAngle(run,arc,i);var roll=Quaternion.AngleAxis(bank,tangent.normalized);
                    side=roll*side;up=roll*up;
                }
                float width = run[i].width;
                float top = thickness * 0.3f, bottom = -thickness * 0.7f;
                float bottomWidth=width*(1+sideFlare);
                float bevel = Mathf.Max(0.001f, Mathf.Min(width * edgeBevel, thickness * 0.25f));
                // Broad top, oriented to the frozen path; bank follows deliberate signed turns.
                Vector2[] ring = {
                    new Vector2(-bottomWidth + bevel, bottom), new Vector2(bottomWidth - bevel, bottom),
                    new Vector2(bottomWidth, bottom + bevel), new Vector2(width, top - bevel),
                    new Vector2(width - bevel, top), new Vector2(-width + bevel, top),
                    new Vector2(-width, top - bevel), new Vector2(-bottomWidth, bottom + bevel)
                };
                Vector3 anchor=transform.InverseTransformPoint(run[i].centre+up*bottom);
                buildCentres.Add(transform.InverseTransformPoint(run[i].centre));buildBases.Add(anchor);buildSampleProgress.Add(run[i].progress);
                foreach (var point in ring)
                {
                    vertices.Add(transform.InverseTransformPoint(run[i].centre + side * point.x + up * point.y));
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
        float BankAngle(List<Section> run,float[] arc,int index)
        {
            float window=Mathf.Min(Mathf.Clamp(bankSampleDistance,.3f,2),arc[arc.Length-1]*.5f);
            if(window<.12f||curveBankStrength<=0)return 0;
            float start=Mathf.Clamp(arc[index]-window,0,arc[arc.Length-1]-2*window);
            Vector3 a=SampleArc(run,arc,start),b=SampleArc(run,arc,start+window),c=SampleArc(run,arc,start+2*window);
            Vector3 before=Vector3.ProjectOnPlane(b-a,Vector3.up),after=Vector3.ProjectOnPlane(c-b,Vector3.up);
            float distance=(before.magnitude+after.magnitude)*.5f;if(distance<.1f)return 0;
            float turn=Mathf.Atan2(Vector3.Dot(Vector3.up,Vector3.Cross(before,after)),Vector3.Dot(before,after));
            float curvature=turn/distance;if(Mathf.Abs(curvature)<.06f)return 0;
            float limit=Mathf.Clamp(maximumBankAngle,0,30);return Mathf.Clamp(-curvature*Mathf.Clamp(curveBankStrength,0,30),-limit,limit);
        }
        static Vector3 SampleArc(List<Section> run,float[] arc,float distance)
        {
            int lo=0,hi=arc.Length-1;while(hi-lo>1){int mid=(lo+hi)/2;if(arc[mid]<distance)lo=mid;else hi=mid;}
            float t=Mathf.InverseLerp(arc[lo],arc[hi],distance);return Vector3.Lerp(run[lo].centre,run[hi].centre,t);
        }
        static Section Blend(Section a, Section b, float t) => new Section
        { centre = Vector3.Lerp(a.centre, b.centre, t), width = Mathf.Lerp(a.width, b.width, t), progress=Mathf.Lerp(a.progress,b.progress,t) };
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
            AppliedMeltFraction=fraction;if(guidedLoft)RefreshGuidedVisual();MeltUpdateCount++;SetMeltWarning(fraction,0);return true;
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
            Color color=Color.Lerp(originalColor,new Color(.3f,.67f,.8f,originalColor.a),Mathf.Clamp01(fraction)*Mathf.Clamp01(meltReadability));color.a=originalColor.a;
            warningProperties.SetColor(BaseColorId,color);warningProperties.SetColor(ColorId,color);iceRenderer.SetPropertyBlock(warningProperties);wasWarning=true;
        }
        public void Clear()
        {
            if(targetRenderer!=null)targetRenderer.enabled=false;
            if(targetFilter!=null)targetFilter.sharedMesh=null;
            if (collision != null) { collision.enabled = false; collision.sharedMesh = null; }
            if (iceObject != null) { iceObject.GetComponent<MeshRenderer>().enabled = false; iceObject.GetComponent<MeshFilter>().sharedMesh = null; }
            Dispose(guidedVisual);guidedVisual=null;guidedDecoration=guidedDeckNormals=null;guidedLoft=false;guidedFrame=default;
            Dispose(mesh); mesh = null;
            originalVertices=currentVertices=sectionCentres=sectionBases=null;sampleProgress=null;
            buildCentres.Clear();buildBases.Clear();buildSampleProgress.Clear();
        }
        static void Dispose(Object obj) { if (obj == null) return; if (Application.isPlaying) Destroy(obj); else DestroyImmediate(obj); }
        void OnDestroy() { Clear(); Dispose(fallbackMaterial); }
    }
}



