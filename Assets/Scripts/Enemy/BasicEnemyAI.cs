using System;
using UnityEngine;

public enum EEnemyState
{
    None,
    Chase,
    Attack
}

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class BasicEnemyAI : GroundEnemyBase
{
    // --- Target Info ---
    protected float m_DistanceToPlayer;
    protected bool m_IsAlignedVertically = false;

    // --- FSM & Movement ---
    protected EEnemyState m_CurrentState = EEnemyState.None;
    protected float m_StateTimer = 0f;

    protected override bool IsAttacking => m_CurrentState == EEnemyState.Attack;

    protected override void ResetState()
    {
        base.ResetState();

        m_CurrentState = EEnemyState.None;
        m_StateTimer = 0f;
    }

    protected override void OnSpawnFinished()
    {
        m_CurrentState = EEnemyState.None;
        ChangeState(EEnemyState.Chase);
    }

    protected virtual void ChangeState(EEnemyState newState)
    {
        if (m_CurrentState == newState)
        {
            return;
        }

        m_CurrentState = newState;
        m_StateTimer = 0f;

        switch (newState)
        {
            case EEnemyState.None:
            case EEnemyState.Chase:
                break;
            case EEnemyState.Attack:
                if (m_Animator != null)
                {
                    m_Animator.SetTrigger("Attack");
                }
                if (m_GroundData != null && m_GroundData.AttackSoundAddress != null)
                {
                    PlayAddressableSFX(m_GroundData.AttackSoundAddress);
                }

                break;
            default:
                throw new NotImplementedException($"unhandled: {newState}");
        }
    }

    protected override void UpdateTargetInfo()
    {
        m_DistanceToPlayer = Vector2.Distance(transform.position, m_Target.position);

        float xDiff = m_Target.position.x - transform.position.x;

        if (Mathf.Abs(xDiff) <= 0.1f)
        {
            m_IsAlignedVertically = true;
        }
        else
        {
            m_IsAlignedVertically = false;
            m_Direction = xDiff > 0 ? 1 : -1;
        }
    }

    protected virtual bool CanAttack()
    {
        return m_DistanceToPlayer <= m_GroundData.AttackRange && m_AttackCooldownTimer <= 0f && m_IsGrounded;
    }

    protected override void StateMachine()
    {
        switch (m_CurrentState)
        {
            case EEnemyState.None:
                break;
            case EEnemyState.Chase:
                UpdateChase();
                break;
            case EEnemyState.Attack:
                UpdateAttack();
                break;
            default:
                throw new NotImplementedException($"unhandled: {m_CurrentState}");
        }
    }

    protected virtual void UpdateChase()
    {
        if (CanAttack())
        {
            ChangeState(EEnemyState.Attack);
            return;
        }

        if (m_IsAlignedVertically)
        {
            m_DesiredVelocityX = 0f;
            return;
        }

        if (!m_IsGrounded)
        {
            m_DesiredVelocityX = m_Direction * m_GroundData.MoveSpeed;
            return;
        }

        if (m_IsWallAhead && m_IsWallTooHigh)
        {
            m_DesiredVelocityX = 0f;
        }
        else if (m_IsWallAhead || !m_IsGroundAhead)
        {
            JumpIfNeeded();
        }
        else
        {
            m_DesiredVelocityX = m_Direction * m_GroundData.MoveSpeed;
        }
    }

    protected virtual void UpdateAttack()
    {
        m_StateTimer += Time.deltaTime;
    }


    public void TriggerAttack()
    {
        if (m_Target != null && m_DistanceToPlayer <= m_GroundData.AttackRange)
        {
            if (m_Target.TryGetComponent(out IDamageable targetDamageable))
            {
                DamageInfo info = new DamageInfo
                {
                    Amount = m_Damage,
                    HitPoint = m_Target.position,
                    HitDirection = new Vector2(m_Direction, 0f),
                    KnockbackForce = 0f,
                    Attacker = gameObject,
                    IsCrit = false,
                    CanProc = false
                };
                targetDamageable.TakeDamage(info);
            }
        }
    }

    public void FinishAttack()
    {
        m_AttackCooldownTimer = m_GroundData.AttackCooldown;
        ChangeState(EEnemyState.Chase);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (m_Collider == null) m_Collider = GetComponent<BoxCollider2D>();
        if (m_Collider == null) return;

        GroundEnemyDataSO gizmoData = m_GroundData != null ? m_GroundData : (m_Data as GroundEnemyDataSO);
        if (gizmoData == null) return;

        int gizmoDir = Application.isPlaying ? m_Direction : (m_IsFacingRight ? 1 : -1);
        if (gizmoDir == 0) gizmoDir = 1;

        float extentsX = m_Collider.bounds.extents.x;
        float checkX = m_Collider.bounds.center.x + (extentsX * gizmoDir);

        Vector2 cliffCheckPos = new Vector2(checkX, m_Collider.bounds.min.y);
        Gizmos.color = Color.red;
        Gizmos.DrawLine(cliffCheckPos, cliffCheckPos + Vector2.down * gizmoData.GroundRayLength);

        Vector2 wallCheckPos = new Vector2(checkX, m_Collider.bounds.center.y - (m_Collider.bounds.extents.y * 0.5f));
        Vector2 wallDir = gizmoDir == 1 ? Vector2.right : Vector2.left;
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(wallCheckPos, wallCheckPos + wallDir * gizmoData.WallRayLength);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, gizmoData.SeparationRadius);
    }
#endif


}