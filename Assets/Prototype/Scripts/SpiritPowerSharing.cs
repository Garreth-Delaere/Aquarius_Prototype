using UnityEngine;
namespace Aquarius.Prototype
{
 public sealed class SpiritPowerSharing:MonoBehaviour
 {
  public Transform[] motes;
  [Min(.2f)]public float duration=.7f;
  [Min(0)]public float arcHeight=.3f;
  float clock;bool active;
  public void Begin(){clock=0;active=true;SetVisible(true);}
  public void Advance(float dt,Vector3 from,Vector3 to)
  {
   if(!active)return;clock+=dt;float t=Mathf.Clamp01(clock/Mathf.Max(.2f,duration));
   for(int i=0;motes!=null&&i<motes.Length;i++)if(motes[i]!=null){float u=Mathf.Clamp01(t*1.3f-i*.12f);motes[i].position=Vector3.Lerp(from,to,u)+Vector3.up*(Mathf.Sin(u*Mathf.PI)*arcHeight);}
   if(t>=1)ResetEffect();
  }
  public void ResetEffect(){active=false;clock=0;SetVisible(false);}
  void SetVisible(bool visible){if(motes!=null)foreach(var mote in motes)if(mote!=null)mote.gameObject.SetActive(visible);}
  void OnDisable(){ResetEffect();}
 }
}
