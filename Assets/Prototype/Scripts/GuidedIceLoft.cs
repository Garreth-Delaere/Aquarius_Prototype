using System.Collections.Generic;
using UnityEngine;
namespace Aquarius.Prototype
{
    // Guided-only swept ribbon. Geometry is generated in world space, then stored locally by WaterIceSurface.
    internal static class GuidedIceLoft
    {
        internal const string TightTurn="Guide the turn more gradually - existing support preserved.";
        internal struct Frame
        {
            public Vector3 centre,tangent,side;
            public float bank,curvature,arc,phase;
        }
        internal sealed class Data
        {
            public readonly List<Vector3> vertices=new List<Vector3>(),centres=new List<Vector3>(),bases=new List<Vector3>(),decoration=new List<Vector3>(),normals=new List<Vector3>();
            public readonly List<float> progress=new List<float>();
            public readonly List<int> triangles=new List<int>();
            public Frame end;public bool safe=true;
        }
        internal static List<WaterStream.Droplet> Curve(Vector3 from,Vector3 to,Vector3 startTangent,int count)
        {
            var drops=new List<WaterStream.Droplet>(count);Vector3 chord=to-from;float length=chord.magnitude;
            Vector3 direction=chord.normalized;
            if(startTangent.sqrMagnitude<.01f)startTangent=direction;
            // New tangent can bend freely over distance; it cannot flip an immutable join inside-out.
            // The moving forecast point leads the camera heading around a curve. Using camera yaw
            // here made every small section bend out and back, producing washboard banking.
            Vector3 flatStart=Vector3.ProjectOnPlane(startTangent,Vector3.up).normalized;
            Vector3 flatChord=Vector3.ProjectOnPlane(direction,Vector3.up).normalized;
            float prediction=flatStart.sqrMagnitude>.01f&&flatChord.sqrMagnitude>.01f?
                Mathf.Clamp(Vector3.SignedAngle(flatStart,flatChord,Vector3.up)*.5f,-30,30):0;
            Vector3 flatEnd=Quaternion.AngleAxis(prediction,Vector3.up)*flatChord;
            Vector3 desired=(flatEnd*Vector3.ProjectOnPlane(direction,Vector3.up).magnitude+Vector3.up*direction.y).normalized;
            Vector3 endTangent=Vector3.RotateTowards(startTangent,desired,Mathf.Deg2Rad*65*length,0).normalized;
            if(Vector3.Dot(endTangent,direction)<.25f)endTangent=Vector3.RotateTowards(direction,endTangent,65*Mathf.Deg2Rad,0).normalized;
            Vector3 a=from+startTangent.normalized*length*.4f,b=to-endTangent*length*.4f;
            for(int i=0;i<count;i++)
            {
                float t=i/(float)Mathf.Max(1,count-1),u=1-t;
                drops.Add(new WaterStream.Droplet{position=u*u*u*from+3*u*u*t*a+3*u*t*t*b+t*t*t*to});
            }
            return drops;
        }
        internal static Data Build(IReadOnlyList<WaterStream.Droplet> drops,WaterIceSurface settings,Frame? seed)
        {
            var data=new Data();var points=new List<Vector3>();
            if(seed.HasValue)points.Add(seed.Value.centre);
            foreach(var d in drops)if(points.Count==0||(d.position-points[points.Count-1]).sqrMagnitude>.000001f)points.Add(d.position);
            if(points.Count<2)return data;
            // Uniform arc-length sampling avoids dense seam rings and long unsupported quads.
            var sampled=new List<Vector3>{points[0]};float carry=0,spacing=Mathf.Clamp(settings.guidedRingSpacing,.1f,.3f);
            for(int i=1;i<points.Count;i++)
            {
                Vector3 a=points[i-1],delta=points[i]-a;float length=delta.magnitude,at=spacing-carry;
                while(at<length){sampled.Add(a+delta*(at/length));at+=spacing;}
                carry=(carry+length)%spacing;
            }
            if(Vector3.Distance(sampled[sampled.Count-1],points[points.Count-1])>.06f)sampled.Add(points[points.Count-1]);
            else sampled[sampled.Count-1]=points[points.Count-1];
            if(sampled.Count<2)sampled.Add(points[points.Count-1]);
            int limit=Mathf.Clamp(settings.maximumRingsPerRun,16,512);
            if(sampled.Count>limit){var bounded=new List<Vector3>(limit);for(int i=0;i<limit;i++)bounded.Add(sampled[Mathf.RoundToInt(i*(sampled.Count-1f)/(limit-1))]);sampled=bounded;}
            Frame frame=seed??new Frame{centre=sampled[0],tangent=(sampled[1]-sampled[0]).normalized,phase=Mathf.Repeat(Vector3.Dot(sampled[0],new Vector3(.73f,1.19f,2.17f)),17)};
            if(!seed.HasValue)frame.side=Vector3.Cross(Vector3.up,frame.tangent).normalized;
            if(frame.side.sqrMagnitude<.01f)frame.side=Vector3.right;
            for(int i=0;i<sampled.Count;i++)
            {
                Vector3 tangent=i==0&&seed.HasValue?frame.tangent:
                    (sampled[Mathf.Min(i+1,sampled.Count-1)]-sampled[Mathf.Max(0,i-1)]).normalized;
                float distance=i==0?0:Vector3.Distance(sampled[i],sampled[i-1]);
                if(i>0)
                {
                    Vector3 transported=Quaternion.FromToRotation(frame.tangent,tangent)*frame.side;
                    Vector3 level=Vector3.Cross(Vector3.up,tangent).normalized;
                    frame.side=level.sqrMagnitude>.01f?Vector3.RotateTowards(transported,level,80*Mathf.Deg2Rad*distance,0).normalized:transported.normalized;
                    Vector3 before=Vector3.ProjectOnPlane(frame.tangent,Vector3.up).normalized,after=Vector3.ProjectOnPlane(tangent,Vector3.up).normalized;
                    float curvature=before.sqrMagnitude>.01f&&after.sqrMagnitude>.01f?Vector3.SignedAngle(before,after,Vector3.up)*Mathf.Deg2Rad/Mathf.Max(.01f,distance):0;
                    frame.curvature=Mathf.Lerp(frame.curvature,curvature,1-Mathf.Exp(-distance/.6f));
                    float bank=Mathf.Clamp(-frame.curvature*settings.guidedBankStrength,-settings.guidedMaximumBankAngle,settings.guidedMaximumBankAngle);
                    frame.bank=Mathf.MoveTowards(frame.bank,bank,settings.guidedBankChangePerMetre*distance);
                    frame.arc+=distance;
                }
                frame.centre=sampled[i];frame.tangent=tangent;
                Vector3 side=Quaternion.AngleAxis(frame.bank,tangent)*frame.side,up=Vector3.Cross(tangent,side).normalized;
                float wave=frame.arc,phase=frame.phase;
                float left=Width(wave,phase,settings),right=Width(wave,phase+2.7f,settings);
                float top=settings.thickness*.3f,bottom=-settings.thickness*.7f;
                float bevel=Mathf.Min(settings.edgeBevel*Mathf.Min(left,right),settings.thickness*.25f);
                Vector2[] ring={new Vector2(-left*(1+settings.sideFlare)+bevel,bottom),new Vector2(right*(1+settings.sideFlare)-bevel,bottom),
                    new Vector2(right*(1+settings.sideFlare),bottom+bevel),new Vector2(right,top-bevel),new Vector2(right-bevel,top),
                    new Vector2(-left+bevel,top),new Vector2(-left,top-bevel),new Vector2(-left*(1+settings.sideFlare),bottom+bevel)};
                data.centres.Add(frame.centre);data.bases.Add(frame.centre+up*bottom);data.progress.Add(frame.arc);
                for(int j=0;j<8;j++)
                {
                    data.vertices.Add(frame.centre+side*ring[j].x+up*ring[j].y);data.normals.Add(up);
                    // Deck vertices4/5 stay exact. Decorative chips remain below the functional walking plane.
                    float noise=.5f+.5f*Mathf.Sin(wave*5.17f+phase+j*.7f)*Mathf.Sin(wave*2.13f+phase*.47f);
                    Vector3 offset=j==4||j==5?Vector3.zero:
                        (side*Mathf.Sign(ring[j].x)*noise-up*(.2f+.8f*noise))*settings.guidedEdgeIrregularity;
                    data.decoration.Add(offset);
                }
                if(i>0)for(int j=0;j<8;j++){int a=(i-1)*8+j,k=(j+1)%8;data.triangles.AddRange(new[]{a,(i-1)*8+k,i*8+j,(i-1)*8+k,i*8+k,i*8+j});}
            }
            for(int i=1;i<data.centres.Count;i++)
            {
                Vector3 forward=(data.centres[i]-data.centres[i-1]).normalized;
                if(Vector3.Dot(data.vertices[i*8+4]-data.vertices[(i-1)*8+4],forward)<-.005f||
                   Vector3.Dot(data.vertices[i*8+5]-data.vertices[(i-1)*8+5],forward)<-.005f)
                {data.safe=false;return data;}
            }
            int end=(sampled.Count-1)*8;
            for(int j=1;j<7;j++)data.triangles.AddRange(new[]{0,j+1,j,end,end+j,end+j+1});
            data.end=frame;return data;
        }
        static float Width(float arc,float phase,WaterIceSurface s)
        {
            float noise=.5f+.25f*Mathf.Sin(arc*.73f+phase)+.25f*Mathf.Sin(arc*1.91f+phase*1.37f);
            return Mathf.Min(Mathf.Max(s.minimumPlatformWidth,s.maximumPlatformWidth)*.5f,s.minimumPlatformWidth*.5f+noise*s.guidedWidthVariation);
        }
    }
}
