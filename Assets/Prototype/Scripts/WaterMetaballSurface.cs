using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aquarius.Prototype
{
    // Visual-only compact-support scalar field. A sparse world-space grid avoids
    // allocating a huge empty volume between distant puddles. Tetrahedra extract
    // the level set with smooth analytical field normals and no custom shader.
    public sealed class WaterMetaballSurface : MonoBehaviour
    {
        [Min(0.03f)] public float cellSize = 0.1f;
        [Range(1.5f, 4f)] public float influenceRadiusMultiplier = 2.4f;
        [Range(0.1f, 2f)] public float surfaceThreshold = 0.5f;
        [Range(5, 60)] public float updatesPerSecond = 20;
        [Min(1000)] public int maximumSamples = 60000;
        [Min(1000)] public int maximumCells = 30000;
        [Min(3000)] public int maximumVertices = 90000;
        public bool BudgetExceeded { get; private set; }
        public int VertexCount => mesh != null ? mesh.vertexCount : 0;
        struct Field { public float value; public Vector3 outward; }
        struct EdgeKey : System.IEquatable<EdgeKey>
        {
            public Vector3Int a, b;
            public bool Equals(EdgeKey other) => a == other.a && b == other.b;
            public override bool Equals(object other) => other is EdgeKey key && Equals(key);
            public override int GetHashCode() => unchecked(a.GetHashCode()*397 ^ b.GetHashCode());
        }
        struct Point { public Vector3 position, normal; public EdgeKey edge; }
        readonly Dictionary<EdgeKey,int> welded = new Dictionary<EdgeKey,int>();
        readonly Vector3Int[] cornerKeys = new Vector3Int[8];
        readonly Dictionary<Vector3Int, Field> field = new Dictionary<Vector3Int, Field>();
        readonly HashSet<Vector3Int> cells = new HashSet<Vector3Int>();
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Vector3> normals = new List<Vector3>();
        readonly List<int> indices = new List<int>();
        readonly Field[] corners = new Field[8];
        readonly Vector3[] positions = new Vector3[8];
        readonly int[] inside = new int[4], outside = new int[4];
        static readonly Vector3Int[] offsets = { new Vector3Int(0,0,0),new Vector3Int(1,0,0),new Vector3Int(1,1,0),new Vector3Int(0,1,0),new Vector3Int(0,0,1),new Vector3Int(1,0,1),new Vector3Int(1,1,1),new Vector3Int(0,1,1) };
        static readonly int[] tetrahedra = {0,5,1,6, 0,1,2,6, 0,2,3,6, 0,3,7,6, 0,7,4,6, 0,4,5,6};
        GameObject surfaceObject;
        MeshRenderer surfaceRenderer;
        Mesh mesh;
        Matrix4x4 worldToLocal, normalToLocal;
        float nextUpdate;
        int previousCount = -1;
        bool ready, needsRebuild = true;
        public bool Show(WaterStream water, Material material)
        {
            if (surfaceObject == null)
            {
                surfaceObject = new GameObject("Liquid metaball surface (visual only)");
                surfaceObject.transform.SetParent(transform, false);
                surfaceRenderer = surfaceObject.AddComponent<MeshRenderer>();
                surfaceRenderer.shadowCastingMode = ShadowCastingMode.Off;
                mesh = new Mesh { name = "Water compact-field isosurface", indexFormat = IndexFormat.UInt32 }; mesh.MarkDynamic();
                surfaceObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            }
            surfaceRenderer.sharedMaterial = material;
            if (Time.unscaledTime >= nextUpdate || needsRebuild || (previousCount != 0 && water.Droplets.Count == 0))
            {
                ready = Rebuild(water);
                needsRebuild = false;
                previousCount = water.Droplets.Count;
                nextUpdate = Time.unscaledTime + (ready ? 1f / Mathf.Max(5, updatesPerSecond) : 0.5f);
            }
            surfaceRenderer.enabled = ready;
            return ready;
        }
        public void Hide() { if (surfaceRenderer != null) surfaceRenderer.enabled = false; previousCount = -1; needsRebuild = true; }
        bool Rebuild(WaterStream water)
        {
            field.Clear(); cells.Clear(); vertices.Clear(); normals.Clear(); indices.Clear(); welded.Clear();
            BudgetExceeded = false;
            worldToLocal = transform.worldToLocalMatrix; normalToLocal = transform.localToWorldMatrix.transpose;
            float step = Mathf.Max(0.03f, cellSize);
            foreach (var drop in water.Droplets)
            {
                float remaining = 1f - Mathf.Clamp01(drop.basinReturn);
                if (remaining < 0.04f) continue;
                Vector3 centre = drop.position - Vector3.up * ((1 - remaining) * water.dropletRadius);
                float radius = Mathf.Max(0.02f, water.dropletRadius * influenceRadiusMultiplier);
                Vector3 axes = drop.grounded ? new Vector3(radius*1.6f,Mathf.Max(radius*0.45f,step*1.25f),radius*1.6f) :
                    new Vector3(radius,radius*(1+Mathf.Min(drop.velocity.magnitude*0.04f,0.65f)),radius);
                axes *= remaining;
                var minimum = Vector3Int.FloorToInt((centre - axes) / step);
                var maximum = Vector3Int.CeilToInt((centre + axes) / step);
                for (int x=minimum.x;x<=maximum.x;x++) for(int y=minimum.y;y<=maximum.y;y++) for(int z=minimum.z;z<=maximum.z;z++)
                {
                    var key = new Vector3Int(x,y,z);
                    Vector3 delta = (Vector3)key * step - centre;
                    Vector3 scaled = new Vector3(delta.x/axes.x,delta.y/axes.y,delta.z/axes.z);
                    float q = scaled.sqrMagnitude; if(q>=1) continue;
                    float f = 1-q;
                    field.TryGetValue(key,out Field sample);
                    sample.value += f*f*f;
                    sample.outward += new Vector3(delta.x/(axes.x*axes.x),delta.y/(axes.y*axes.y),delta.z/(axes.z*axes.z))*(6*f*f);
                    field[key] = sample;
                    if(field.Count>maximumSamples) return Overflow();
                }
            }
            foreach(var sample in field)
                for(int i=0;i<8;i++) { cells.Add(sample.Key-offsets[i]); if(cells.Count>maximumCells)return Overflow(); }
            foreach(var cell in cells)
            {
                bool anyInside=false,anyOutside=false;
                for(int i=0;i<8;i++)
                {
                    var key=cell+offsets[i];cornerKeys[i]=key;field.TryGetValue(key,out corners[i]);positions[i]=(Vector3)key*step;
                    if(corners[i].value>=surfaceThreshold)anyInside=true;else anyOutside=true;
                }
                if(!anyInside||!anyOutside)continue;
                for(int t=0;t<tetrahedra.Length;t+=4)
                {
                    int ni=0,no=0;
                    for(int j=0;j<4;j++){int c=tetrahedra[t+j];if(corners[c].value>=surfaceThreshold)inside[ni++]=c;else outside[no++]=c;}
                    if(ni==0||ni==4)continue;
                    if(ni==1) Triangle(Edge(inside[0],outside[0]),Edge(inside[0],outside[1]),Edge(inside[0],outside[2]));
                    else if(ni==3) Triangle(Edge(outside[0],inside[0]),Edge(outside[0],inside[1]),Edge(outside[0],inside[2]));
                    else
                    {
                        Point a=Edge(inside[0],outside[0]),b=Edge(inside[0],outside[1]),c=Edge(inside[1],outside[0]),d=Edge(inside[1],outside[1]);
                        Triangle(a,b,c);Triangle(b,d,c);
                    }
                    if(indices.Count>maximumVertices)return Overflow();
                }
            }
            mesh.Clear(); mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();
            return true;
        }
        Point Edge(int a,int b)
        {
            float denominator=corners[b].value-corners[a].value;
            float t=Mathf.Abs(denominator)<0.000001f?0.5f:Mathf.Clamp01((surfaceThreshold-corners[a].value)/denominator);
            Vector3Int first=cornerKeys[a],second=cornerKeys[b];
            if(first.x>second.x||(first.x==second.x&&(first.y>second.y||(first.y==second.y&&first.z>second.z)))){var swap=first;first=second;second=swap;}
            return new Point {edge=new EdgeKey{a=first,b=second},position=Vector3.Lerp(positions[a],positions[b],t),normal=Vector3.Lerp(corners[a].outward,corners[b].outward,t).normalized};
        }
        void Triangle(Point a,Point b,Point c)
        {
            Vector3 face=Vector3.Cross(b.position-a.position,c.position-a.position);
            if(face.sqrMagnitude<0.000000000001f)return;
            if(Vector3.Dot(face,a.normal+b.normal+c.normal)<0){Point swap=b;b=c;c=swap;face=-face;}
            Vector3 fallback=face.normalized;
            Add(a,fallback);Add(b,fallback);Add(c,fallback);
        }
        void Add(Point p,Vector3 fallback)
        {
            if(welded.TryGetValue(p.edge,out int existing)){indices.Add(existing);return;}
            int index=vertices.Count;welded.Add(p.edge,index);indices.Add(index);
            vertices.Add(worldToLocal.MultiplyPoint3x4(p.position));
            normals.Add(normalToLocal.MultiplyVector(p.normal.sqrMagnitude>0.01f?p.normal:fallback).normalized);
        }
        bool Overflow(){BudgetExceeded=true;mesh.Clear();return false;}
        void OnDestroy()
        {
            if(mesh!=null){if(Application.isPlaying)Destroy(mesh);else DestroyImmediate(mesh);}
            if(surfaceObject!=null){if(Application.isPlaying)Destroy(surfaceObject);else DestroyImmediate(surfaceObject);}
        }
    }
}
