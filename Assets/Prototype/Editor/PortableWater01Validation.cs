using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype.Editor
{
    public static class PortableWater01Validation
    {
        const BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
        static FirstPersonMotor player;static CharacterController body;static StreamManipulator input;
        static PortableWaterStorage storage;static WaterStream water;static InputActionAsset actions;
        static readonly Vector3 origin=new Vector3(2400,0,2400);
        static readonly StringBuilder report=new StringBuilder();
        static void Need(bool value,string message){if(!value)throw new InvalidOperationException(message);}
        static void Setup(string path,int start=160,int capacity=160)
        {
            if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);
            EditorSceneManager.OpenScene(path);player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();body=player.GetComponent<CharacterController>();input=player.GetComponent<StreamManipulator>();water=input.water;storage=input.portableWater;storage.requireGourdPickup=false;storage.gateWithTutorial=true;
            Need(storage!=null,"Storage not installed: "+path);
            typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(player,null);actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Private).GetValue(player);
            // These fixtures exercise storage in isolation. Shared-key/dialogue priority is
            // exercised with the narrative enabled by Refinement07Validation.
            var narrative=player.GetComponent<CavernRescueOnboarding>();if(narrative!=null)narrative.enabled=false;
            water.Initialize();water.ResetWater();storage.startingQuantity=start;storage.maximumCapacity=capacity;storage.Initialize();
        }
        static void Place(Vector3 at)
        {
            player.ResetPlayer();storage.SynchronizeReset();water.Projectiles.SimulateStep(0);
            body.enabled=false;player.transform.SetPositionAndRotation(at,Quaternion.identity);body.enabled=true;
            input.view.transform.localRotation=Quaternion.identity;Physics.SyncTransforms();body.Move(Vector3.up*.001f);
        }
        static void FreeSpace(float height=.03f)
        {
            storage.gateWithTutorial=false;Place(origin+Vector3.up*height);
            var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Temporary storage validation floor";
            floor.transform.position=origin+Vector3.down*.1f;floor.transform.localScale=new Vector3(100,.2f,100);Physics.SyncTransforms();
        }
        static void Step(float dt,bool draw=false,bool refill=false,bool freeze=false,bool shoot=false,Vector2 move=default,bool jump=false,bool sprint=false,bool motor=true)
        {
            if(motor)player.SimulateMovement(move,jump,dt,sprint);
            input.ProcessBendingInput(false,false,freeze,Vector2.zero,0,dt,shoot,draw,refill);
            water.SimulateStep(dt);
            Need(storage.StoredQuantity>=0&&storage.StoredQuantity<=storage.maximumCapacity,"Reserve out of bounds");
        }
        static void DrawAll(float dt)
        {
            for(int i=0;i<Mathf.CeilToInt(.65f/dt);i++)Step(dt,true);
            Need(storage.StoredQuantity==0&&water.IsHeld,"Reserve failed to draw completely");
        }
        static void AimSource()
        {
            var source=input.source;Place(source.transform.position+new Vector3(0,.1f,-1));input.view.transform.LookAt(source.transform.position);
            Need(input.TryFindSource(new Ray(input.view.transform.position,input.view.transform.forward),out _,out _),"Cannot aim at existing refill source");
        }

        [MenuItem("Aquarius/Portable Water 01/Validate Storage And Accounting")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))return;
            var previous=EditorSceneManager.GetSceneManagerSetup();report.Clear();Directory.CreateDirectory(PortableWater01Builder.Output);
            try
            {
                foreach(string path in new[]{ValleySceneBuilder.ScenePath,IsolatedStartingAreaBuilder.ScenePath})
                {
                    Setup(path);Need(storage.StoredQuantity==160&&storage.maximumCapacity==water.dropletsPerDraw,"Starting reserve/capacity wrong");
                    Need(!storage.Available,"Tutorial starts with usable portable water");
                    Step(1f/60,true,motor:false);Need(storage.StoredQuantity==160&&water.Droplets.Count==0,"Portable water bypasses tutorial gate");
                    var tutorial=storage.tutorial;Place(tutorial.tutorialSpace.TransformPoint(new Vector3(0,4,10)));if(tutorial.traversal!=null){var story=player.GetComponent<CavernRescueOnboarding>();typeof(CavernRescueOnboarding).GetProperty("PowersShared").SetValue(story,true);tutorial.traversal.Evaluate(1f/60);Need(!storage.Available,"High interior position bypassed cavern gate");body.enabled=false;player.transform.position=tutorial.tutorialSpace.TransformPoint(new Vector3(24,.4f,2));body.enabled=true;tutorial.traversal.Evaluate(1f/60);body.enabled=false;player.transform.position=tutorial.tutorialSpace.TransformPoint(new Vector3(24,.9f,16));body.enabled=true;tutorial.traversal.Evaluate(1f/60);body.enabled=false;player.transform.position=tutorial.tutorialSpace.TransformPoint(new Vector3(15,3.7f,17));body.enabled=true;tutorial.traversal.Evaluate(1f/60);// This storage-only fixture arranges completion of the independently tested new chamber.
                    if(tutorial.traversal.guidedChamber!=null)typeof(GuidedTraversalChamber).GetProperty("Completed").SetValue(tutorial.traversal.guidedChamber,true);
                    body.enabled=false;player.transform.position=tutorial.tutorialSpace.TransformPoint(tutorial.traversal.requireRevealArea?tutorial.traversal.revealArea.center:new Vector3(0,4,10));body.enabled=true;tutorial.traversal.Evaluate(1f/60);}tutorial.Evaluate();
                    body.enabled=false;player.transform.position-=Vector3.up*5;body.enabled=true;
                    Need(storage.Available,"Fast tutorial exit/drop does not unlock reserve");
                    player.ResetPlayer();storage.SynchronizeReset();Need(!storage.Available&&storage.StoredQuantity==160,"Tutorial reset gate/reserve wrong");
                    foreach(float dt in new[]{1f/30,1f/60,1f/144})
                    {
                        Setup(path);FreeSpace();DrawAll(dt);Need(water.SelectedCount==160,"Draw changed units with framerate");
                        for(int i=0;i<60;i++)Step(dt,true);Need(water.SelectedCount==160,"Empty reserve emitted more water");
                        for(int i=0;i<Mathf.CeilToInt(.25f/dt);i++)Step(dt,refill:true);
                        Need(storage.StoredQuantity>0&&storage.StoredQuantity<160&&storage.StoredQuantity+water.SelectedCount==160,"Partial return does not conserve quantity");
                        for(int i=0;i<Mathf.CeilToInt(1f/dt);i++)Step(dt,refill:true);
                        Need(storage.StoredQuantity==160&&water.Droplets.Count==0,"Full return duplicated/dropped units");
                        for(int i=0;i<180;i++)water.SimulateStep(dt);Need(water.Droplets.Count==0,"Storage started environmental emission");
                        Setup(path);FreeSpace();int jumps=player.JumpCount;
                        for(int i=0;i<Mathf.CeilToInt(.65f/dt);i++)Step(dt,true,move:Vector2.up,jump:i==0,sprint:true);
                        Need(player.JumpCount>jumps&&player.transform.position.z>origin.z+1&&water.SelectedCount==160&&storage.StoredQuantity==0,"Moving/jumping draw failed");
                        Setup(path);FreeSpace(8);input.view.transform.localRotation=Quaternion.Euler(80,0,0);storage.drawingDistance=1.65f;
                        for(int i=0;i<5;i++)player.SimulateMovement(Vector2.zero,false,dt);
                        Step(dt,true);Need(player.DownwardSpeed>0&&water.SelectedCount>0,"Cannot draw during actual fall");
                        int count=water.SelectedCount;Step(dt,true,freeze:true);
                        Need(water.FrozenCount==1&&water.FrozenStructures[0].IsSolid&&storage.StoredQuantity+count==160,"Airborne manual freeze failed: "+water.FreezeMessage);
                    }
                    report.AppendLine("PASS: "+path+" starts with finite 160-unit reserve, tutorial gate/relock works; 30/60/144 Hz full draw, empty guiding, partial/full return, moving/sprinting/jumping draw and actual falling draw/manual underfoot freeze conserve quantity. No automatic emergency platform.");
                }
                string valley=ValleySceneBuilder.ScenePath;
                Setup(valley,0);FreeSpace();Step(1f/60,true);Need(!water.IsHeld&&water.Droplets.Count==0,"Empty gourd created water");
                AimSource();storage.gateWithTutorial=false;
                for(int i=0;i<15;i++)Step(1f/60,refill:true,motor:false);
                Need(storage.StoredQuantity>=39&&storage.StoredQuantity<=40&&water.Droplets.Count==0,"Partial source refill wrong");
                for(int i=0;i<90;i++)Step(1f/60,refill:true,motor:false);
                Need(storage.StoredQuantity==160&&storage.Status=="Full"&&water.Droplets.Count==0,"Full source refill overflow or creates liquid");
                Setup(valley,0,400);FreeSpace();AimSource();storage.gateWithTutorial=false;input.source.limitDraws=true;input.source.drawLimit=2;input.source.ResetDraws();
                for(int i=0;i<240;i++)Step(1f/60,refill:true,motor:false);
                Need(storage.StoredQuantity==320&&input.source.DrawsRemaining==0,"Refill bypasses finite source allowance");
                report.AppendLine("PASS: empty/partial/full refilling uses existing aimed sources without spawning liquid; source stock is honored (two finite draws authorize 320 units), capacity never overflows. Defaults remain endless sources.");

                Setup(valley);FreeSpace(5);water.BeginSource(origin+new Vector3(0,6,3));for(int i=0;i<180;i++)water.SimulateStep(1f/90);
                Vector3 guide=water.SmoothedTarget,head=water.Droplets[0].position;
                storage.ProcessStorageInput(true,false,1f/60);
                Need(water.SelectedCount>160&&storage.StoredQuantity+water.SelectedCount==320&&water.SmoothedTarget==guide&&water.Droplets[0].position==head,"Adding portable water resets existing head/guide or duplicates");
                Setup(valley);FreeSpace(5);water.dropletBudget=64;water.AddControlledWater(63,origin+new Vector3(0,6,3));
                storage.ProcessStorageInput(true,false,1f/60);Need(water.Droplets.Count==64&&storage.StoredQuantity==159,"Budget draw charged wrong amount");
                for(int i=0;i<20;i++)storage.ProcessStorageInput(true,false,1f/60);Need(storage.StoredQuantity==159,"Blocked full budget spends reserve");
                report.AppendLine("PASS: adding reserve to an existing held selection preserves its head/guide and exact total; active-water limit accepts/charges only available slots, repeated blocked input spends nothing.");
                Setup(valley);FreeSpace(5);
                var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=input.view.transform.position+Vector3.forward*1.3f;wall.transform.localScale=new Vector3(4,4,.2f);Physics.SyncTransforms();
                Step(1f/60,true,motor:false);Need(storage.StoredQuantity==160&&water.Droplets.Count==0,"Portable draw spawns through wall or spends blocked reserve");
                UnityEngine.Object.DestroyImmediate(wall);
                for(int i=0;i<40;i++)
                {
                    Step(1f/60,true,motor:false);Step(1f/60,true,refill:true,motor:false);Step(1f/60,motor:false);
                    Need(storage.StoredQuantity+water.Droplets.Count==160,"Rapid draw/return/release duplicated water");
                }
                report.AppendLine("PASS: new-mass spawn respects clear space and line of sight; blocked attempts spend nothing. Rapid draw/return/release sequences preserve the original total.");

                Setup(valley);FreeSpace(5);DrawAll(1f/60);
                input.ProcessBendingInput(false,false,false,Vector2.zero,0,1f/60,true,true,false);
                Need(water.Projectiles.ActiveCount==1&&water.Projectiles.InFlightWaterQuantity==40&&water.SelectedCount==120,"Portable projectile consumption wrong");
                input.ProcessBendingInput(false,false,true,Vector2.zero,0,1f/60,true,true,true);
                Need(water.FrozenCount==1&&water.FrozenStructures[0].Snapshot.Count==120&&storage.StoredQuantity==0,"Freeze/return/shoot priority duplicates water");
                var ice=water.FrozenStructures[0];ice.AdvanceLifetime(17.5f);Need(ice.RecoverableWaterCount==30,"Melting accounting wrong");
                Need(water.Melt(ice)&&water.Droplets.Count==30&&water.BeginPickup(0),"Cannot recover portable meltwater");
                for(int i=0;i<60;i++)storage.ProcessStorageInput(false,true,1f/60);
                Need(storage.StoredQuantity==30&&water.Droplets.Count==0,"Returning melted remainder duplicates initial water");
                water.Projectiles.SimulateStep(5);Need(storage.StoredQuantity==30,"Projectile expiration refills reserve");
                for(int i=0;i<60;i++)Step(1f/60,true);Need(storage.StoredQuantity==0,"Recovered reserve cannot draw again");
                Need(water.FreezeHeld(),"Recovered water freeze failed");water.FrozenStructures[0].AdvanceLifetime(31);
                Need(storage.StoredQuantity==0&&water.Droplets.Count==0&&water.FrozenCount==0,"Natural ice expiration refills reserve or leaves mass");
                report.AppendLine("PASS: 160 stored -> 40 projectile + 120 frozen -> 30 recoverable after half cross-section melt; return stores exactly 30. Projectile/natural ice expiration never refill storage. F has priority over return/draw/shoot.");

                Setup(valley);FreeSpace(5);storage.initialDrawQuantity=40;storage.drawingRate=1;Step(1f/60,true);
                Need(storage.StoredQuantity==120&&water.Droplets.Count==40,"Reset accounting fixture wrong");
                player.ResetPlayer();storage.SynchronizeReset();Need(storage.StoredQuantity==120&&water.Droplets.Count==40&&!water.IsHeld,"R reset duplicates reserve or loses released mass");
                body.enabled=false;player.transform.position=new Vector3(0,-100,0);body.enabled=true;
                typeof(FirstPersonMotor).GetMethod("Update",Private).Invoke(player,null);storage.SynchronizeReset();Need(storage.StoredQuantity==120,"Out-of-bounds refills gourd");
                Setup(valley);Need(storage.StoredQuantity==160&&water.Droplets.Count==0,"Scene restart did not restore starting state");
                report.AppendLine("PASS: manual/out-of-bounds reset aborts portable action but retains remaining reserve, preventing duplication with surviving water/ice. Scene reload restores starting reserve with fresh world state.");
                report.AppendLine("MANUAL: Q/E comfort, clear-space restriction, mid-air reaction timing/freehand footholds, HUD readability, audio-free state feedback and target-machine FPS require playtesting. Gourd model/quest/progressive freezing/automatic platforms are absent. Deck inclination correction remains banked.");
            }
            catch(Exception e){report.AppendLine("FAIL: "+e);Debug.LogException(e);}
            finally
            {
                if(water!=null)water.ResetWater();if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);
                File.WriteAllText(PortableWater01Builder.Output+"/validation.txt",report.ToString());Debug.Log(report.ToString());if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);
            }
        }
    }
}
