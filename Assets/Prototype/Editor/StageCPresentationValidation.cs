using System;using System.IO;using System.Reflection;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class StageCPresentationValidation
 {
  public const string Output="Builds/NarrativeStageC";
  public static void Run()
  {
   Directory.CreateDirectory(Output);var flags=BindingFlags.Static|BindingFlags.NonPublic;
   foreach(string field in new[]{"PurposeLines","WaterLines"})foreach(string line in (string[])typeof(CavernRescueOnboarding).GetField(field,flags).GetValue(null))if(!line.StartsWith("Water Spirit:")&&!line.StartsWith("Your response:"))throw new Exception("Spoken protagonist remains after awakening");
   var opening=typeof(CavernRescueOnboarding).GetMethod("OpeningLine",flags);if(!((string)opening.Invoke(null,new object[]{1})).StartsWith("Player:"))throw new Exception("Opening exception lost");
   foreach(var size in new[]{new Vector2(640,360),new Vector2(1280,720),new Vector2(1920,1080),new Vector2(2560,1080),new Vector2(800,1000)})
   {var controls=AdventureDialoguePresentation.ControlsRect(size);var box=AdventureDialoguePresentation.DialogueRect(size,Mathf.Min(120,size.y*.27f));if(controls.xMax>size.x||Mathf.Abs(controls.center.y-size.y*.5f)>.01f||controls.Overlaps(box))throw new Exception("Presentation bounds overlap "+size);}
   StageBCorrectionsValidation.Run();NarrativeStageBValidation.Run();
   File.WriteAllText(Output+"/presentation-validation.txt","PASS: post-opening dialogue spirit-only; opening protagonist preserved; centered right-side controls and bottom-panel bounds at five landscape/portrait resolutions; Space/Enter/get-up/held/jump-protection and updated narrative progression fixtures pass. Actual UI screenshots/readability require visual inspection.\n");
  }
 }
}

