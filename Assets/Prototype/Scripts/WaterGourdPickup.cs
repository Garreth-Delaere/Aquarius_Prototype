using UnityEngine;
namespace Aquarius.Prototype
{
    // One static, nonblocking pickup; ownership/quantity remain in the existing reserve.
    public sealed class WaterGourdPickup : MonoBehaviour
    {
        public PortableWaterStorage storage;
        public Camera view;
        [Range(1,3)] public float pickupDistance=2.4f;
        public Vector3 localInteractionPoint=new Vector3(0,.35f,0);
        readonly RaycastHit[] hits=new RaycastHit[16];
        public Vector3 InteractionPoint=>transform.TransformPoint(localInteractionPoint);
        public bool CanPickUp
        {
            get
            {
                if(!isActiveAndEnabled||storage==null||storage.bankedForNow||view==null||!storage.requireGourdPickup||storage.GourdAcquired)return false;
                storage.Initialize();if(storage.player==null)return false;
                Vector3 delta=InteractionPoint-view.transform.position;float length=delta.magnitude;
                if(length>pickupDistance||length<.001f||Vector3.Dot(view.transform.forward,delta/length)<.45f)return false;
                int count=Physics.RaycastNonAlloc(view.transform.position,delta/length,hits,length-.03f,~0,QueryTriggerInteraction.Ignore);
                if(count==hits.Length)return false;
                for(int i=0;i<count;i++)if(hits[i].collider!=null&&!hits[i].transform.IsChildOf(storage.player.transform)&&!hits[i].transform.IsChildOf(transform))return false;
                return true;
            }
        }
        public bool TryCollect()
        {
            if(!CanPickUp||!storage.TryAcquireGourd())return false;
            gameObject.SetActive(false);return true;
        }
    }
}
