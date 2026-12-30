using UnityEngine;
using UnityEngine.Rendering;
namespace Aquarius.Prototype {
 // Shared torso selection and cosmetic projection. No camera movement, enemy tracking or damage API.
 [DefaultExecutionOrder(220)] [DisallowMultipleComponent]
 public sealed class WaterAimReticle:MonoBehaviour {
  public StreamManipulator bending;public FirstPersonLook look;public Material material;
  [Tooltip("Maximum sphere projection distance, including sky. Initially matches the attack range.")] [Min(1)] public float projectionDistance=20;
  [Tooltip("Angular distance from the aiming ray to acquire a visible torso, in degrees.")] [Range(.1f,12)] public float targetAcquisitionTolerance=3.5f;
  [Tooltip("Larger angular tolerance keeps a selected torso stable near the edge.")] [Range(.1f,16)] public float targetReleaseTolerance=5.5f;
  [Min(.1f)] public float latchingResponsiveness=12;
  [Tooltip("Height above the existing torso pivot in its local space; a single chest anchor, not anatomy selection.")] [Range(0,1)] public float upperChestOffset=.55f;
  [Range(.02f,.2f)] public float sphereRadius=.075f;
  [Range(.01f,.15f)] public float visualLag=.045f;
  [Range(0,4)] public float maximumLagDegrees=1.5f;
  public Color neutralColor=new Color(.65f,.92f,1,.32f),enemyColor=new Color(1,.42f,.08f,.42f);
  public Color waterColor=new Color(.25f,.78f,1,.32f);
  public bool WaterAcquirable {get;private set;}
  public bool HasSurface {get;private set;} public Vector3 AimPoint {get;private set;}
  public Collider AimCollider {get;private set;} public FireGhoul TargetCandidate {get;private set;}
  public Vector3 DisplayPoint {get;private set;} public bool Orange {get;private set;}
  public bool Visible=>orb!=null&&orb.enabled;
  public int QueryCount {get;private set;}
  bool castSaturated;RaycastHit aimHit;readonly RaycastHit[] hits=new RaycastHit[64];readonly Collider[] nearby=new Collider[128];readonly FireGhoul[] considered=new FireGhoul[128];
  MeshRenderer orb;GameObject visual;Material instance;Vector3 displayDirection,latchPoint;bool directionReady,distanceReady;float displayDistance,latchBlend;
  Camera projectionCamera;CombatSurvival survival;DirectedWaterMovement controller;FireGhoul latchedTarget;
  Camera View{get{if(projectionCamera==null)projectionCamera=bending!=null&&bending.view!=null?bending.view:look!=null?look.GetComponentInChildren<Camera>():null;return projectionCamera;}}
  public bool Available{get{if(survival==null)survival=GetComponent<CombatSurvival>();return enabled&&look!=null&&View!=null&&!look.ExternalCursorReleased&&(survival==null||!survival.IsDead);}}
  void Awake(){if(bending==null)bending=GetComponent<StreamManipulator>();if(look==null)look=GetComponent<FirstPersonLook>();}
  bool Cast(Vector3 direction,float distance,out RaycastHit nearest)=>CastFrom(View!=null?View.transform.position:Vector3.zero,direction,distance,out nearest);
  bool CastFrom(Vector3 origin,Vector3 direction,float distance,out RaycastHit nearest){
   nearest=default;castSaturated=false;if(View==null||distance<=0)return false;
   int count=Physics.RaycastNonAlloc(origin,direction,hits,distance,~(1<<2),QueryTriggerInteraction.Ignore);QueryCount++;
   if(count==hits.Length){castSaturated=true;return false;}float best=float.MaxValue;bool found=false;
   for(int i=0;i<count;i++){var h=hits[i];if(h.collider==null||h.transform.IsChildOf(transform)||(bending!=null&&bending.water!=null&&h.transform.IsChildOf(bending.water.transform))||h.distance>=best)continue;best=h.distance;nearest=h;found=true;}return found;
  }
  bool SelectionAllowed(){if(controller==null)controller=GetComponent<DirectedWaterMovement>();return bending!=null&&!bending.ExternalInputBlocked&&!look.ExternalInputBlocked&&controller!=null&&controller.enabled&&bending.water!=null&&bending.water.IsHeld&&!bending.CompleteFreezeActive;}
  // Single replacement point for future target-point design. No anatomical targeting implemented.
  public static Vector3 TorsoPoint(FireGhoul g,float height=.55f){if(g.appearance!=null&&g.appearance.torso!=null)return g.appearance.torso.TransformPoint(Vector3.up*height);var body=g.GetComponent<CharacterController>();return (body!=null&&body.enabled?body.bounds.center:g.transform.position+Vector3.up)+g.transform.TransformVector(Vector3.up*height);}
  public static bool LiveTarget(FireGhoul g)=>g!=null&&!g.Defeated&&g.gameObject.activeInHierarchy;
  public bool CanTrack(FireGhoul g,Vector3 from,float range){
   if(!LiveTarget(g)||View==null)return false;var point=TorsoPoint(g,upperChestOffset);
   if(Vector3.Distance(View.transform.position,point)>range)return false;var delta=point-from;
   bool hit=CastFrom(from,delta.normalized,delta.magnitude,out var h);return !castSaturated&&(!hit||h.collider.GetComponentInParent<FireGhoul>()==g);
  }
  public bool CanSeeLockAnchor(Vector3 point, Transform target){
   if(View==null)return false;
   Vector3 delta=point-View.transform.position;
   bool hit=Cast(delta.normalized,delta.magnitude,out var nearest);
   return !castSaturated&&(!hit||(target!=null&&nearest.transform.IsChildOf(target)));
  }
  bool InCone(FireGhoul g,float tolerance,out float score){
   score=float.MaxValue;if(!LiveTarget(g))return false;
   var delta=TorsoPoint(g,upperChestOffset)-View.transform.position;float distance=delta.magnitude;if(distance<.05f||distance>Mathf.Min(controller.maximumTargetingDistance,Mathf.Max(1,projectionDistance))||Vector3.Dot(delta,View.transform.forward)<=0)return false;
   score=Vector3.Angle(View.transform.forward,delta);return score<=tolerance;
  }
  bool VisibleTorso(FireGhoul g){var delta=TorsoPoint(g,upperChestOffset)-View.transform.position;bool hit=Cast(delta.normalized,delta.magnitude,out var h);return !castSaturated&&(!hit||h.collider.GetComponentInParent<FireGhoul>()==g);}
  public void SampleAim(){
   HasSurface=false;AimCollider=null;TargetCandidate=null;if(!Available||View==null){latchedTarget=null;return;}
   Ray aimingRay=bending!=null&&bending.view!=null?bending.WaterAimRay:new Ray(View.transform.position,View.transform.forward);
   float range=Mathf.Max(1,projectionDistance);HasSurface=Cast(aimingRay.direction,range,out aimHit);AimPoint=HasSurface?aimHit.point:aimingRay.GetPoint(range);AimCollider=HasSurface?aimHit.collider:null;
   if(look.IndependentAimActive){latchedTarget=null;return;}
   if(!SelectionAllowed()){latchedTarget=null;return;}
   FireGhoul best=null;float bestScore=float.MaxValue;
   if(InCone(latchedTarget,Mathf.Max(targetAcquisitionTolerance,targetReleaseTolerance),out var incumbent)&&VisibleTorso(latchedTarget)){best=latchedTarget;bestScore=incumbent;}
   int count=Physics.OverlapSphereNonAlloc(View.transform.position,Mathf.Max(1,controller.maximumTargetingDistance),nearby,~(1<<2),QueryTriggerInteraction.Ignore);QueryCount++;
   // Bound work and fail closed on saturation. Direct-ray selection remains available.
   int used=0;if(count<nearby.Length)for(int i=0;i<count;i++){
    var g=nearby[i]!=null?nearby[i].GetComponentInParent<FireGhoul>():null;if(g==null||g==best)continue;bool duplicate=false;for(int j=0;j<used;j++)if(considered[j]==g){duplicate=true;break;}if(duplicate)continue;considered[used++]=g;
    if(!InCone(g,targetAcquisitionTolerance,out var score))continue;
    float threshold=best==latchedTarget?bestScore*.65f:bestScore;if(score>=threshold||!VisibleTorso(g))continue;best=g;bestScore=score;
   }
   for(int i=0;i<used;i++)considered[i]=null;
   if(best==null&&HasSurface){var direct=aimHit.collider.GetComponentInParent<FireGhoul>();if(InCone(direct,180,out _)&&VisibleTorso(direct))best=direct;}
   latchedTarget=TargetCandidate=best;if(best!=null){AimPoint=TorsoPoint(best,upperChestOffset);AimCollider=best.GetComponent<CharacterController>();}
  }
  void LateUpdate(){Refresh(Time.unscaledDeltaTime);}
  public void Refresh(float dt){
   SampleAim();if(!Available||View==null){Hide();return;}
   if(look.UsesCenteredWaterGuide){
    // Locked aiming shares the live draw ray and guide. Cosmetic lag or
    // enemy latching here would put the cursor on a different target.
    latchBlend=0;Orange=false;
    Vector3 acquirablePoint=default;
    WaterAcquirable=bending!=null&&bending.TryGetAcquirablePoint(bending.WaterAimRay,out acquirablePoint);
    if(bending!=null&&bending.water!=null&&bending.water.IsHeld&&!bending.CompleteFreezeActive)
     DisplayPoint=bending.ManipulationTarget;
    else DisplayPoint=WaterAcquirable?acquirablePoint:AimPoint;
    // Seed ordinary projection from the last locked sphere when release completes.
    Vector3 displayedRay=DisplayPoint-View.transform.position;
    displayDistance=displayedRay.magnitude;
    displayDirection=displayDistance>.001f?displayedRay/displayDistance:View.transform.forward;
    directionReady=distanceReady=true;
    DrawSphere(WaterAcquirable?waterColor:neutralColor);
    return;
   }
   var actual=View.transform.forward;float elapsed=Mathf.Max(0,dt),blend=1-Mathf.Exp(-elapsed/Mathf.Max(.001f,visualLag));
   if(!directionReady||dt<=0){displayDirection=actual;directionReady=true;}
   else{displayDirection=Vector3.Slerp(displayDirection,actual,blend);displayDirection=Vector3.RotateTowards(actual,displayDirection,Mathf.Max(0,maximumLagDegrees)*Mathf.Deg2Rad,0).normalized;}
   bool surface=Cast(displayDirection,Mathf.Max(1,projectionDistance),out var displayHit);float goal=surface?displayHit.distance:Mathf.Max(1,projectionDistance);
   if(!distanceReady||dt<=0){displayDistance=goal;distanceReady=true;}else displayDistance=Mathf.Lerp(displayDistance,goal,blend);
   // Never smooth the fallback behind a newly encountered foreground wall.
   if(surface)displayDistance=Mathf.Min(displayDistance,goal);
   var basePoint=View.transform.position+displayDirection*displayDistance;
   float attract=1-Mathf.Exp(-Mathf.Max(.1f,latchingResponsiveness)*elapsed);
   if(TargetCandidate!=null){if(latchBlend<.001f)latchPoint=basePoint;latchPoint=Vector3.Lerp(latchPoint,AimPoint,attract);}
   latchBlend=Mathf.Lerp(latchBlend,TargetCandidate!=null?1:0,attract);
   DisplayPoint=Vector3.Lerp(basePoint,latchPoint,latchBlend);
   // A changing latch must not project its cosmetic sphere through intervening rock either.
   var ray=DisplayPoint-View.transform.position;if(Cast(ray.normalized,ray.magnitude,out var obstruction)&&obstruction.distance<ray.magnitude-.03f&&(TargetCandidate==null||obstruction.collider.GetComponentInParent<FireGhoul>()!=TargetCandidate))DisplayPoint=obstruction.point;
   Orange=TargetCandidate!=null;WaterAcquirable=!Orange&&bending!=null&&bending.CanAcquireWater(new Ray(View.transform.position,actual));
   DrawSphere(Orange?enemyColor:WaterAcquirable?waterColor:neutralColor);
  }
  void DrawSphere(Color color){
   EnsureVisual();float radius=Mathf.Max(.02f,sphereRadius);visual.transform.position=DisplayPoint-(DisplayPoint-View.transform.position).normalized*(radius*.55f);visual.transform.localScale=Vector3.one*(radius*2);
   instance.SetColor("_BaseColor",color);instance.SetColor("_Color",color);orb.enabled=true;
  }
  void EnsureVisual(){if(orb!=null)return;
   visual=GameObject.CreatePrimitive(PrimitiveType.Sphere);visual.name="Projected aim sphere - cosmetic only";visual.layer=2;visual.hideFlags=HideFlags.DontSave;visual.transform.SetParent(transform,false);
   var collision=visual.GetComponent<Collider>();if(Application.isPlaying)Destroy(collision);else DestroyImmediate(collision);
   orb=visual.GetComponent<MeshRenderer>();orb.shadowCastingMode=ShadowCastingMode.Off;orb.receiveShadows=false;orb.lightProbeUsage=LightProbeUsage.Off;orb.reflectionProbeUsage=ReflectionProbeUsage.Off;
   var source=material;instance=source!=null?new Material(source):new Material(Shader.Find("Aquarius/Projected Aim Sphere"));instance.name="Projected aim sphere - transparent instance";instance.hideFlags=HideFlags.HideAndDontSave;
   instance.SetFloat("_Surface",1);instance.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);instance.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);instance.SetFloat("_ZWrite",0);instance.SetFloat("_AlphaClip",0);instance.SetOverrideTag("RenderType","Transparent");instance.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");instance.DisableKeyword("_ALPHATEST_ON");instance.renderQueue=(int)RenderQueue.Transparent;orb.sharedMaterial=instance;
  }
  void Hide(){if(orb!=null)orb.enabled=false;directionReady=false;Orange=WaterAcquirable=false;latchBlend=0;distanceReady=false;}
  void OnDisable(){Hide();HasSurface=false;AimCollider=null;TargetCandidate=latchedTarget=null;}
  void OnDestroy(){if(instance!=null){if(Application.isPlaying)Destroy(instance);else DestroyImmediate(instance);}if(visual!=null){if(Application.isPlaying)Destroy(visual);else DestroyImmediate(visual);}}
 }
}
