using Agents;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using System.Runtime.InteropServices;
using UnityEngine;

namespace RefactoredUpdatedExtraSettings.Modules.EnvironmentHazards.TentacleTrap
{
    public class TentacleTrapDamage : MonoBehaviour
    {
        private TentacleTrapEnemy? _tentacleTrap;

        public void SetupFromTrap(TentacleTrapEnemy baseEnemy) 
        {
            _tentacleTrap = baseEnemy;
            //GenericDamageComponent component = gameObject.AddComponent<GenericDamageComponent>();
            //component.OnGenericDamageTaken += (Action<float>)((s) => _tentacleTrap.OnDead());
        }

        public void BulletDamage(float dam, Agent sourceAgent, Vector3 position, Vector3 direction, Vector3 normal, bool allowDirectionalBonus = false, float staggerMulti = 1f, float precisionMulti = 1f, uint gearCategoryId = 0u)
        {
            _tentacleTrap.OnDead();
        }


        public void ExplosionDamage(float dam, Vector3 sourcePos, Vector3 force, uint gearCategoryId = 0u)
        {
            _tentacleTrap.OnDead();
        }

        public void MeleeDamage(float dam, Agent sourceAgent, Vector3 position, Vector3 direction, float staggerMulti = 1f, float precisionMulti = 1f, float environmentMulti = 1f, float backstabberMulti = 1f, float sleeperMulti = 1f, bool skipLimbDestruction = false, DamageNoiseLevel damageNoiseLevel = DamageNoiseLevel.Normal, uint gearCategoryId = 0u)
        {
            skipLimbDestruction = true;
            _tentacleTrap.OnDead();
        }

        public void FireDamage(float dam, Agent sourceAgent)
        {
        }

        public void FreezeDamage(float dam, Agent sourceAgent)
        {
        }

        public void GlueDamage(float glueAmount)
        {
        }

        public void PushDamage(float dam, Agent sourceAgent, Vector3 position, Vector3 direction)
        {
        }

        public void TentacleAttackDamage(float dam, Agent sourceAgent, Vector3 position)
        {
        }

        public void TentacleTrapGrabDamage(float dam, uint staticEnemyID)
        {
        }

        public void ParasiteTrapDamage(float dam, uint staticEnemyID)
        {
        }

        public void TentacleTankGrabDamage(float dam, Agent sourceAgent)
        {
        }

        public void TentacleGrabStop()
        {
        }

        public void ShooterProjectileDamage(float dam, Vector3 position)
        {
        }

        public void FallDamage(float dam)
        {
        }

        public void NoAirDamage(float dam)
        {
        }

        public void ParasiteDamage(float dam)
        {
        }

        public IDamageable GetBaseDamagable() => new IDamageable(Pointer);

        public Agent GetBaseAgent() => null;

        public float GetHealthRel() => 0;

        public bool IgnoreGlue { get; }
        public Vector3 DamageTargetPos => transform.position;
        public string? DebugName { get; set; }
        public uint TempSearchID { get; set; }
    }
}
