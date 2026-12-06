using Player.Components;
using UnityEngine;

namespace Player.Skills.Bandit
{
    /// <summary>
    /// 밴딧 소등/암살. 단일 고배율 사격 후 처치 시 모든 스킬 쿨다운을 초기화합니다.
    /// 타이머 비율 트리거 방식(ShieldSlam과 동일 패턴)이라 애니메이션 이벤트가 필요 없습니다.
    /// </summary>
    public class LightsOutState : IState
    {
        private readonly PlayerHub m_Player;
        private readonly SkillDefinition m_Definition;
        private readonly float m_Duration;
        private float m_Timer;
        private bool m_HasFired;

        // AI작성: 
        public LightsOutState(PlayerHub player, SkillDefinition definition)
        {
            m_Player = player;
            m_Definition = definition;
            m_Duration = definition.BaseDuration / player.Stats.AttackSpeed.Value;
        }

        // AI작성: 
        public void Enter()
        {
            m_Timer = 0f;
            m_HasFired = false;
            if (m_Player.Rb != null)
            {
                m_Player.Rb.linearVelocity = new Vector2(0f, m_Player.Rb.linearVelocity.y);
            }
            if (m_Player.Anim != null)
            {
                m_Player.Anim.speed = m_Player.Stats.AttackSpeed.Value;
                m_Player.Anim.Play(m_Definition.AnimationName);
            }
            EventBus.Subscribe<MonsterDiedEvent>(OnMonsterDied);
            m_Player.CooldownManager.UseSkill(m_Definition.SlotType, m_Definition.CooldownOverride);
        }

        // AI작성: 
        public void Update()
        {
            m_Timer += Time.deltaTime;
            if (!m_HasFired && m_Timer >= m_Duration * m_Definition.ActionTriggerRatio)
            {
                m_HasFired = true;
                ExecuteShot();
            }
            if (m_Timer >= m_Duration)
            {
                if (m_Player.MovementInput.x != 0f)
                {
                    m_Player.ChangeState(new PlayerWalkState(m_Player));
                }
                else
                {
                    m_Player.ChangeState(new PlayerIdleState(m_Player));
                }
            }
        }

        // AI작성: 
        public void Exit()
        {
            EventBus.Unsubscribe<MonsterDiedEvent>(OnMonsterDied);
            if (m_Player.Anim != null)
            {
                m_Player.Anim.speed = 1.0f;
            }
        }

        // AI작성: 
        private void ExecuteShot()
        {
            Vector2 direction = m_Player.IsFacingRight ? Vector2.right : Vector2.left;
            Vector2 origin = m_Player.Combat.GetShootOrigin(direction);
            RaycastHit2D[] hits = m_Player.Combat.RaycastHitScan(origin, direction, m_Definition.Range);
            DamageRoll roll = m_Player.Combat.RollDamage(m_Definition.DamageMultiplier);
            bool hitSomething = false;
            foreach (RaycastHit2D hit in hits)
            {
                IDamageable damageable = hit.collider.GetComponent<IDamageable>();
                if (damageable == null)
                {
                    continue;
                }
                DamageInfo info = m_Player.Combat.CreateDamageInfo(roll, hit.point, direction, m_Definition.KnockbackForce);
                m_Player.Combat.ApplyDamage(damageable, info, hit.collider.gameObject);
                hitSomething = true;
                break;
            }
            string sfxAddress = string.IsNullOrEmpty(m_Definition.SFXAddress)
                ? m_Player.V_SFXAddress
                : m_Definition.SFXAddress;
            m_Player.PlayAddressableSFX(sfxAddress);
            float shakeForce = hitSomething
                ? m_Definition.HitShakeForceOnHit
                : m_Definition.HitShakeForceOnMiss;
            m_Player.TriggerHitFeedback(direction, shakeForce, m_Definition.HitStopDuration);
        }

        // AI작성: 
        private void OnMonsterDied(MonsterDiedEvent e)
        {
            if (!m_HasFired)
            {
                return;
            }
            m_Player.CooldownManager.ResetAllCooldowns();
            Debug.Log("<color=yellow>[밴딧] 소등 처치 성공: 모든 스킬 쿨다운 초기화</color>");
        }
    }
}