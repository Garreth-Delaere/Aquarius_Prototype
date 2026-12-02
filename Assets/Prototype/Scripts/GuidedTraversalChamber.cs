using UnityEngine;
namespace Aquarius.Prototype
{
    // One authored encounter, using the existing dialogue and companion lead/wait system.
    [DefaultExecutionOrder(260)]
    public sealed class GuidedTraversalChamber : MonoBehaviour
    {
        public CavernRescueOnboarding story;
        public WaterbendingTraversal traversal;
        public Transform space, entranceAttention, departure, destination;
        public Bounds invitationArea=new Bounds(new Vector3(15,4.5f,23.5f),new Vector3(4,4,5));
        public Bounds arrivalArea=new Bounds(new Vector3(20,5.4f,28),new Vector3(2.6f,2.4f,3));
        public bool Introduced {get;private set;}
        public bool Completed {get;private set;}
        int reset=-1;bool conversing;
        void LateUpdate(){Evaluate(Application.isFocused&&Cursor.lockState==CursorLockMode.Locked);}
        public void Evaluate(bool presentationAvailable)
        {
            if(story==null||space==null||traversal==null)return;
            if(reset!=story.player.ResetVersion){reset=story.player.ResetVersion;Introduced=Completed=conversing=false;}
            if(!story.PowersShared||!traversal.Ascended||Completed)return;
            var at=space.InverseTransformPoint(story.player.transform.position);
            var companion=story.companion;
            if(!Introduced)
            {
                if(companion!=null){companion.CancelLead();companion.FocusOn(entranceAttention);}
                if(presentationAvailable&&invitationArea.Contains(at)&&story.BeginGuidedTraversalConversation())
                {Introduced=conversing=true;}
                return;
            }
            if(conversing)
            {
                if(story.CurrentConversation!=CavernRescueOnboarding.Conversation.None)return;
                conversing=false;
            }
            if(companion!=null)companion.LeadTo(destination,departure);
            if(arrivalArea.Contains(at))
            {
                Completed=true;
                if(companion!=null){companion.CancelLead();companion.ClearFocus();}
            }
        }
    }
}
