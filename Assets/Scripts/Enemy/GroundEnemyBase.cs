using UnityEngine;

public abstract class GroundEnemyBase : EnemyBase
{
    [SerializeField] private LayerMask m_GroundLayer;
    [SerializeField] private LayerMask m_EnemyLayer;

    protected BoxCollider2D m_Collider;
    protected SeparationSolver m_Separation;
    protected float m_LastJumpTime;

    /// <summary>
    /// 센서가 지형을 판정할 때 콜라이더에서 띄울 거리
    /// </summary>
    protected virtual float SensorSkin => 0f;

    /// <summary>
    /// 공격 모션 중인지. 공격 중에는 flip 시도X
    /// </summary>
    protected abstract bool IsAttacking {get;}

    /// <summary>
    /// 이동할 때 주변 몬스터와 밀어내기를 적용할 지
    /// </summary>
    protected virtual bool ShouldApplySeparation => true;

    /// <summary>
    /// 최대 낙하 속도
    /// </summary>
    protected virtual float MaxFallSpeed => 20f;

    // components
    protected GroundEnemyDataSO m_GroundData;
    protected Animator m_Animator;
    protected GroundSensor m_Sensor;

    // state
    protected Transform m_Target;
    protected bool m_IsFacingRight = true;
    protected bool m_IsSpawnFinished = false;
    protected int m_Direction;

    // combat
    protected float m_Damage;
    protected float m_AttackCooldownTimer = 0f;

    // sensor data
    protected bool m_IsGrounded = true;
    protected bool m_IsWallAhead = false;
    protected bool m_IsGroundAhead = true;
    protected bool m_IsWallTooHigh = false;

    // movement
    protected float m_DesiredVelocityX = 0f;

    public override void MakeElite(EliteBuff buff)
    {
        base.MakeElite(buff);
        m_Damage *= buff.DamageMultiplier;
    }

    public override void OnSpawn()
    {
        base.OnSpawn();
        m_GroundData ??= m_Data as GroundEnemyDataSO;


        var difficulty = DifficultyManager.Instance;
        m_Damage = difficulty != null ? difficulty.ScaleEnemyStat(m_GroundData.BaseDamage)
                                    : m_GroundData.BaseDamage;
        

        ResetState();
        ResetPhysics();

        m_IsSpawnFinished = false;

        if (m_Animator != null)
        {
            m_Animator.Rebind();
            m_Animator.Update(0f);
            m_Animator.Play("Spawn", -1, 0f);
        }
        else
        {
            SpawnComplete();
        }
    }

    public override void OnDespawn()
    {
        base.OnDespawn();

        m_IsSpawnFinished = false;
        m_Rigidbody.linearVelocity = Vector2.zero;

        if (m_Animator != null)
        {
            m_Animator.Rebind();
            m_Animator.Update(0f);
        }
    }

    public override void SetTarget(Transform target)
    {
        m_Target = target;
    }

    public void DeathComplete()
    {
        this.ReturnToPool();
    }

    public void SpawnComplete()
    {
        m_IsSpawnFinished = true;
        OnSpawnFinished();
    }

    protected void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody2D>();
        m_Collider = GetComponent<BoxCollider2D>();
        m_Animator = GetComponent<Animator>();

        m_GroundData = m_Data as GroundEnemyDataSO;

        m_Separation = new SeparationSolver(transform, m_EnemyLayer);
        m_Sensor = new GroundSensor(m_Collider, m_GroundLayer, SensorSkin);
    }

    protected void Update()
    {
        if (!m_IsSpawnFinished || m_Target == null || m_CurrentHp <= 0f)
        {
            return;
        }

        m_DesiredVelocityX = 0f;

        UpdateTargetInfo();
        UpdateSensors();
        UpdateCombat();

        FaceTarget();
        StateMachine();
        ApplyMovement();
    }

    protected abstract void UpdateTargetInfo();
    protected abstract void StateMachine();
    protected abstract void OnSpawnFinished();
    protected void ResetPhysics()
    {
        m_Rigidbody.linearVelocity = Vector2.zero;
        m_Rigidbody.angularVelocity = 0f;
        m_Rigidbody.rotation = 0f;
    }

    protected void UpdateSensors()
    {
        m_Sensor.Tick(m_Direction, m_GroundData, GetMaxJumpHeight());

        m_IsGrounded = m_Sensor.IsGrounded;
        m_IsGroundAhead = m_Sensor.IsGroundAhead;
        m_IsWallAhead = m_Sensor.IsWallAhead;
        m_IsWallTooHigh = m_Sensor.IsWallTooHigh;

        if (m_Animator != null)
        {
            m_Animator.SetFloat("Speed", Mathf.Abs(m_Rigidbody.linearVelocity.x));
            m_Animator.SetBool("IsGrounded", m_IsGrounded);
        }
    }

    protected void UpdateCombat()
    {
        if (m_AttackCooldownTimer > 0f)
        {
            m_AttackCooldownTimer -= Time.deltaTime;
        }
    }

    protected void Flip()
    {
        m_IsFacingRight = !m_IsFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }

    protected virtual void ResetState()
    {
        gameObject.layer = LayerMask.NameToLayer("Enemy");

        m_IsFacingRight = true;
        m_IsGrounded = true;
        m_LastJumpTime = 0f;
        m_AttackCooldownTimer = 0f;

        Vector3 localScale = transform.localScale;
        localScale.x = Mathf.Abs(localScale.x);
        transform.localScale = localScale;
    }

    protected void JumpIfNeeded()
    {
        if (Time.time - m_LastJumpTime >= m_GroundData.JumpCooldown && m_IsGrounded)
        {
            m_LastJumpTime = Time.time;
            m_IsGrounded = false;

            if (m_Animator != null)
            {
                m_Animator.SetTrigger("Jump");
            }

            m_Rigidbody.linearVelocity = new Vector2(m_Rigidbody.linearVelocity.x, 0f);
            m_Rigidbody.AddForce(Vector2.up * m_GroundData.JumpForce, ForceMode2D.Impulse);
        }
    }

    protected override void Die()
    {
        m_IsSpawnFinished = false;
        m_DesiredVelocityX = 0f;

        base.Die();

        gameObject.layer = LayerMask.NameToLayer("DeadEnemy");
        m_Rigidbody.linearVelocity = Vector2.zero;

        if (m_Animator != null)
        {
            m_Animator.SetTrigger("Death");
        }
        else
        {
            this.ReturnToPool();
        }
    }

    /// <summary>
    /// 목표 속도에 밀어내기를 더하고, 가속도로 부드럽게 맞춘 뒤 낙하 속도 제한
    /// </summary>
    protected void ApplyMovement()
    {
        float separationX = ShouldApplySeparation
                ? m_Separation.SolveHorizontal(m_GroundData)
                : 0f;
        
        float finalTargetVelocityX = m_DesiredVelocityX + separationX;

        float currentVelocityX = m_Rigidbody.linearVelocity.x;
        float smoothedVelocityX = Mathf.MoveTowards(
                                                    currentVelocityX,
                                                    finalTargetVelocityX,
                                                    m_GroundData.Acceleration * Time.deltaTime
                                                    );
        
        float clampedFallY = Mathf.Max(m_Rigidbody.linearVelocity.y, -MaxFallSpeed);
        m_Rigidbody.linearVelocity = new Vector2(smoothedVelocityX, clampedFallY);
    }

    private float GetMaxJumpHeight()
    {
        float v = m_GroundData.JumpForce / m_Rigidbody.mass;
        return (v * v) / (2f * Mathf.Abs(Physics2D.gravity.y) * m_Rigidbody.gravityScale);
    }

    private void FaceTarget()
    {
        if (IsAttacking)
        {
            return;
        }

        if ((m_Direction == 1 && !m_IsFacingRight) || (m_Direction == -1 && m_IsFacingRight))
        {
            Flip();
        }
    }
}
