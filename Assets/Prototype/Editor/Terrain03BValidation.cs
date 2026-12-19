using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
namespace Aquarius.Prototype.Editor
{
 public static class Terrain03BValidation
 {
  public const string Output="Builds/Terrain03B";
  public static CavernRescueOnboarding Setup(){var s=Frozone03Validation.SetupChamber();s.enabled=true;s.fountainChapter.Initialize();s.player.GetComponent<CombatSurvival>().Initialize();s.player.GetComponent<CombatSurvival>().encounter.Initialize();s.SkipFullTutorial();s.enabled=false;s.player.ExternalInputBlocked=false;return s;}
  public static void Diagnose()
  {
   Directory.CreateDirectory(Output);File.WriteAllText(Output+"/before.txt","Native CharacterController, arranged repeated Space presses every.2s. Not human freehand.\n");
   foreach(float a in new[]{45f,55f,65f,70f,78f,82f,85f})foreach(bool assistance in new[]{false,true})Ramp(a,assistance,"before");
   var s=Setup();File.AppendAllText(Output+"/before.txt","Serialized motor: speed="+s.player.walkingSpeed+" sprint="+s.player.sprintSpeed+" jump="+s.player.jumpHeight+" slope="+s.player.slopeLimit+" radius="+s.player.GetComponent<CharacterController>().radius+" ledgeRise="+s.player.GetComponent<PlayerLedgeClimb>().maximumRise+" reach="+s.player.GetComponent<PlayerLedgeClimb>().forwardReach+"\n");
   var lines=new System.Collections.Generic.List<string>();foreach(var c in UnityEngine.Object.FindObjectsByType<MeshCollider>(FindObjectsSortMode.None).Where(c=>c.transform.position.z> -34&&c.sharedMesh!=null))if(c.name.Contains("buttress")||c.name.Contains("spire")||c.name.Contains("ridge")||c.name.Contains("shoulder")||c.name.Contains("outcrop")||c.name.Contains("continuous valley"))lines.Add(c.name+" tris="+c.sharedMesh.triangles.Length/3+" convex="+c.convex+" bounds="+c.bounds);
   File.WriteAllLines(Output+"/collider-inspection.txt",lines);
  }
  public static void CheckRamps()
  {
   Directory.CreateDirectory(Output);File.WriteAllText(Output+"/after.txt","Qualified support; native controller, arranged inputs, not human freehand.\n");
   foreach(float a in new[]{30f,45f,55f,65f,70f,78f,82f,85f})foreach(bool assistance in new[]{false,true})Ramp(a,assistance,"after");
  }

  public static void Focused()
  {
   Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Native collision with arranged inputs. Not human freehand.\n");failures=0;
   Group("footprints",Footprints);Group("ground",GroundMovement);Group("catch",CatchBudget);Group("meshes",InspectMeshes);Group("rocks",RealRocks);
   if(failures>0)throw new Exception(failures+" focused groups failed");
  }

  public static void IceRoutes()
  {
   Directory.CreateDirectory(Output);File.WriteAllText(Output+"/ice-routes.txt","");int errors=0;
   foreach(var test in new (string,Action)[]{("final ascent",SpiritFountain01Validation.AscentOnly),("cave freeform",CoreRefocus01Validation.Chamber),("buttress",()=>typeof(Terrain03Validation).GetMethod("Shelf",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,null))})
   {
    try{test.Item2();File.AppendAllText(Output+"/ice-routes.txt","PASS "+test.Item1+"\n");}catch(Exception e){errors++;File.AppendAllText(Output+"/ice-routes.txt","FAIL "+test.Item1+" "+e+"\n");var m=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();var body=m.GetComponent<CharacterController>();var at=m.transform.position;
     File.AppendAllText(Output+"/ice-routes.txt","stalled at="+at+" hasWalkable="+m.HasWalkableGround+" nativeBelow="+body.isGrounded+" slope="+body.slopeLimit+" step="+body.stepOffset+" skin="+body.skinWidth+" centre="+body.center+" height="+body.height+" radius="+body.radius+" normal="+m.LastGroundNormal+" ground="+m.GroundCollider+"\n");
     foreach(var hit in Physics.RaycastAll(at+Vector3.up,Vector3.down,2,~0,QueryTriggerInteraction.Ignore))File.AppendAllText(Output+"/ice-routes.txt","centre ray: "+hit.collider.name+" at="+hit.point+" normal="+hit.normal+"\n");
    }
   }
   if(errors>0)throw new Exception(errors+" ice routes failed");
  }

  // Test-only sculpting of existing paid water. No water added and no world geometry changed.
  public static void LiftArrangedCurve(WaterStream water,Vector3 tail,Vector3 head,float height)
  {
   const System.Reflection.BindingFlags f=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
   var selected=(System.Collections.Generic.List<int>)typeof(WaterStream).GetField("selected",f).GetValue(water);
   var drops=(System.Collections.Generic.List<WaterStream.Droplet>)water.Droplets;
   for(int k=0;k<selected.Count;k++){int i=selected[k];var d=drops[i];d.position+=Vector3.up*(Mathf.Sin(Mathf.PI*k/Mathf.Max(1f,selected.Count-1))*height);drops[i]=d;}
   var guide=(System.Collections.Generic.List<Vector3>)typeof(WaterStream).GetField("guide",f).GetValue(water);
   var distances=(System.Collections.Generic.List<float>)typeof(WaterStream).GetField("distances",f).GetValue(water);guide.Clear();distances.Clear();float length=0;
   for(int i=0;i<=24;i++){float t=i/24f;var point=Vector3.Lerp(tail,head,t)+Vector3.up*(Mathf.Sin(Mathf.PI*t)*height);if(i>0)length+=Vector3.Distance(point,guide[i-1]);guide.Add(point);distances.Add(length);}
   if(length>water.maximumStreamLength)throw new Exception("Arranged clearance curve exceeds existing water length budget");
   typeof(WaterStream).GetField("guideLength",f).SetValue(water,length);
   File.AppendAllText(Output+"/curve-fixture.txt","Existing paid water sculpted "+height+"m above old straight centreline; length="+length+"m, units="+selected.Count+". Shape fixture only; no scene changes.\n");
  }
  static int failures;
  static void Require(bool yes,string message)
  {File.AppendAllText(Output+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new InvalidOperationException(message);}
  static void Group(string name,Action action)
  {try{action();}catch(Exception e){failures++;File.AppendAllText(Output+"/validation.txt","GROUP FAILURE "+name+": "+e+"\n");}}
  [MenuItem("Aquarius/Terrain03B/Validate Movement Integrity")]
  public static void ValidateFromMenu()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode)return;
   if(!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
   string previous=UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
   try{Run();}finally{if(!string.IsNullOrEmpty(previous))UnityEditor.SceneManagement.EditorSceneManager.OpenScene(previous);}
  }
  public static void Run()
  {
   Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Native CharacterController and arranged input, not human freehand playtesting. No saved scene mutations.\n");failures=0;
   Group("steep faces",SteepFaces);Group("footprints and seams",Footprints);Group("ground movement",GroundMovement);Group("ledge catch budget",CatchBudget);Group("collider inspection",InspectMeshes);Group("real rock contacts",RealRocks);
   Group("buffered jumps",()=>{PrimaryGameplayValidation.RunJump();Require(!File.ReadAllText("primary-jump-validation.txt").Contains("FAIL:"),"existing buffering, ice landings and reset cases");});
   Group("climb interruptions",()=>{ClimbSafetyValidation.RunComparableCases();Require(!File.ReadAllText("climb-safety-comparable.txt").Contains("FAIL:"),"existing obstruction, timeout, concavity, narrow/50-degree ledge, expiring/intersecting ice cases");});
   Group("current valley and chapter",Terrain03Validation.Run);
   if(failures>0)throw new Exception(failures+" Terrain03B groups failed. See "+Output+"/validation.txt");
  }
  static void SteepFaces()
  {
   File.WriteAllText(Output+"/final-ramps.txt","");
   foreach(float hz in new[]{30f,60f,144f})foreach(float angle in new[]{65f,78f,85f})foreach(bool assist in new[]{false,true})
   {
    var result=Ramp(angle,assist,"final-ramps",1/hz);
    Require(result.peak<1.6f&&result.climbs==0,"no elevation ratchet on "+angle+" degrees, ledge="+assist+", Hz="+hz+", peak="+result.peak.ToString("F3"));
    var m=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();float y=m.transform.position.y;
    for(int i=0;i<120;i++)m.SimulateMovement(Vector2.down,false,1f/60);
    Require(m.transform.position.y<30.25f&&m.transform.position.y<=y+.1f,"retreat from steep face restores ordinary ground, no movement lock");
   }
  }
  static GameObject Box(string name,Vector3 centre,Vector3 size)
  {var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.position=centre;go.transform.localScale=size;Physics.SyncTransforms();return go;}
  static void Pose(CavernRescueOnboarding s,Vector3 at)
  {s.player.ResetPlayer();s.player.ExternalInputBlocked=false;SpiritFountain01Validation.Pose(s,at,at+Vector3.forward*3);}
  static void Steps(FirstPersonMotor m,int count,Vector2 input,bool sprint=false,float dt=1f/60)
  {for(int i=0;i<count;i++)m.SimulateMovement(input,false,dt,sprint);}
  static void Footprints()
  {
   var s=Setup();var m=s.player;Vector3 at=new Vector3(7000,30,7000);
   var tiny=Box("Temporary two-centimetre accidental foothold",at-Vector3.up*.5f,new Vector3(.02f,1,.02f));
   Pose(s,at+Vector3.up*.02f);m.SimulateMovement(Vector2.zero,false,1f/60);int jumps=m.JumpCount;m.SimulateMovement(Vector2.zero,true,1f/60);
   Require(!m.HasWalkableGround&&m.JumpCount==jumps,"tiny isolated foothold does not restore jump eligibility");UnityEngine.Object.DestroyImmediate(tiny);
   Box("Temporary left seam floor",at+new Vector3(-2,-.5f,0),new Vector3(4,1,16));Box("Temporary right seam floor",at+new Vector3(2,-.5f,0),new Vector3(4,1,16));
   Box("Temporary adjoining vertical wall",at+new Vector3(.45f,8,2),new Vector3(.2f,16,16));
   Pose(s,at+Vector3.up*.02f);Steps(m,20,Vector2.zero);jumps=m.JumpCount;m.SimulateMovement(Vector2.up,true,1f/60);
   Require(m.JumpCount==jumps+1,"real floor at a collider seam beside a wall still supports immediate jump");
   Pose(s,at+new Vector3(-1,.03f,0));Steps(m,20,Vector2.zero);Steps(m,20,Vector2.right);Require(m.HasWalkableGround,"walking across neighbouring coplanar colliders retains valid support");
   // One small floor ends at z=8; use the actual motor's walk-off state, not a forged coyote timer.
   Pose(s,at+new Vector3(-1,.03f,7.8f));Steps(m,15,Vector2.zero);int frames=0;while(m.HasWalkableGround&&frames++<40)m.SimulateMovement(Vector2.up,false,1f/60);
   jumps=m.JumpCount;m.SimulateMovement(Vector2.up,true,1f/60);Require(m.JumpCount==jumps+1,"approved coyote jump after walking off real support");
  }
  static void GroundMovement()
  {
   File.WriteAllText(Output+"/movement.txt","");
   foreach(float angle in new[]{0f,30f,45f,55f,-30f,-45f})foreach(bool sprint in new[]{false,true})
   {
    var s=Setup();var m=s.player;m.GetComponent<PlayerLedgeClimb>().assistanceEnabled=false;var at=new Vector3(7000,60,7000);
    var slope=Box("Temporary walking slope",at,new Vector3(30,1,100));slope.transform.rotation=Quaternion.Euler(-angle,0,0);Physics.SyncTransforms();
    slope.GetComponent<Collider>().Raycast(new Ray(at+Vector3.up*100,Vector3.down),out var hit,200);Pose(s,hit.point+Vector3.up*.6f);Steps(m,60,Vector2.zero);
    var start=m.transform.position;var watch=System.Diagnostics.Stopwatch.StartNew();Steps(m,180,Vector2.up,sprint);watch.Stop();var delta=m.transform.position-start;
    File.AppendAllText(Output+"/movement.txt",$"angle={angle} sprint={sprint} delta={delta} walkable={m.HasWalkableGround} normal={m.LastGroundNormal} step={m.GetComponent<CharacterController>().stepOffset} CPUms/step={watch.Elapsed.TotalMilliseconds/180:F5}\n");
    Require(delta.z>4&&Mathf.Sign(delta.y)==Mathf.Sign(angle)||angle==0&&delta.z>8,"ordinary slope movement "+angle+" sprint="+sprint);
    Steps(m,60,Vector2.zero);
    Require(m.HasWalkableGround,"standing support settles normally after traversing "+angle+" degrees");
   }
  }
  static void CatchBudget()
  {
   var s=Setup();var m=s.player;var c=m.GetComponent<PlayerLedgeClimb>();var body=m.GetComponent<CharacterController>();var at=new Vector3(7000,30,7000);
   var box=Box("Temporary legitimate ledge",at+new Vector3(0,.7f,1),new Vector3(4,1.4f,2));Pose(s,at+new Vector3(0,.1f,-.9f));
   Require(c.TryBegin(Vector2.up,0,.3f),"legitimate broad ledge still accepted at approved reach/rise");for(int i=0;i<180&&c.IsClimbing;i++)m.SimulateMovement(Vector2.zero,false,1f/60);
   Require(c.LastEndReason==PlayerLedgeClimb.EndReason.Completed,"legitimate ledge completes");
   body.enabled=false;m.transform.position=at+new Vector3(0,.1f,-.9f);body.enabled=true;Physics.SyncTransforms();
   Require(!c.TryBegin(Vector2.up,0,.3f),"same jump cannot catch another ledge without a new takeoff");
   c.Cancel();UnityEngine.Object.DestroyImmediate(box);Box("Temporary pin ledge",at+new Vector3(0,.7f,1),new Vector3(.03f,1.4f,2));Pose(s,at+new Vector3(0,.1f,-.9f));
   Require(!c.TryBegin(Vector2.up,0,.3f),"pin-sized protrusion is not a mantle destination");
  }

  static void RealRocks()
  {
   File.WriteAllText(Output+"/rock-contacts.txt","Native collision with unmodified copies of actual valley rock meshes, matched scale/rotation. Arranged inputs, no human freehand.\n");
   foreach(string name in new[]{"Sheared buttress shoulder - attached elevated escape","Short split spire","Upper west broken ridge"})foreach(Vector3 outward in new[]{Vector3.forward,Vector3.back,Vector3.right,Vector3.left})
   {
    var s=Setup();var m=s.player;var original=GameObject.Find(name).GetComponent<MeshCollider>();var copy=new GameObject("Temporary real rock collision");copy.transform.SetPositionAndRotation(new Vector3(7000,50,7000),original.transform.rotation);copy.transform.localScale=original.transform.lossyScale;
    var collider=copy.AddComponent<MeshCollider>();collider.sharedMesh=original.sharedMesh;collider.cookingOptions=original.cookingOptions;Physics.SyncTransforms();copy.transform.position+=Vector3.up*(30-collider.bounds.min.y);Physics.SyncTransforms();var bounds=collider.bounds;
    Box("Temporary surrounding floor",new Vector3(7000,29.5f,7000),new Vector3(120,1,120));var origin=new Vector3(bounds.center.x,30.8f,bounds.center.z)+outward*50;
    Require(collider.Raycast(new Ray(origin,-outward),out var face,100),"real rock face available "+name);
    Pose(s,new Vector3(face.point.x,30.03f,face.point.z)+outward*.4f);m.transform.rotation=Quaternion.LookRotation(-outward);Steps(m,20,Vector2.zero);float low=m.transform.position.y,peak=low;
    for(int i=0;i<600;i++){m.SimulateMovement(Vector2.up,i%12==0,1f/60,true,false,i%12==0);peak=Mathf.Max(peak,m.transform.position.y);}
    File.AppendAllText(Output+"/rock-contacts.txt",name+" side="+outward+" faceAngle="+Vector3.Angle(face.normal,Vector3.up)+" peakRise="+(peak-low)+"\n");
    Require(peak-low<1.6f,"no repeated-Space scaling on real "+name+" side="+outward);
    Steps(m,120,Vector2.down);Require(m.transform.position.y<30.25f,"real rock retreat returns to ground "+name);
   }
  }
  static void InspectMeshes()
  {
   Setup();File.WriteAllText(Output+"/mesh-audit.txt","Position-welded topology audit; visual meshes and collider meshes are not edited.\n");int checkedCount=0;
   foreach(var c in UnityEngine.Object.FindObjectsByType<MeshCollider>(FindObjectsSortMode.None).Where(c=>c.sharedMesh!=null&&c.sharedMesh.triangles.Length==132&&c.transform.position.z> -34))
   {
    var mesh=c.sharedMesh;var vertices=mesh.vertices;var ix=mesh.triangles;var welded=new System.Collections.Generic.Dictionary<Vector3,int>();var indices=new int[vertices.Length];
    for(int i=0;i<vertices.Length;i++){if(!welded.TryGetValue(vertices[i],out int id)){id=welded.Count;welded.Add(vertices[i],id);}indices[i]=id;}
    var edges=new System.Collections.Generic.Dictionary<string,int>();int degenerate=0;
    for(int i=0;i<ix.Length;i+=3){if(Vector3.Cross(vertices[ix[i+1]]-vertices[ix[i]],vertices[ix[i+2]]-vertices[ix[i]]).sqrMagnitude<1e-10f)degenerate++;for(int j=0;j<3;j++){int a=indices[ix[i+j]],b=indices[ix[i+(j+1)%3]];string key=Math.Min(a,b)+":"+Math.Max(a,b);edges[key]=edges.TryGetValue(key,out int n)?n+1:1;}}
    Require(degenerate==0&&edges.All(e=>e.Value==2),"closed, nondegenerate low-poly collision: "+c.name);
    var visual=c.GetComponent<MeshFilter>();float error=0;
    if(visual!=null&&visual.sharedMesh!=null){foreach(var v in vertices){float best=float.MaxValue;foreach(var w in visual.sharedMesh.vertices)best=Mathf.Min(best,Vector3.Distance(c.transform.TransformPoint(v),visual.transform.TransformPoint(w)));error=Mathf.Max(error,best);}}
    Require(visual!=null&&error<.001f,"visual/collision vertex match retained: "+c.name+" error="+error);
    File.AppendAllText(Output+"/mesh-audit.txt","convex="+c.convex+" visualColliderVertexError="+error+"; ");
    File.AppendAllText(Output+"/mesh-audit.txt",c.name+";44tri; weldedVerts="+welded.Count+";degenerate="+degenerate+";edges="+edges.Count+";cooking="+c.cookingOptions+"\n");checkedCount++;
   }
   Require(checkedCount>=12,"representative valley rocks audited: "+checkedCount);
  }
  public static (float peak,int jumps,int climbs) Ramp(float angle,bool assistance,string file,float dt=1f/60)
  {
   var s=Setup();var m=s.player;var ledge=m.GetComponent<PlayerLedgeClimb>();ledge.assistanceEnabled=assistance;
   var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Temporary movement floor";floor.transform.position=new Vector3(7000,29.5f,7000);floor.transform.localScale=new Vector3(50,1,120);
   float a=angle*Mathf.Deg2Rad;var slope=GameObject.CreatePrimitive(PrimitiveType.Cube);slope.name="Temporary steep face "+angle;slope.transform.position=new Vector3(7000,30+40*Mathf.Sin(a),7000+40*Mathf.Cos(a));slope.transform.localScale=new Vector3(20,1,80);slope.transform.rotation=Quaternion.Euler(-angle,0,0);Physics.SyncTransforms();
   SpiritFountain01Validation.Pose(s,new Vector3(7000,30.05f,6998.4f),new Vector3(7000,30,7010));for(int i=0;i<30;i++)m.SimulateMovement(Vector2.zero,false,dt);float low=m.transform.position.y,peak=low;int jump=m.JumpCount,climb=ledge.ClimbCount,steepGround=0;
   for(int i=0;i<Mathf.CeilToInt(10/dt);i++){bool press=i%Mathf.Max(2,Mathf.RoundToInt(.2f/dt))==0;m.SimulateMovement(Vector2.up,press,dt,true,false,press);peak=Mathf.Max(peak,m.transform.position.y);if(m.HasGroundProbe&&m.LastGroundNormal.y<Mathf.Cos(m.slopeLimit*Mathf.Deg2Rad))steepGround++;}
   File.AppendAllText(Output+"/"+file+".txt",$"angle={angle} ledge={assistance} Hz={1/dt:F0} peakRise={peak-low:F3} finalRise={m.transform.position.y-low:F3} jumps={m.JumpCount-jump} climbs={ledge.ClimbCount-climb} steepProbeFrames={steepGround}\n");return(peak-low,m.JumpCount-jump,ledge.ClimbCount-climb);
  }
 }
}
