using Player.Components;
using Player.FSM;
using Player.Skills;
using UnityEngine;

namespace Player.Commando
{
    public class FullMetalJacketState : PlayerAttackState
    {
        private readonly SkillDefinition m_Definition;

        public FullMetalJacketState(PlayerHub player, SkillDefinition definition)
            : base(player, definition.AnimationName, definition.BaseDuration / player.Stats.AttackSpeed.Value, definition.SlotType)
        {
            m_Definition = definition;
            m_CooldownOverride = definition.CooldownOverride;
        }

        protected override void ExecuteShoot()
        {
            Vector2 shootDirection = m_Player.transform.right;
            bool isShootingRight = shootDirection.x > 0;
            m_Player.SpawnDustEffect(isShootingRight, EDustType.Recoil);
            Vector2 shootOrigin = m_Player.Combat.GetShootOrigin(shootDirection);
            var roll = m_Player.Combat.RollDamage(m_Definition.DamageMultiplier);
            RaycastHit2D[] hits = m_Player.Combat.RaycastHitScan(shootOrigin, shootDirection, m_Definition.Range);
            bool hitSomething = false;
            foreach (RaycastHit2D hit in hits)
            {
                IDamageable damageable = hit.collider.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    DamageInfo info = m_Player.Combat.CreateDamageInfo(roll, hit.point, shootDirection, m_Definition.KnockbackForce);
                    m_Player.Combat.ApplyDamage(damageable, info, hit.collider.gameObject);
                    hitSomething = true;
                }
            }

            string sfxAddress = string.IsNullOrEmpty(m_Definition.SFXAddress) ? m_Player.X_SFXAddress : m_Definition.SFXAddress;
            m_Player.PlayAddressableSFX(sfxAddress);

            if (hitSomething)
            {
                m_Player.TriggerHitFeedback(shootDirection, m_Definition.HitShakeForceOnHit, m_Definition.HitStopDuration);
            }
            else
            {
                m_Player.TriggerHitFeedback(shootDirection, m_Definition.HitShakeForceOnMiss, m_Definition.HitStopDuration);
            }
        }
    }
}