using UnityEngine;

namespace Aquarius.Prototype
{
    // Fixed pool, authored arrival arcs, and a bounded live population. No wave timer UI or kill gate.
    public sealed class WitheredEncounter : MonoBehaviour
    {
        public SpiritFountainChapter fountain;
        public WitheredJourney journey;
        public void CompleteAtFountain(){FountainReached=true;Running=false;Stage=EncounterStage.Complete;}
        public CavernRescueOnboarding story;
        public CombatSurvival survival;
        public FireGhoul[] population;
        [Tooltip("Retain the small variant in the pool for experimentation; exclude it from encounters when disabled.")]
        public bool allowSmallWithered = false;
        public bool allowLargeWithered = false;
        public Transform[] entryStarts,entryCrests,entryLandings;
        [Tooltip("Prefer authored cliff entrances ahead towards the fountain, independent of camera facing.")]
        public bool preferForwardArrivals;
        [Range(1,32)] public int maximumActive=24;
        [Range(.2f,1)] public float offscreenSpeedMultiplier=.6f;
        [Min(.1f)] public float pursuitSpeedResponsiveness=3;
        [Min(2)] public float closeThreatDistance=3.5f;
        public WitheredSoundscape soundscape;
        public WitheredRemains remains;
        public ValleyAtmosphere atmosphere;
        public Transform[] emergencePoints;
        [Min(.5f)] public float duskDuration=12,retryDuskDuration=2,emergenceDuration=2.8f,emergenceGrace=1.2f;
        [Header("Progression-aware nightfall")]
        [Min(.1f)] public float lakeDepartureDelay=.3f;
        [Min(1)] public float progressionDistanceForNight=18;
        [Min(.5f)] public float progressionHeightForNight=5;
        [Range(.05f,1)] public float maximumDuskProgressPerSecond=.4f;
        [Min(.5f)] public float firstWarningDuration=2,secondWarningDuration=2.6f,combatAdviceDuration=4;
        [Min(.1f)] public float warningPreviewBeforeEmergence=.35f;
        public const string FirstWarning="Oh no... I was afraid this was going to happen...";
        public const string DarknessWarning="It's getting dark. The Withers will come out again.";
        public const string WaterAdvice="Strike with moving water. Faster sweeps hit harder; reverse for another strike.\nFreeze them in place when you need breathing room!";
        public string CombatWaterAdvice=>story!=null&&story.bending.TargetControlActive?"Hold RMB to guide water. Build momentum, then press LMB to strike an orange Withered.\nPress F to freeze them when you need breathing room!":WaterAdvice;
        public bool DarknessWarningIssued {get;private set;}
        public float NightProgress {get;private set;}
        public float ProgressionPressure {get;private set;}
        Vector3 departurePosition;
        float outsideLakeClock,remarkClock,secondWarningAge;
        public enum EncounterStage { AwaitingLake,Peaceful,Dusk,Emergence,Pursuit,Complete }
        public EncounterStage Stage {get;private set;}
        public bool SeenIntroduction {get;private set;}
        public bool NightWarningIssued {get;private set;}
        public bool CombatAdviceIssued {get;private set;}
        float phaseClock;bool retry;
        [Min(0)] public float initialDelay=2.5f;
        [Min(1)] public float minimumInterval=6,maximumInterval=9;
        [Range(1,2)] public int arrivalsPerBatch=1;
        [Min(.5f)] public float entryDuration=2.4f;
        [Min(3)] public float minimumPlayerDistance=10;
        [Tooltip("Zero preserves legacy unbounded arrivals. Expanded terrain uses nearby authored entrances only.")]
        [Min(0)] public float maximumArrivalDistance=0;
        [HideInInspector] public float stuckRetirementTime=18; // Legacy serialization; no longer silently retires live actors.
        public Bounds playableArea=new Bounds(new Vector3(0,32,0),new Vector3(136,80,136));
        public Bounds lakeArrivalArea=new Bounds(new Vector3(0,2,-30),new Vector3(75,12,35));
        public bool Running {get;private set;}
        public bool HasBegun {get;private set;}
        public bool FountainReached {get;private set;}
        public int ArrivalCount {get;private set;}
        public int ActiveCount {get{int n=0;if(population!=null)foreach(var g in population)if(g!=null&&g.gameObject.activeSelf&&!g.Defeated)n++;return n;}}
        float clock;int nextEntry,nextEnemy,reset;bool initialized;
        void Awake(){Initialize();}
        public void Initialize(){if(initialized)return;reset=story.player.ResetVersion;initialized=true;ResetEncounter();}
        public void ResetEncounter(bool retryAttempt=false)
        {
            journey?.ResetJourney();
            NightWarningIssued=DarknessWarningIssued=CombatAdviceIssued=false;
            NightProgress=ProgressionPressure=outsideLakeClock=remarkClock=secondWarningAge=0;
            retry=retryAttempt;
            SeenIntroduction=retryAttempt&&SeenIntroduction;
            bool practice=story!=null&&story.combatPractice;
            Stage=practice?EncounterStage.Pursuit:EncounterStage.AwaitingLake;
            phaseClock=0;
            if(!retryAttempt||practice)remains?.Clear();
            soundscape?.ResetSounds();atmosphere?.Apply(0);GetComponent<WaterGameFeel>()?.ResetFeedback();
            // The practice session owns its pool across both player and survival resets.
            if(!practice&&population!=null)foreach(var g in population)if(g!=null)g.gameObject.SetActive(false);
            Running=HasBegun=practice;
            FountainReached=false;
            clock=initialDelay;nextEntry=nextEnemy=ArrivalCount=0;
        }
        public void SuspendForFainting(){Running=false;}
        void Update(){Simulate(Time.deltaTime);}
        public void Simulate(float dt)
        {
            Initialize();if(reset!=story.player.ResetVersion){reset=story.player.ResetVersion;ResetEncounter();}
            if(survival.IsDead){Running=false;return;}
            if(story.combatPractice){Running=true;return;}
            if(!story.PowersShared||story.ControlsLocked)return;
            if(!HasBegun&&lakeArrivalArea.Contains(story.player.transform.position)&&story.player.transform.position.y<5&&
               (story.player.HasGroundProbe||story.player.GetComponent<CharacterController>().isGrounded))Begin();
            if(!HasBegun)return;
            if(Stage==EncounterStage.Peaceful)
            {
                bool outside=atmosphere!=null&&!atmosphere.Contains(story.player.transform.position,atmosphere.departureMargin);
                if(!outside){outsideLakeClock=0;departurePosition=story.player.transform.position;return;}
                if(outsideLakeClock<=0)departurePosition=story.player.transform.position;
                outsideLakeClock+=Mathf.Max(0,dt);
                if(outsideLakeClock>=lakeDepartureDelay){Stage=EncounterStage.Dusk;phaseClock=0;SeenIntroduction=true;}
                return;
            }
            if(Stage==EncounterStage.Dusk)
            {
                phaseClock+=Mathf.Max(0,dt);
                var delta=story.player.transform.position-departurePosition;
                ProgressionPressure=Mathf.Clamp01(Mathf.Max(Vector3.ProjectOnPlane(delta,Vector3.up).magnitude/Mathf.Max(1,progressionDistanceForNight),Mathf.Max(0,delta.y)/Mathf.Max(.5f,progressionHeightForNight)));
                float target=Mathf.Clamp01(Mathf.Max(phaseClock/Mathf.Max(.1f,retry?retryDuskDuration:duskDuration),ProgressionPressure));
                NightProgress=Mathf.MoveTowards(NightProgress,Mathf.Max(NightProgress,target),Mathf.Max(.01f,maximumDuskProgressPerSecond)*Mathf.Max(0,dt));
                atmosphere?.Apply(NightProgress);AdvanceNightRemarks(dt);
                bool warned=retry||(NightWarningIssued&&DarknessWarningIssued&&secondWarningAge>=warningPreviewBeforeEmergence);
                if(NightProgress>=.9999f&&warned){Stage=EncounterStage.Emergence;phaseClock=0;StartEmergence();}
                return;
            }
            AdvanceNightRemarks(dt);
            if(Stage==EncounterStage.Emergence){phaseClock+=dt;if(phaseClock>=emergenceDuration+(retry?.5f:emergenceGrace)){Stage=EncounterStage.Pursuit;Running=true;clock=initialDelay;}return;}
            if(!Running)return;
            if(fountain==null&&story.fountainGoal!=null&&Vector3.Distance(story.player.transform.position,story.fountainGoal.position)<3){CompleteAtFountain();return;}
            if(journey!=null&&journey.isActiveAndEnabled){journey.Simulate(dt);return;}
            clock-=dt;if(clock>0||ActiveCount>=maximumActive)return;
            int spawned=0;for(int i=0;i<arrivalsPerBatch&&ActiveCount<maximumActive;i++)if(TryArrival())spawned++;
            clock=spawned>0?Random.Range(minimumInterval,Mathf.Max(minimumInterval,maximumInterval)):1;
        }
        public void Begin(){if(HasBegun)return;HasBegun=true;Running=false;Stage=EncounterStage.Peaceful;phaseClock=0;clock=initialDelay;}
        void AdvanceNightRemarks(float dt)
        {
            if(retry)return;
            if(DarknessWarningIssued)secondWarningAge+=Mathf.Max(0,dt);
            remarkClock=Mathf.Max(0,remarkClock-Mathf.Max(0,dt));
            if(remarkClock>0||!story.CanShowEncounterRemark)return;
            if(!NightWarningIssued&&NightProgress>=.025f)
            {if(story.TryShowEncounterRemark(FirstWarning,firstWarningDuration)){NightWarningIssued=true;remarkClock=firstWarningDuration;}return;}
            if(NightWarningIssued&&!DarknessWarningIssued)
            {if(story.TryShowEncounterRemark(DarknessWarning,secondWarningDuration)){DarknessWarningIssued=true;remarkClock=secondWarningDuration;}return;}
            if(DarknessWarningIssued&&!CombatAdviceIssued)
            {if(story.TryShowEncounterRemark(CombatWaterAdvice,combatAdviceDuration)){CombatAdviceIssued=true;remarkClock=combatAdviceDuration;}}
        }
        void StartEmergence()
        {
            if(journey!=null&&journey.isActiveAndEnabled){journey.BeginJourney();return;}
            if(emergencePoints==null)return;int n=0;
            // Prefer authored points ahead of the player along the fountain route, never beside them.
            foreach(var point in emergencePoints){float d=Vector3.Distance(story.player.transform.position,point.position);if(d<5||d>38)continue;var to=Vector3.ProjectOnPlane(point.position-story.player.transform.position,Vector3.up);if(Vector3.Dot(to.normalized,Vector3.ProjectOnPlane(story.bending.view.transform.forward,Vector3.up).normalized)<-.35f)continue;
                if(n>=3||ActiveCount>=maximumActive)break;var free=NextAvailableEnemy();if(free==null)break;free.gameObject.SetActive(true);free.BeginEmergence(point.position,emergenceDuration);n++;}
            if(n==0){foreach(var point in emergencePoints){if(Vector3.Distance(story.player.transform.position,point.position)<5)continue;var g=NextAvailableEnemy();if(g!=null){g.gameObject.SetActive(true);g.BeginEmergence(point.position,emergenceDuration);}break;}}
        }
        // Rotate pool slots so frequently defeated small enemies cannot starve the heavy variant.
        FireGhoul NextAvailableEnemy()
        {
            if(population==null||population.Length==0)return null;
            for(int i=0;i<population.Length;i++)
            {
                int index=(nextEnemy+i)%population.Length;
                var g=population[index];
                if(g==null||journey!=null&&journey.IsReservedActor(g))continue;
                if(!allowSmallWithered&&g.meleeVariant==FireGhoul.MeleeVariant.Small)continue;
                if(!allowLargeWithered&&g.meleeVariant==FireGhoul.MeleeVariant.Large)continue;
                if(!g.gameObject.activeSelf||(g.Defeated&&g.DefeatAge>=Mathf.Max(.9f,remains!=null?remains.collapseDuration:g.ashLifetime)))
                {nextEnemy=(index+1)%population.Length;return g;}
            }
            return null;
        }
        static bool LandingOccupied(FireGhoul enemy,Vector3 feet)
        {
            var capsule=enemy.GetComponent<CharacterController>();
            var centre=feet+capsule.center;
            float half=Mathf.Max(0,capsule.height*.5f-capsule.radius);
            return Physics.CheckCapsule(centre-Vector3.up*half+Vector3.up*.08f,
                centre+Vector3.up*half+Vector3.up*.08f,capsule.radius,~0,QueryTriggerInteraction.Ignore);
        }
        public FireGhoul SpawnJourney(Transform post,int preferredVariant,bool standing,int cliffEntry=-1,FireGhoul reservedActor=null){
            if(post==null||ActiveCount>=maximumActive||population==null)return null;
            if(preferredVariant==(int)FireGhoul.MeleeVariant.Large&&!allowLargeWithered||preferredVariant==(int)FireGhoul.MeleeVariant.Small&&!allowSmallWithered)preferredVariant=(int)FireGhoul.MeleeVariant.Standard;
            FireGhoul free=reservedActor;
            if(free!=null&&(free.gameObject.activeSelf||free.meleeVariant!=FireGhoul.MeleeVariant.Standard))return null;
            if(free==null&&preferredVariant>=0)foreach(var g in population)if(g!=null&&(journey==null||!journey.IsReservedActor(g))&&(int)g.meleeVariant==preferredVariant&&(!g.gameObject.activeSelf||(g.Defeated&&g.DefeatAge>=Mathf.Max(.9f,remains!=null?remains.collapseDuration:g.ashLifetime)))){free=g;break;}
            if(free==null)free=NextAvailableEnemy();if(free==null)return null;
            Vector3 end=post.position;
            if(Vector3.Distance(story.player.transform.position,end)<minimumPlayerDistance||atmosphere!=null&&atmosphere.Contains(end)||fountain!=null&&fountain.Contains(end))return null;
            if(!Physics.Raycast(end+Vector3.up*2,Vector3.down,out var h,4,~0,QueryTriggerInteraction.Ignore)||h.normal.y<.6f||Mathf.Abs(h.point.y-end.y)>1||h.collider.GetComponentInParent<FireGhoul>()!=null)return null;
            end=h.point+Vector3.up*.03f;if(LandingOccupied(free,end))return null;
            free.gameObject.SetActive(true);
            if(standing)free.PlaceWaiting(end,post.rotation);
            else if(cliffEntry>=0&&entryStarts!=null&&cliffEntry<entryStarts.Length&&cliffEntry<entryCrests.Length)free.BeginArrival(entryStarts[cliffEntry].position,entryCrests[cliffEntry].position,end,entryDuration);
            else free.BeginEmergence(end,emergenceDuration);
            ArrivalCount++;return free;
        }
        public bool TryArrival()
        {
            if(ActiveCount>=maximumActive||population==null||entryLandings==null||entryLandings.Length==0)return false;
            var free=NextAvailableEnemy();
            if(free==null)return false;
            if(preferForwardArrivals&&story.fountainGoal!=null)
            {
                var forward=Vector3.ProjectOnPlane(story.fountainGoal.position-story.player.transform.position,Vector3.up).normalized;
                int preferred=nextEntry%entryLandings.Length;float best=float.MaxValue;
                for(int i=0;i<entryLandings.Length;i++)
                {
                    int k=(nextEntry+i)%entryLandings.Length;var delta=entryLandings[k].position-story.player.transform.position;float distance=delta.magnitude;
                    if(distance<minimumPlayerDistance||(maximumArrivalDistance>0&&distance>maximumArrivalDistance))continue;
                    float alignment=Vector3.Dot(Vector3.ProjectOnPlane(delta,Vector3.up).normalized,forward);
                    float score=distance+(alignment<-.15f?32:0)-alignment*10;
                    if(score<best){best=score;preferred=k;}
                }
                nextEntry=preferred;
            }
            for(int i=0;i<entryLandings.Length;i++){
                int k=nextEntry++%entryLandings.Length;var authored=entryLandings[k].position;
                // A few bounded alternatives prevent a stationary enemy from monopolising an entrance.
                for(int candidate=0;candidate<9;candidate++){
                    var offset=candidate==0?Vector3.zero:Quaternion.Euler(0,(candidate-1)*45,0)*Vector3.forward*1.65f;
                    var end=authored+offset;
                    if(!Physics.Raycast(end+Vector3.up*3,Vector3.down,out var ground,7,~0,QueryTriggerInteraction.Ignore)||ground.normal.y<.6f||Mathf.Abs(ground.point.y-authored.y)>1.9f||ground.collider.GetComponentInParent<FireGhoul>()!=null)continue;
                    end=ground.point;float playerDistance=Vector3.Distance(story.player.transform.position,end);if(playerDistance<minimumPlayerDistance||(maximumArrivalDistance>0&&playerDistance>maximumArrivalDistance)||(atmosphere!=null&&atmosphere.Contains(end))||LandingOccupied(free,end))continue;
                    free.gameObject.SetActive(true);free.BeginArrival(entryStarts[k].position+offset,entryCrests[k].position+offset,end,entryDuration);ArrivalCount++;return true;
                }
            }
            return false;
        }
    }
}

