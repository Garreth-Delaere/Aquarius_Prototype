using UnityEngine;
namespace Aquarius.Prototype
{
 public sealed class WindingParkourGuidance:MonoBehaviour
 {
  public FirstPersonMotor player;public Transform space;
  public bool ContainsPlayer=>player!=null&&space!=null&&space.InverseTransformPoint(player.transform.position).z< -34;
  public string CurrentPrompt
  {get{var p=space.InverseTransformPoint(player.transform.position);if(p.y<.5f)return "Follow the nearby slope back up to retry.";if(p.z< -60.5f)return "Space - jump to the rock ahead.";if(p.x>.3f&&p.z< -51)return "Turn left, then jump to the next rock.";if(p.x< -1&&p.z< -46.8f)return "Build sprint speed, jump near the edge and keep moving forward to catch the higher ledge.";return "Follow the passage towards the cries.";}}
 }
}
