using UnityEngine;
using UnityEngine.Rendering;
namespace Aquarius.Prototype {
 // Presentation and shared selection query only. Never moves/damages gameplay water.
 [DefaultExecutionOrder(220)] [DisallowMultipleComponent]
 public sealed class WaterAimReticle:MonoBehaviour {
  public StreamManipulator bending;public FirstPersonLook look;public Material material;
  [Min(5)] public float projectionDistance=100;
  [Range(.02f,.2f)] public float sphereRadius=.075f;
  [Range(.01f,.15f)] public float visualLag=.045f;
  [Range(0,4)] public float maximumLagDegrees=1.5f;
  public Color neutralColor=new Color(.65f,.92f,1,.32f),enemyColor=new Color(1,.42f,.08f,.42f);
  public bool HasSurface {get;private set;} public Vector3 AimPoint {get;private set;}
  public Collider AimCollider {get;private set;} public FireGhoul TargetCandidate {get;private set;}
  public Vector3 DisplayPoint {get;private set;} public bool Orange {get;private set;}
  public bool Visible=>orb!=null&&orb.enabled;
  public int QueryCount {get;private set;}
  RaycastHit aimHit;readonly RaycastHit[] hits=new RaycastHit[64];
  MeshRenderer orb;GameObject visual;Material instance;Vector3 displayDirection;bool directionReady;
  Camera projectionCamera;CombatSurvival survival;
  Camera View{get{if(projectionCamera==null)projectionCamera=bending!=null&&bending.view!=null?bending.view:look!=null?look.GetComponentInChildren<Camera>():null;return projectionCamera;}}
  // Projection is available before powers. Target permission is checked separately below.
  public bool Available{get{if(survival==null)survival=GetComponent<CombatSurvival>();return enabled&&look!=null&&View!=null&&!look.ExternalCursorReleased&&(survival==null||!survival.IsDead);}}
  void Awake(){if(bending==null)bending=GetComponent<StreamManipulator>();if(look==null)look=GetComponent<FirstPersonLook>();}
  bool Cast(Vector3 direction,out RaycastHit nearest){
   nearest=default;if(View==null)return false;
   int count=Physics.RaycastNonAlloc(View.transform.position,direction,hits,Mathf.Max(5,projectionDistance),~(1<<2),QueryTriggerInteraction.Ignore);QueryCount++;
   // Fail closed on saturation rather than display/select an unchecked through-wall result.
   if(count==hits.Length)return false;float best=float.MaxValue;bool found=false;
   for(int i=0;i<count;i++){var h=hits[i];if(h.collider==null||h.transform.IsChildOf(transform)||(bending!=null&&bending.water!=null&&h.transform.IsChildOf(bending.water.transform))||h.distance>=best)continue;best=h.distance;nearest=h;found=true;}return found;
  }
  FireGhoul Candidate(RaycastHit hit){
   var c=GetComponent<DirectedWaterMovement>();if(bending==null||bending.ExternalInputBlocked||look.ExternalInputBlocked||c==null||!c.enabled||bending.water==null||!bending.water.IsHeld||bending.CompleteFreezeActive||hit.distance>c.maximumTargetingDistance)return null;
   var g=hit.collider!=null?hit.collider.GetComponentInParent<FireGhoul>():null;
   return g!=null&&!g.Defeated&&!g.Arriving&&g.gameObject.activeInHierarchy?g:null;
  }
  public void SampleAim(){HasSurface=false;AimCollider=null;TargetCandidate=null;if(!Available||View==null)return;
   if(!Cast(View.transform.forward,out var hit))return;aimHit=hit;HasSurface=true;AimPoint=hit.point;AimCollider=hit.collider;TargetCandidate=Candidate(hit);
  }
  void LateUpdate(){Refresh(Time.unscaledDeltaTime);}
  public void Refresh(float dt){
   SampleAim();if(!Available||View==null){Hide();return;}
   var actual=View.transform.forward;
   if(!directionReady||dt<=0){displayDirection=actual;directionReady=true;}
   else{displayDirection=Vector3.Slerp(displayDirection,actual,1-Mathf.Exp(-Mathf.Max(0,dt)/Mathf.Max(.001f,visualLag)));displayDirection=Vector3.RotateTowards(actual,displayDirection,Mathf.Max(0,maximumLagDegrees)*Mathf.Deg2Rad,0).normalized;}
   RaycastHit displayHit;
   if(Vector3.Angle(actual,displayDirection)<.001f&&HasSurface){displayHit=aimHit;}
   else if(!Cast(displayDirection,out displayHit)){Hide();return;}
   // Smooth the ray, then reproject it. Never lerp the marker through a wall/corner.
   EnsureVisual();DisplayPoint=displayHit.point;float radius=Mathf.Max(.02f,sphereRadius);
   visual.transform.position=DisplayPoint+displayHit.normal*(radius*.55f);visual.transform.localScale=Vector3.one*(radius*2);
   Orange=TargetCandidate!=null&&Candidate(displayHit)==TargetCandidate;
   var color=Orange?enemyColor:neutralColor;instance.SetColor("_BaseColor",color);instance.SetColor("_Color",color);orb.enabled=true;
  }
  void EnsureVisual(){if(orb!=null)return;
   visual=GameObject.CreatePrimitive(PrimitiveType.Sphere);visual.name="Projected aim sphere - cosmetic only";visual.layer=2;visual.hideFlags=HideFlags.DontSave;visual.transform.SetParent(transform,false);
   var collision=visual.GetComponent<Collider>();if(Application.isPlaying)Destroy(collision);else DestroyImmediate(collision);
   orb=visual.GetComponent<MeshRenderer>();orb.shadowCastingMode=ShadowCastingMode.Off;orb.receiveShadows=false;orb.lightProbeUsage=LightProbeUsage.Off;orb.reflectionProbeUsage=ReflectionProbeUsage.Off;
   var source=material;instance=source!=null?new Material(source):new Material(Shader.Find("Aquarius/Projected Aim Sphere"));instance.name="Projected aim sphere - transparent instance";instance.hideFlags=HideFlags.HideAndDontSave;
   instance.SetFloat("_Surface",1);instance.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);instance.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);instance.SetFloat("_ZWrite",0);instance.SetFloat("_AlphaClip",0);instance.SetOverrideTag("RenderType","Transparent");instance.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");instance.DisableKeyword("_ALPHATEST_ON");instance.renderQueue=(int)RenderQueue.Transparent;orb.sharedMaterial=instance;
  }
  void Hide(){if(orb!=null)orb.enabled=false;directionReady=false;Orange=false;}
  void OnDisable(){Hide();HasSurface=false;AimCollider=null;TargetCandidate=null;}
  void OnDestroy(){if(instance!=null){if(Application.isPlaying)Destroy(instance);else DestroyImmediate(instance);}if(visual!=null){if(Application.isPlaying)Destroy(visual);else DestroyImmediate(visual);}}
 }
}
