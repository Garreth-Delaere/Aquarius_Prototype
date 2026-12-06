using UnityEngine;
namespace Aquarius.Prototype
{
    // Heavy, inertial rock on an authored collision-safe track. Kinematic, not a free rolling prop.
    [RequireComponent(typeof(Rigidbody),typeof(BoxCollider))]
    public sealed class ShoveableRock : MonoBehaviour
    {
        public CavernRescueOnboarding story;
        public WitheredSoundscape sounds;
        public Vector3[] track;
        [Min(1)] public float mass=85;
        [Min(1)] public float shoveImpulse=60;
        [Min(.1f)] public float drag=1.4f,maximumSpeed=4.5f;
        [Min(.1f)] public float clearDistance=3.3f;
        public float Travel {get;private set;}
        public bool Cleared=>Travel>=clearDistance;
        public bool CanIntroduce=>isActiveAndEnabled&&!Cleared&&story!=null&&!story.ControlsLocked&&!story.FullTutorialSkipped&&Vector3.Distance(story.player.transform.position,transform.position)<5;
        Rigidbody body;float velocity,length,scrapeClock;int reset=-1;bool moving;
        void Awake(){Initialize();}
        void Initialize(){if(body!=null)return;body=GetComponent<Rigidbody>();body.isKinematic=true;body.useGravity=false;body.mass=mass;body.interpolation=RigidbodyInterpolation.Interpolate;length=0;if(track!=null)for(int i=1;i<track.Length;i++)length+=Vector3.Distance(track[i-1],track[i]);if(story!=null)reset=story.player.ResetVersion;}
        public void ReceiveShove(float strength){Initialize();if(track==null||track.Length<2||Travel>=length)return;velocity=Mathf.Min(maximumSpeed,velocity+strength*shoveImpulse/Mathf.Max(1,mass));sounds?.Play(WitheredSoundscape.Sound.Stone,transform.position,.65f);sounds?.Debris(transform.position-Vector3.up,.5f,true);}
        void FixedUpdate(){Simulate(Time.fixedDeltaTime);}
        public void Simulate(float dt){Initialize();if(story==null||track==null||track.Length<2)return;
            if(reset!=story.player.ResetVersion){reset=story.player.ResetVersion;Travel=velocity=0;moving=false;body.position=track[0];}
            if(story.FullTutorialSkipped){Travel=length;velocity=0;body.position=track[track.Length-1];return;}
            if(velocity<=0)return;Travel=Mathf.Min(length,Travel+velocity*Mathf.Max(0,dt));velocity=Mathf.MoveTowards(velocity,0,drag*dt);if(Travel>=length)velocity=0;
            var target=At(Travel);if(Application.isPlaying)body.MovePosition(target);else body.position=target;
            scrapeClock-=dt;if(scrapeClock<=0){scrapeClock=.32f;sounds?.Play(WitheredSoundscape.Sound.Scrape,target,.35f);sounds?.Debris(target-Vector3.up,.2f,true);}
            if(moving&&velocity<=0)sounds?.Play(WitheredSoundscape.Sound.Stone,target,.5f);moving=velocity>0;
        }
        public Vector3 At(float distance){if(track==null||track.Length==0)return transform.position;for(int i=1;i<track.Length;i++){float d=Vector3.Distance(track[i-1],track[i]);if(distance<=d)return Vector3.Lerp(track[i-1],track[i],d<.001f?1:distance/d);distance-=d;}return track[track.Length-1];}
    }
}
