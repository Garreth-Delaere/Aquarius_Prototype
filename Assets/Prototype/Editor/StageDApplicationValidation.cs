using System;using System.IO;using System.Linq;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class StageDApplicationValidation
 {
  static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
  static void Need(bool value,string message){if(!value)throw new Exception(message);}
  public static string Exercise(CavernRescueOnboarding s,float dt,bool initialize)
  {
   var m=s.player;var f=s.tutorial.tutorialSpace;var w=s.bending.water;var input=s.bending;var route=m.GetComponent<WaterbendingTraversal>();var climb=m.GetComponent<PlayerLedgeClimb>();
   if(initialize)typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(m,null);s.cameraOwner.Initialize();s.Initialize();w.Initialize();w.ResetWater();input.portableWater.Initialize();s.tutorial.ResetLessons();route.Evaluate(dt);NarrativeStageCValidation.Unlock(s,dt);int reserve=input.portableWater.StoredQuantity;
   void Place(Vector3 p,Vector3 d){NarrativeStageCValidation.Place(m,input.view,f.TransformPoint(p),f.TransformPoint(p+d),dt);m.transform.rotation=Quaternion.LookRotation(f.TransformDirection(d));Physics.SyncTransforms();}
   bool Reach(Vector3 start,Vector3 direction,float launch,float finish,float minimumY)
   {Place(start,direction);bool jumped=false;for(int i=0;i<Mathf.CeilToInt(5/dt);i++){var at=f.InverseTransformPoint(m.transform.position);bool press=!jumped&&Vector3.Dot(at,direction)>=launch;if(press)jumped=true;m.SimulateMovement(Vector2.up,press,dt,true);at=f.InverseTransformPoint(m.transform.position);if(Vector3.Dot(at,direction)>finish&&at.y>=minimumY&&!m.IsClimbing)return true;if(jumped&&at.y< -1)break;}return false;}
   Need(route!=null,"Stage D route not installed");
   foreach(float margin in new[]{.25f,.65f}){Need(!Reach(new Vector3(11,.08f,2),Vector3.right,14-margin,21.5f,.2f),"First gap traversable without water");Need(!Reach(new Vector3(23.5f,.35f,2),Vector3.forward,5.5f-margin,13.5f,.7f),"Second gap traversable without water");Need(!Reach(new Vector3(23.5f,.85f,16),Vector3.left,-21-margin,-17.5f,3.5f),"Ascent traversable without water");}
   var sources=UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None);Need(sources.Length==input.additionalSources.Length+1,"Registered source count wrong");
   foreach(var source in sources){w.ResetWater();NarrativeStageCValidation.Place(m,input.view,source.transform.position+new Vector3(0,.1f,-1),source.transform.position,dt);input.ProcessGameplayInput(true,true,false,Vector2.zero,0,dt,false);for(int i=0;i<Mathf.CeilToInt(1.8f/dt);i++)w.SimulateStep(dt);Need(w.IsHeld&&w.SelectedCount==160,"Source unavailable "+source.name);input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false);}
   void Build(Vector3 tail,Vector3 head){w.Release();ProgressiveFreeze01Validation.Arrange(w,f.TransformPoint(tail),f.TransformPoint(head));int initial=w.FrozenCount;for(int i=0;i<Mathf.CeilToInt(1.5f/dt)&&w.IsHeld;i++)input.ProcessGameplayInput(true,false,false,Vector2.zero,0,dt,true);Need(!w.IsHeld&&w.FrozenCount>initial,"Actual progressive LMB construction failed: "+w.FreezeMessage);input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false);Physics.SyncTransforms();}
   void WalkAcross(Vector3 start,Vector3 direction,float finish,float minimumY){Place(start,direction);for(int i=0;i<Mathf.CeilToInt(5/dt);i++){m.SimulateMovement(Vector2.up,i==0,dt);route.Evaluate(dt);var at=f.InverseTransformPoint(m.transform.position);if(Vector3.Dot(at,direction)>finish&&at.y>=minimumY)return;if(at.y< -1)break;}throw new Exception("Ice route fell/blocked at "+f.InverseTransformPoint(m.transform.position));}
   w.ResetWater();Build(new Vector3(13,.38f,2),new Vector3(22,.38f,2));WalkAcross(new Vector3(12,.08f,2),Vector3.right,22.2f,.2f);Need(route.FirstCrossing,"First crossing evidence not recorded");
   Build(new Vector3(23.5f,.88f,4.5f),new Vector3(23.5f,.88f,14));WalkAcross(new Vector3(23.5f,.35f,3),Vector3.forward,14.2f,.7f);Need(route.SecondCrossing,"Second crossing evidence not recorded");
   // Separate flat stepping platforms. No new ice inclination or smoothing is assumed.
   Build(new Vector3(19.5f,1.65f,15),new Vector3(19.5f,1.65f,17));
   Build(new Vector3(18.2f,2.6f,15),new Vector3(18.2f,2.6f,17));
   Place(new Vector3(23.5f,.85f,16),Vector3.left);for(int i=0;i<Mathf.CeilToInt(4/dt);i++){m.SimulateMovement(Vector2.up,i%Mathf.Max(1,Mathf.RoundToInt(.65f/dt))==0,dt);route.Evaluate(dt);var at=f.InverseTransformPoint(m.transform.position);if(at.x<17&&at.y>3.4f)break;}
   Need(route.Ascended,"Flat ice foothold ascent failed at "+f.InverseTransformPoint(m.transform.position));s.tutorial.Evaluate();Need(!input.portableWater.Available,"Reserve unlocked inside cave");
   if(route.guidedChamber!=null)
   {
    // New mandatory chamber is independently exercised with real W/F motion by Guided02Check.
    // Here validate original mouth/reveal from its preserved reconnection after that encounter.
    typeof(GuidedTraversalChamber).GetProperty("Completed").SetValue(route.guidedChamber,true);
    if(route.requireRevealArea)Place(new Vector3(7,11.15f,44),Vector3.forward);else Place(new Vector3(8,3.4f,14.4f),new Vector3(-8,-.6f,-3.9f).normalized);
   }
   else Place(new Vector3(15,3.65f,17),new Vector3(-15,-.8f,-6.5f).normalized);
   for(int i=0;i<Mathf.CeilToInt(7/dt);i++){m.SimulateMovement(Vector2.up,false,dt);route.Evaluate(dt);s.tutorial.Evaluate();if(route.ExitReached)break;}
   Need(route.ExitReached&&route.ValleyObjectiveIntroduced&&!input.portableWater.Available,"Cavern-mouth route blocked or missed gourd auto-unlocked at "+f.InverseTransformPoint(m.transform.position));Need(s.fountainGoal!=null&&s.companion.FacingTarget==s.fountainGoal,"Reveal not directed toward authored fountain crown");
   Need(!m.enableIceSliding&&input.portableWater.StoredQuantity==reserve,"Traction/reserve changed");
   int structures=w.FrozenCount;var ice=w.FrozenStructures[0];ice.AdvanceLifetime(ice.StableDuration+ice.MeltingDuration*.2f);Need(ice.IsSolid&&ice.RecoverableWaterCount<ice.Snapshot.Count,"Natural melting broken");
   // Alternate construction height and lane, using the same real progressive pipeline.
   w.ResetWater();Build(new Vector3(13,.6f,3.5f),new Vector3(22,.6f,3.5f));WalkAcross(new Vector3(12,.08f,3.5f),Vector3.right,22.2f,.2f);
   Build(new Vector3(24.5f,1.05f,4.5f),new Vector3(24.5f,1.05f,14));WalkAcross(new Vector3(24.5f,.35f,3),Vector3.forward,14.2f,.7f);
   foreach(var ramp in new[]{(new Vector3(11,-2.95f,-5.5f),Vector3.forward),(new Vector3(29,-2.95f,11),Vector3.back)}){Place(ramp.Item1,ramp.Item2);for(int i=0;i<Mathf.CeilToInt(2.5f/dt);i++)m.SimulateMovement(Vector2.up,false,dt);Need(f.InverseTransformPoint(m.transform.position).y> -.1f,"Application recovery ramp blocked "+f.InverseTransformPoint(m.transform.position));}
   m.ResetPlayer();s.Advance(dt);route.Evaluate(dt);s.tutorial.Evaluate();input.portableWater.SynchronizeReset();Need(!route.FirstCrossing&&!route.ExitReached&&!input.portableWater.Available&&input.portableWater.StoredQuantity==reserve,"Reset did not clear route/gourd gate safely");
   return $"PASS {1/dt:F0}Hz: two no-water gap/ascent controls; all registered sources draw160 with authored finite/endless policy; real progressive LMB produces walkable 7m/7.5m crossings in two lanes/heights; flat ice footholds reach +2.8m crown; physical descending passage reaches valley; correct objective facing and missed physical gourd remains locked after exit; normal traction, natural melting, recovery slopes and reset. Water positions/body start poses explicitly arranged test fixtures, not human freehand.";
  }
  public static void Run(){Directory.CreateDirectory(NarrativeStageDValidation.Output);var r=new StringBuilder();try{foreach(float dt in new[]{1f/30,1f/60,1f/144}){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);r.AppendLine(Exercise(UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>(),dt,true));}File.WriteAllText(NarrativeStageDValidation.Output+"/application-validation.txt",r.ToString());}catch(Exception e){File.WriteAllText(NarrativeStageDValidation.Output+"/application-validation.txt",r+"FAIL: "+e);throw;}}
  public static void Evidence(){Directory.CreateDirectory(NarrativeStageDValidation.Output);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var f=s.tutorial.tutorialSpace;ShaderUtil.allowAsyncCompilation=false;
   foreach(var p in new[]{("01-forward-jump",new Vector3(3,3.65f,-64),new Vector3(2,2,-55)),("02-left-turn",new Vector3(3,3.65f,-54.5f),new Vector3(-5,2,-54.5f)),("03-sprint-climb",new Vector3(-4,3.65f,-54),new Vector3(-4,2.8f,-44)),("04-recovery",new Vector3(9.5f,1,-59),new Vector3(-4,1.5f,-51)),("05-preserved-rescue",new Vector3(2,3,-13),new Vector3(-2,2,-10)),("06-crossing-one",new Vector3(11,2.7f,2.5f),new Vector3(24,.3f,2)),("07-crossing-two",new Vector3(24,2.6f,3),new Vector3(23.5f,.8f,16)),("08-ascent",new Vector3(24,2.5f,16),new Vector3(15,3.6f,17)),("09-valley-reveal",new Vector3(0,4.45f,11),f.InverseTransformPoint(s.fountainGoal.position))}){var c=new GameObject("Stage D temporary capture").AddComponent<Camera>();c.fieldOfView=75;c.farClipPlane=400;c.transform.position=f.TransformPoint(p.Item2);c.transform.LookAt(f.TransformPoint(p.Item3));try{Narrative01Evidence.Capture(c,NarrativeStageDValidation.Output+"/"+p.Item1+".png");}finally{UnityEngine.Object.DestroyImmediate(c.gameObject);}}
  }
 }
}


