using UnityEditor;
namespace Aquarius.Prototype.Editor {
 public static class CoreMechanics10B {
 public const string O="Builds/CoreMechanics10B";
 [MenuItem("Aquarius/Core10B/Select directed water movement")]
 public static void Select(){CoreMechanics10A.Select();}
 public static void CompleteValidation(){CoreMechanics10BValidation.Run();CoreMechanics10BPreservation.Run();UnifiedWaterPlaySmoke.Start();}
 }
}
