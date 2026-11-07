using System.Collections.Generic;
using UnityEngine;

namespace Player.Components
{
    /// <summary>
    /// 1회 데미지 => 크리티컬은 샷당 1회만 결정되어 전 피격에 공유
    /// </summary>
    public struct DamageRoll
    {
        public float Amount;
        public bool IsCrit;
    }

    /// <summary>
    /// 데미지, DamageInfo 생성, 판정 스캔 전담 전투 모듈
    /// 공격 State는 이 컴포넌트의 메서드만 호출하며 데미지를 직접 생성하지 않습니다.
    /// </summary>
    public class PlayerCombat : MonoBehaviour
    {
        private PlayerHub m_Player;
        private PlayerStats m_Stats;

        private int m_ScanLayerMask;
        private int m_EnemyLayerMask;
        private int m_GroundLayer;
        private int m_WallLayer;
        private int m_DefaultLayer;
        private int m_OneWayLayer;

        private void Awake()
        {
            m_Player = GetComponent<PlayerHub>();
            m_Stats = GetComponent<PlayerStats>();
            m_ScanLayerMask = LayerMask.GetMask("Enemy", "FlyingEnemy", "Ground", "OneWayGround", "Wall", "Default");
            m_EnemyLayerMask = LayerMask.GetMask("Enemy", "FlyingEnemy");
            m_GroundLayer = LayerMask.NameToLayer("Ground");
            m_WallLayer = LayerMask.NameToLayer("Wall");
            m_DefaultLayer = LayerMask.NameToLayer("Default");
            m_OneWayLayer = LayerMask.NameToLayer("OneWayGround");
        }

        // ==========================================
        //  데미지 롤 / 정보 생성 / 적용
        // ==========================================

        /// <summary>
        /// 크리티컬을 1회 롤하고 최종 데미지를 계산합니다.
        /// </summary>
        public DamageRoll RollDamage(float damageMultiplier)
        {
            bool isCrit = m_Stats.RollCriticalHit();
            float baseDamage = m_Stats.Damage.Value * damageMultiplier;
            float finalDamage = isCrit ? baseDamage * m_Stats.CritDamage.Value : baseDamage;
            return new DamageRoll { Amount = finalDamage, IsCrit = isCrit };
        }

        /// <summary>
        /// 롤 결과로 DamageInfo를 생성합니다
        /// </summary>
        public DamageInfo CreateDamageInfo(DamageRoll roll, Vector2 hitPoint, Vector2 hitDirection, float knockbackForce, GameObject attacker = null, bool canProc = true)
        {
            return new DamageInfo
            {
                Amount = roll.Amount,
                HitPoint = hitPoint,
                HitDirection = hitDirection,
                KnockbackForce = knockbackForce,
                Attacker = attacker != null ? attacker : m_Player.gameObject,
                IsCrit = roll.IsCrit,
                CanProc = canProc
            };
        }

        /// <summary>
        /// 데미지를 적용 -> 아이템 발동(OnEnemyHit)은 target 전달 시에만 수행합니다.
        /// </summary>
        public void ApplyDamage(IDamageable damageable, DamageInfo info, GameObject target = null)
        {
            damageable.TakeDamage(info);
            if (info.CanProc && target != null)
            {
                OnEnemyHit(target, info.Amount);
            }
        }


        //======================================================
        //피격, 방어, 사망 판정 
        //======================================================
        /// <summary>
        /// Applies the specified damage information.
        /// </summary>
        /// <param name="info">Damage information to apply.</param>
        public void TakeDamage(DamageInfo info)
        {
            if (m_Player.CurrentState is PlayerDeathState || m_Player.IsInvincible)
            {
                return;
            }

            //방패 방어 모드 (전방 타격 무효)
            if (m_Player.IsDefending)
            {
                bool hasHorizontalComponent = Mathf.Abs(info.HitDirection.x) > 0.01f;
                bool isAttackFromFront = !hasHorizontalComponent ||
                                  (m_Player.IsFacingRight && info.HitDirection.x < 0) ||
                                  (!m_Player.IsFacingRight && info.HitDirection.x > 0);

                if (isAttackFromFront && !info.IsUnblockable)
                {
                    Debug.Log($"<color=cyan>[방어 성공]</color> 방패로 데미지 {info.Amount:F1}를 막아냈습니다!");
                    EventBus.Publish<PlayerBlockSuccessEvent>(new PlayerBlockSuccessEvent
                    {
                        BlockedAmount = info.Amount,
                        HitPoint = m_Player.transform.position + new Vector3(0, 1f, 0)
                    });

                    m_Player.OnBlockSuccess(info);
                    return;
                }
            }
            float finalDamage = info.Amount;
            if (m_Player.Inventory != null)
            {
                m_Player.Inventory.OnTakeDamageTrigger(finalDamage);
            }

            if (m_Player.Stats != null)
            {
                m_Player.Stats.CurrentHealth -= finalDamage;
                m_Player.Stats.CurrentHealth = Mathf.Max(0f, m_Player.Stats.CurrentHealth);

                Debug.Log($"[Player] 피격! 받은 데미지: {finalDamage:F1} / " +
                    $"남은 체력: {m_Player.Stats.CurrentHealth:F1} " +
                    $"/ 최대 체력: {m_Player.Stats.MaxHealth.Value:F1}");

                EventBus.Publish<PlayerDamagedEvent>(new PlayerDamagedEvent
                {
                    CurrentHp = m_Player.Stats.CurrentHealth,
                    MaxHp = m_Player.Stats.MaxHealth.Value
                });

                if (m_Player.Stats.CurrentHealth <= 0f)
                {
                    m_Player.Die();
                }
            }
        }

        /// <summary>
        ///방향 정보 없이 순수 데미지만 넣는 함수 , 방어 판정은 하지 않음, -> 치트 디버그 사용 
        ///
        public void TakeDamage(float incomingDamage)
        {
            TakeDamage(new DamageInfo { Amount = incomingDamage, IsUnblockable = true });
        }

        /// <summary>
        /// 히트박스 제어 
        /// </summary>
        public void EnableHitbox()
        {
            if (m_Player.MeleeCollider != null)
            {
                m_Player.MeleeCollider.enabled = true;
            }
            else
            {
                Debug.LogWarning("[PlayerCombat] MeleeCollider가 인스펙터에 할당되지 않았습니다");
            }
        }
        public void DisableHitbox()
        {
            if (m_Player.MeleeCollider != null)
            {
                m_Player.MeleeCollider.enabled = false;
            }
        }


        // ==========================================
        //  판정 스캔
        // ==========================================

        /// <summary>
        /// 총구 원점을 반환합니다. MuzzlePos가 없으면 기존 폴백 공식을 사용합니다.
        /// </summary>
        public Vector2 GetShootOrigin(Vector2 shootDirection)
        {
            if (m_Player.MuzzlePos != null)
            {
                return (Vector2)m_Player.MuzzlePos.position;
            }
            return (Vector2)m_Player.transform.position + new Vector2(shootDirection.x * 0.5f, 0.2f);
        }

        /// <summary>
        /// 선형 스캔. 거리순 정렬 후 지형에서 절단합니다.
        /// </summary>
        public RaycastHit2D[] RaycastHitScan(Vector2 origin, Vector2 direction, float range)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, range, m_ScanLayerMask);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            return TruncateAtTerrain(hits);
        }

        /// <summary>
        /// 박스형 방향 스캔(샷건 계열). 거리순 정렬 후 지형에서 절단합니다.
        /// </summary>
        public RaycastHit2D[] BoxHitScan(Vector2 origin, Vector2 size, Vector2 direction, float range)
        {
            RaycastHit2D[] hits = Physics2D.BoxCastAll(origin, size, 0f, direction, range, m_ScanLayerMask);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            return TruncateAtTerrain(hits);
        }

        /// <summary>
        /// 정적 박스 오버랩 스캔(EnemyLayer 전용)
        /// </summary>
        public Collider2D[] OverlapBoxHitScan(Vector2 center, Vector2 size)
        {
            return Physics2D.OverlapBoxAll(center, size, 0f, m_EnemyLayerMask);
        }

        /// <summary>
        /// 원형 오버랩 스캔(EnemyLayer 전용). 원본과 동일하게 정렬하지 않습니다.
        /// </summary>
        public Collider2D[] OverlapCircleHitScan(Vector2 center, float radius)
        {
            return Physics2D.OverlapCircleAll(center, radius, m_EnemyLayerMask);
        }

        // ==========================================
        //  private
        // ==========================================

        private RaycastHit2D[] TruncateAtTerrain(RaycastHit2D[] hits)
        {
            List<RaycastHit2D> result = new List<RaycastHit2D>();
            foreach (RaycastHit2D hit in hits)
            {
                // 지형 레이어인지 확인
                if (IsTerrainLayer(hit.collider.gameObject.layer))
                {
                    break;
                }
                result.Add(hit);
            }
            return result.ToArray();
        }

        private bool IsTerrainLayer(int layer)
        {
            return layer == m_GroundLayer || layer == m_WallLayer || layer == m_DefaultLayer || layer == m_OneWayLayer;
        }

        // ==========================================
        //  적 타격·처치 중계
        // ==========================================

        /// <summary>
        /// 적을 타격했을 때 호출합니다.
        /// </summary>
        public void OnEnemyHit(GameObject target, float damage)
        {
            if (m_Player.Inventory != null)
            {
                m_Player.Inventory.OnHitEnemyTrigger(target, damage);
            }
        }

        /// <summary>
        /// 적을 처치했을 때 호출합니다.
        /// </summary>
        public void OnEnemyKilled(GameObject target)
        {
            if (m_Player.Inventory != null)
            {
                m_Player.Inventory.OnKillEnemyTrigger(target);
            }
        }
    }
}