using Cinemachine;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace Player.Components
{
    public enum EDustType
    {
        Dash,
        Jump,
        Recoil
    }

    public class PlayerModerator : MonoBehaviour, IDamageable
    {
        [Header("Survivor Data")]
        [SerializeField] private SurvivorData survivorData;
        public SurvivorData SurvivorData => survivorData;
        protected IState m_CurrentState;

        private bool m_IsHitStopping = false;
        private PlayerInventory m_inventory;

        public PlayerMovement Movement { get; private set; }
        public PlayerCombat Combat { get; private set; }
        public PlayerStats Stats { get; private set; }
        public Rigidbody2D Rb { get; private set; }
        public Animator Anim { get; private set; }
        public bool IsInvincible { get; set; } = false; // 무적 상태 스위치
        public int OriginalLayer { get; private set; }  // 원래 레이어 기억용

        public virtual IState GetPrimaryAttackState() { return null; }
        public virtual IState GetSecondaryAttackState() { return null; }
        public virtual IState GetUtilitySkillState() { return null; }
        public virtual IState GetUltimateSkillState() { return null; }

        public SpriteRenderer SpriteRendererComponent { get; private set; }

        [Header("Defense System")]
        public bool IsDefending { get; protected set; } = false;

        [Header("Player Stats")]
        public float JumpForce = 5f;
        public float MaxFallSpeed = 10f;

        [Header("VFX Settings")]
        [SerializeField] private GameObject m_ShieldSlamDustPrefab;
        public GameObject ShieldSlamDustPrefab => m_ShieldSlamDustPrefab;

        [Header("Effects (Addressable)")]
        public string DustAddress = "PlayerDustEffect";
        public Transform FeetPos;

        [Header("Dash Settings")]
        public float DashSpeed = 5f;
        public float DashDuration = 0.2f;

        [Header("Hit Feedback")]
        public CinemachineImpulseSource ImpulseSource;

        [Header("Skill System")]
        public SkillCooldownManager CooldownManager;

        [Header("Skill Sounds (Addressable)")]
        public string Z_SFXAddress = "";
        public string X_SFXAddress = "";
        [Tooltip("C 스킬 사운드 필요시 등록, 회피 별개  ")]
        public string C_SFXAddress = "";
        public string V_SFXAddress = "";
        public string VStrengthened_SFXAddress = "";

        [Header("Movement Sounds (Addressable)")]
        public string Jump_SFXAddress = "";
        public string Dash_SFXAddress = "";

        [Header("Ladder Settings")]
        public LayerMask LadderLayer;
        public float LadderCheckDistance = 0.5f;

        [Header("Muzzle Position")]
        public Transform MuzzlePos;

        [Header("Melee Hitbox")]
        public Collider2D MeleeCollider;

        public PlayerInput Input { get; private set; }
        public Vector2 MovementInput { get; private set; }
        public bool IsFacingRight { get; private set; } = true;

        private void Awake()
        {
            Rb = GetComponent<Rigidbody2D>();
            Anim = GetComponentInChildren<Animator>();
            SpriteRendererComponent = GetComponentInChildren<SpriteRenderer>();
            CooldownManager = GetComponent<SkillCooldownManager>();
            OriginalLayer = gameObject.layer;
            Stats = GetComponent<PlayerStats>();
            m_inventory = GetComponent<PlayerInventory>();
            Input = GetComponent<PlayerInput>();
            Movement = GetComponent<PlayerMovement>();
            Combat = GetComponent<PlayerCombat>();

            if (Input == null)
            {
                Input = gameObject.AddComponent<PlayerInput>();
                Debug.LogWarning("[PlayerModerator] 프리팹에 PlayerInput이 없어 런타임에 추가됬습니다. ");
            }

            if (Movement == null)
            {
                Movement = gameObject.AddComponent<PlayerMovement>();
                Debug.LogWarning("[PlayerModerator] PlayerMovement가 프리팹에 없어 런타임에 추가됬습니다.");
            }

            if (Combat == null)
            {
                Combat = gameObject.AddComponent<PlayerCombat>();
                Debug.LogWarning("[PlayerModerator] PlayerCombat이 프리팹에 없어 런타임에 추가됬습니다.");
            }

            if (DifficultyManager.Instance.SelectedDifficulty == EGameDifficulty.Drizzle)
            {
                // 이슬비 난이도일 경우 체력 50% 증가, 초당 재생량 증가
                Stats.MaxHealth.AddModifier(new StatModifier(0.5f, StatModType.PercentAdd, "DrizzleBuff"));
                Stats.HealthRegen.AddModifier(new StatModifier(2.0f, StatModType.Flat, "DrizzleBuff"));
            }
        }

        private void OnEnable()
        {
            EventBus.Subscribe<PlayerKnockbackEvent>(OnPlayerKnockback);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<PlayerKnockbackEvent>(OnPlayerKnockback);
        }

        private void Start()
        {
            ChangeState(new PlayerIdleState(this));
        }

        private void Update()
        {
            MovementInput = Input.Movement.normalized;
            UpdateFacingDirection();

            if (m_CurrentState != null)
            {
                m_CurrentState.Update();
            }
        }

        /// <summary>
        /// Z/X/C/V 스킬 입력을 처리합니다.
        /// 스킬이 발동되어 상태 전이가 발생하면 true를 반환
        /// </summary>
        public bool TryHandleSkillInput()
        {
            // Z 스킬 (Primary Attack)
            if (Input.IsPrimaryAttackPressed && CooldownManager.IsSkillReady(SkillType.Primary_Z))
            {
                IState state = GetPrimaryAttackState();
                if (state != null)
                {
                    ChangeState(state);
                    return true;
                }
            }

            // X 스킬 (Secondary Attack)
            if (Input.IsSecondaryAttackPressed && CooldownManager.IsSkillReady(SkillType.Secondary_X))
            {
                IState state = GetSecondaryAttackState();
                if (state != null)
                {
                    ChangeState(state);
                    return true;
                }
            }

            // C 스킬 (Utility Skill)
            if (Input.IsUtilitySkillPressed && CooldownManager.IsSkillReady(SkillType.Utility_C))
            {
                IState state = GetUtilitySkillState();
                if (state != null)
                {
                    ChangeState(state);
                    return true;
                }
            }

            // V 스킬 (Ultimate Skill)
            if (Input.IsUltimateSkillPressed && CooldownManager.IsSkillReady(SkillType.Ultimate_V))
            {
                IState state = GetUltimateSkillState();
                if (state != null)
                {
                    ChangeState(state);
                    return true;
                }
            }

            return false;
        }

        // ==========================================
        //  넉백 이벤트 발생 시 실행 로직
        // ==========================================
        private void OnPlayerKnockback(PlayerKnockbackEvent e)
        {
            if (IsInvincible) return;

            Vector2 finalKnockback = Vector2.zero;

            if (Mathf.Abs(e.HitDirection.x) > Mathf.Abs(e.HitDirection.y))
            {
                // 좌/우 타격 
                float pushDirX = Mathf.Sign(e.HitDirection.x);
                finalKnockback = new Vector2(pushDirX, 0.3f).normalized * e.KnockbackForce;
            }
            else
            {
                // 위/아래 타격
                if (e.HitDirection.y > 0)
                {
                    finalKnockback = new Vector2(0f, 1f) * e.KnockbackForce;
                }
                else
                {
                    float backwardDir = (transform.position.x > e.AttackerPosX) ? 1f : -1f;
                    finalKnockback = new Vector2(backwardDir, 0.5f).normalized * e.KnockbackForce;
                }
            }

            Rb.linearVelocity = Vector2.zero;
            Rb.AddForce(finalKnockback, ForceMode2D.Impulse);

            //Todo : 플레이어 스턴 구현 
        }

        /// <summary>
        /// 캐릭터의 좌우 방향 전환을 처리합니다. 자식 클래스에서 오버라이드하여 방향을 고정
        /// </summary>
        protected virtual void UpdateFacingDirection()
        {
            if (MovementInput.x > 0)
            {
                IsFacingRight = true;
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
            else if (MovementInput.x < 0)
            {
                IsFacingRight = false;
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
        }

        public void ChangeState(IState newState)
        {
            if (m_CurrentState != null) m_CurrentState.Exit();
            m_CurrentState = newState;
            m_CurrentState.Enter();
        }

        private void FixedUpdate()
        {
            if (Rb.linearVelocity.y < -MaxFallSpeed)
            {
                Rb.linearVelocity = new Vector2(Rb.linearVelocity.x, -MaxFallSpeed);
            }
        }

        /// <summary>
        /// 어드레서블 주소로 오디오 클립을 비동기 로드하여 사운드 매니저를 통해 재생합니다.
        /// </summary>
        public void PlayAddressableSFX(string sfxAddress)
        {
            if (string.IsNullOrEmpty(sfxAddress)) return;

            AddressableManager.Instance.LoadAssetAsync<AudioClip>(sfxAddress, (clip) =>
            {
                if (clip != null)
                {
                    SoundManager.Instance.PlaySFX(clip);
                }
                else
                {
                    Debug.LogError($"[어드레서블 에러] '{sfxAddress}' 주소로 효과음을 찾을 수 없습니다!");
                }
            });
        }

        public void SpawnDustEffect(bool isFacingRight, EDustType dustType)
        {
            if (FeetPos == null)
            {
                Debug.LogWarning(" FeetPos가 할당되지 않았습니다 ,인스펙터를 확인하세요.");
                return;
            }

            AddressableManager.Instance.LoadAssetAsync<GameObject>(DustAddress, (prefab) =>
            {
                if (prefab != null)
                {
                    Vector3 spawnPos = FeetPos.position;
                    string animName = "";

                    switch (dustType)
                    {
                        case EDustType.Dash:
                            animName = isFacingRight ? "Dash_Right_Dust" : "Dash_Left_Dust";
                            break;
                        case EDustType.Jump:
                            animName = isFacingRight ? "Jump_Right_Dust" : "Jump_Left_Dust";
                            break;
                        case EDustType.Recoil:
                            animName = isFacingRight ? "Dash_Left_Dust" : "Dash_Right_Dust";
                            float offsetX = isFacingRight ? -0.5f : 0.5f;
                            spawnPos = new Vector3(spawnPos.x + offsetX, spawnPos.y, spawnPos.z);
                            break;
                        default:
                            throw new NotImplementedException($"unhandled: {dustType}");
                    }

                    GameObject dust = Instantiate(prefab, spawnPos, Quaternion.identity);
                    Animator dustAnim = dust.GetComponent<Animator>();
                    if (dustAnim != null)
                    {
                        dustAnim.Play(animName);
                    }
                    Destroy(dust, 0.5f);
                }
                else
                {
                    Debug.LogError($"[어드레서블 에러] '{DustAddress}' 주소로 프리팹을 찾을 수 없습니다! " +
                        $"Addressables Groups 창의 Key와 이름이 똑같은지 확인하세요.");
                }
            });
        }

        /// <summary>
        /// Scene 뷰에서 플레이어 몸 중심과 발밑에서 레이저를 시각적으로 표시합니다. (디버그용)
        /// </summary>
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Vector2 centerPos = (Vector2)transform.position + new Vector2(-0.04f, 0.2f);
            Gizmos.DrawRay(centerPos, Vector2.up * LadderCheckDistance);

            if (FeetPos != null)
            {
                Gizmos.DrawRay(FeetPos.position, Vector2.down * LadderCheckDistance);
            }
        }

        public void TriggerHitFeedback(Vector2 direction, float shakeForce, float hitStopDuration)
        {
            if (ImpulseSource != null)
            {
                ImpulseSource.GenerateImpulse(new Vector3(direction.x * shakeForce, 0f, 0f));
            }

            if (!m_IsHitStopping && hitStopDuration > 0f)
            {
                StartCoroutine(HitStopRoutine(hitStopDuration));
            }
        }

        /// <summary>
        /// 싱글 플레이 기반으로 플레이어가 공격을 맞았을 때 잠시 시간을 멈추는 효과를 발생시킵니다. (Hit Stop)
        /// 멀티 플레이에서는 사용하지 않을 계획입니다. 
        /// </summary>
        /// <param name="duration">멈춤 지속 시간</param>
        public void TriggerHitStop(float duration = 0.05f)
        {
            if (!m_IsHitStopping && duration > 0f)
            {
                StartCoroutine(HitStopRoutine(duration));
            }
        }

        private IEnumerator HitStopRoutine(float duration)
        {
            m_IsHitStopping = true;
            Time.timeScale = 0f;
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = 1f;
            m_IsHitStopping = false;
        }

        public void OnSkillActionTrigger()
        {
            if (m_CurrentState is PlayerAttackState attackState)
            {
                attackState.OnActionTriggered();
            }
        }

        /// <summary>
        /// 애니메이션 이벤트에서 호출하여, 공격 후딜레이 캔슬(대시 등)을 허용합니다.
        /// </summary>
        public void EnableActionCancel()
        {
            if (m_CurrentState is PlayerAttackState attackState)
            {
                attackState.SetCanCancel(true);
            }
        }

        public void EnableHitbox()
        {
            //Debug.Log("<color=cyan>[PlayerModerator] EnableHitbox 호출 - 공격 판정 ON</color>");
            if (MeleeCollider != null)
            {
                MeleeCollider.enabled = true;
            }
            else
            {
                Debug.LogWarning("[PlayerModerator] MeleeCollider가 인스펙터에 할당되지 않았습니다");
            }
        }

        public void DisableHitbox()
        {
            Debug.Log("<color=cyan>[PlayerModerator] DisableHitbox 호출 - 공격 판정 OFF</color>");
            if (MeleeCollider != null)
            {
                MeleeCollider.enabled = false;
            }
        }

        /// <summary>
        /// 적을 타격했을 때 호출합니다.
        /// </summary>
        public void OnEnemyHit(GameObject target, float damage)
        {
            if (m_inventory != null)
            {
                m_inventory.OnHitEnemyTrigger(target, damage);
            }
        }

        /// <summary>
        /// 적을 처치했을 때 호출합니다. 
        /// </summary>
        public void OnEnemyKilled(GameObject target)
        {
            if (m_inventory != null)
            {
                m_inventory.OnKillEnemyTrigger(target);
            }
        }

        /// <summary>
        /// 플레이어가 피해를 입었을 때 호출합니다.
        /// </summary>
        public void TakeDamage(DamageInfo info)
        {
            if (m_CurrentState is PlayerDeathState || IsInvincible)
            {
                return;
            }

            // ==========================================
            //  방패 방어 모드 (전방 타격 무효화)
            // ==========================================
            if (IsDefending)
            {
                bool hasHorizontalComponent = Mathf.Abs(info.HitDirection.x) > 0.01f;
                bool isAttackFromFront = !hasHorizontalComponent ||
                                          (IsFacingRight && info.HitDirection.x < 0) ||
                                          (!IsFacingRight && info.HitDirection.x > 0);

                if (isAttackFromFront && !info.IsUnblockable)
                {
                    Debug.Log($"<color=cyan>[방어 성공]</color> 방패로 데미지 {info.Amount:F1}를 막아냈습니다!");
                    EventBus.Publish<PlayerBlockSuccessEvent>(new PlayerBlockSuccessEvent
                    {
                        BlockedAmount = info.Amount,
                        HitPoint = transform.position + new Vector3(0, 1f, 0)
                    });

                    OnBlockSuccess(info);   //자식 클래스가 가져가서 사용 
                    return;
                }
            }

            // ==========================================
            // . 기존 피격 및 체력 차감 로직 (방어 실패 또는 일반 피격)
            // ==========================================
            float finalDamage = info.Amount;

            if (m_inventory != null)
            {
                m_inventory.OnTakeDamageTrigger(finalDamage);
            }

            if (Stats != null)
            {
                Stats.CurrentHealth -= finalDamage;
                Stats.CurrentHealth = Mathf.Max(0f, Stats.CurrentHealth);

                Debug.Log($"[Player] 피격! 받은 데미지: {finalDamage:F1} / 남은 체력: {Stats.CurrentHealth:F1} / 최대 체력: {Stats.MaxHealth.Value:F1}");

                EventBus.Publish<PlayerDamagedEvent>(new PlayerDamagedEvent
                {
                    CurrentHp = Stats.CurrentHealth,
                    MaxHp = Stats.MaxHealth.Value
                });

                if (Stats.CurrentHealth <= 0f)
                {
                    Die();
                }
            }
        }

        /// <summary>
        /// 방어 성공 시 호출됩니다. 자식 클래스(Enforcer)에서 오버라이드하여 사운드나 이펙트를 추가할 수 있습니다.
        /// </summary>
        protected virtual void OnBlockSuccess(DamageInfo info)
        {
            // 기본 플레이어는 아무것도 안 해도 됩니다.
        }

        /// <summary>
        /// 방향 정보 없이 순수 데미지만 넣는 함수. 방어 불가 처리,
        /// 치트/디버그 전용
        /// </summary>
        /// <param name="incomingDamage"></param>
        public void TakeDamage(float incomingDamage)
        {
            TakeDamage(new DamageInfo { Amount = incomingDamage, IsUnblockable = true });
        }

        /// <summary>
        /// 플레이어 사망 처리 함수
        /// </summary>
        public void Die()
        {
            if (m_CurrentState is not PlayerDeathState)
            {
                ChangeState(new PlayerDeathState(this));
            }
        }
    }
}