using UnityEngine;
using System.Collections.Generic;
namespace Aquarius.Prototype
{
    // Independent bounded corpse slots allow the live enemy pool to recycle. No ragdolls/colliders.
    public sealed class WitheredRemains : MonoBehaviour
    {
        [Range(4,48)] public int maximumCorpses=24;
        [Min(.15f)] public float collapseDuration=.65f;
        [Header("Pooled wooden fragmentation — visual trajectories, no rigidbodies")]
        [Range(1,8)] public int maximumFlyingCorpses=4;
        [Min(.2f)] public float fragmentFlightDuration=.9f;
        [Range(.5f,9)] public float fragmentRange=6;
        [Range(.1f,3)] public float fragmentArcHeight=1.7f;
        [Range(4,12)] public int splinterCount=8;
        [Range(.2f,2)] public float lateralScatter=1.2f;
        public int FragmentationCount {get;private set;}
        public Vector3 LastFragmentDirection {get;private set;}
        public int FlyingCount {get{int n=0;if(slots!=null)foreach(var s in slots)if(s!=null&&s.root.gameObject.activeSelf&&s.flying)n++;return n;}}
        public WitheredSoundscape sounds;
        public Mesh splinterMesh;
        public int Count {get;private set;}
        public int SettledCount {get{int n=0;if(slots!=null)foreach(var s in slots)if(s!=null&&s.root.gameObject.activeSelf&&!s.flying)n++;return n;}}
        sealed class Slot {public Transform root;public Transform[] parts;public Vector3[] from,to,scale;public Quaternion[] fromRot,toRot;public float age,pitch,duration,remaining;public bool rattled,hadSupport,flying;public float[] arcs;public Vector3[] spins;public Collider support;public readonly List<Transform> baked=new List<Transform>();public readonly List<Mesh> ownedMeshes=new List<Mesh>();}
        Slot[] slots;int next;
        public void Add(FireGhoul source,Vector3 fatalMotion=default)
        {
            if(source.appearance==null)return;
            LimitFlying();
            if(slots==null)slots=new Slot[Mathf.Clamp(maximumCorpses,4,48)];int index=next++%slots.Length;var s=slots[index];
            var a=source.appearance;var originals=new[]{a.torso,a.leftArm,a.rightArm,a.leftLeg,a.rightLeg};
            s=Allocate(index,5+Mathf.Clamp(splinterCount,4,12),true);s.remaining=0;
            var at=source.transform.position;Vector3 normal=Vector3.up;s.support=null;float nearest=float.MaxValue;foreach(var hit in Physics.RaycastAll(at+Vector3.up*.5f,Vector3.down,80,~0,QueryTriggerInteraction.Ignore)){if(hit.collider.GetComponentInParent<FireGhoul>()!=null||hit.collider.GetComponentInParent<FirstPersonMotor>()!=null||hit.normal.y<.35f||hit.distance>=nearest)continue;nearest=hit.distance;at=hit.point;normal=hit.normal;s.support=hit.collider;}s.hadSupport=s.support!=null;
            s.root.SetPositionAndRotation(at+normal*.04f,Quaternion.FromToRotation(Vector3.up,normal)*Quaternion.Euler(0,Random.Range(0,360),0));s.root.gameObject.SetActive(true);foreach(var baked in s.baked)baked.gameObject.SetActive(false);s.age=0;s.pitch=source.appearance.soundPitch;s.rattled=false;s.flying=true;s.duration=Mathf.Max(collapseDuration,fragmentFlightDuration);
            Vector3 direction=Vector3.ProjectOnPlane(fatalMotion,Vector3.up).normalized;float strength=Mathf.Clamp01(fatalMotion.magnitude/10);
            LastFragmentDirection=direction;FragmentationCount++;
            var sideways=Vector3.Cross(Vector3.up,direction.sqrMagnitude>.01f?direction:source.transform.forward);
            var locations=new[]{new Vector3(0,0,.35f),new Vector3(-.5f,0,.2f),new Vector3(.5f,0,.2f),new Vector3(-.2f,0,-.55f),new Vector3(.2f,0,-.55f)};
            for(int i=0;i<s.parts.Length;i++){var p=s.parts[i];var mf=p.GetComponent<MeshFilter>();var r=p.GetComponent<MeshRenderer>();r.enabled=true;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=true;
                if(i<5){var original=originals[i];mf.sharedMesh=original.GetComponent<MeshFilter>().sharedMesh;r.sharedMaterials=original.GetComponent<MeshRenderer>().sharedMaterials;s.scale[i]=original.lossyScale;p.SetPositionAndRotation(original.position,original.rotation);s.to[i]=locations[i]*source.remainsSpread+new Vector3(Random.Range(-.08f,.08f),0,Random.Range(-.1f,.1f));s.toRot[i]=Quaternion.Euler(Random.Range(78,100),i==1?-27:i==2?30:Random.Range(-12,12),Random.Range(-8,8));
                    if(i==0){var hollow=original.GetComponentsInChildren<MeshFilter>(true);foreach(var face in hollow){if(face.transform.parent!=original||!face.name.Contains("Hollow"))continue;var child=p.Find(face.name);if(child==null){child=new GameObject(face.name).transform;child.SetParent(p,false);child.gameObject.AddComponent<MeshFilter>();child.gameObject.AddComponent<MeshRenderer>();}child.localPosition=face.transform.localPosition;child.localRotation=face.transform.localRotation;child.localScale=face.transform.localScale;child.GetComponent<MeshFilter>().sharedMesh=face.sharedMesh;child.GetComponent<MeshRenderer>().sharedMaterials=face.GetComponent<MeshRenderer>().sharedMaterials;child.GetComponent<MeshRenderer>().enabled=true;}}
                }else{mf.sharedMesh=splinterMesh!=null?splinterMesh:originals[1].GetComponent<MeshFilter>().sharedMesh;r.sharedMaterial=originals[0].GetComponent<MeshRenderer>().sharedMaterial;s.scale[i]=new Vector3(.045f,Random.Range(.16f,.32f),.045f);p.SetPositionAndRotation(source.transform.position+Vector3.up*.8f,source.transform.rotation);s.to[i]=new Vector3(Random.Range(-1,1),.04f,Random.Range(-1,1));s.toRot[i]=Quaternion.Euler(90,Random.Range(0,360),Random.Range(0,40));}
                float distance=Mathf.Lerp(.55f,fragmentRange,strength)*(i==0?.55f:i<5?1:1.15f);
                Vector3 scatter=direction*distance+sideways*Random.Range(-lateralScatter,lateralScatter)*Mathf.Lerp(.5f,1.4f,strength);
                if(direction.sqrMagnitude<.01f)scatter=Quaternion.Euler(0,Random.Range(0,360),0)*Vector3.forward*distance;
                var target=source.transform.position+scatter;Vector3 up=normal;Collider support=null;
                foreach(var ground in Physics.RaycastAll(target+Vector3.up*12,Vector3.down,80,~0,QueryTriggerInteraction.Ignore)){
                    if(ground.collider.GetComponentInParent<FireGhoul>()!=null||ground.collider.GetComponentInParent<FirstPersonMotor>()!=null||ground.normal.y<.35f||ground.point.y>source.transform.position.y+2.5f)continue;
                    if(support==null||ground.point.y>target.y){target=ground.point;up=ground.normal;support=ground.collider;}
                }
                if(support==null)target=at+scatter;
                var localUp=s.root.InverseTransformDirection(up).normalized;s.toRot[i]=Quaternion.FromToRotation(Vector3.up,localUp)*s.toRot[i];
                s.to[i]=s.root.InverseTransformPoint(target);
                s.arcs[i]=fragmentArcHeight*Mathf.Lerp(.45f,1.2f,strength)*(i==0?.6f:Random.Range(.7f,1.4f));
                s.spins[i]=Random.onUnitSphere*Random.Range(130,340)*Mathf.Lerp(.5f,1,strength);
                p.localScale=s.scale[i];s.from[i]=p.localPosition;s.fromRot[i]=p.localRotation;var bounds=mf.sharedMesh.bounds;float minimum=float.MaxValue;for(int corner=0;corner<8;corner++){var v=bounds.center+Vector3.Scale(bounds.extents,new Vector3((corner&1)==0?-1:1,(corner&2)==0?-1:1,(corner&4)==0?-1:1));minimum=Mathf.Min(minimum,Vector3.Dot(localUp,s.toRot[i]*Vector3.Scale(v,s.scale[i])));}s.to[i]+=localUp*(.025f-minimum);
            }
            Count=Mathf.Min(slots.Length,Count+1);sounds?.Debris(at,.8f);
        }
        void LimitFlying(){if(FlyingCount>=Mathf.Clamp(maximumFlyingCorpses,1,8)){Slot oldest=null;foreach(var slot in slots)if(slot!=null&&slot.flying&&slot.root.gameObject.activeSelf&&(oldest==null||slot.age>oldest.age))oldest=slot;if(oldest!=null)Finish(oldest);}}
        Slot Allocate(int index,int count,bool corpse){
            var s=slots[index];if(s!=null)return s;
            s=new Slot();s.root=new GameObject((corpse?"Pooled recognizable Withered remains ":"Pooled environmental wood remains ")+index).transform;s.root.SetParent(transform,false);
            s.parts=new Transform[count];s.from=new Vector3[count];s.to=new Vector3[count];s.scale=new Vector3[count];s.fromRot=new Quaternion[count];s.toRot=new Quaternion[count];s.arcs=new float[count];s.spins=new Vector3[count];
            for(int i=0;i<count;i++){var part=new GameObject(corpse?(i<5?"Collapsed torso/limb "+i:"Scattered dry splinter"):"Detached dry wood "+i).transform;part.SetParent(s.root,false);part.gameObject.AddComponent<MeshFilter>();part.gameObject.AddComponent<MeshRenderer>();s.parts[i]=part;}slots[index]=s;return s;
        }
        readonly RaycastHit[] woodGroundHits=new RaycastHit[24];
        public void AddWood(Transform[] pieces,Vector3 motion,float lifetime=18){
            if(pieces==null||pieces.Length==0)return;LimitFlying();if(slots==null)slots=new Slot[Mathf.Clamp(maximumCorpses,4,48)];int index=next++%slots.Length;var s=Allocate(index,pieces.Length,false);
            foreach(var baked in s.baked)baked.gameObject.SetActive(false);var at=pieces[0].position;s.root.SetPositionAndRotation(at,Quaternion.identity);s.root.gameObject.SetActive(true);s.age=0;s.duration=fragmentFlightDuration;s.remaining=Mathf.Max(1,lifetime);s.pitch=1;s.rattled=false;s.flying=true;s.hadSupport=false;
            var direction=Vector3.ProjectOnPlane(motion,Vector3.up).normalized;if(direction.sqrMagnitude<.01f)direction=Vector3.forward;LastFragmentDirection=direction;FragmentationCount++;var side=Vector3.Cross(Vector3.up,direction);float strength=Mathf.Clamp01(motion.magnitude/10);
            for(int i=0;i<pieces.Length;i++){
                var original=pieces[i];var mf=original.GetComponent<MeshFilter>();var p=s.parts[i];p.GetComponent<MeshFilter>().sharedMesh=mf.sharedMesh;var renderer=p.GetComponent<MeshRenderer>();renderer.sharedMaterial=original.GetComponent<MeshRenderer>().sharedMaterial;renderer.enabled=true;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                p.SetPositionAndRotation(original.position,original.rotation);s.scale[i]=original.lossyScale;p.localScale=s.scale[i];s.from[i]=p.localPosition;s.fromRot[i]=p.localRotation;
                var end=original.position+direction*(fragmentRange*Mathf.Lerp(.6f,1,strength)*(.65f+i*.12f))+side*Random.Range(-lateralScatter,lateralScatter);
                int count=Physics.RaycastNonAlloc(end+Vector3.up*12,Vector3.down,woodGroundHits,120,~0,QueryTriggerInteraction.Ignore);bool found=false;float nearest=float.MaxValue;Vector3 normal=Vector3.up;
                for(int j=0;j<count;j++){var hit=woodGroundHits[j];if(hit.normal.y<.35f||hit.collider.GetComponentInParent<FireGhoul>()!=null||hit.collider.GetComponentInParent<FirstPersonMotor>()!=null||hit.collider.GetComponentInParent<WaterBreakableTree>()!=null||hit.distance>=nearest)continue;nearest=hit.distance;end=hit.point;normal=hit.normal;found=true;}
                if(!found)end-=Vector3.up*16;
                s.toRot[i]=Quaternion.FromToRotation(Vector3.right,direction)*Quaternion.Euler(Random.Range(-15,15),Random.Range(-30,30),0);
                float minimum=float.MaxValue;var bounds=mf.sharedMesh.bounds;for(int corner=0;corner<8;corner++){var v=bounds.center+Vector3.Scale(bounds.extents,new Vector3((corner&1)==0?-1:1,(corner&2)==0?-1:1,(corner&4)==0?-1:1));minimum=Mathf.Min(minimum,Vector3.Dot(normal,s.toRot[i]*Vector3.Scale(v,s.scale[i])));}
                s.to[i]=s.root.InverseTransformPoint(end+normal*(.025f-minimum));s.arcs[i]=fragmentArcHeight*Mathf.Lerp(.5f,1,strength)*(1+Mathf.Clamp(motion.normalized.y,-.5f,1));s.spins[i]=Random.onUnitSphere*Random.Range(140,310);
            }
            Count=0;foreach(var slot in slots)if(slot!=null&&slot.root.gameObject.activeSelf)Count++;
        }
        void Update(){Simulate(Time.deltaTime);}
        public void Simulate(float dt){
            if(slots==null)return;
            foreach(var s in slots){
                if(s==null||!s.root.gameObject.activeSelf)continue;
                if(s.remaining>0){s.remaining-=Mathf.Max(0,dt);if(s.remaining<=0){s.root.gameObject.SetActive(false);Count=Mathf.Max(0,Count-1);continue;}}
                if(s.flying){
                    s.age+=Mathf.Max(0,dt);float t=Mathf.Clamp01(s.age/s.duration);
                    for(int i=0;i<s.parts.Length;i++){
                        // A parabolic arc detaches real anatomy; supported endpoints were projected once at death.
                        float u=Mathf.Clamp01(t/(i==0?1:Mathf.Lerp(.72f,1,(i%4)/3f)));
                        s.parts[i].localPosition=Vector3.Lerp(s.from[i],s.to[i],u)+s.root.InverseTransformVector(Vector3.up)*(4*s.arcs[i]*u*(1-u));
                        s.parts[i].localRotation=Quaternion.Slerp(s.fromRot[i],s.toRot[i],u)*Quaternion.Euler(s.spins[i]*(4*u*(1-u)));
                    }
                    if(t>=1)Finish(s);
                }else if(s.hadSupport&&(s.support==null||!s.support.enabled||!s.support.gameObject.activeInHierarchy)){
                    s.hadSupport=false;if(Physics.Raycast(s.root.position+Vector3.up*.15f,Vector3.down,out var hit,100,~0,QueryTriggerInteraction.Ignore)){s.root.position=hit.point+hit.normal*.04f;s.support=hit.collider;s.hadSupport=true;}
                }
            }
        }
        void Finish(Slot s){
            for(int i=0;i<s.parts.Length;i++){s.parts[i].localPosition=s.to[i];s.parts[i].localRotation=s.toRot[i];}
            s.age=s.duration;s.flying=false;Bake(s);
            if(!s.rattled){s.rattled=true;sounds?.Play(WitheredSoundscape.Sound.Stone,s.root.position,.65f,s.pitch);sounds?.Play(WitheredSoundscape.Sound.Rattle,s.root.position,.55f,s.pitch);}
        }
        void Bake(Slot s){
            // Once per collapse: retain original material groups but reduce settled draw calls.
            var groups=new Dictionary<Material,List<CombineInstance>>();
            foreach(var part in s.parts)foreach(var r in part.GetComponentsInChildren<MeshRenderer>()){
                var mf=r.GetComponent<MeshFilter>();var mat=r.sharedMaterial;if(mf==null||mf.sharedMesh==null||mat==null)continue;
                if(!groups.TryGetValue(mat,out var list)){list=new List<CombineInstance>();groups.Add(mat,list);}
                list.Add(new CombineInstance{mesh=mf.sharedMesh,transform=s.root.worldToLocalMatrix*r.localToWorldMatrix});r.enabled=false;
            }
            int index=0;foreach(var group in groups){if(index>=s.baked.Count){var go=new GameObject("Settled static remains material group");go.transform.SetParent(s.root,false);go.AddComponent<MeshFilter>();var r=go.AddComponent<MeshRenderer>();r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;s.baked.Add(go.transform);s.ownedMeshes.Add(new Mesh{name="Bounded combined static Withered corpse"});}
                var target=s.baked[index];var mesh=s.ownedMeshes[index];mesh.Clear();mesh.CombineMeshes(group.Value.ToArray(),true,true);target.GetComponent<MeshFilter>().sharedMesh=mesh;target.GetComponent<MeshRenderer>().sharedMaterial=group.Key;target.gameObject.SetActive(true);index++;}
        }
        void OnDestroy(){if(slots==null)return;foreach(var s in slots)if(s!=null)foreach(var mesh in s.ownedMeshes)if(mesh!=null){if(Application.isPlaying)Destroy(mesh);else DestroyImmediate(mesh);}}
        public void Clear(){if(slots!=null)foreach(var s in slots)if(s!=null)s.root.gameObject.SetActive(false);Count=next=FragmentationCount=0;}
    }
}
