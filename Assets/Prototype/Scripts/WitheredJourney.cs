using System;
using UnityEngine;
namespace Aquarius.Prototype
{
    // Geographic scheduling over the existing actor pool. No kill gates, player barriers or new AI.
    public sealed class WitheredJourney : MonoBehaviour
    {
        public enum Activity { Combat, Escape, Ambient }
        [Serializable] public sealed class Region
        {
            public string name;
            public Activity activity;
            public Bounds triggerArea, pursuitArea;
            public Transform[] posts;
            [Min(0)] public int preplaced=2,largePreplaced;
            [Min(1)] public int initialCount=3,totalBudget=3,maximumAlive=3;
            [Min(.5f)] public float deployInterval=2,reinforcementInterval=6;
            public int[] cliffEntries;
            [Tooltip("Dedicated pooled actor; never reused by major encounters while dormant.")] public FireGhoul ambientActor;
        }
        public WitheredEncounter encounter;
        public Region[] regions;
        [Header("Isolated ambient survivors; no replacements within an attempt")]
        [Min(1)] public float ambientWakeDistance=18,ambientSleepDistance=24;
        [Min(.25f)] public float ambientCheckInterval=.5f;
        float ambientClock;
        public bool IsReservedActor(FireGhoul g){if(!enabled||regions==null)return false;foreach(var r in regions)if(r.activity==Activity.Ambient&&r.ambientActor==g)return true;return false;}
        public int CurrentRegion {get;private set;}=-1;
        public int StandingCount {get;private set;}
        public int TotalEmitted {get;private set;}
        public bool Started {get;private set;}
        sealed class State {public bool activated;public int emitted,nextPost;public float clock,activeAge;}
        State[] state;
        int[] owner;
        Vector3[] home;
        void Ensure(){
            int n=regions!=null?regions.Length:0,p=encounter!=null&&encounter.population!=null?encounter.population.Length:0;
            if(state==null||state.Length!=n){state=new State[n];for(int i=0;i<n;i++)state[i]=new State();}
            if(owner==null||owner.Length!=p){owner=new int[p];home=new Vector3[p];for(int i=0;i<p;i++)owner[i]=-1;}
        }
        public void ResetJourney(){Ensure();Started=false;ambientClock=0;CurrentRegion=-1;StandingCount=TotalEmitted=0;foreach(var s in state){s.activated=false;s.emitted=s.nextPost=0;s.clock=s.activeAge=0;}for(int i=0;i<owner.Length;i++)owner[i]=-1;}
        public int Emitted(int region){Ensure();return region>=0&&region<state.Length?state[region].emitted:0;}
        public int Alive(int region){Ensure();int n=0;for(int i=0;i<owner.Length;i++){var g=encounter.population[i];if(owner[i]==region&&g!=null&&g.gameObject.activeSelf&&!g.Defeated)n++;}return n;}
        int Slot(FireGhoul g){Ensure();for(int i=0;i<owner.Length;i++)if(encounter.population[i]==g)return i;return -1;}
        public bool IsEngaged(FireGhoul g){int i=Slot(g);return i<0||owner[i]<0||regions[owner[i]].pursuitArea.Contains(encounter.story.player.transform.position);}
        public Vector3 PursuitTarget(FireGhoul g,Vector3 playerTarget){int i=Slot(g);return i>=0&&owner[i]>=0&&!regions[owner[i]].pursuitArea.Contains(playerTarget)?home[i]:playerTarget;}
        bool HiddenFromPlayer(Vector3 feet){
            var view=encounter.story.bending.view;var point=feet+Vector3.up;
            if(Vector3.Distance(view.transform.position,point)>view.farClipPlane)return true;
            var vp=view.WorldToViewportPoint(point);if(vp.z<=0||vp.x<-.05f||vp.x>1.05f||vp.y<-.05f||vp.y>1.05f)return true;
            var start=view.transform.position+(point-view.transform.position).normalized*.5f;
            return Physics.Linecast(start,point,out var hit,~0,QueryTriggerInteraction.Ignore)&&hit.collider.GetComponentInParent<FireGhoul>()==null&&hit.collider.GetComponentInParent<FirstPersonMotor>()==null;
        }
        bool Spawn(int region,bool standing,int preferred=-1,bool reinforcement=false){
            var r=regions[region];var s=state[region];if(s.emitted>=r.totalBudget||Alive(region)>=r.maximumAlive||r.posts==null)return false;
            // Reinforcements may reuse the already authored, visible cliff-fall entrances.
            if(reinforcement&&r.cliffEntries!=null&&s.emitted%2==1)foreach(int k in r.cliffEntries){
                if(k<0||encounter.entryLandings==null||k>=encounter.entryLandings.Length)continue;
                var post=encounter.entryLandings[k];if(!r.pursuitArea.Contains(post.position))continue;
                var g=encounter.SpawnJourney(post,preferred,false,k);if(g!=null){Own(g,region,post.position);return true;}
            }
            for(int i=0;i<r.posts.Length;i++){
                int p=s.nextPost++%r.posts.Length;var post=r.posts[p];if(post==null||standing&&!HiddenFromPlayer(post.position))continue;
                var g=encounter.SpawnJourney(post,preferred,standing,-1,r.activity==Activity.Ambient?r.ambientActor:null);if(g!=null){Own(g,region,post.position);return true;}
            }
            return false;
        }
        void Own(FireGhoul g,int region,Vector3 feet){int slot=Slot(g);owner[slot]=region;home[slot]=feet;g.activationArea=regions[region].pursuitArea;state[region].emitted++;TotalEmitted++;}
        public void BeginJourney(){
            Ensure();if(Started)return;Started=true;
            // Future groups can already occupy their terrain. Visible posts use emergence instead.
            for(int i=0;i<regions.Length;i++)for(int n=0;n<(regions[i].activity==Activity.Ambient?0:regions[i].preplaced);n++){
                int preferred=n>=regions[i].preplaced-regions[i].largePreplaced?(int)FireGhoul.MeleeVariant.Large:(int)FireGhoul.MeleeVariant.Standard;
                if(Spawn(i,true,preferred))StandingCount++;
            }
            Simulate(0);
        }
        public void Simulate(float dt){
            Ensure();if(!Started)return;CurrentRegion=-1;var player=encounter.story.player.transform.position;
            ambientClock-=Mathf.Max(0,dt);bool checkAmbient=ambientClock<=0;if(checkAmbient){ambientClock=Mathf.Max(.25f,ambientCheckInterval);SleepDistantAmbient(player);}
            for(int i=0;i<regions.Length;i++){
                var r=regions[i];var s=state[i];bool here=r.triggerArea.Contains(player);if(here)CurrentRegion=i;
                if(r.activity==Activity.Ambient){if(checkAmbient)UpdateAmbient(i,player,here);continue;}
                if(here&&!s.activated){s.activated=true;s.clock=0;s.activeAge=0;}
                if(!s.activated)continue;s.activeAge+=Mathf.Max(0,dt);s.clock=Mathf.Max(0,s.clock-dt);
                if(!here||s.clock>0||s.emitted>=r.totalBudget)continue;
                bool initial=s.emitted<r.initialCount;
                if(initial&&s.activeAge>14&&r.activity==Activity.Combat)continue;
                if(!initial&&r.activity!=Activity.Escape)continue;
                bool spawned=Spawn(i,false,-1,!initial);s.clock=spawned?(s.emitted>=r.initialCount?r.reinforcementInterval:r.deployInterval):1;
            }
        }
        // Visibility-gated sleeping retains wounded survivors in place, rather than recycling them
        // into distant groups. No health reset, teleport, continuous query, or replacement spawn.
        void SleepDistantAmbient(Vector3 player){
            foreach(var r in regions){var g=r.ambientActor;if(r.activity!=Activity.Ambient||g==null||!g.gameObject.activeSelf)continue;
                if(g.Defeated){if(g.DefeatAge>=Mathf.Max(.9f,encounter.remains!=null?encounter.remains.collapseDuration:g.ashLifetime))g.gameObject.SetActive(false);continue;}
                float range=Mathf.Max(ambientWakeDistance+2,ambientSleepDistance);
                if(Vector3.Distance(player,g.transform.position)<=range||r.pursuitArea.Contains(player)||g.Arriving||g.IsFrozen||g.IsRecoveringFromFall||g.AttackAnticipating||Vector3.ProjectOnPlane(g.KnockbackVelocity,Vector3.up).sqrMagnitude>.25f)continue;
                if(HiddenFromPlayer(g.transform.position))g.gameObject.SetActive(false);
            }
        }
        static bool WakeClear(FireGhoul g){
            var body=g.GetComponent<CharacterController>();var centre=g.transform.position+body.center;
            float half=Mathf.Max(0,body.height*.5f-body.radius);
            return !Physics.CheckCapsule(centre-Vector3.up*half+Vector3.up*.08f,centre+Vector3.up*half+Vector3.up*.08f,body.radius,~0,QueryTriggerInteraction.Ignore);
        }
        void UpdateAmbient(int i,Vector3 player,bool here){
            var r=regions[i];var s=state[i];var g=r.ambientActor;if(g==null||!here||g.gameObject.activeSelf||encounter.ActiveCount>=encounter.maximumActive)return;
            if(s.emitted>0){
                if(!g.Defeated&&Vector3.Distance(player,g.transform.position)<=ambientWakeDistance&&HiddenFromPlayer(g.transform.position)&&WakeClear(g))g.gameObject.SetActive(true);
                return;
            }
            // One finite first arrival. Visible posts use the existing soil emergence.
            if(r.posts==null)return;
            foreach(var p in r.posts){if(p==null||Vector3.Distance(player,p.position)>ambientWakeDistance)continue;
                var actor=encounter.SpawnJourney(p,(int)FireGhoul.MeleeVariant.Standard,HiddenFromPlayer(p.position),-1,g);
                if(actor!=null){Own(actor,i,p.position);break;}
            }
        }
        void OnDrawGizmosSelected(){if(regions==null)return;foreach(var r in regions){Gizmos.color=r.activity==Activity.Escape?new Color(1,.35f,.2f,.7f):new Color(1,.75f,.2f,.7f);Gizmos.DrawWireCube(r.triggerArea.center,r.triggerArea.size);Gizmos.color=new Color(.3f,.6f,1,.4f);Gizmos.DrawWireCube(r.pursuitArea.center,r.pursuitArea.size);}}
    }
}
