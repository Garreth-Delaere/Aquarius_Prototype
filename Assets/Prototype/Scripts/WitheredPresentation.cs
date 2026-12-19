using UnityEngine;

namespace Aquarius.Prototype
{
    // Five inexpensive articulated mesh pieces; no Animator, per-frame mesh rebuilding or added lights.
    public sealed class WitheredPresentation : MonoBehaviour
    {
        public FireGhoul enemy;
        public Transform torso,leftArm,rightArm,leftLeg,rightLeg;
        public Transform healthBar,healthFill,damageTrail;
        [Header("Compact health feedback")]
        [Min(2)] public float healthBarRange=14;
        [Min(.05f)] public float trailDelay=.32f,trailDrain=1.5f,healthResponsiveness=22;
        public float DisplayedHealth {get;private set;}
        public float TrailingHealth {get;private set;}
        float lastHealth=-1,damageFlash,trailWait,deadBarAge;
        Renderer fillRenderer;MaterialPropertyBlock healthBlock;
        public void ResetPresentation(){lastHealth=-1;deadBarAge=damageFlash=trailWait=0;age=stridePhase=0;stepPositionReady=false;steppedDistance=0;filteredRecoil=previousRecoil=Vector3.zero;recoilLean=Vector2.zero;secondaryAge=10;secondaryStrength=0;GroundImpactCount=0;}
        [Header("Visible inertia — does not change knockback physics")]
        [Range(.04f,.4f)] public float recoilFollowTime=.11f;
        [Range(0,8)] public float secondaryMotionDegrees=2;
        [Range(.08f,.6f)] public float secondarySettleTime=.22f;
        [Range(-12,12)] public float torsoCantDegrees;
        [Range(0,1)] public float bodyPulseScale=.2f;
        public int GroundImpactCount {get;private set;}
        public Vector2 VisibleRecoilLean=>recoilLean;
        Vector3 filteredRecoil,previousRecoil;
        Vector2 recoilLean;
        float secondaryAge=10,secondaryStrength;
        public void GroundImpact(Vector3 point)
        {
            GroundImpactCount++;
            enemy.encounter?.soundscape?.Play(WitheredSoundscape.Sound.Stone,point,.9f,soundPitch);
            enemy.encounter?.soundscape?.Debris(point,.9f);
            secondaryAge=0;secondaryStrength=1;
        }
        [Header("Melee sound and stride")]
        [Range(.5f,1.5f)] public float soundPitch = 1;
        [Range(.5f,1.5f)] public float impactWeight = 1;
        [Range(.5f,1.6f)] public float strideRate = 1;
        [Range(0,1)] public float footstepVolume;
        [Min(.3f)] public float footstepDistance = 1.15f;
        Vector3 lastStepPosition;
        float steppedDistance;
        bool stepPositionReady;
        public void PlayDamage(WitheredSoundscape.Sound kind,float strength=1)
        {
            enemy.encounter?.soundscape?.Play(kind,transform.position+Vector3.up,
                strength*impactWeight,soundPitch*(enemy.locomotion!=null?enemy.locomotion.VoicePitch:1),enemy.transform);
        }
        [Header("Existing attack states — preparation, contact, recovery")]
        [Range(0,.35f)] public float windupCrouch=.17f;
        [Range(10,65)] public float windupArmDraw=48;
        public float AttackLowering=>windupCrouch*(enemy.AttackAnticipating?enemy.AttackPose:enemy.locomotion!=null?enemy.locomotion.AnticipationPose*.6f:0);
        public Camera view;
        [Range(6,28)] public float hunchedAngle=12;
        [Range(0,1)] public float voiceVolume=.22f;
        Renderer[] bark;
        CharacterController body;
        MaterialPropertyBlock block;
        float age,voiceClock,stridePhase;bool ready;Color lastTint=new Color(-1,-1,-1);
        public bool BarVisible=>healthBar!=null&&healthBar.gameObject.activeSelf;
        void Awake(){Initialize();}
        public void Initialize()
        {
            if(ready||enemy==null)return;ready=true;body=enemy.GetComponent<CharacterController>();block=new MaterialPropertyBlock();bark=enemy.model.GetComponentsInChildren<Renderer>();
            healthBlock=new MaterialPropertyBlock();if(healthFill!=null)fillRenderer=healthFill.GetComponent<Renderer>();voiceClock=Random.Range(2,5);
        }
        void LateUpdate(){Animate(Time.deltaTime);}
        public void Animate(float dt)
        {
            Initialize();if(!ready)return;age+=dt;bool dead=enemy.Defeated;
            UpdateHealth(dt,dead);
            if(dead||enemy.IsFrozen)return;
            var localRecoil=transform.InverseTransformDirection(enemy.KnockbackVelocity);
            var change=localRecoil-previousRecoil;previousRecoil=localRecoil;
            if(change.magnitude>2)
            {
                float residual=secondaryStrength*Mathf.Exp(-secondaryAge/Mathf.Max(.08f,secondarySettleTime));
                secondaryStrength=Mathf.Max(residual,Mathf.Clamp01(change.magnitude/9));secondaryAge=0;
            }
            float deltaTime=Mathf.Max(0,dt);
            filteredRecoil=Vector3.Lerp(filteredRecoil,localRecoil,1-Mathf.Exp(-deltaTime/Mathf.Max(.04f,recoilFollowTime)));
            var lag=localRecoil-filteredRecoil;
            var leanTarget=Vector2.ClampMagnitude(new Vector2(-lag.z,lag.x)*1.6f,11);
            recoilLean=Vector2.Lerp(recoilLean,leanTarget,1-Mathf.Exp(-18*deltaTime));
            secondaryAge+=deltaTime;
            float secondary=Mathf.Sin(secondaryAge*19)*Mathf.Exp(-secondaryAge/Mathf.Max(.08f,secondarySettleTime))*secondaryStrength*secondaryMotionDegrees;
            float moving=enemy.Active&&(enemy.encounter==null||enemy.encounter.journey==null||enemy.HasLocomotion)&&!enemy.AttackAnticipating&&!enemy.IsRecoveringFromFall?1:0;stridePhase+=dt*8.5f*strideRate*(enemy.locomotion!=null?enemy.locomotion.StrideMultiplier:1);float stride=Mathf.Sin(stridePhase)*moving;float prepare=enemy.AttackAnticipating?Mathf.SmoothStep(0,1,enemy.AttackPose):0;
            float movementPrepare=enemy.locomotion!=null?enemy.locomotion.AnticipationPose:0;
            float execute=enemy.AttackExecutionPose;float attack=enemy.AttackRecoveryPose;
            float draw=Mathf.Max(prepare,movementPrepare*.7f)*windupArmDraw;
            float desperate=enemy.locomotion!=null?enemy.locomotion.LungePose*25-enemy.locomotion.AnticipationPose*14+enemy.locomotion.StumblePose*moving*7:0;
            float down=enemy.KnockdownPose;
            float collapse=Mathf.Max(enemy.LandingPose,down*.65f);
            torso.localRotation=Quaternion.Euler(enemy.LandingPose*60+(hunchedAngle+Mathf.Sin(age*2.7f)*2+attack*10+execute*18-prepare*8+recoilLean.x+desperate)*(1-down),Mathf.Sin(age*4)*2*(1-down),Mathf.Sin(age*7)*moving*3+(torsoCantDegrees+recoilLean.y)*(1-down)+secondary*.15f);
            leftArm.localRotation=Quaternion.Euler(stride*26+draw-attack*65-execute*35-collapse*65+secondary,0,-12-attack*14-down*18);rightArm.localRotation=Quaternion.Euler(-stride*32+draw*1.1f-attack*85-execute*45-collapse*75-secondary*.8f,0,9+attack*12+down*18);
            leftLeg.localRotation=Quaternion.Euler(-stride*25+prepare*14+down*12-secondary*.25f,0,-3-down*8);rightLeg.localRotation=Quaternion.Euler(stride*30+prepare*12-down*9+secondary*.2f,0,5+down*9);
            // Distance-triggered footsteps avoid idle/airborne sound and require no ground ray.
            var delta = stepPositionReady ? Vector3.ProjectOnPlane(transform.position-lastStepPosition,Vector3.up).magnitude : 0;
            lastStepPosition=transform.position;stepPositionReady=true;
            if(moving>0&&!enemy.Arriving&&body.isGrounded&&delta<1)
            {
                steppedDistance+=delta;
                if(footstepVolume>0&&steppedDistance>=footstepDistance)
                {
                    steppedDistance%=footstepDistance;
                    enemy.encounter?.soundscape?.Play(WitheredSoundscape.Sound.Stone,transform.position,footstepVolume,soundPitch);
                }
            }
            voiceClock-=dt;if(enemy.Active&&!enemy.Arriving&&voiceClock<=0&&(enemy.encounter==null||enemy.encounter.journey==null||(enemy.encounter.Running&&enemy.encounter.journey.IsEngaged(enemy)))){voiceClock=Random.Range(3.2f,6);enemy.encounter?.soundscape?.Play(Random.value<.55f?WitheredSoundscape.Sound.Moan:WitheredSoundscape.Sound.Breath,transform.position+Vector3.up,Mathf.Clamp01(voiceVolume*2.5f),soundPitch*(enemy.locomotion!=null?enemy.locomotion.VoicePitch:1),enemy.transform);}
        }
        void UpdateHealth(float dt,bool dead){
            float f=Mathf.Clamp01(enemy.RemainingHealth/Mathf.Max(1,enemy.health));
            if(lastHealth<0||f>lastHealth){DisplayedHealth=TrailingHealth=f;trailWait=damageFlash=deadBarAge=0;}
            else if(f<lastHealth){damageFlash=.18f;trailWait=trailDelay;}
            lastHealth=f;damageFlash=Mathf.Max(0,damageFlash-dt);trailWait=Mathf.Max(0,trailWait-dt);if(dead)deadBarAge+=dt;
            DisplayedHealth=Mathf.Lerp(DisplayedHealth,f,1-Mathf.Exp(-healthResponsiveness*dt));if(trailWait<=0)TrailingHealth=Mathf.MoveTowards(TrailingHealth,f,dt*(dead?4:trailDrain));TrailingHealth=Mathf.Max(TrailingHealth,DisplayedHealth);
            if(healthBar==null||view==null)return;var vp=view.WorldToViewportPoint(healthBar.position);bool show=!enemy.Arriving&&(enemy.Active||f<1)&&(!dead||deadBarAge<.6f)&&vp.z>0&&vp.x>0&&vp.x<1&&vp.y>0&&vp.y<1&&Vector3.Distance(view.transform.position,transform.position)<healthBarRange;
            healthBar.gameObject.SetActive(show);if(!show)return;healthBar.rotation=view.transform.rotation;
            healthFill.localScale=new Vector3(DisplayedHealth,.09f,1);healthFill.localPosition=new Vector3((DisplayedHealth-1)*.5f,0,-.012f);
            if(damageTrail!=null){damageTrail.localScale=new Vector3(TrailingHealth,.09f,1);damageTrail.localPosition=new Vector3((TrailingHealth-1)*.5f,0,-.006f);}
            if(fillRenderer!=null){fillRenderer.GetPropertyBlock(healthBlock);healthBlock.SetColor("_BaseColor",Color.Lerp(new Color(.35f,.83f,.48f),Color.white,damageFlash/.18f));fillRenderer.SetPropertyBlock(healthBlock);}
        }
        GameObject restraint;Mesh restraintMesh;
        public bool RestraintVisible=>restraint!=null&&restraint.activeSelf;
        public void SetFrozen(bool active){
            if(!active){if(restraint!=null)restraint.SetActive(false);return;}
            Initialize();if(!ready)return;
            if(restraint==null){restraint=new GameObject("Pooled cosmetic ice restraint - no collision");restraint.transform.SetParent(enemy.model,false);restraintMesh=new Mesh{name="Octagonal ice restraint bands"};restraint.AddComponent<MeshFilter>().sharedMesh=restraintMesh;var renderer=restraint.AddComponent<MeshRenderer>();renderer.sharedMaterial=enemy.water.GetComponent<WaterIceSurface>().iceMaterial;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}
            enemy.Capsule(out var bottom,out var top);var axis=(top-bottom).normalized;if(axis.sqrMagnitude<.1f)axis=Vector3.up;
            var side=Vector3.Cross(axis,Vector3.forward).normalized;if(side.sqrMagnitude<.1f)side=Vector3.right;var front=Vector3.Cross(side,axis);
            var vertices=new System.Collections.Generic.List<Vector3>(256);var indices=new System.Collections.Generic.List<int>(384);
            float radius=body.radius*1.75f;
            for(int ring=0;ring<2;ring++){var centre=Vector3.Lerp(bottom,top,ring==0?.22f:.78f);for(int i=0;i<8;i++){
                var a=(side*Mathf.Cos(i*Mathf.PI/4)+front*Mathf.Sin(i*Mathf.PI/4));var b=(side*Mathf.Cos((i+1)*Mathf.PI/4)+front*Mathf.Sin((i+1)*Mathf.PI/4));
                Vector3[] corners={centre+a*radius-axis*.12f,centre+b*radius-axis*.12f,centre+b*radius+axis*.12f,centre+a*radius+axis*.12f,centre+a*radius*.82f-axis*.12f,centre+b*radius*.82f-axis*.12f,centre+b*radius*.82f+axis*.12f,centre+a*radius*.82f+axis*.12f};
                int[] quads={0,1,2,3,7,6,5,4,3,2,6,7,4,5,1,0};
                for(int face=0;face<4;face++){int start=vertices.Count;for(int j=0;j<4;j++)vertices.Add(enemy.model.InverseTransformPoint(corners[quads[face*4+j]]));indices.AddRange(new[]{start,start+1,start+2,start,start+2,start+3});}
            }}
            restraintMesh.Clear();restraintMesh.SetVertices(vertices);restraintMesh.SetTriangles(indices,0);restraintMesh.RecalculateNormals();restraintMesh.RecalculateBounds();restraint.SetActive(true);
        }
        void OnDestroy(){if(restraintMesh!=null){if(Application.isPlaying)Destroy(restraintMesh);else DestroyImmediate(restraintMesh);}}
        public void Tint(Color color){Initialize();if(!ready||lastTint==color)return;lastTint=color;foreach(var r in bark){if(r.name.Contains("eyes"))continue;r.GetPropertyBlock(block);block.SetColor("_BaseColor",color);r.SetPropertyBlock(block);}}

    }
}

