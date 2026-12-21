using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype
{
    // A reserve of the same integer units as droplets. Input is sequenced by StreamManipulator.
    public sealed class PortableWaterStorage : MonoBehaviour
    {
        public FirstPersonMotor player;
        public StreamManipulator manipulator;
        public EnvironmentalOnboarding tutorial;
        [Header("Reserve, in existing water units")]
        [Min(1)] public int maximumCapacity=160;
        [Min(0)] public int startingQuantity=160;
        [Min(0)] public int initialDrawQuantity=24;
        [Min(1)] public float drawingRate=320;
        [Min(1)] public float refillingRate=160;
        [Min(1)] public float returningRate=320;
        [Min(.25f)] public float drawingDistance=2.5f;
        [Header("Controls")]
        public Key drawKey=Key.Q;
        public Key refillKey=Key.E;
        public bool gateWithTutorial=true;
        [Header("Valley physical pickup; sandbox leaves this disabled")]
        [Tooltip("Temporarily bank the gourd: no pickup, storage inputs or HUD. Stored water is preserved.")]
        public bool bankedForNow;
        public bool requireGourdPickup;
        public bool GourdAcquired { get; private set; }
        public bool AwaitingAcquisitionInputRelease { get; private set; }
        [Range(4,12)] public float pickupInstructionDuration=8;
        float pickupHintRemaining;
        public bool TryAcquireGourd()
        {
            Initialize();
            if(bankedForNow||!initialized||!requireGourdPickup||GourdAcquired)return false;
            GourdAcquired=true;AwaitingAcquisitionInputRelease=true;pickupHintRemaining=pickupInstructionDuration;
            CancelInput();IdleStatus();return true; // Existing reserve only: never top it up on pickup.
        }
        public bool allowReturningControlledWater=true;
        public bool showIndicator=true;
        [Range(14,28)] public int indicatorFontSize=18;
        public int StoredQuantity { get; private set; }
        public string Status { get; private set; }="Ready";
        public bool Available { get { Initialize();return !bankedForNow&&initialized&&isActiveAndEnabled&&GateOpen(); } }
        public bool IndicatorVisible=>showIndicator&&Available;
        bool PickupInstructionsVisible=>pickupHintRemaining>0&&Available&&!DialogueBlocksStorage&&
            (narrative==null||narrative.tutorial==null||narrative.tutorial.traversal==null||string.IsNullOrEmpty(narrative.tutorial.traversal.CurrentHint));
        public bool DrawKeyHeld=>!bankedForNow&&isActiveAndEnabled&&Keyboard.current!=null&&drawKey!=Key.None&&Keyboard.current[drawKey].isPressed;
        public bool RefillKeyHeld=>!bankedForNow&&isActiveAndEnabled&&Keyboard.current!=null&&refillKey!=Key.None&&
            Keyboard.current[refillKey].isPressed&&!RefillBlockedByInteraction;
        CavernRescueOnboarding narrative;
        bool DialogueBlocksStorage=>narrative!=null&&narrative.isActiveAndEnabled&&narrative.ControlsLocked;
        public bool RefillBlockedByInteraction
        {
            get{Initialize();return narrative!=null&&narrative.isActiveAndEnabled&&
                narrative.interactionKey==refillKey&&narrative.BlocksSharedStorageKey;}
        }
        public string RefillControlHint
        {
            get
            {
                Initialize();
                if(DialogueBlocksStorage)return "Dialogue active";
                if(AwaitingAcquisitionInputRelease)return "Release Q / E";
                if(RefillBlockedByInteraction)return narrative.InteractionPressConsumed?"Release "+refillKey:refillKey+" interact";
                return refillKey+" refill / return";
            }
        }

        bool initialized,gatePassed,wasDrawing,portableActive;
        int resetVersion,sourceAllowance;
        float drawCredit,refillCredit,returnCredit;
        WaterSource refillSource;
        GUIStyle label,pickupHintStyle;
        WaterStream Water=>manipulator!=null?manipulator.water:null;
        int Capacity=>Mathf.Max(1,maximumCapacity);

        public void Initialize()
        {
            if(initialized)return;
            if(player==null)player=GetComponent<FirstPersonMotor>();
            if(manipulator==null)manipulator=GetComponent<StreamManipulator>();
            if(player==null||Water==null)return;
            narrative=GetComponent<CavernRescueOnboarding>();
            StoredQuantity=Mathf.Clamp(startingQuantity,0,Capacity);
            resetVersion=player.ResetVersion;initialized=true;
        }
        void Awake(){Initialize();}
        bool bankPresentationReady,lastBanked;
        void RefreshBankedPresentation(){if(bankPresentationReady&&lastBanked==bankedForNow)return;bankPresentationReady=true;lastBanked=bankedForNow;CancelInput();if(narrative!=null&&narrative.gourdPickup!=null)narrative.gourdPickup.gameObject.SetActive(!bankedForNow&&!GourdAcquired);}
        void Update(){SynchronizeReset();RefreshBankedPresentation();if(Application.isFocused&&PickupInstructionsVisible)pickupHintRemaining=Mathf.Max(0,pickupHintRemaining-Time.unscaledDeltaTime);}
        bool GateOpen()
        {
            if(requireGourdPickup)return GourdAcquired;
            if(!gateWithTutorial||tutorial==null)return true;
            // Use the tutorial's run identity, not the player's current height: a fast exit/drop
            // can leave the reveal before this component gets its next update.
            if(!gatePassed&&tutorial.Finished&&tutorial.ProgressResetVersion==player.ResetVersion)gatePassed=true;
            return gatePassed;
        }
        public void SynchronizeReset()
        {
            Initialize();if(!initialized)return;
            StoredQuantity=Mathf.Clamp(StoredQuantity,0,Capacity);
            if(resetVersion==player.ResetVersion)return;
            bool release=portableActive;
            resetVersion=player.ResetVersion;gatePassed=false;pickupHintRemaining=0;CancelInput();IdleStatus();if(release)Water.Release();
            // Player resets preserve existing constructions: retain the reserve to avoid free-water duplication.
        }
        public void CancelInput()
        {
            wasDrawing=false;drawCredit=refillCredit=returnCredit=0;
            portableActive=false;
            sourceAllowance=0;refillSource=null;
        }
        void IdleStatus(){Status=StoredQuantity==0?"Empty":StoredQuantity>=Capacity?"Full":"Ready";}

        public void ProcessStorageInput(bool drawHeld,bool refillHeld,float dt)
        {
            SynchronizeReset();if(!Available){CancelInput();Status=requireGourdPickup?"Find the water gourd":"Available after tutorial";return;}
            if(AwaitingAcquisitionInputRelease)
            {
                bool rawRefill=Keyboard.current!=null&&refillKey!=Key.None&&Keyboard.current[refillKey].isPressed;
                if(drawHeld||refillHeld||DrawKeyHeld||rawRefill||(narrative!=null&&narrative.InteractionPressConsumed))
                {CancelInput();Status="Release Q / E";return;}
                AwaitingAcquisitionInputRelease=false;
            }
            if(DialogueBlocksStorage||(refillHeld&&RefillBlockedByInteraction))
            {CancelInput();Status=RefillControlHint;return;}
            if(dt<=0)return;
            dt=Mathf.Min(dt,.1f);
            portableActive=drawHeld||refillHeld;
            if(refillHeld)
            {
                wasDrawing=false;drawCredit=0;
                if(Water.IsHeld&&allowReturningControlledWater)ReturnControlled(dt);
                else RefillFromSource(dt);
                return;
            }
            refillSource=null;sourceAllowance=0;refillCredit=returnCredit=0;
            if(!drawHeld){wasDrawing=false;drawCredit=0;IdleStatus();return;}
            if(!wasDrawing)drawCredit=Mathf.Max(0,initialDrawQuantity);
            wasDrawing=true;drawCredit=Mathf.Min(Capacity,drawCredit+Mathf.Max(1,drawingRate)*dt);
            if(StoredQuantity==0){Status=Water.IsHeld?"Empty - guiding water":"Empty - find water";return;}
            if(Water.BudgetFull){Status="Active water limit";return;}
            int requested=Mathf.Min(StoredQuantity,Mathf.FloorToInt(drawCredit));
            if(requested<=0){Status="Drawing";return;}
            if(!manipulator.PreparePortableDraw(drawingDistance,out Vector3 origin)){Status="Aim into clear space";return;}
            int added=Water.AddControlledWater(requested,origin);
            StoredQuantity-=added;drawCredit-=added;
            Status=StoredQuantity==0?"Empty - guiding water":"Drawing";
        }

        internal void SpendForConstruction(int quantity)
        {StoredQuantity-=quantity;CancelInput();IdleStatus();}
        void ReturnControlled(float dt)
        {
            refillSource=null;sourceAllowance=0;refillCredit=0;
            if(StoredQuantity>=Capacity){Status="Full";return;}
            returnCredit=Mathf.Min(Capacity,returnCredit+Mathf.Max(1,returningRate)*dt);
            int quantity=Mathf.Min(Capacity-StoredQuantity,Mathf.Min(Water.SelectedCount,Mathf.FloorToInt(returnCredit)));
            if(quantity>0)
            {
                Water.StopSourceEmission();
                if(Water.ConsumeControlledWater(quantity)){StoredQuantity+=quantity;returnCredit-=quantity;}
            }
            Status=StoredQuantity>=Capacity?"Full":"Returning water";
        }
        void RefillFromSource(float dt)
        {
            returnCredit=0;
            if(StoredQuantity>=Capacity){Status="Full";return;}
            var ray=new Ray(manipulator.view.transform.position,manipulator.view.transform.forward);
            if(!manipulator.TryFindSource(ray,out var source,out _))
            {refillSource=null;sourceAllowance=0;refillCredit=0;Status="Aim at a water source";return;}
            if(refillSource!=source){refillSource=source;sourceAllowance=0;refillCredit=0;}
            refillCredit=Mathf.Min(Capacity,refillCredit+Mathf.Max(1,refillingRate)*dt);
            int requested=Mathf.Min(Capacity-StoredQuantity,Mathf.FloorToInt(refillCredit));
            while(requested>0)
            {
                if(sourceAllowance==0)
                {
                    if(!source.TryAuthorizeStorageRefill()){Status="Source empty";return;}
                    sourceAllowance=Mathf.Max(1,Water.dropletsPerDraw);
                }
                int quantity=Mathf.Min(requested,sourceAllowance);
                StoredQuantity+=quantity;sourceAllowance-=quantity;refillCredit-=quantity;requested-=quantity;
            }
            Status=StoredQuantity>=Capacity?"Full":"Refilling";
        }
        void OnDisable(){CancelInput();}
        void OnGUI()
        {
            if(!IndicatorVisible)return;
            if(label==null)label=new GUIStyle(GUI.skin.label){normal={textColor=Color.white}};
            label.fontSize=indicatorFontSize;
            const float width=300;float x=16,y=Screen.height-92;
            GUI.Box(new Rect(x-8,y-6,width+16,86),GUIContent.none);
            GUI.Label(new Rect(x,y,width,25),"Gourd - "+Status,label);
            Color previous=GUI.color;GUI.color=new Color(.12f,.18f,.22f);GUI.DrawTexture(new Rect(x,y+29,width,9),Texture2D.whiteTexture);
            GUI.color=new Color(.15f,.8f,1);GUI.DrawTexture(new Rect(x,y+29,width*StoredQuantity/Capacity,9),Texture2D.whiteTexture);GUI.color=previous;
            GUI.Label(new Rect(x,y+44,width,28),drawKey+" draw / guide   "+RefillControlHint,label);
            if(PickupInstructionsVisible&&(player==null||player.GetComponent<MechanicCues>()==null))
            {
                var box=new Rect(x-8,y-92,Mathf.Min(440,Screen.width-24),80);GUI.Box(box,GUIContent.none);
                if(pickupHintStyle==null)pickupHintStyle=new GUIStyle(label){wordWrap=true};pickupHintStyle.fontSize=indicatorFontSize;
                GUI.Label(new Rect(box.x+10,box.y+8,box.width-20,box.height-16),
                    "Hold Q to draw water from the gourd.\nHold E to refill the gourd or return held water.",pickupHintStyle);
            }
        }
    }
}
