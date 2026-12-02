using System;using System.Collections.Generic;using System.IO;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 public static class GourdIntroduction08Setup
 {
  public const string Folder="Assets/Prototype/GourdIntroduction08",Root="Water gourd - collect with E";
  public static void Apply()
  {
   Directory.CreateDirectory("Builds/Refinement08");EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);if(GameObject.Find(Root)!=null)throw new Exception("Gourd already installed");
   if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","GourdIntroduction08");
   var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var p=s.bending.portableWater;var frame=s.tutorial.tutorialSpace;
   Vector3 at=frame.TransformPoint(new Vector3(6.2f,4.3f,13.8f));if(!Physics.Raycast(at,Vector3.down,out var floor,3)||floor.normal.y<.6f)throw new Exception("No safe existing ledge for gourd");
   var root=new GameObject(Root);root.transform.SetPositionAndRotation(floor.point+Vector3.up*.015f,frame.rotation*Quaternion.Euler(0,20,0));
   var body=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Placeholder warm water gourd"};body.SetColor("_BaseColor",new Color(.49f,.24f,.075f));body.SetFloat("_Smoothness",.25f);AssetDatabase.CreateAsset(body,Folder+"/GourdBody.mat");
   var cork=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Narrative01/M_SpiritEyes.mat");var band=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Narrative01/M_SpiritWater_NarrativeOnly.mat");
   Add(root.transform,"Two-lobed gourd",new[]{new Vector2(0,0),new Vector2(.13f,.025f),new Vector2(.21f,.12f),new Vector2(.22f,.22f),new Vector2(.11f,.33f),new Vector2(.15f,.43f),new Vector2(.14f,.51f),new Vector2(.065f,.57f),new Vector2(.065f,.66f),new Vector2(0,.66f)},body,"Body");
   Add(root.transform,"Dark stopper",new[]{new Vector2(0,.645f),new Vector2(.07f,.645f),new Vector2(.075f,.70f),new Vector2(0,.715f)},cork,"Stopper");
   Add(root.transform,"Water-blue waist band",new[]{new Vector2(.115f,.32f),new Vector2(.125f,.32f),new Vector2(.125f,.35f),new Vector2(.115f,.35f)},band,"Band");
   var pickup=root.AddComponent<WaterGourdPickup>();pickup.storage=p;pickup.view=s.bending.view;s.gourdPickup=pickup;p.requireGourdPickup=true;
   EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());AssetDatabase.SaveAssets();
   File.WriteAllText("Builds/Refinement08/placement.txt","Gourd on existing pre-mouth stone ledge: local "+frame.InverseTransformPoint(root.transform.position)+"; 0.715m tall, three small rendered meshes, one new material, existing stopper/band materials, no collider/light/particle/marker.\n");
   EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);var sandbox=UnityEngine.Object.FindFirstObjectByType<PortableWaterStorage>();sandbox.gateWithTutorial=false;sandbox.requireGourdPickup=false;EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
   Capture();
  }
  static void Add(Transform parent,string name,Vector2[] profile,Material material,string asset)
  {
   const int sides=12;var v=new List<Vector3>();var tri=new List<int>();
   foreach(var p in profile)for(int j=0;j<sides;j++){float a=j*Mathf.PI*2/sides;v.Add(new Vector3(Mathf.Cos(a)*p.x,p.y,Mathf.Sin(a)*p.x));}
   for(int ring=0;ring<profile.Length-1;ring++)for(int j=0;j<sides;j++){int a=ring*sides+j,b=ring*sides+(j+1)%sides,c=b+sides,d=a+sides;tri.AddRange(new[]{a,c,b,a,d,c});}
   var mesh=new Mesh{name="Placeholder gourd "+asset};mesh.SetVertices(v);mesh.SetTriangles(tri,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,Folder+"/"+asset+".asset");
   var go=new GameObject(name);go.transform.SetParent(parent,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;
  }
  public static void Capture()
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var frame=s.tutorial.tutorialSpace;var camera=new GameObject("Temporary gourd placement view").AddComponent<Camera>();camera.fieldOfView=65;camera.farClipPlane=200;camera.aspect=1.6f;camera.transform.position=frame.TransformPoint(new Vector3(8.4f,4.75f,14.8f));camera.transform.LookAt(s.gourdPickup.InteractionPoint);ShaderUtil.allowAsyncCompilation=false;
   try{Narrative01Evidence.Capture(camera,"Builds/Refinement08/gourd-placement.png");}finally{UnityEngine.Object.DestroyImmediate(camera.gameObject);}
  }
 }
}
