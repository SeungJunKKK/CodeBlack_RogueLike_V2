using UnityEngine;
using Player.Components;

namespace Player.Commando
{
    public class DoubleTapState : PlayerAttackState
    {
        private readonly float m_TotalDuration;


        public DoubleTapState(PlayerModerator player, float duration)
            : base(player, "Z_DoubleTap", duration, SkillType.Primary_Z)
        {
            m_TotalDuration = duration;
        }


        protected override void ExecuteShoot()
        {
            m_Player.PlayAddressableSFX(m_Player.Z_SFXAddress);
            Vector2 shootDirection = m_Player.transform.right;
            Vector2 shootOrigin = m_Player.Combat.GetShootOrigin(shootDirection);

            var roll = m_Player.Combat.RollDamage(0.6f);
            RaycastHit2D[] hits = m_Player.Combat.RaycastHitScan(shootOrigin, shootDirection, 30f);

            bool hitSomething = false;
            foreach (RaycastHit2D hit in hits)
            {
                IDamageable damageable = hit.collider.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    DamageInfo info = m_Player.Combat.CreateDamageInfo(roll, hit.point, shootDirection, 0.2f);
                    m_Player.Combat.ApplyDamage(damageable, info, hit.collider.gameObject);
                    hitSomething = true;
                    break;
                }
            }

            if (hitSomething) m_Player.TriggerHitFeedback(shootDirection, 0.3f, 0f);
            else m_Player.TriggerHitFeedback(shootDirection, 0.1f, 0f);
        }


    }
}