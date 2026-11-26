using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Aquarius.Prototype.Editor
{
    public static class WaterSourceLimitValidation
    {
        [MenuItem("Aquarius/Validate Basin Draw Limits")]
        public static void Run()
        {
            var previous=SceneManager.GetActiveScene();
            if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,Application.isBatchMode?NewSceneMode.Single:NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            try
            {
                var a=new GameObject("Basin A").AddComponent<WaterSource>();
                Require(!a.limitDraws && a.infiniteSupply,"Draw limits must default off even when legacy scene data is absent.");
                var b=new GameObject("Basin B").AddComponent<WaterSource>();
                // Explicitly exercise the optional limited mode; new sources default to endless.
                a.limitDraws=true;b.limitDraws=true;
                var legacy=new GameObject("Legacy source settings").AddComponent<WaterSource>();
                EditorJsonUtility.FromJsonOverwrite("{\"infiniteSupply\":false,\"drawLimit\":2}",legacy);
                Require(!legacy.limitDraws && legacy.infiniteSupply,"Legacy finite-source flags must not restore depletion.");
                var water=new GameObject("Water").AddComponent<WaterStream>();water.Initialize();
                var surfaceA=new GameObject("Basin surface A").AddComponent<MeshRenderer>();surfaceA.transform.SetParent(a.transform);
                var surfaceB=new GameObject("Basin surface B").AddComponent<MeshRenderer>();surfaceB.transform.SetParent(b.transform);
                var stone=new GameObject("Stone bed").AddComponent<MeshRenderer>();stone.transform.SetParent(a.transform);
                a.ResetDraws();b.ResetDraws();
                Require(a.waterSurfaceRenderer==surfaceA && b.waterSurfaceRenderer==surfaceB,"Only water surface children should be selected.");
                CheckColor(surfaceA,a.fullColor);CheckColor(surfaceB,b.fullColor);
                var origin=new Vector3(2000,20,2000);
                Require(a.DrawsRemaining==2 && b.DrawsRemaining==2,"Configured limited sources must start with two draws.");
                Require(a.TryBeginDraw(water,origin),"First draw must start.");water.SimulateStep(1f/90);
                Require(water.Droplets.Count>0 && a.DrawsRemaining==1,"First draw must create water and consume one allowance.");
                CheckColor(surfaceA,a.lowColor);CheckColor(surfaceB,b.fullColor);
                Require(!a.TryBeginDraw(water,origin) && a.DrawsRemaining==1,"Holding water must not start or charge a second draw.");
                water.Release();Require(a.DrawsRemaining==1,"Early release must not refund a draw.");
                Require(a.TryBeginDraw(water,origin),"Second draw must start.");water.SimulateStep(1f/90);water.Release();
                Require(a.DrawsRemaining==0 && !a.TryBeginDraw(water,origin),"Third draw must fail.");
                CheckColor(surfaceA,a.emptyColor);
                var untouched=new MaterialPropertyBlock();stone.GetPropertyBlock(untouched);Require(untouched.isEmpty,"Stone must not be tinted.");
                Require(water.BeginPickup(0),"Exhausting a basin must not block reuse of loose water.");water.Release();
                a.enabled=false;a.enabled=true;Require(a.DrawsRemaining==0,"Toggling a source must not refill it.");
                Require(b.DrawsRemaining==2 && b.TryBeginDraw(water,origin),"A second basin must have its own allowance.");water.Release();
                water.ResetWater();var drops=(List<WaterStream.Droplet>)water.Droplets;
                for(int i=0;i<water.dropletBudget;i++)drops.Add(new WaterStream.Droplet{position=origin});
                Require(!b.TryBeginDraw(water,origin) && b.DrawsRemaining==1,"Full liquid budget must not consume a draw.");
                water.ResetWater();
                var controls=new GameObject("Controls").AddComponent<StreamManipulator>();controls.water=water;controls.source=a;controls.additionalSources=new[]{b};controls.ResetSourceDraws();
                Require(a.DrawsRemaining==2 && b.DrawsRemaining==2,"Full sandbox reset must refill registered sources.");
                CheckColor(surfaceA,a.fullColor);CheckColor(surfaceB,b.fullColor);
                Require(a.TryPick(new Ray(Vector3.up,Vector3.down),6,out _),"Exhaustion feedback must retain geometric source selection.");
                var unlimited=new GameObject("Infinite puddle").AddComponent<WaterSource>();unlimited.infiniteSupply=true;unlimited.drawLimit=0;
                var unlimitedSurface=new GameObject("Puddle surface").AddComponent<MeshRenderer>();unlimitedSurface.transform.SetParent(unlimited.transform);unlimited.ResetDraws();
                for(int i=0;i<10;i++){Require(unlimited.TryBeginDraw(water,origin),"Infinite supply must allow repeated draws.");water.SimulateStep(1f/90);water.Release();}
                Require(unlimited.DrawsRemaining==int.MaxValue,"Infinite supply must not deplete.");CheckColor(unlimitedSurface,unlimited.fullColor);
                unlimited.ellipticalSurface=true;unlimited.surfaceSize=new Vector2(2.5f,1.8f);
                Require(unlimited.TryPick(new Ray(Vector3.up,Vector3.down),6,out _),"Oval puddle center must be selectable.");
                Require(!unlimited.TryPick(new Ray(new Vector3(1.2f,1,0.8f),Vector3.down),6,out _),"Empty corners outside oval must not be selectable.");
                var shape=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                var filter=unlimitedSurface.gameObject.AddComponent<MeshFilter>();filter.sharedMesh=shape.GetComponent<MeshFilter>().sharedMesh;
                UnityEngine.Object.DestroyImmediate(shape);
                unlimitedSurface.transform.localScale=new Vector3(14.89f,0.02f,10.38f);
                unlimitedSurface.transform.localPosition=new Vector3(5.2f,-0.02f,7.3f);
                Vector3 visibleEdge=unlimitedSurface.transform.TransformPoint(new Vector3(0.4f,1,0));
                Require(unlimited.TryPick(new Ray(visibleEdge+Vector3.up*2,Vector3.down),6,out float scaledDistance)&&Mathf.Abs(scaledDistance-2)<0.001f,"Scaled and moved child water must be selectable near its visible edge.");
                Vector3 outside=unlimitedSurface.transform.TransformPoint(new Vector3(0.49f,1,0.49f));
                Require(!unlimited.TryPick(new Ray(outside+Vector3.up*2,Vector3.down),6,out _),"Scaled oval must still reject corners.");
                unlimited.transform.localScale=new Vector3(2,1.5f,0.7f);unlimited.transform.rotation=Quaternion.Euler(8,37,0);
                visibleEdge=unlimitedSurface.transform.TransformPoint(new Vector3(0.4f,1,0));
                Vector3 normal=unlimitedSurface.transform.worldToLocalMatrix.transpose.MultiplyVector(Vector3.up).normalized;
                Require(unlimited.TryPick(new Ray(visibleEdge+normal*2,-normal),6,out scaledDistance)&&Mathf.Abs(scaledDistance-2)<0.001f,"Parent nonuniform scale and tilt must preserve selection.");
                Require(!unlimited.TryPick(new Ray(visibleEdge+normal*7,-normal),6,out _),"Scaled puddles must still respect reach.");
                var pass="PASS: limits default off, legacy finite flags ignored, explicit opt-in limited mode; two successful draws, third denied, early release charged, held redraw rejected, independent basins, loose-water reuse, no refill from toggling, full-budget attempts not charged, full sandbox refill, existing ray selection; full/low/empty stock colors, independent renderer tints, stone exclusion, reset color restoration; repeated infinite draws retain full color, oval center/corner selection; moved/scaled child meshes, parent nonuniform scale/tilt, unchanged six-metre reach.";
                File.WriteAllText("WaterSourceLimitValidation.txt",pass);Debug.Log(pass);
            }
            catch(Exception e){File.WriteAllText("WaterSourceLimitValidation.txt","FAIL: "+e);Debug.LogException(e);}
            finally{if(previous.IsValid()&&previous.isLoaded)SceneManager.SetActiveScene(previous);if(SceneManager.sceneCount>1)EditorSceneManager.CloseScene(scene,true);}
        }
        static void CheckColor(Renderer renderer,Color expected)
        {
            var properties=new MaterialPropertyBlock();renderer.GetPropertyBlock(properties);
            Require(properties.GetColor("_BaseColor")==expected && properties.GetColor("_Color")==expected,"Water surface stock color mismatch.");
        }
        static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    }
}
