using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class Combat06BEnvironment {
 public const string RootName="Combat06B - waterfall buttress composition";
 static readonly List<string> ids=new List<string>();
 static void Track(UnityEngine.Object o){EditorUtility.SetDirty(o);ids.Add(unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId).ToString());}
 static Transform root;static List<Renderer> crystals;static List<Light> lights;static List<string> report;
 public static void Apply(){
 Directory.CreateDirectory(Combat06B.O);var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();if(GameObject.Find(RootName)!=null)throw new Exception("Already authored; preserve human edits.");if(!AssetDatabase.IsValidFolder(Combat06B.Folder))AssetDatabase.CreateFolder("Assets/Prototype","Combat06B");ids.Clear();
 var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;s.look.controlledWater=s.bending.water;s.look.reduceLookWhileBending=true;s.look.bendingLookMultiplier=.6f;Track(s.look);Track(s.bending);
 var w=s.bending.water;w.deliberateSculpting=true;w.recollectionSpeed=14;w.extensionGrace=.65f;Track(w);var display=w.GetComponent<WaterDropletRenderer>();display.tailVisualScale=.45f;display.neckVisualScale=.78f;display.headVolumeShare=.85f;Track(display);
 foreach(var g in e.population.Where(x=>x.meleeVariant==FireGhoul.MeleeVariant.Standard)){g.appearance.windupCrouch=.17f;g.appearance.windupArmDraw=48;Track(g.appearance);Track(g);}
 root=new GameObject(RootName).transform;var guide=e.atmosphere.nightGuidance;crystals=guide.crystals.ToList();lights=guide.trailLights.ToList();report=new List<string>();var from=Terrain02.Top(23,54)+Vector3.up*1.65f;
 var first=Cue(new Vector3(29,26,48),from,2.4f,guide,"Buttress shoulder - elevated destination");var upper=Cue(new Vector3(36,31,51.5f),first+Vector3.up*1.65f,1.8f,guide,"Sheltered rain catchment - onward destination");
 Paint(new[]{new[]{new Vector3(19,14.7f,51),new Vector3(21,15.8f,52),new Vector3(23,17.35f,54)},new[]{new Vector3(28.8f,26,47.5f),new Vector3(30.2f,26,46.6f)},new[]{new Vector3(35,31,51),new Vector3(36,31,52)},new[]{new Vector3(36,29.1f,58),new Vector3(38,28,60)}},s);
 Dress(s,first,upper);guide.crystals=crystals.ToArray();guide.trailLights=lights.ToArray();Track(guide);Physics.SyncTransforms();
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllLines(Combat06B.O+"/changed.txt",ids.Distinct());File.WriteAllLines(Combat06B.O+"/composition.txt",report);Combat06B.Capture("after");
 }
 public static bool ClearView(Vector3 a,Vector3 b)=>!Physics.Raycast(a,(b-a).normalized,Mathf.Max(0,Vector3.Distance(a,b)-.1f),~0,QueryTriggerInteraction.Ignore);
 static Vector3 Cue(Vector3 preferred,Vector3 eye,float height,ValleyNightGuidance guide,string name){
 Vector3 foot=default;bool found=false;for(int ring=0;ring<5&&!found;ring++)for(int k=0;k<(ring==0?1:12);k++){var p=preferred+new Vector3(Mathf.Cos(k*Mathf.PI/6),0,Mathf.Sin(k*Mathf.PI/6))*ring*.45f;if(!Terrain04C.Ground(p,out var h)||h.normal.y<.85f||Mathf.Abs(h.point.y-preferred.y)>.25f)continue;if(!ClearView(eye,h.point+Vector3.up*height*.7f))continue;foot=h.point;found=true;break;}
 if(!found)throw new Exception("No clear grounded marker around "+preferred);var template=guide.crystals.First(r=>r!=null&&r.name=="Bank crystal - destination glow");var mesh=template.GetComponent<MeshFilter>().sharedMesh;
 for(int j=0;j<2;j++){var go=new GameObject(name+" crystal "+j);go.transform.SetParent(root,false);float scale=height*(j==0?1:.52f)/mesh.bounds.size.y;go.transform.localScale=Vector3.one*scale;go.transform.position=foot+new Vector3(j*.42f,-mesh.bounds.min.y*scale,j*.12f);go.transform.rotation=Quaternion.Euler(0,25,j==0?-5:12);go.AddComponent<MeshFilter>().sharedMesh=mesh;var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=template.sharedMaterial;r.shadowCastingMode=ShadowCastingMode.Off;go.isStatic=true;crystals.Add(r);}
 var light=new GameObject(name+" light").AddComponent<Light>();light.transform.SetParent(root,false);light.transform.position=foot+Vector3.up*1.4f;light.type=LightType.Point;light.color=new Color(.37f,.73f,1);light.range=5.5f;light.shadows=LightShadows.None;light.intensity=0;lights.Add(light);report.Add(name+" foot="+foot+" visible from="+eye);return foot;
 }
 static void Paint(Vector3[][] paths,CavernRescueOnboarding s){var v=new List<Vector3>();var ix=new List<int>();foreach(var path in paths)for(int j=1;j<path.Length;j++){var a=path[j-1];var b=path[j];int steps=Mathf.CeilToInt(Vector3.Distance(a,b)/.45f);var side=Vector3.Cross(Vector3.up,(b-a).normalized)*1.1f;
 for(int k=0;k<steps;k++){var p=Vector3.Lerp(a,b,k/(float)steps);var q=Vector3.Lerp(a,b,(k+1)/(float)steps);var corners=new[]{p-side,q-side,q+side,p+side};bool valid=true;for(int n=0;n<4;n++){var expected=corners[n];if(!Terrain04C.Ground(expected,out var h)||h.normal.y<.7f){valid=false;break;}foreach(var water in s.bending.additionalSources)if(water!=null&&water.isActiveAndEnabled&&water.TryPick(new Ray(h.point+Vector3.up*3,Vector3.down),3.1f,out _)){valid=false;break;}corners[n]=h.point+Vector3.up*.045f;}if(!valid)continue;int start=v.Count;v.AddRange(corners);ix.AddRange(new[]{start,start+1,start+2,start,start+2,start+3});}}
 SaveMesh("Worn launch and onward clearings",v,ix,AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Terrain03C/Worn bank earth.mat"));}
 static void SaveMesh(string name,List<Vector3> v,List<int> ix,Material material){var mesh=new Mesh{name=name};mesh.SetVertices(v);mesh.SetTriangles(ix,0);mesh.SetUVs(0,v.Select(p=>new Vector2(p.x,p.z)*.35f).ToList());mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,Combat06B.Folder+"/"+name+".asset");var go=new GameObject(name+" - static decoration");go.transform.SetParent(root,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;var rr=go.AddComponent<MeshRenderer>();rr.sharedMaterial=material;rr.shadowCastingMode=ShadowCastingMode.Off;go.isStatic=true;report.Add(name+" triangles="+ix.Count/3);}
 static void Dress(CavernRescueOnboarding s,Vector3 first,Vector3 upper){
 // Reuse a small cluster from the existing combined bank vegetation, not its valley-wide mesh.
 var source=GameObject.Find(Terrain03C.RootName).GetComponentsInChildren<MeshFilter>().First(f=>f.name.Contains("Bank leaves"));var mesh=source.sharedMesh;var vertices=mesh.vertices;var triangles=mesh.triangles;var seed=vertices[triangles[0]];var selected=new List<Vector3>();for(int i=0;i<triangles.Length;i+=3){var centre=(vertices[triangles[i]]+vertices[triangles[i+1]]+vertices[triangles[i+2]])/3;if(Vector3.Distance(centre,seed)>1.2f)continue;for(int j=0;j<3;j++)selected.Add(vertices[triangles[i+j]]-seed);}
 var v=new List<Vector3>();var ix=new List<int>();foreach(var desired in new[]{new Vector2(18,54),new Vector2(25,54),new Vector2(27.5f,45.3f),new Vector2(34.4f,50.7f),new Vector2(38,51.4f)}){var ground=Terrain02.Top(desired.x,desired.y);foreach(var p in selected){ix.Add(v.Count);v.Add(ground+p*.8f);}}SaveMesh("Framing bank vegetation",v,ix,source.GetComponent<MeshRenderer>().sharedMaterial);
 // Fallen wood is decorative and outside the gathering/walking centre; no new collision queries at runtime.
 var branch=s.player.GetComponent<CombatSurvival>().encounter.population.First(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard).appearance.leftArm.GetComponent<MeshFilter>();v.Clear();ix.Clear();foreach(var p in new[]{new Vector3(18,0,54.2f),new Vector3(18.5f,0,54.5f),new Vector3(35,0,52.4f)}){var ground=Terrain02.Top(p.x,p.z);var transform=Matrix4x4.TRS(ground+Vector3.up*.08f,Quaternion.Euler(85,31+p.x,25),new Vector3(.1f,1.7f,.1f));var mv=branch.sharedMesh.vertices;int start=v.Count;foreach(var point in mv)v.Add(transform.MultiplyPoint3x4(point));foreach(int i in branch.sharedMesh.triangles)ix.Add(start+i);}SaveMesh("Fallen roots beside sheltered water",v,ix,branch.GetComponent<MeshRenderer>().sharedMaterial);
 report.Add("Reuse existing buttress and catchment geometry; no new staircase, terrain patch, source or collision barrier. Two shadowless lights; four reused crystal renderers; three combined decoration renderers.");
 }
 }
}
