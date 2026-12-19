using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor {
 public static class CoreMechanics07 {
 public const string O="Builds/CoreMechanics07",RootName="Core07 - safe water momentum practice";
 public static void FinalValidation(){CoreMechanics07Validation.Run();CoreMechanics07PlaySmoke.Start();}
 public static void ValidateAndCapture(){CoreMechanics07Validation.Run();Evidence();}
 public const string Folder="Assets/Prototype/CoreMechanics07";
 [MenuItem("Aquarius/Core07/Open momentum practice")]
 public static void Open(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Selection.activeGameObject=GameObject.Find(RootName);SceneView.lastActiveSceneView?.FrameSelected();}
 public static void Apply(){Directory.CreateDirectory(O);var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);if(GameObject.Find(RootName)!=null)throw new Exception("Already installed");
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","CoreMechanics07");
 var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.education;var r=s.bending.water.GetComponent<WaterDropletRenderer>();var h=s.player.GetComponent<FirstPersonHeadBob>();
 s.look.enableBendingFocus=s.look.allowBendingCameraLock=true;r.smoothLeadingSurface=true;r.ribbonLeadingThickness=1.2f;r.ribbonTailThickness=.95f;r.ribbonWidth=1.8f;r.ribbonDepth=.85f;r.headVolumeShare=.15f;r.tailVisualScale=.9f;r.neckVisualScale=1;
 var root=new GameObject(RootName).transform;var sound=s.player.GetComponent<CombatSurvival>().encounter.soundscape;
 var log=Wood(false);AssetDatabase.CreateAsset(log,Folder+"/Loose log.asset");var branch=Wood(true);AssetDatabase.CreateAsset(branch,Folder+"/Loose forked branch.asset");
 var stone=AssetDatabase.LoadAssetAtPath<Mesh>(Narrative02ParkourBuilder.Folder+"/PassageStone.asset");var woodMat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Combat02/Dry bark.mat");var stoneMat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");
 var list=new System.Collections.Generic.List<WaterResponsiveProp>();var positions=new[]{new Vector3(-3.7f,0,-91),new Vector3(1.6f,0,-90.2f),new Vector3(-3.5f,0,-89.3f),new Vector3(2.3f,0,-89),new Vector3(-1.7f,0,-90.7f),new Vector3(1.8f,0,-92.5f)};
 Physics.SyncTransforms();for(int k=0;k<6;k++){
 bool isStone=k>=4,isBranch=k<2;var at=positions[k];if(!Physics.Raycast(new Vector3(at.x,12,at.z),Vector3.down,out var hit,4,~0,QueryTriggerInteraction.Ignore))throw new Exception("Missing practice floor");at.y=hit.point.y+(isStone?.2f:isBranch?.09f:.17f)+.025f;
 var go=new GameObject(isStone?"Loose heavy stone "+k:isBranch?"Loose light branch "+k:"Loose log "+k);go.transform.SetParent(root,false);go.transform.SetPositionAndRotation(at,Quaternion.Euler(0,k*47,0));
 var body=go.AddComponent<Rigidbody>();body.mass=isStone?6:isBranch?.45f:1.8f;body.linearDamping=.45f;body.angularDamping=1;body.interpolation=RigidbodyInterpolation.Interpolate;body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;body.sleepThreshold=.03f;
 if(isStone)go.AddComponent<SphereCollider>().radius=.22f;else{var c=go.AddComponent<CapsuleCollider>();c.direction=0;c.radius=isBranch?.075f:.145f;c.height=isBranch?1.05f:1.35f;}
 var visual=new GameObject("Reused natural geometry");visual.transform.SetParent(go.transform,false);visual.AddComponent<MeshFilter>().sharedMesh=isStone?stone:isBranch?branch:log;var renderer=visual.AddComponent<MeshRenderer>();renderer.sharedMaterial=isStone?stoneMat:woodMat;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 if(isStone){var bounds=stone.bounds;var scale=new Vector3(.48f/bounds.size.x,.36f/bounds.size.y,.43f/bounds.size.z);visual.transform.localScale=scale;visual.transform.localPosition=-Vector3.Scale(bounds.center,scale);}
 var p=go.AddComponent<WaterResponsiveProp>();p.water=s.bending.water;p.story=s;p.impactTuning=r.impactTuning;p.sounds=sound;p.feedback=s.player.GetComponent<WaterGameFeel>();p.wooden=!isStone;p.recoveryBounds=new Bounds(new Vector3(0,11,-91),new Vector3(18,9,16));list.Add(p);
 }
 e.practiceProps=list.ToArray();e.momentumPracticeDuration=7;
 var ids=new System.Collections.Generic.List<string>();foreach(var o in new UnityEngine.Object[]{s.look,s.bending,h,r,e}){EditorUtility.SetDirty(o);ids.Add(unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId).ToString());}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllLines(O+"/changed.txt",ids);CoreMechanics07Validation.Run();Evidence();
 }
 static Mesh Wood(bool forked){var primitive=GameObject.CreatePrimitive(PrimitiveType.Cylinder);var cylinder=primitive.GetComponent<MeshFilter>().sharedMesh;var pieces=new System.Collections.Generic.List<CombineInstance>();
 void Stem(Vector3 a,Vector3 b,float radius){pieces.Add(new CombineInstance{mesh=cylinder,transform=Matrix4x4.TRS((a+b)*.5f,Quaternion.FromToRotation(Vector3.up,b-a),new Vector3(radius*2,(b-a).magnitude*.5f,radius*2))});}
 Stem(Vector3.left*(forked?.5f:.65f),Vector3.right*(forked?.5f:.65f),forked?.07f:.14f);Stem(new Vector3(-.1f,0,0),new Vector3(.25f,.03f,.32f),forked?.04f:.06f);if(forked)Stem(new Vector3(.1f,0,0),new Vector3(.42f,-.015f,-.22f),.035f);
 var mesh=new Mesh{name=forked?"Shared loose forked branch":"Shared loose log"};mesh.CombineMeshes(pieces.ToArray());mesh.RecalculateBounds();UnityEngine.Object.DestroyImmediate(primitive);return mesh;}
 public static void Evidence(){var s=Terrain03C.Setup();s.player.GetComponent<CombatSurvival>().encounter.atmosphere.Apply(.65f);var w=s.bending.water;var origin=new Vector3(17,32.6f,101);w.ResetWater();w.AddControlledWater(160,origin);var drops=(System.Collections.Generic.List<WaterStream.Droplet>)w.Droplets;
 for(int n=0;n<drops.Count;n++){var d=drops[n];float t=n/(float)(drops.Count-1);d.position=origin+new Vector3(-Mathf.Sin(t*4)*1.3f,-t*.6f,-t*3)+new Vector3(Mathf.Sin(n*2.4f),Mathf.Cos(n*2.4f),0)*.09f;d.velocity=Vector3.right*10;drops[n]=d;}
 var r=w.GetComponent<WaterDropletRenderer>();var cam=new GameObject("Temporary Core07 evidence").AddComponent<Camera>();cam.fieldOfView=65;cam.transform.position=origin+new Vector3(3,.7f,-2.5f);cam.transform.LookAt(origin+new Vector3(-.2f,-.2f,-.7f));r.Show(w);Narrative01Evidence.Capture(cam,O+"/water-ribbon.png");UnityEngine.Object.DestroyImmediate(cam.gameObject);
 EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);cam=new GameObject("Temporary Core07 practice camera").AddComponent<Camera>();cam.fieldOfView=65;cam.transform.position=new Vector3(0,12,-94.2f);cam.transform.LookAt(new Vector3(-.7f,10.4f,-90));Narrative01Evidence.Capture(cam,O+"/momentum-practice.png");UnityEngine.Object.DestroyImmediate(cam.gameObject);
 File.WriteAllText(O+"/evidence.txt","Native static renders with arranged camera/physical water. Ribbon fixture matches previous06B Revision image. Practice shot shows authored props, not human freehand input. No camera comfort or gameplay FPS claim.\n");
 }
 public static void Inspect(){Directory.CreateDirectory(O);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.education;var frame=s.tutorial.tutorialSpace;
 var text="frame="+frame.position+" rotation="+frame.eulerAngles+"\nsource="+e.sourceAttention.position+" practice="+e.practiceAttention.position+" local="+frame.InverseTransformPoint(e.practiceAttention.position)+"\n";
 foreach(var source in UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).Where(x=>Vector3.Distance(x.transform.position,e.practiceAttention.position)<20))text+="SOURCE "+source.name+" "+source.transform.position+" local="+frame.InverseTransformPoint(source.transform.position)+"\n";
 for(int x=-4;x<=4;x+=2)for(int z=-2;z<=4;z+=2){var p=e.sourceAttention.position+frame.TransformDirection(new Vector3(x,0,z));if(Physics.Raycast(p+Vector3.up*3,Vector3.down,out var h,10,~0,QueryTriggerInteraction.Ignore))text+="FLOOR offset "+x+","+z+" world="+h.point+" "+h.collider.name+"\n";}
 File.WriteAllText(O+"/inspection.txt",text);}
 }
}
