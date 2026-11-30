using System.Collections.Generic;using UnityEngine;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 // Editor-only subtraction for cave openings. Outside vertices keep original normals/UV/material groups.
 public static class CaveOpeningClipper
 {
  struct V{public Vector3 p,q,n;public Vector2 uv;public static V Lerp(V a,V b,float t)=>new V{p=Vector3.Lerp(a.p,b.p,t),q=Vector3.Lerp(a.q,b.q,t),n=Vector3.Lerp(a.n,b.n,t).normalized,uv=Vector2.Lerp(a.uv,b.uv,t)};}
  public static Mesh Subtract(Mesh source,Transform meshTransform,Transform frame,Bounds opening)
  {
   var positions=source.vertices;var normals=source.normals;var uvs=source.uv;var output=new List<V>();var groups=new List<int>[source.subMeshCount];
   float Distance(V v,int plane){switch(plane){case 0:return v.q.x-opening.min.x;case 1:return opening.max.x-v.q.x;case 2:return v.q.y-opening.min.y;case 3:return opening.max.y-v.q.y;case 4:return v.q.z-opening.min.z;default:return opening.max.z-v.q.z;}}
   void Emit(List<V> polygon,List<int> indices){for(int i=1;i<polygon.Count-1;i++){int start=output.Count;output.Add(polygon[0]);output.Add(polygon[i]);output.Add(polygon[i+1]);indices.Add(start);indices.Add(start+1);indices.Add(start+2);}}
   for(int group=0;group<source.subMeshCount;group++)
   {
    groups[group]=new List<int>();var indices=source.GetTriangles(group);
    for(int i=0;i<indices.Length;i+=3)
    {
     var polygon=new List<V>(3);for(int j=0;j<3;j++){int id=indices[i+j];polygon.Add(new V{p=positions[id],q=frame.InverseTransformPoint(meshTransform.TransformPoint(positions[id])),n=normals.Length==positions.Length?normals[id]:Vector3.up,uv=uvs.Length==positions.Length?uvs[id]:Vector2.zero});}
     for(int plane=0;plane<6&&polygon.Count>0;plane++)
     {
      var inside=new List<V>();var outside=new List<V>();V previous=polygon[polygon.Count-1];float before=Distance(previous,plane);
      foreach(var current in polygon){float after=Distance(current,plane);if((before>=0)!=(after>=0)){var split=V.Lerp(previous,current,before/(before-after));inside.Add(split);outside.Add(split);}if(after>=0)inside.Add(current);else outside.Add(current);previous=current;before=after;}
      Emit(outside,groups[group]);polygon=inside;
     }
    }
   }
   var p=new Vector3[output.Count];var n=new Vector3[output.Count];var uv=new Vector2[output.Count];for(int i=0;i<output.Count;i++){p[i]=output[i].p;n[i]=output[i].n;uv[i]=output[i].uv;}
   var mesh=new Mesh{name=source.name+" - local cave aperture",indexFormat=output.Count>65535?IndexFormat.UInt32:IndexFormat.UInt16};mesh.vertices=p;mesh.normals=n;mesh.uv=uv;mesh.subMeshCount=groups.Length;for(int i=0;i<groups.Length;i++)mesh.SetTriangles(groups[i],i);mesh.RecalculateBounds();return mesh;
  }
 }
}
