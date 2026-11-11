using Player.Components;
using Player.Core;
using Player.FSM;
using UnityEngine;

namespace Player.Commando
{
    public class FullMetalJacketState : PlayerAttackState
    {
        public FullMetalJacketState(PlayerHub player, float duration)
            : base(player, "X_FullMetalJacket", duration, ESkillType.Secondary_X) { }

        protected override void ExecuteShoot()
        {
            Vector2 shootDirection = m_Player.transform.right;
            bool isShootingRight = shootDirection.x > 0;
            m_Player.SpawnDustEffect(isShootingRight, EDustType.Recoil);
            Vector2 shootOrigin = m_Player.Combat.GetShootOrigin(shootDirection);

            var roll = m_Player.Combat.RollDamage(2.3f);
            RaycastHit2D[] hits = m_Player.Combat.RaycastHitScan(shootOrigin, shootDirection, 30f);

            bool hitSomething = false;
            foreach (RaycastHit2D hit in hits)
            {
                IDamageable damageable = hit.collider.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    DamageInfo info = m_Player.Combat.CreateDamageInfo(roll, hit.point, shootDirection, 0.3f);
                    m_Player.Combat.ApplyDamage(damageable, info, hit.collider.gameObject);
                    hitSomething = true;
                }
            }

            m_Player.PlayAddressableSFX(m_Player.X_SFXAddress);
            if (hitSomething) m_Player.TriggerHitFeedback(shootDirection, 0.6f, 0f);
            else m_Player.TriggerHitFeedback(shootDirection, 0.2f, 0f);
        }
    }
}