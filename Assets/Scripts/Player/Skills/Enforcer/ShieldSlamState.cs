using Player.Components;
using UnityEngine;

namespace Player.Skills.Enforcer
{
    public class ShieldSlamState : IState
    {
        private readonly PlayerHub m_Player;
        private readonly SkillDefinition m_Definition;
        private readonly float m_Duration;
        private float m_Timer;
        private bool m_HasSlammed;

        public ShieldSlamState(PlayerHub player, SkillDefinition definition)
        {
            m_Player = player;
            m_Definition = definition;
            m_Duration = definition.BaseDuration / player.Stats.AttackSpeed.Value;
        }

        public void Enter()
        {
            m_Timer = 0f;
            m_HasSlammed = false;
            //Debug.Log($"<color=magenta>[디버그] AttackSpeed: {m_Player.Stats.AttackSpeed.Value} / Duration: {m_Duration} / Anim null? {m_Player.Anim == null}</color>");
            if (m_Player.Rb != null)
            {
                m_Player.Rb.linearVelocity = new Vector2(0f, m_Player.Rb.linearVelocity.y);
            }

            if (m_Player.Anim != null)
            {
                m_Player.Anim.speed = m_Player.Stats.AttackSpeed.Value;
                m_Player.Anim.Play(m_Definition.AnimationName);
            }

           // Debug.Log("<color=cyan>[Player] 방패 밀치기(Shield Slam) 진입</color>");
        }

        public void Update()
        {
            m_Timer += Time.deltaTime;
            if (!m_HasSlammed && m_Timer >= m_Duration * m_Definition.ActionTriggerRatio)
            {
                m_HasSlammed = true;
                ExecuteSlam();
            }

            if (m_Timer >= m_Duration)
            {
                m_Player.ChangeState(new PlayerIdleState(m_Player));
            }
        }

        public void Exit()
        {
            if (m_Player.Anim != null)
            {
                m_Player.Anim.speed = 1.0f;
            }
        }

        private void ExecuteSlam()
        {
            Vector2 slamDirection = m_Player.IsFacingRight ? Vector2.right : Vector2.left;
            Vector2 center = (Vector2)m_Player.transform.position + m_Definition.HitboxOffset;
            var roll = m_Player.Combat.RollDamage(m_Definition.DamageMultiplier);
            Collider2D[] hits = m_Player.Combat.OverlapBoxHitScan(center, m_Definition.HitboxSize);
            bool hitSomething = false;
            foreach (Collider2D hit in hits)
            {
                IDamageable damageable = hit.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    DamageInfo info = m_Player.Combat.CreateDamageInfo(roll, (Vector2)hit.transform.position,
                        slamDirection, m_Definition.KnockbackForce);
                    m_Player.Combat.ApplyDamage(damageable, info, hit.gameObject);
                    hitSomething = true;
                    GameObject dustPrefab = m_Definition.DustPrefab != null
                        ? m_Definition.DustPrefab
                        : m_Player.ShieldSlamDustPrefab;
                    if (dustPrefab != null)
                    {
                        PoolManager.Instance.Get(dustPrefab, hit.transform.position, Quaternion.identity);
                    }

                    if (hit.TryGetComponent<Rigidbody2D>(out var enemyRb))
                    {
                        Vector2 knockbackVector = new Vector2(slamDirection.x * m_Definition.KnockbackForce,
                            m_Definition.KnockbackUpwardForce);
                        enemyRb.linearVelocity = knockbackVector;
                    }
                }
            }

            string sfxAddress = string.IsNullOrEmpty(m_Definition.SFXAddress)
                ? m_Player.X_SFXAddress
                : m_Definition.SFXAddress;
            m_Player.PlayAddressableSFX(sfxAddress);
            if (hitSomething)
            {
                m_Player.TriggerHitFeedback(slamDirection, m_Definition.HitShakeForceOnHit,
                    m_Definition.HitStopDuration);
            }
        }
    }
}