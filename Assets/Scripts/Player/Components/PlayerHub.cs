using Cinemachine;
using Player.Core;
using Player.FSM;
using UnityEngine;
using Player.Skills;

namespace Player.Components
{
    public enum EDustType
    {
        Dash,
        Jump,
        Recoil
    }

    /// <summary>
    /// 플레이어 허브. 컴포넌트 연결, FSM 상태 관리, 입력 라우팅, 애니메이션 이벤트 중계를 담당
    /// 컴포넌트 조립형 허브 구조
    /// </summary>
    public class PlayerHub : MonoBehaviour, IDamageable
    {
        [Header("Survivor Data")]
        [SerializeField] private SurvivorData m_SurvivorData;
        public SurvivorData SurvivorData => m_SurvivorData;
        protected IState m_CurrentState;

        private PlayerInventory m_Inventory;

        public PlayerMovement Movement { get; private set; }
        public PlayerCombat Combat { get; private set; }
        public PlayerFeedback Feedback { get; private set; }
        public PlayerSkillCaster SkillCaster { get; private set; }
        public PlayerStats Stats { get; private set; }
        public Rigidbody2D Rb { get; private set; }
        public Animator Anim { get; private set; }
        
        public bool IsInvincible { get; set; }
        public int OriginalLayer { get; private set; }
        public IState CurrentState => m_CurrentState;
        public PlayerInventory Inventory => m_Inventory;

        public virtual IState GetPrimaryAttackState() { return null; }
        public virtual IState GetSecondaryAttackState() { return null; }
        public virtual IState GetUtilitySkillState() { return null; }
        public virtual IState GetUltimateSkillState() { return null; }

        public SpriteRenderer SpriteRendererComponent { get; private set; }

        [Header("Defense System")]
        public bool IsDefending { get;  set; } = false;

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
            m_Inventory = GetComponent<PlayerInventory>();
            Input = GetComponent<PlayerInput>();
            Movement = GetComponent<PlayerMovement>();
            Combat = GetComponent<PlayerCombat>();
            Feedback = GetComponent<PlayerFeedback>();

            if (Input == null)
            {
                Input = gameObject.AddComponent<PlayerInput>();
                Debug.LogWarning("[PlayerHub] 프리팹에 PlayerInput이 없어 런타임에 추가됬습니다. ");
            }

            if (Movement == null)
            {
                Movement = gameObject.AddComponent<PlayerMovement>();
                Debug.LogWarning("[PlayerHub] PlayerMovement가 프리팹에 없어 런타임에 추가됬습니다.");
            }

            if (Combat == null)
            {
                Combat = gameObject.AddComponent<PlayerCombat>();
                Debug.LogWarning("[PlayerHub] PlayerCombat이 프리팹에 없어 런타임에 추가됬습니다.");
            }

            if (Feedback == null)
            {
                Feedback = gameObject.AddComponent<PlayerFeedback>();
                Debug.LogWarning("[PlayerHub] PlayerFeedback이 프리팹에 없어 런타임에 추가됬습니다.");
            }

            SkillCaster = GetComponent<PlayerSkillCaster>();
            if (SkillCaster == null)
            {
                SkillCaster = gameObject.AddComponent<PlayerSkillCaster>();
                Debug.LogWarning("[PlayerHub] PlayerSKillCast가 프리팹에 없어 런타임에 추가됬습니다.");
            }
            Feedback.Setup(ImpulseSource, FeetPos, DustAddress);
            SkillCaster.Initialize(this);
            

            if (DifficultyManager.Instance.SelectedDifficulty == EGameDifficulty.Drizzle)
            {
                Stats.MaxHealth.AddModifier(new StatModifier(0.5f, StatModType.PercentAdd, "DrizzleBuff"));
                Stats.HealthRegen.AddModifier(new StatModifier(2.0f, StatModType.Flat, "DrizzleBuff"));
            }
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
        /// 스킬이 발동되어 상태 전이가 발생하면 true를 반환합니다.
        /// </summary>
        public bool TryHandleSkillInput()
        {
            // Z 스킬 (Primary Attack)
            if (Input.IsPrimaryAttackPressed && CooldownManager.IsSkillReady(ESkillType.Primary_Z))
            {
                IState state = SkillCaster.CreateState(ESkillType.Primary_Z);
                if (state == null)
                {
                    state = GetPrimaryAttackState();
                }
                if (state != null)
                {
                    ChangeState(state);
                    return true;
                }
            }

            // X 스킬 (Secondary Attack)
            if (Input.IsSecondaryAttackPressed && CooldownManager.IsSkillReady(ESkillType.Secondary_X))
            {
                IState state = SkillCaster.CreateState(ESkillType.Secondary_X);
                if (state == null)
                {
                    state = GetSecondaryAttackState();
                }
                if (state != null)
                {
                    ChangeState(state);
                    return true;
                }
            }

            // C 스킬 (Utility Skill)
            if (Input.IsUtilitySkillPressed && CooldownManager.IsSkillReady(ESkillType.Utility_C))
            {
                IState state = SkillCaster.CreateState(ESkillType.Utility_C);
                if (state == null)
                {
                    state = GetUtilitySkillState();
                }
                if (state != null)
                {
                    ChangeState(state);
                    return true;
                }
            }

            // V 스킬 (Ultimate Skill)
            if (Input.IsUltimateSkillPressed && CooldownManager.IsSkillReady(ESkillType.Ultimate_V))
            {
                IState state = SkillCaster.CreateState(ESkillType.Ultimate_V);
                if (state == null)
                {
                    state = GetUltimateSkillState();
                }
                if (state != null)
                {
                    ChangeState(state);
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 캐릭터의 좌우 방향 전환을 처리합니다. 자식 클래스에서 오버라이드하여 방향을 고정합니다.
        /// </summary>
        protected virtual void UpdateFacingDirection()
        {
            if (IsDefending)
            {
                return;
            }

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

        // ==========================================
        //  위임 메서드 
        // ==========================================

        public void PlayAddressableSFX(string sfxAddress)
        {
            Feedback.PlayAddressableSFX(sfxAddress);
        }

        public void SpawnDustEffect(bool isFacingRight, EDustType dustType)
        {
            Feedback.SpawnDustEffect(isFacingRight, dustType);
        }

        public void TriggerHitFeedback(Vector2 direction, float shakeForce, float hitStopDuration)
        {
            Feedback.TriggerHitFeedback(direction, shakeForce, hitStopDuration);
        }

        public void TriggerHitStop(float duration = 0.05f)
        {
            Feedback.TriggerHitStop(duration);
        }

        public void OnSkillActionTrigger()
        {
            if (m_CurrentState is PlayerAttackState attackState)
            {
                attackState.OnActionTriggered();
            }
        }

        public void EnableActionCancel()
        {
            if (m_CurrentState is PlayerAttackState attackState)
            {
                attackState.SetCanCancel(true);
            }
        }

        public void EnableHitbox()
        {
            Combat.EnableHitbox();
        }

        public void DisableHitbox()
        {
            Combat.DisableHitbox();
        }

        public void OnEnemyHit(GameObject target, float damage)
        {
            Combat.OnEnemyHit(target, damage);
        }

        public void OnEnemyKilled(GameObject target)
        {
            Combat.OnEnemyKilled(target);
        }

        public void TakeDamage(DamageInfo info)
        {
            Combat.TakeDamage(info);
        }

        public virtual void OnBlockSuccess(DamageInfo info)
        {
            SkillDefinition definition = SkillCaster.GetDefinition(ESkillType.Utility_C);
            if (definition == null)
            {
                return;
            }

            string sfxAddress = string.IsNullOrEmpty(definition.BlockSFXAddress) ? X_SFXAddress : definition.BlockSFXAddress;
            PlayAddressableSFX(sfxAddress);
        }

        public void TakeDamage(float incomingDamage)
        {
            Combat.TakeDamage(incomingDamage);
        }

        public void Die()
        {
            if (m_CurrentState is not PlayerDeathState)
            {
                ChangeState(new PlayerDeathState(this));
            }
        }
    }
}