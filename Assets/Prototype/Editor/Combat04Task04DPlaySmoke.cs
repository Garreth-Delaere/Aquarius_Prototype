using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    [InitializeOnLoad]
    public static class Combat04Task04DPlaySmoke
    {
        const string Key="Aquarius.Task04D.Smoke.";
        static string Output=>Combat04Task04D.Output;
        static Combat04Task04DPlaySmoke(){EditorApplication.update+=Tick;}
        static void Set(object owner,string name,object value)=>owner.GetType().GetProperty(name).SetValue(owner,value);
        static void Require(bool condition,string message){if(!condition)throw new Exception(message);}
        public static void Start()
        {
            Directory.CreateDirectory(Output);
            File.WriteAllText(Output+"/playmode-smoke.txt","Actual Unity Play Mode frames; programmatic skip/fatal damage, not physical keyboard or human freehand.\n");
            File.WriteAllText(Output+"/playmode-trace.csv","cycle,frame,dead,phase,fade,timeScale,audioGain,cameraDrop\n");
            EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            SessionState.SetFloat(Key+"originalScale",Time.timeScale);SessionState.SetFloat(Key+"originalAudio",AudioListener.volume);
            SessionState.SetBool(Key+"active",true);SessionState.SetInt(Key+"stage",0);SessionState.SetInt(Key+"cycle",0);
            SessionState.SetFloat(Key+"start",(float)EditorApplication.timeSinceStartup);
            EditorApplication.isPlaying=true;
        }
        static void Arm(CavernRescueOnboarding s,CombatSurvival hp)
        {
            Set(hp.encounter,"Running",true);Set(hp.encounter,"HasBegun",true);Set(hp.encounter,"SeenIntroduction",true);
            Set(hp.encounter,"Stage",WitheredEncounter.EncounterStage.Pursuit);
            Require(hp.TryDamage(1000,s.player.transform.position+Vector3.forward),"actual fatal input rejected");
            SessionState.SetBool(Key+"sawSlow",false);SessionState.SetBool(Key+"sawBlack",false);SessionState.SetBool(Key+"sawAwake",false);
            SessionState.SetInt(Key+"stage",1);SessionState.SetInt(Key+"lastFrame",-1);
        }
        static void Tick()
        {
            if(!SessionState.GetBool(Key+"active",false))return;
            try
            {
                if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"start",0)>100)throw new Exception("Play Mode smoke timeout");
                int stage=SessionState.GetInt(Key+"stage",0);
                if(stage==3&&!EditorApplication.isPlaying)
                {
                    SessionState.SetBool(Key+"active",false);
                    File.AppendAllText(Output+"/playmode-smoke.txt","PASS two real-frame faint/awake cycles, retained progression/resources, global state restoration and safe retry support.\n");
                    EditorApplication.Exit(0);return;
                }
                if(!EditorApplication.isPlaying||EditorApplication.isCompiling||Time.frameCount<5)return;
                var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();if(s==null)return;
                var hp=s.player.GetComponent<CombatSurvival>();
                if(stage==0)
                {
                    Require(s.SkipFullTutorial(),"opening tutorial skip failed in Play Mode");
                    typeof(PortableWaterStorage).GetMethod("SpendForConstruction",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(s.bending.portableWater,new object[]{23});
                    SessionState.SetInt(Key+"reserve",s.bending.portableWater.StoredQuantity);SessionState.SetInt(Key+"reset",s.player.ResetVersion);
                    Time.timeScale=.8f;AudioListener.volume=.63f;Arm(s,hp);return;
                }
                if(stage==2)
                {
                    if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Key+"finished",0)<1.3f)return;
                    Require(Mathf.Abs(s.player.transform.position.y-hp.revivalPoint.position.y)<.5f,"retry point does not support native standing");
                    Arm(s,hp);return;
                }
                if(SessionState.GetInt(Key+"lastFrame",-1)==Time.frameCount)return;
                SessionState.SetInt(Key+"lastFrame",Time.frameCount);
                int cycle=SessionState.GetInt(Key+"cycle",0);
                File.AppendAllText(Output+"/playmode-trace.csv",FormattableString.Invariant($"{cycle},{Time.frameCount},{hp.IsDead},{hp.CurrentFaintStage},{hp.FadeOpacity},{Time.timeScale},{AudioListener.volume},{s.cameraOwner.CombatCameraOffset.y}\n"));
                if(hp.IsDead)
                {
                    Require(s.player.ExternalInputBlocked&&s.bending.ExternalInputBlocked&&s.look.ExternalInputBlocked,"native presentation/input owner was overwritten");
                    if(Time.timeScale<.7f&&Time.timeScale>0)SessionState.SetBool(Key+"sawSlow",true);
                    if(hp.FadeOpacity>.995f)SessionState.SetBool(Key+"sawBlack",true);
                    if(hp.CurrentFaintStage==CombatSurvival.FaintStage.Awakening)
                    {
                        Require(hp.Health==hp.maximumHealth&&!hp.TryDamage(1,s.player.transform.position),"awakening accepts damage");
                        SessionState.SetBool(Key+"sawAwake",true);
                    }
                    return;
                }
                Require(SessionState.GetBool(Key+"sawSlow",false)&&SessionState.GetBool(Key+"sawBlack",false)&&SessionState.GetBool(Key+"sawAwake",false),"native loop skipped a required presentation phase");
                Require(Mathf.Abs(Time.timeScale-.8f)<.00001f&&Mathf.Abs(AudioListener.volume-.63f)<.00001f,"time/audio not restored after native updates/hit-stop");
                Require(!s.player.ExternalInputBlocked&&!s.bending.ExternalInputBlocked&&!s.look.ExternalInputBlocked&&s.cameraOwner.CombatCameraOffset==Vector3.zero,"native controls/camera remained locked");
                Require(s.PowersShared&&s.FullTutorialSkipped&&s.bending.portableWater.GourdAcquired&&s.bending.portableWater.StoredQuantity==SessionState.GetInt(Key+"reserve",-1)&&s.player.ResetVersion==SessionState.GetInt(Key+"reset",-1),"native respawn reset powers, inventory or tutorial");
                Require(hp.RevivalCount==cycle+1,"native transition relocated multiple times");
                File.AppendAllText(Output+"/playmode-smoke.txt","PASS native cycle "+cycle+"\n");
                if(cycle==0)
                {
                    SessionState.SetInt(Key+"cycle",1);SessionState.SetInt(Key+"stage",2);
                    SessionState.SetFloat(Key+"finished",(float)EditorApplication.timeSinceStartup);return;
                }
                Time.timeScale=SessionState.GetFloat(Key+"originalScale",1);AudioListener.volume=SessionState.GetFloat(Key+"originalAudio",1);
                SessionState.SetInt(Key+"stage",3);EditorApplication.isPlaying=false;
            }
            catch(Exception ex)
            {
                File.AppendAllText(Output+"/playmode-smoke.txt","FAIL "+ex+"\n");SessionState.SetBool(Key+"active",false);
                foreach(var hp in UnityEngine.Object.FindObjectsByType<CombatSurvival>(FindObjectsSortMode.None))hp.CancelFainting();
                Time.timeScale=SessionState.GetFloat(Key+"originalScale",1);AudioListener.volume=SessionState.GetFloat(Key+"originalAudio",1);
                EditorApplication.Exit(1);
            }
        }
    }
}
