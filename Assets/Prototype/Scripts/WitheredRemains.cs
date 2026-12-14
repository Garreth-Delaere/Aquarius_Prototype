using UnityEngine;
using System.Collections.Generic;
namespace Aquarius.Prototype
{
    // Independent bounded corpse slots allow the live enemy pool to recycle. No ragdolls/colliders.
    public sealed class WitheredRemains : MonoBehaviour
    {
        [Range(4,48)] public int maximumCorpses=24;
        [Min(.15f)] public float collapseDuration=.65f;
        public WitheredSoundscape sounds;
        public Mesh splinterMesh;
        public int Count {get;private set;}
        public int SettledCount {get{int n=0;if(slots!=null)foreach(var s in slots)if(s!=null&&s.root.gameObject.activeSelf&&s.age>=collapseDuration)n++;return n;}}
        sealed class Slot {public Transform root;public Transform[] parts;public Vector3[] from,to,scale;public Quaternion[] fromRot,toRot;public float age,pitch;public bool rattled,hadSupport;public Collider support;public readonly List<Transform> baked=new List<Transform>();public readonly List<Mesh> ownedMeshes=new List<Mesh>();}
        Slot[] slots;int next;
        public void Add(FireGhoul source)
        {
            if(source.appearance==null)return;if(slots==null)slots=new Slot[Mathf.Clamp(maximumCorpses,4,48)];int index=next++%slots.Length;var s=slots[index];
            var a=source.appearance;var originals=new[]{a.torso,a.leftArm,a.rightArm,a.leftLeg,a.rightLeg};
            if(s==null){s=new Slot();s.root=new GameObject("Pooled recognizable Withered remains "+index).transform;s.root.SetParent(transform,false);s.parts=new Transform[9];s.from=new Vector3[9];s.to=new Vector3[9];s.scale=new Vector3[9];s.fromRot=new Quaternion[9];s.toRot=new Quaternion[9];for(int i=0;i<9;i++){var part=new GameObject(i<5?"Collapsed torso/limb "+i:"Scattered dry splinter").transform;part.SetParent(s.root,false);part.gameObject.AddComponent<MeshFilter>();part.gameObject.AddComponent<MeshRenderer>();s.parts[i]=part;}slots[index]=s;}
            var at=source.transform.position;Vector3 normal=Vector3.up;s.support=null;if(Physics.Raycast(at+Vector3.up*.5f,Vector3.down,out var hit,12,~0,QueryTriggerInteraction.Ignore)){at=hit.point;normal=hit.normal;s.support=hit.collider;}s.hadSupport=s.support!=null;
            s.root.SetPositionAndRotation(at+normal*.04f,Quaternion.FromToRotation(Vector3.up,normal)*Quaternion.Euler(0,Random.Range(0,360),0));s.root.gameObject.SetActive(true);foreach(var baked in s.baked)baked.gameObject.SetActive(false);s.age=0;s.pitch=source.appearance.soundPitch;s.rattled=false;
            var locations=new[]{new Vector3(0,0,.35f),new Vector3(-.5f,0,.2f),new Vector3(.5f,0,.2f),new Vector3(-.2f,0,-.55f),new Vector3(.2f,0,-.55f)};
            for(int i=0;i<9;i++){var p=s.parts[i];var mf=p.GetComponent<MeshFilter>();var r=p.GetComponent<MeshRenderer>();r.enabled=true;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=true;
                if(i<5){var original=originals[i];mf.sharedMesh=original.GetComponent<MeshFilter>().sharedMesh;r.sharedMaterials=original.GetComponent<MeshRenderer>().sharedMaterials;s.scale[i]=original.lossyScale;p.SetPositionAndRotation(original.position,original.rotation);s.to[i]=locations[i]*source.remainsSpread+new Vector3(Random.Range(-.08f,.08f),0,Random.Range(-.1f,.1f));s.toRot[i]=Quaternion.Euler(Random.Range(78,100),i==1?-27:i==2?30:Random.Range(-12,12),Random.Range(-8,8));
                    if(i==0){var hollow=original.GetComponentsInChildren<MeshFilter>(true);foreach(var face in hollow){if(face.transform.parent!=original||!face.name.Contains("Hollow"))continue;var child=p.Find(face.name);if(child==null){child=new GameObject(face.name).transform;child.SetParent(p,false);child.gameObject.AddComponent<MeshFilter>();child.gameObject.AddComponent<MeshRenderer>();}child.localPosition=face.transform.localPosition;child.localRotation=face.transform.localRotation;child.localScale=face.transform.localScale;child.GetComponent<MeshFilter>().sharedMesh=face.sharedMesh;child.GetComponent<MeshRenderer>().sharedMaterials=face.GetComponent<MeshRenderer>().sharedMaterials;child.GetComponent<MeshRenderer>().enabled=true;}}
                }else{mf.sharedMesh=splinterMesh!=null?splinterMesh:originals[1].GetComponent<MeshFilter>().sharedMesh;r.sharedMaterial=originals[0].GetComponent<MeshRenderer>().sharedMaterial;s.scale[i]=new Vector3(.045f,Random.Range(.16f,.32f),.045f);p.SetPositionAndRotation(source.transform.position+Vector3.up*.8f,source.transform.rotation);s.to[i]=new Vector3(Random.Range(-1,1),.04f,Random.Range(-1,1));s.toRot[i]=Quaternion.Euler(90,Random.Range(0,360),Random.Range(0,40));}
                p.localScale=s.scale[i];s.from[i]=p.localPosition;s.fromRot[i]=p.localRotation;var bounds=mf.sharedMesh.bounds;float minimum=float.MaxValue;for(int corner=0;corner<8;corner++){var v=bounds.center+Vector3.Scale(bounds.extents,new Vector3((corner&1)==0?-1:1,(corner&2)==0?-1:1,(corner&4)==0?-1:1));minimum=Mathf.Min(minimum,(s.toRot[i]*Vector3.Scale(v,s.scale[i])).y);}s.to[i]=new Vector3(s.to[i].x,.025f-minimum,s.to[i].z);
            }
            Count=Mathf.Min(slots.Length,Count+1);sounds?.Debris(at,.8f);
        }
        void Update(){Simulate(Time.deltaTime);}
        public void Simulate(float dt){if(slots==null)return;foreach(var s in slots){if(s==null||!s.root.gameObject.activeSelf)continue;if(s.age<collapseDuration){s.age+=Mathf.Max(0,dt);float t=Mathf.Clamp01(s.age/collapseDuration),fall=t*t;for(int i=0;i<s.parts.Length;i++){s.parts[i].localPosition=Vector3.Lerp(s.from[i],s.to[i],fall)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*.025f);s.parts[i].localRotation=Quaternion.Slerp(s.fromRot[i],s.toRot[i],fall);}
                    if(t>=1&&!s.rattled){Bake(s);s.rattled=true;sounds?.Play(WitheredSoundscape.Sound.Stone,s.root.position,.65f,s.pitch);sounds?.Play(WitheredSoundscape.Sound.Rattle,s.root.position,.55f,s.pitch);}}
                else if(s.hadSupport&&(s.support==null||!s.support.enabled||!s.support.gameObject.activeInHierarchy)){s.hadSupport=false;if(Physics.Raycast(s.root.position+Vector3.up*.15f,Vector3.down,out var hit,100,~0,QueryTriggerInteraction.Ignore)){s.root.position=hit.point+hit.normal*.04f;s.support=hit.collider;s.hadSupport=true;}}
            }}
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
        public void Clear(){if(slots!=null)foreach(var s in slots)if(s!=null)s.root.gameObject.SetActive(false);Count=next=0;}
    }
}
