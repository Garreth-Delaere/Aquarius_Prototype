using UnityEngine;
using UnityEngine.Rendering;
namespace Aquarius.Prototype
{
    // Decorative only: one bounded particle system and one reusable front marker, no water units/collision.
    [DefaultExecutionOrder(300)]
    public sealed class GuidedConstructionFeedback : MonoBehaviour
    {
        public StreamManipulator bending;
        public Material waterMaterial, iceMaterial;
        public Mesh moteMesh;
        [Range(8,48)] public int maximumMotes=24;
        [Range(8,60)] public float motesPerSecond=32;
        [Range(.2f,.8f)] public float flowLifetime=.45f;
        [Range(.03f,.2f)] public float moteSize=.065f;
        [Range(.1f,.5f)] public float frontLinger=.28f;
        ParticleSystem flow;ParticleSystem.Particle[] particles;
        Mesh ownedMesh;Transform front;int version=-1;float linger,credit,clock;
        public int LiveMotes=>flow!=null?flow.particleCount:0;
        public bool FrontVisible=>front!=null&&front.gameObject.activeSelf;
        void Start(){Initialize();}
        public void Initialize()
        {
            if(flow!=null||bending==null)return;
            var mesh=moteMesh;
            if(mesh==null){ownedMesh=WaterDropletRenderer.CreateDroplet(0);mesh=ownedMesh;}
            var obj=new GameObject("Guided water flow - decorative only");obj.transform.SetParent(transform,false);
            flow=obj.AddComponent<ParticleSystem>();flow.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=flow.main;main.loop=false;main.playOnAwake=false;main.maxParticles=maximumMotes;
            main.simulationSpace=ParticleSystemSimulationSpace.World;main.startLifetime=flowLifetime;main.startSpeed=0;
            var emission=flow.emission;emission.enabled=false;var shape=flow.shape;shape.enabled=false;
            var renderer=flow.GetComponent<ParticleSystemRenderer>();renderer.renderMode=ParticleSystemRenderMode.Mesh;
            renderer.mesh=mesh;renderer.sharedMaterial=waterMaterial;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            var marker=new GameObject("Gathering water - active ice front");front=marker.transform;front.SetParent(transform,false);
            marker.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=marker.AddComponent<MeshRenderer>();r.sharedMaterial=iceMaterial;r.shadowCastingMode=ShadowCastingMode.Off;
            var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",new Color(.3f,1,1,1));block.SetColor("_Color",new Color(.3f,1,1,1));r.SetPropertyBlock(block);
            marker.SetActive(false);particles=new ParticleSystem.Particle[maximumMotes];
        }
        void LateUpdate(){Advance(Time.deltaTime);}
        public void Advance(float dt)
        {
            Initialize();if(flow==null||dt<=0)return;clock+=dt;
            if(version!=bending.GuidedCommitVersion){version=bending.GuidedCommitVersion;linger=frontLinger;}
            linger=Mathf.Max(0,linger-dt);
            bool active=isActiveAndEnabled&&bending.IsGuidedInputHeld&&bending.GuidedFrontAvailable&&linger>0&&!bending.ExternalInputBlocked;
            front.gameObject.SetActive(active);
            if(active)
            {
                Vector3 target=bending.GuidedFront+Vector3.up*.15f;
                front.position=target;front.localScale=new Vector3(.8f,.06f,.32f)*(1+Mathf.Sin(clock*18)*.06f);
                front.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(bending.view.transform.forward,Vector3.up));
                if(!flow.isPlaying)flow.Play();credit+=dt*motesPerSecond;
                while(credit>=1)
                {
                    credit--;Vector3 origin=bending.view.transform.position+bending.view.transform.forward-bending.view.transform.up*.25f+bending.view.transform.right*.32f;
                    var emit=new ParticleSystem.EmitParams{position=origin,velocity=Vector3.zero,startLifetime=flowLifetime,startSize=moteSize,startColor=new Color(.2f,.85f,1,1)};
                    flow.Emit(emit,1);
                }
            }
            else credit=0;
            int count=flow.GetParticles(particles);
            for(int i=0;i<count;i++)
            {
                // Continue the last flow naturally on release, then expire; never create gameplay droplets.
                Vector3 delta=bending.GuidedFront+Vector3.up*.1f-particles[i].position;
                particles[i].velocity=delta*9+Vector3.up*Mathf.Sin(clock*8+i)*.3f;
                float age=1-particles[i].remainingLifetime/Mathf.Max(.01f,particles[i].startLifetime);
                particles[i].startColor=Color.Lerp(new Color(.15f,.7f,1,1),new Color(.75f,1,1,.2f),age);
                particles[i].startSize=moteSize*Mathf.Lerp(1,.35f,age);
            }
            flow.SetParticles(particles,count);
        }
        void OnDestroy(){if(ownedMesh!=null)Destroy(ownedMesh);}
        void OnDisable(){if(flow!=null)flow.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);if(front!=null)front.gameObject.SetActive(false);linger=credit=0;}
    }
}
