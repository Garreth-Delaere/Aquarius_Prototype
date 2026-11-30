using System;using System.IO;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor{
public static class Core03Evidence{
public static void Run(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var input=UnityEngine.Object.FindFirstObjectByType<StreamManipulator>();var water=input.water;water.Initialize();water.ResetWater();ProgressiveFreeze01Validation.Arrange(water,ProgressiveFreeze01Validation.Origin,ProgressiveFreeze01Validation.Origin+Vector3.forward*6);Directory.CreateDirectory(Core03Validation.Output+"/frames");
for(int frame=0;frame<=8;frame++){if(frame>0)input.ProcessGameplayInput(true,false,false,Vector2.zero,0,.1f,true);string name="core03-front-"+frame.ToString("D2");ProgressiveFreeze01Validation.Shot(name,water);File.Copy(ProgressiveFreeze01Builder.Output+"/"+name+".png",Core03Validation.Output+"/frames/"+frame.ToString("D2")+".png",true);}
if(water.IsHeld||water.FrozenCount!=1)throw new Exception("Evidence did not complete primary gradual freeze");
var ice=water.FrozenStructures[0];input.view.transform.position=ice.Surface.Collision.bounds.center+new Vector3(0,2,-3);input.view.transform.LookAt(ice.Surface.Collision.bounds.center);input.ProcessGameplayInput(false,false,false,Vector2.zero,0,1f/60,false);if(input.AimedIce!=ice||!ice.Surface.IsTargetHighlighted)throw new Exception("Evidence outline target");
ProgressiveFreeze01Validation.Shot("core03-melt-target",water);File.Copy(ProgressiveFreeze01Builder.Output+"/core03-melt-target.png",Core03Validation.Output+"/melt-target.png",true);
ice.Surface.ApplyMeltStage(.5f,2);input.ProcessGameplayInput(false,false,false,Vector2.zero,0,1f/60,false);ProgressiveFreeze01Validation.Shot("core03-melt-target-shrunk",water);File.Copy(ProgressiveFreeze01Builder.Output+"/core03-melt-target-shrunk.png",Core03Validation.Output+"/melt-target-shrunk.png",true);water.ResetWater();
File.WriteAllText(Core03Validation.Output+"/evidence.txt","Nine actual primary LMB mesh states over .8s of held input on an arranged six-metre stream; tail-to-tip. Targeted shared marine rim before/after physical melting. Captured rendered geometry, not human freehand gameplay.\n");}}
}
