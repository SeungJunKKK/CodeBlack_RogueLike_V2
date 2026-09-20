using UnityEngine;

public abstract class GroundEnemyBase : EnemyBase
{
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

        StateMachine();
        ApplyMovement();
    }

    protected abstract void UpdateTargetInfo();
    protected abstract void StateMachine();
    protected abstract void ApplyMovement();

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

    private float GetMaxJumpHeight()
    {
        float v = m_GroundData.JumpForce / m_Rigidbody.mass;
        return (v * v) / (2f * Mathf.Abs(Physics2D.gravity.y) * m_Rigidbody.gravityScale);
    }
}
