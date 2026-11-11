using Player.Components;
using Player.Core;
using Player.FSM;
using UnityEngine;

namespace Player.Commando
{
    public class SuppressiveBarrageState : PlayerAttackState
    {
        private int m_CurrentShotCount = 0;
        private bool m_IsSingleMode;

        public SuppressiveBarrageState(PlayerHub player, float duration)
            : base(player, "", duration, ESkillType.Ultimate_V) { }

        public override void Enter()
        {
            base.Enter();
            m_Player.Rb.linearVelocity = Vector2.zero;
            m_Player.CooldownManager.UseSkill(m_SkillType);

            m_IsSingleMode = m_Player.MovementInput.x != 0;

            if (m_IsSingleMode)
            {
                float dir = Mathf.Sign(m_Player.MovementInput.x);
                m_Player.transform.rotation = Quaternion.Euler(0, dir > 0 ? 0 : 180, 0);
                m_Player.Anim.Play("SuppressiveBarrage_Single");
            }
            else
            {
                m_Player.Anim.Play("SuppressiveBarrage_Both");
            }
        }

        protected override void ExecuteShoot()
        {
            m_CurrentShotCount++;
            Vector2 shootDirection;
            Vector2 shootOrigin;
            if (m_IsSingleMode)
            {
                shootDirection = m_Player.transform.right;
                bool isShootingRight = shootDirection.x > 0;
                m_Player.SpawnDustEffect(isShootingRight, EDustType.Recoil);
                shootOrigin = m_Player.Combat.GetShootOrigin(shootDirection);
            }
            else
            {
                float dir = (m_CurrentShotCount % 2 == 1) ? 1f : -1f;
                shootDirection = new Vector2(dir, 0f);
                bool isShootingRight = shootDirection.x > 0;
                m_Player.SpawnDustEffect(isShootingRight, EDustType.Recoil);
                if (m_Player.MuzzlePos != null)
                {
                    Vector3 localPos = m_Player.MuzzlePos.localPosition;
                    Vector3 mirroredOffset = new Vector3(Mathf.Abs(localPos.x) * dir, localPos.y, localPos.z);
                    shootOrigin = m_Player.transform.position + mirroredOffset;
                }
                else
                {
                    shootOrigin = (Vector2)m_Player.transform.position + new Vector2(dir * 0.5f, 0.2f);
                }
            }

            var roll = m_Player.Combat.RollDamage(0.6f);
            RaycastHit2D[] hits = m_Player.Combat.RaycastHitScan(shootOrigin, shootDirection, 30f);

            bool hitSomething = false;
            foreach (RaycastHit2D hit in hits)
            {
                IDamageable damageable = hit.collider.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    DamageInfo info = m_Player.Combat.CreateDamageInfo(roll, hit.point, shootDirection, 0.5f);
                    m_Player.Combat.ApplyDamage(damageable, info, hit.collider.gameObject);
                    hitSomething = true;
                }
            }

            if (hitSomething) m_Player.TriggerHitFeedback(shootDirection, 0.4f, 0f);
            else m_Player.TriggerHitFeedback(shootDirection, 0.2f, 0f);
            m_Player.PlayAddressableSFX(m_Player.V_SFXAddress);
        }
    }
}