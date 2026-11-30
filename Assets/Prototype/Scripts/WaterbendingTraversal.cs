using UnityEngine;
namespace Aquarius.Prototype
{
 [DefaultExecutionOrder(250)]
 public sealed class WaterbendingTraversal:MonoBehaviour
 {
  public FirstPersonMotor player;public CavernRescueOnboarding story;public WaterbendingEducation education;public Transform space;
  public Transform[] companionPoints;
  public Bounds startArea=new Bounds(new Vector3(10,1,2),new Vector3(8,8,7));
  public Bounds revealArea=new Bounds(new Vector3(0,4,10.5f),new Vector3(4.5f,4,5));
  [Min(5)]public float firstHintDelay=15,secondHintDelay=28,ascentHintDelay=20;
  [Range(18,32)]public int fontSize=24;
  public bool FirstCrossing {get;private set;}public bool SecondCrossing {get;private set;}public bool Ascended {get;private set;}public bool ExitReached {get;private set;}public bool ValleyObjectiveIntroduced {get;private set;}
  public string CurrentHint {get;private set;}int resetVersion=-1,stage=-1;float age,revealAge;
  readonly AdventureDialoguePresentation presentation=new AdventureDialoguePresentation();
  void LateUpdate(){Evaluate(Time.deltaTime);}
  public void Evaluate(float dt)
  {
   if(player==null||story==null||space==null||dt<=0)return;
   if(resetVersion!=player.ResetVersion){resetVersion=player.ResetVersion;FirstCrossing=SecondCrossing=Ascended=ExitReached=ValleyObjectiveIntroduced=false;stage=-1;age=revealAge=0;CurrentHint=null;if(story.companion!=null){story.companion.ClearFocus();story.companion.FacingTarget=null;}}
   if(!story.PowersShared)return;
   var at=space.InverseTransformPoint(player.transform.position);age+=dt;
   // Spatial crossing evidence accepts alternate constructions, not a prescribed landing shape.
   if(at.x>=21&&at.x<=33&&at.z>=-6.5f&&at.z<=20.5f&&at.y>=.15f)FirstCrossing=true;
   if(FirstCrossing&&at.z>=13&&at.z<=20.5f&&at.x>=20.5f&&at.x<=33&&at.y>=.65f)SecondCrossing=true;
   if(SecondCrossing&&((at.x>=11.5f&&at.x<=18.5f&&at.z>=13.5f&&at.z<=20&&at.y>=3.4f)||(revealArea.Contains(at)&&at.y>=2.6f)))Ascended=true;
   if(Ascended&&((revealArea.Contains(at)&&at.y>=2.6f)||(at.z>8&&at.x<2.5f)||(at.z>21&&at.z<70))){ExitReached=true;ValleyObjectiveIntroduced=true;}
   int next=ExitReached?4:Ascended?3:SecondCrossing?2:FirstCrossing?1:0;
   if(next!=stage){stage=next;age=0;if(story.companion!=null&&companionPoints!=null&&stage<companionPoints.Length)story.companion.FocusOn(companionPoints[stage]);}
   CurrentHint=null;
   if(ExitReached){revealAge+=dt;if(story.companion!=null){story.companion.FacingTarget=revealAge<7?story.fountainGoal:null;if(revealAge>=7)story.companion.ClearFocus();}if(revealAge<7)CurrentHint="Water Spirit: There—the tallest crown. That's where the Spirit Fountain is.";return;}
   if(education!=null&&(!education.Completed||!string.IsNullOrEmpty(education.CurrentHint)))return;
   if(stage==0&&!startArea.Contains(at)){age=0;return;}
   float delay=stage==0?firstHintDelay:stage==1?secondHintDelay:ascentHintDelay;
   if(age>=delay&&(age-delay)%30<7)CurrentHint=stage==0?"Water Spirit: Your ice can carry you across.":stage==1?"Water Spirit: Find your own way across this one.":stage==2?"Water Spirit: You can build your way upward, one foothold at a time.":null;
  }
  void OnGUI(){if(story==null||story.ControlsLocked||string.IsNullOrEmpty(CurrentHint)||!string.IsNullOrEmpty(story.bending.water.FreezeMessage))return;int old=GUI.depth;GUI.depth=-89;presentation.Draw(CurrentHint,false,fontSize);GUI.depth=old;}
 }
}


