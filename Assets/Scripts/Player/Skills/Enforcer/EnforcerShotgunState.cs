using UnityEngine;
using Player.Components;
using Player.FSM;
using Player.Skills;

namespace Player.Skills.Enforcer
{
    public class EnforcerShotgunState : PlayerAttackState
    {
        private readonly SkillDefinition m_Definition;

        public EnforcerShotgunState(PlayerHub player, SkillDefinition definition)
            : base(player, definition.AnimationName, definition.BaseDuration / player.Stats.AttackSpeed.Value,
                definition.SlotType)
        {
            m_Definition = definition;
            m_CooldownOverride = definition.CooldownOverride;
        }

        public override void Enter()
        {
            float verticalVelocity = m_Player.Rb.linearVelocity.y;
            base.Enter();
            m_Player.Rb.linearVelocity = new Vector2(0f, verticalVelocity);
            m_Player.Anim.speed = Mathf.Max(0.1f, m_Player.Stats.AttackSpeed.Value);

            if (m_Player.IsDefending)
            {
                m_Player.Anim.Play(m_Definition.AltAnimationName);
            }
            else
            {
                m_Player.Anim.Play(m_Definition.AnimationName);
            }
        }

        protected override void ExecuteShoot()
        {
            Vector2 shootDirection = m_Player.IsFacingRight ? Vector2.right : Vector2.left;
            bool isShootingRight = shootDirection.x > 0;
            m_Player.SpawnDustEffect(isShootingRight, EDustType.Recoil);
            Vector2 shootOrigin = m_Player.Combat.GetShootOrigin(shootDirection);
            var roll = m_Player.Combat.RollDamage(m_Definition.DamageMultiplier);
            RaycastHit2D[] hits = m_Player.Combat.BoxHitScan(shootOrigin, m_Definition.HitboxSize, shootDirection,
                m_Definition.Range);
            bool hitSomething = false;
            foreach (RaycastHit2D hit in hits)
            {
                IDamageable damageable = hit.collider.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    Vector2 hitPoint = hit.point != Vector2.zero ? hit.point : (Vector2)hit.collider.transform.position;
                    DamageInfo info = m_Player.Combat.CreateDamageInfo(roll, hitPoint, shootDirection,
                        m_Definition.KnockbackForce);
                    m_Player.Combat.ApplyDamage(damageable, info, hit.collider.gameObject);
                    hitSomething = true;
                }
            }

            string sfxAddress = string.IsNullOrEmpty(m_Definition.SFXAddress)
                ? m_Player.Z_SFXAddress
                : m_Definition.SFXAddress;
            m_Player.PlayAddressableSFX(sfxAddress);

            if (hitSomething)
            {
                m_Player.TriggerHitFeedback(shootDirection, m_Definition.HitShakeForceOnHit,
                    m_Definition.HitStopDuration);
            }
            else
            {
                m_Player.TriggerHitFeedback(shootDirection, m_Definition.HitShakeForceOnMiss,
                    m_Definition.HitStopDuration);
            }
        }
    }
}