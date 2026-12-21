using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Aquarius.Prototype.Editor
{
    [InitializeOnLoad]
    public static class CoreMechanics09BPlaySmoke
    {
        const string Key="Aquarius.CoreMechanics09B.Smoke.";
        static string Output=>CoreMechanics09B.O;
        static CoreMechanics09BPlaySmoke(){EditorApplication.update+=Tick;}
        static void Check(bool yes,string message){if(!yes)throw new Exception(message);File.AppendAllText(Output+"/playmode-smoke.txt","PASS "+message+"\n");}
        public static void Start()
        {
            Directory.CreateDirectory(Output);File.WriteAllText(Output+"/playmode-smoke.txt","Actual Unity Play Mode frames/physics and scene restart; programmatic tutorial skip, positioning and E/Space entry methods. Focus is supplied to narrative advancement because the hidden batch Game view is unfocused. Not physical keyboard or human freehand.\n");
            File.WriteAllText(Output+"/prop-rest.txt","");File.WriteAllText(Output+"/playmode-trace.csv","frame,stage,name,controlLock,health,gourd\n");
            var scenes=EditorBuildSettings.scenes.ToList();if(!scenes.Any(x=>x.path==ValleySceneBuilder.ScenePath&&x.enabled)){scenes.Add(new EditorBuildSettingsScene(ValleySceneBuilder.ScenePath,true));EditorBuildSettings.scenes=scenes.ToArray();}
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);SessionState.SetBool(Key+"feedbackDone",false);SessionState.SetBool(Key+"waited",false);SessionState.SetBool(Key+"capture",false);SessionState.SetBool(Key+"active",true);SessionState.SetInt(Key+"step",0);SessionState.SetFloat(Key+"start",(float)EditorApplication.timeSinceStartup);EditorApplication.isPlaying=true;
        }
        static void E(CavernRescueOnboarding s){File.AppendAllText(Output+"/playmode-smoke.txt","E context: player="+s.player.transform.position+" spirit="+s.spirit.position+" camera="+s.bending.view.transform.position+" pickup="+s.fountainChapter.CanPickUp+" place="+s.fountainChapter.CanPlace+" blocked="+s.ControlsLocked+"\n");s.ProcessInteractionInput(false);var defence=s.player.GetComponent<PlayerDefence>();int shoves=defence.ShoveCount;defence.ProcessShovePress();Check(s.InteractionPressConsumed&&defence.ShoveCount==shoves,"native contextual E begins fountain interaction without also shoving");}
        static void Tick()
        {
            if(!SessionState.GetBool(Key+"active",false))return;
            try
            {
                if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"start",0)>110)throw new Exception("Fountain native smoke timeout");
                if(SessionState.GetInt(Key+"step",0)==7&&!EditorApplication.isPlaying){SessionState.SetBool(Key+"active",false);EditorApplication.Exit(0);return;}
                if(!EditorApplication.isPlaying||EditorApplication.isCompiling||Time.frameCount<5)return;
                if(SessionState.GetInt(Key+"frame",-1)==Time.frameCount)return;SessionState.SetInt(Key+"frame",Time.frameCount);
                var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();if(s==null)return;var c=s.fountainChapter;var hp=s.player.GetComponent<CombatSurvival>();int step=SessionState.GetInt(Key+"step",0);
                // Hidden batch Play Mode has no focused Game view. Inject only that focus condition;
                // real frame time, physics, narrative E arbitration, effects and scene reload remain native.
                if(!Application.isFocused){s.Advance(Time.unscaledDeltaTime,true);c.Advance(Time.unscaledDeltaTime,true);}
                File.AppendAllText(Output+"/playmode-trace.csv",$"{Time.frameCount},{c.Stage},{c.NameRevealed},{s.ControlsLocked},{hp.Health},{s.bending.portableWater.StoredQuantity}\n");
                if(step==0&&!SessionState.GetBool(Key+"feedbackDone",false)){
                    var feel=s.player.GetComponent<WaterGameFeel>();feel.ResetFeedback();int count=feel.HardCameraBurstCount;int stops=feel.HitstopCount;Time.timeScale=.75f;
                    for(int i=0;i<16;i++)feel.HardWaterImpact(s.player.transform.position+Vector3.forward*3,Vector3.right,1);
                    Check(Time.timeScale==0&&feel.HitstopCount==stops+1&&feel.HardCameraBurstCount==count+1,"actual Play Mode hard hitstop and camera gate coalesce sixteen group hits");
                    SessionState.SetFloat(Key+"feedbackUntil",Time.unscaledTime+.16f);SessionState.SetInt(Key+"step",-1);return;
                }
                if(step==-1){
                    if(Time.unscaledTime<SessionState.GetFloat(Key+"feedbackUntil",0))return;
                    var feel=s.player.GetComponent<WaterGameFeel>();Check(Mathf.Approximately(Time.timeScale,.75f)&&!feel.StoppingTime,"real unscaled frames restore pre-impact timescale after short hitstop");
                    feel.HardWaterImpact(s.player.transform.position,Vector3.left,1);Check(Time.timeScale==0,"next separate impact can pause briefly again");feel.ResetFeedback();Check(Mathf.Approximately(Time.timeScale,.75f)&&feel.CameraOffset==Vector3.zero,"feedback reset during stop restores timescale and camera");Time.timeScale=1;
                    SessionState.SetBool(Key+"feedbackDone",true);SessionState.SetInt(Key+"step",0);return;
                }
                if(step==0)
                {
                    Check(s.SkipFullTutorial(),"native opening skip grants abilities/gourd without completing chapter");Check(s.bending.portableWater.bankedForNow&&!s.bending.portableWater.Available&&!s.bending.portableWater.GourdAcquired,"native tutorial skip leaves gourd banked and storage unavailable");Check(!c.NameRevealed&&!c.OwnsPresentation,"no premature ending/name on skip");Check(s.education.MomentumIntroduced&&s.player.GetComponent<MechanicCues>().HasShownControl("precision"),"native tutorial skip includes momentum and Ctrl controls");
                    var w=s.bending.water;var comparison=w.GetComponent<WaterResearchComparison>();Check(comparison!=null&&comparison.variant>=WaterResearchComparison.Variant.A_Droplets,"saved water appearance is retained with09A active");s.bending.PreparePortableDraw(4,out var origin);w.AddControlledWater(160,origin);s.look.ExternalCursorReleased=false;
                    var before=s.player.transform.rotation;s.look.ApplyLookDelta(new Vector2(30,0),true,1f/60);
                    Check(!s.look.CameraLocked&&Quaternion.Angle(before,s.player.transform.rotation)>.1f,"native09A Ctrl retains ordinary look rather than camera lock");
                    s.bending.ProcessExperimentalInput(false,false,false,Vector2.zero,0,1f/60);Check(w.IsHeld&&w.SelectedCount==160,"native09A water remains acquired without holding RMB");
                    var horizontal=s.player.GetComponent<HorizontalWaterControl>();Check(horizontal!=null&&horizontal.Active,"native09B horizontal mapping starts active with controlled water");float oldDepth=horizontal.Depth,y=horizontal.GuidePosition.y;
                    for(int k=0;k<8;k++){s.bending.ProcessExperimentalInput(false,false,false,Vector2.up*20,0,1f/60);w.SimulateStep(1f/60);}
                    Check(horizontal.Depth>oldDepth&&Mathf.Abs(horizontal.GuidePosition.y-y)<.001f,"native vertical mouse drives depth while preserving plane height");float pitch=s.look.Pitch;s.look.ApplyLookDelta(Vector2.up*200,false,1f/60);Check(Mathf.Abs(s.look.Pitch-pitch)<=horizontal.maximumPitchSpeed/60+.001f,"native held mouse Y cannot cause unrestricted camera pitch");s.bending.ProcessExperimentalInput(false,false,false,Vector2.zero,1,1f/60);Check(horizontal.GuidePosition.y>y+.8f,"native scroll raises world height");
                    s.bending.ProcessExperimentalInput(true,false,false,Vector2.zero,0,1f/60);Check(!w.IsHeld&&!s.player.GetComponent<TargetDirectedBending>().IsLocked,"native second RMB releases water and target state");
                    w.ResetWater();s.look.ResetPitch();Check(!w.CombatGuidanceActive,"native water reset clears scoped combat guidance");

                    SessionState.SetInt(Key+"reserve",s.bending.portableWater.StoredQuantity);
                    var e=hp.encounter;SpiritFountain01Validation.Pose(s,new Vector3(7,.05f,-26),new Vector3(7,4,20));e.GetType().GetProperty("HasBegun").SetValue(e,true);e.GetType().GetProperty("Stage").SetValue(e,WitheredEncounter.EncounterStage.Pursuit);e.GetType().GetProperty("Running").SetValue(e,true);e.atmosphere.Apply(1);e.journey.BeginJourney();
                    SpiritFountain01Validation.Pose(s,new Vector3(-3,9,15),new Vector3(16,8,12));SessionState.SetFloat(Key+"stageUntil",Time.unscaledTime+.55f);SessionState.SetInt(Key+"step",-2);return;
                }
                if(step==-2){if(Time.unscaledTime<SessionState.GetFloat(Key+"stageUntil",0))return;Check(hp.encounter.journey.Started&&hp.encounter.journey.Emitted(0)>0,"actual Play Mode activates localized lower emergence from the authored profile");var tree=UnityEngine.Object.FindObjectsByType<WaterBreakableTree>(FindObjectsSortMode.None).OrderBy(t=>t.transform.position.z).First();var savedStory=tree.story;tree.story=null;var contact=WaterContactCapsule.From(tree.contacts[0]);var water=s.bending.water;water.ResetWater();water.AddControlledWater(160,(contact.Bottom+contact.Top)*.5f);CoreMechanics08B.Motion(water,(contact.Bottom+contact.Top)*.5f,Vector3.right*10);int cameraBursts=s.player.GetComponent<WaterGameFeel>().HardCameraBurstCount;tree.Simulate(.08f);Check(tree.Broken&&tree.BreakCount==1&&water.SelectedCount==160,"actual Play Mode water contact breaks tree once without consuming water");Check(s.player.GetComponent<WaterGameFeel>().HardCameraBurstCount==cameraBursts&&tree.fragments.FlyingCount<=2,"tree feedback avoids hard camera burst and respects environmental fragment cap");foreach(var mode in new[]{WaterResearchComparison.Variant.A_Droplets,WaterResearchComparison.Variant.B_Continuous,WaterResearchComparison.Variant.C_Hybrid}){var comparison=water.GetComponent<WaterResearchComparison>();comparison.variant=mode;water.GetComponent<WaterDropletRenderer>().Show(water);Check(water.SelectedCount==160&&tree.BreakCount==1,"native live render switch "+mode+" retains quantity and one environmental break");}water.GetComponent<WaterResearchComparison>().variant=WaterResearchComparison.Variant.B_Continuous;water.ResetWater();tree.story=savedStory;SpiritFountain01Validation.Pose(s,new Vector3(22,31.05f,101),new Vector3(30,38,101));SessionState.SetFloat(Key+"stageUntil",Time.unscaledTime+.55f);SessionState.SetInt(Key+"step",-3);return;}
                if(step==-3){if(Time.unscaledTime<SessionState.GetFloat(Key+"stageUntil",0))return;Check(hp.encounter.journey.CurrentRegion==3&&hp.encounter.journey.Alive(3)>=3&&hp.Health>0,"actual Play Mode begins fountain-foot pressure without a kill gate");Check(hp.encounter.population.Where(g=>g.gameObject.activeSelf&&!g.Defeated).All(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard),"actual Play Mode stages contain standards only");SpiritFountain01Validation.Pose(s,s.fountainGoal.position+new Vector3(0,.02f,-2.8f),c.waterContact.position);SessionState.SetInt(Key+"step",1);return;}
                if(step==1&&c.Stage==SpiritFountainChapter.ChapterStage.Ready)
                {
                    if(!SessionState.GetBool(Key+"waited",false)){SessionState.SetBool(Key+"waited",true);SessionState.SetFloat(Key+"waitUntil",Time.unscaledTime+2.5f);return;}
                    if(Time.unscaledTime<SessionState.GetFloat(Key+"waitUntil",0))return;
                    Check(!s.ControlsLocked&&c.RejuvenationCount==0&&s.ObjectiveText=="Speak to the water spirit","native spirit waits beside fountain until deliberate E");
                    s.bending.view.transform.LookAt(s.spirit.position);Narrative01Evidence.Capture(s.bending.view,Output+"/native-waiting.png");E(s);
                    Check(c.Stage==SpiritFountainChapter.ChapterStage.Placing&&!c.CarryingSpirit,"native E initiates independent water entry without pickup");SessionState.SetInt(Key+"step",3);return;
                }
                if(step==3)
                {
                    if(c.Stage==SpiritFountainChapter.ChapterStage.Rejuvenating&&c.rejuvenation.Progress>.48f&&!SessionState.GetBool(Key+"capture",false))
                    {SessionState.SetBool(Key+"capture",true);Narrative01Evidence.Capture(s.bending.view,Output+"/native-rejuvenation.png");}
                    if(c.Stage!=SpiritFountainChapter.ChapterStage.Gratitude)return;
                    Check(c.RejuvenationCount==1&&!c.NameRevealed&&c.rejuvenation.AcquisitionCount==1,"native full recovery completes exactly once before naming");
                    for(int i=0;i<4;i++){c.ProcessDialogueInput(false,true,1f/60);c.ProcessDialogueInput(true,true,1f/60);}
                    Check(c.NameRevealed&&c.Stage==SpiritFountainChapter.ChapterStage.Quiet&&!s.ControlsLocked,"native Umi reveal leads to freely controllable lookout pause");SessionState.SetInt(Key+"step",4);return;
                }
                if(step==4&&c.Stage==SpiritFountainChapter.ChapterStage.Farewell){c.SkipDialogue();SessionState.SetInt(Key+"step",5);return;}
                if(step==5&&c.Stage==SpiritFountainChapter.ChapterStage.Complete)
                {
                    Check(c.CompletionOpacity==1&&s.look.ExternalInputBlocked&&s.bending.portableWater.StoredQuantity==SessionState.GetInt(Key+"reserve",-1),"native completion locks input and conserves water");
                    var props=UnityEngine.Object.FindObjectsByType<WaterResponsiveProp>(FindObjectsSortMode.None);var caveRoot=GameObject.Find(CoreMechanics07.RootName).transform;var cave=props.Where(p=>p.transform.IsChildOf(caveRoot)).ToArray();var outdoor=props.Except(cave).ToArray();
                    Check(cave.Length==6&&cave.All(p=>p.GetComponent<Rigidbody>().IsSleeping()&&p.SampleCount==0),"approved distant cave props remain sleeping without liquid polling");
                    int scans=props.Sum(p=>p.SampleCount);foreach(var prop in props)prop.Sample(.08f);Check(props.Sum(p=>p.SampleCount)==scans,"distant/blocked outdoor props stop polling after traversal; earlier nearby samples are permitted");
                    foreach(var prop in outdoor)File.AppendAllText(Output+"/prop-rest.txt",prop.name+" asleep="+prop.GetComponent<Rigidbody>().IsSleeping()+" speed="+prop.GetComponent<Rigidbody>().linearVelocity.magnitude+" scans="+prop.SampleCount+" position="+prop.transform.position+"\n");
                    Check(outdoor.Count(p=>p.GetComponent<Rigidbody>().IsSleeping())>=12,"at least twelve outdoor props reach supported rest by chapter completion");SessionState.SetInt(Key+"step",6);c.RestartChapter();return;
                }
                if(step==6&&c.Stage==SpiritFountainChapter.ChapterStage.Travelling)
                {
                    Check(!s.PowersShared&&!c.NameRevealed&&!s.bending.portableWater.GourdAcquired&&s.Phase==CavernRescueOnboarding.RescuePhase.Awakening,"actual scene restart returns to a fresh opening with no ending state");
                    Check(s.SkipFullTutorial()&&s.PowersShared&&!c.OwnsPresentation,"tutorial skip remains functional after chapter restart");Check(s.player.GetComponent<HorizontalWaterControl>().enabled,"scene restart preserves09B configuration");Check(UnityEngine.Object.FindObjectsByType<WaterResponsiveProp>(FindObjectsSortMode.None).Length==24,"restart recreates six cave/eighteen outdoor props without duplicates");
                    Check(UnityEngine.Object.FindObjectsByType<WaterBreakableTree>(FindObjectsSortMode.None).Length==5&&UnityEngine.Object.FindObjectsByType<WaterBreakableTree>(FindObjectsSortMode.None).All(t=>!t.Broken),"chapter restart restores five intact optional trees");SessionState.SetInt(Key+"step",7);EditorApplication.isPlaying=false;
                }
            }
            catch(Exception ex){File.AppendAllText(Output+"/playmode-smoke.txt","FAIL "+ex+"\n");SessionState.SetBool(Key+"active",false);EditorApplication.Exit(1);}
        }
    }
}
