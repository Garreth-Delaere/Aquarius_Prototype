using System;using System.IO;using System.Reflection;using System.Globalization;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using Aquarius.Prototype;
namespace Aquarius.Prototype.Editor
{
 public static class Refinement06Comparison
 {
  public const string Output="Builds/Refinement06";
  public static string Variant="after";
  static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
  public static void Before(){Variant="before";Run();}
  public static void After(){Variant="after";Run();}
  static string F(float value)=>value.ToString("F5",CultureInfo.InvariantCulture);
  public static float Yaw(string gesture,float t,float duration)
  {
   float u=Mathf.Clamp01(t/duration);
   return gesture=="turns"?Mathf.Sin(u*Mathf.PI*2-Mathf.PI*.5f)*65:Mathf.Lerp(-65,65,u);
  }
  public static void Pose(FirstPersonMotor m,StreamManipulator input,float yaw)
  {m.transform.rotation=Quaternion.Euler(0,yaw,0);input.view.transform.localRotation=Quaternion.Euler(5,0,0);}
  public static float OrderedLength(WaterStream w)
  {
   float length=0;Vector3 previous=Vector3.zero;bool has=false;
   for(int i=0;i<w.Droplets.Count;i+=5){Vector3 centre=Vector3.zero;int count=Mathf.Min(5,w.Droplets.Count-i);for(int j=0;j<count;j++)centre+=w.Droplets[i+j].position;centre/=count;if(has)length+=Vector3.Distance(previous,centre);previous=centre;has=true;}return length;
  }
  public static void Run()
  {
   Directory.CreateDirectory(Output);var csv=new StringBuilder("distance,gesture,guideLength,orderedLength,separation,restGuide,restDiagonal,count\n");
   foreach(float distance in new[]{1.25f,2f,3f,4f,7f})foreach(string gesture in new[]{"slow","fast","turns","body"})
   {
    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;var input=s.bending;var w=input.water;
    typeof(FirstPersonMotor).GetMethod("Awake",Hidden).Invoke(m,null);var actions=(UnityEngine.InputSystem.InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Hidden).GetValue(m);
    try{
     s.cameraOwner.Initialize();s.Initialize();s.SkipOpening();input.ExternalInputBlocked=false;m.ExternalInputBlocked=false;
     var body=m.GetComponent<CharacterController>();body.enabled=false;m.transform.SetPositionAndRotation(new Vector3(4500,6,4500),Quaternion.identity);body.enabled=true;
     var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(4500,5.45f,4500);floor.transform.localScale=new Vector3(60,1,60);Physics.SyncTransforms();
     w.Initialize();w.ResetWater();typeof(WaterStream).GetField("elapsed",Hidden).SetValue(w,0f);input.SetHoldDistance(distance);Pose(m,input,-65);w.BeginSource(input.CenteredManipulationTarget);
     const float dt=1f/60;
     void Step(Vector2 movement,Vector2 delta){m.SimulateMovement(movement,false,dt);input.ProcessGameplayInput(true,false,false,delta,0,dt,false);for(int j=0;j<2;j++)w.SimulateStep(dt*.5f);}
     for(int i=0;i<120;i++)Step(Vector2.zero,Vector2.zero);
     float duration=gesture=="slow"?4:gesture=="turns"?2.5f:1.4f,oldYaw=-65;
     for(int i=0;i<Mathf.CeilToInt(duration/dt);i++)
     {float yaw=Yaw(gesture,(i+1)*dt,duration);Pose(m,input,yaw);Step(gesture=="body"?Vector2.right*.35f:Vector2.zero,new Vector2((yaw-oldYaw)/.1f,0));oldYaw=yaw;}
     float guide=(float)typeof(WaterStream).GetField("guideLength",Hidden).GetValue(w);float ordered=OrderedLength(w);float separation=Vector3.Distance(w.Droplets[0].position,w.Droplets[w.Droplets.Count-1].position);
     using(var stream=new BinaryWriter(File.Create(Output+"/"+Variant+"-"+F(distance)+"-"+gesture+".bin")))foreach(var d in w.Droplets){stream.Write(d.position.x);stream.Write(d.position.y);stream.Write(d.position.z);}
     for(int i=0;i<240;i++)Step(Vector2.zero,Vector2.zero);
     var bounds=new Bounds(w.Droplets[0].position,Vector3.zero);foreach(var d in w.Droplets)bounds.Encapsulate(d.position);
     float rest=(float)typeof(WaterStream).GetField("guideLength",Hidden).GetValue(w);
     csv.AppendLine(F(distance)+","+gesture+","+F(guide)+","+F(ordered)+","+F(separation)+","+F(rest)+","+F(bounds.size.magnitude)+","+w.Droplets.Count);
     UnityEngine.Object.DestroyImmediate(floor);w.ResetWater();
    }finally{UnityEngine.Object.DestroyImmediate(actions);}
   }
   File.WriteAllText(Output+"/"+Variant+"-comparison.csv",csv.ToString());
  }
 }
}
