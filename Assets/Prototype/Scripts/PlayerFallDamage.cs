using UnityEngine;

namespace Aquarius.Prototype
{
    [RequireComponent(typeof(FirstPersonMotor), typeof(CharacterController))]
    public sealed class PlayerFallDamage : MonoBehaviour
    {
        [Header("Banked damage functionality - disabled in current prototype")]
        public bool enableFallDamage = false;
        [Min(1)] public float maximumHealth = 100;
        [Min(0)] public float safeImpactSpeed = 11;
        [Min(.1f)] public float lethalImpactSpeed = 23;
        [Range(.5f,3)] public float severityExponent = 1.3f;
        [Min(0)] public float minimumSafeWaterDepth = 1.2f;
        public SafeWaterLanding[] safeWaterLandings = new SafeWaterLanding[0];
        public float Health { get; private set; }
        public float LastImpactSpeed { get; private set; }
        public float LastDamage { get; private set; }
        public float LastLandingSeverity { get; private set; }
        public bool LastLandingProtected { get; private set; }
        public bool LastWasFatal { get; private set; }
        public int DamageCount { get; private set; }
        public int FatalCount { get; private set; }
        public int LandingCount { get; private set; }
        float peakDownwardSpeed;
        bool lastMoveHadGround = true, initialized;
        Collider contactCollider;
        Vector3 contactPoint;
        float lowestContact;
        public Collider LastContactCollider { get; private set; }
        public Vector3 LastContactPoint { get; private set; }
        void Awake() { Initialize(); }
        public void Initialize() { if (initialized) return; initialized=true; Health=Mathf.Max(1,maximumHealth); }
        public void BeginStep(float previousVerticalVelocity)
        {
            if (!isActiveAndEnabled) return;
            Initialize();
            // Preserve pre-probe impact speed. The existing short ground probe can slow the final approach.
            // Do not re-record last frame's impact after it has already been consumed.
            if (!lastMoveHadGround) TrackDescent(previousVerticalVelocity);
            contactCollider=null;lowestContact=float.PositiveInfinity;
        }
        public void TrackDescent(float verticalVelocity)
        {
            if (isActiveAndEnabled) peakDownwardSpeed=Mathf.Max(peakDownwardSpeed,-verticalVelocity);
        }
        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (!isActiveAndEnabled || hit.moveDirection.y >= 0 || hit.normal.y < .17f || hit.point.y >= lowestContact) return;
            lowestContact=hit.point.y;contactPoint=hit.point;contactCollider=hit.collider;
        }
        // Called after the motor's existing capsule move; returns true only when respawn is needed.
        public bool CompleteStep(CollisionFlags flags, CharacterController capsule)
        {
            if (!isActiveAndEnabled) return false;
            bool previouslyGrounded=lastMoveHadGround;
            lastMoveHadGround=(flags&CollisionFlags.Below)!=0;
            if (!lastMoveHadGround) return false;
            float impact=peakDownwardSpeed;peakDownwardSpeed=0;
            if(previouslyGrounded)return false; // Sustained contact is not a new landing.
            LandingCount++;LastImpactSpeed=impact;
            LastLandingSeverity=Mathf.Pow(Mathf.InverseLerp(safeImpactSpeed,Mathf.Max(safeImpactSpeed+.1f,lethalImpactSpeed),impact),severityExponent);
            LastLandingProtected=false;
            Vector3 feet=capsule.bounds.center;feet.y=capsule.bounds.min.y;
            // Contact identity prevents ice/rocks above the pond from inheriting its protection.
            // Use central foot X/Z so a small shoreline contact does not protect an outside landing.
            // Usually supplied by the native movement callback. Only a potentially damaging landing
            // without a callback needs this one short fallback ray (also supports editor-driven tests).
            if(contactCollider==null && LastImpactSpeed>safeImpactSpeed && safeWaterLandings!=null && safeWaterLandings.Length>0 &&
                Physics.Raycast(feet+Vector3.up*.15f,Vector3.down,out var fallback,.5f,~0,QueryTriggerInteraction.Ignore))
            {contactCollider=fallback.collider;contactPoint=fallback.point;}
            feet.y=contactCollider!=null?contactPoint.y:feet.y;
            if (contactCollider!=null && safeWaterLandings!=null)
                foreach(var water in safeWaterLandings)
                    if(water!=null && water.Protects(contactCollider,feet,minimumSafeWaterDepth)){LastLandingProtected=true;break;}
            LastContactCollider=contactCollider;LastContactPoint=feet;
            if (!enableFallDamage || LastLandingProtected || LastImpactSpeed<=Mathf.Max(0,safeImpactSpeed)) return false;
            LastDamage=Mathf.Min(Health,Mathf.Max(1,Mathf.Round(maximumHealth*LastLandingSeverity)));
            Health=Mathf.Max(0,Health-LastDamage);DamageCount++;LastWasFatal=Health<=0;
            if(LastWasFatal)FatalCount++;
            return LastWasFatal;
        }
        public void CancelFall() { peakDownwardSpeed=0;lastMoveHadGround=true;contactCollider=null; }
        public void ResetForRespawn() { Initialize();Health=Mathf.Max(1,maximumHealth);CancelFall(); }
        void OnDisable() { CancelFall(); }
    }
}
