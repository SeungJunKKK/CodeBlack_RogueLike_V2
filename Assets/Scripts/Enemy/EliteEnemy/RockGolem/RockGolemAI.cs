using UnityEngine;

public enum ERockGolemState
{
    None,
    Idle,
    Chase,
    Attack
}

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class RockGolemAI : GroundEnemyBase
{
    [Header("Rock Golem Unique Setting")]
    [SerializeField] private Transform m_ShockwaveSpawnPos;
    [SerializeField] private GameObject m_ShockwavePrefab;

    [SerializeField] private GameObject m_EliteShockwavePrefab;

    protected override float SensorSkin => 0.1f;

    // --- Target Info ---
    private int m_LockedAttackDirection;

    // --- FSM & Movement ---
    private ERockGolemState m_CurrentState = ERockGolemState.None;

    protected override void ResetState()
    {
        base.ResetState();

        m_CurrentState = ERockGolemState.None;
    }

    protected override void UpdateTargetInfo()
    {
        m_Direction = m_Target.position.x > transform.position.x ? 1 : -1;
    }

    protected override void OnSpawnFinished()
    {
        m_CurrentState = ERockGolemState.None;
        ChangeState(ERockGolemState.Chase);
    }

    private bool CanAttack()
    {
        float horizontalDistance = Mathf.Abs(m_Target.position.x - transform.position.x);

        return horizontalDistance <= m_GroundData.AttackRange
            && m_AttackCooldownTimer <= 0f
            && m_IsGrounded
            && !m_IsWallAhead;
    }
 

    private void ChangeState(ERockGolemState newState)
    {
        if (m_CurrentState == newState) return;

        m_CurrentState = newState;

        switch (newState)
        {
            case ERockGolemState.Idle:
                m_DesiredVelocityX = 0f;
                break;

            case ERockGolemState.None:
            case ERockGolemState.Chase:
                break;
            case ERockGolemState.Attack:
                m_LockedAttackDirection = m_IsFacingRight ? 1 : -1;
                if (m_Animator != null)
                { 
                    m_Animator.SetTrigger("Attack");
                }
                
                if (m_GroundData != null && !string.IsNullOrEmpty(m_GroundData.AttackSoundAddress))
                {
                    PlayAddressableSFX(m_GroundData.AttackSoundAddress);
                }

                break;
            default:
                break;
        }
    }

    protected override void StateMachine()
    {
        if (m_CurrentState != ERockGolemState.Attack)
        {
            if ((m_Direction == 1 && !m_IsFacingRight) || (m_Direction == -1 && m_IsFacingRight))
            {
                Flip();
            }
        }

        switch (m_CurrentState)
        {
            case ERockGolemState.None:
                break;
            case ERockGolemState.Idle:   
                UpdateIdle();
                break;
            case ERockGolemState.Chase:
                UpdateChase();
                break;
            case ERockGolemState.Attack:
                UpdateAttack();
                break;
        }
    }

    private void UpdateChase()
    {
        if (CanAttack())
        {
            ChangeState(ERockGolemState.Attack);
            return;
        }

        if (m_IsGrounded && !m_IsGroundAhead)
        {
            ChangeState(ERockGolemState.Idle);
            return;
        }

        if (m_IsWallAhead && m_IsGroundAhead)
        {
            if (m_IsWallTooHigh)
            {
                ChangeState(ERockGolemState.Idle);
                return;                             
            }
            JumpIfNeeded();
        }

        m_DesiredVelocityX = m_Direction * m_GroundData.MoveSpeed;
    }

    private void UpdateAttack()
    {
        m_DesiredVelocityX = 0f;
    }

    private void UpdateIdle()
    {
        m_DesiredVelocityX = 0f;

        if (CanAttack())
        {
            ChangeState(ERockGolemState.Attack);
            return;
        }
        if (m_IsGroundAhead && !m_IsWallTooHigh)
        {
            ChangeState(ERockGolemState.Chase);
        }

        //float distanceToPlayer = Vector2.Distance(transform.position, m_Target.position);

        //if (m_IsGroundAhead || distanceToPlayer <= m_GroundData.AttackRange * 1.5f)
        //{
        //    ChangeState(ERockGolemState.Chase);
        //}
    }


    public void SpawnShockwave()
    {
        if (!m_IsSpawnFinished || m_CurrentState != ERockGolemState.Attack || m_CurrentHp <= 0f) return;

        GameObject prefabToFire = (IsElite && m_EliteShockwavePrefab != null) ? m_EliteShockwavePrefab : m_ShockwavePrefab;

        if (prefabToFire == null)
        {
            return;
        }

        if (PoolManager.Instance == null) return;

        Vector2 spawnPos = m_ShockwaveSpawnPos != null ? (Vector2)m_ShockwaveSpawnPos.position : (Vector2)transform.position;
        Vector2 attackDir = m_LockedAttackDirection == 1 ? Vector2.right : Vector2.left;

        GameObject shockwaveObj = PoolManager.Instance.Get(prefabToFire, spawnPos, Quaternion.identity);

        if (shockwaveObj == null) return;

        if (shockwaveObj.TryGetComponent(out RockShockwave shockwave))
        {
            shockwave.Init(m_Damage, attackDir, gameObject, IsElite);
        }
    }
    public void EndAttack()
    {
        if (m_CurrentState != ERockGolemState.Attack || m_CurrentHp <= 0f) return;

        m_AttackCooldownTimer = m_GroundData.AttackCooldown;
        ChangeState(ERockGolemState.Chase);
    }

    protected override void ApplyMovement()
    {
        float separationX = 0f;

        if (m_CurrentState != ERockGolemState.Attack)
        {
            separationX = m_Separation.SolveHorizontal(m_GroundData);
        }

        float finalTargetVelocityX = m_DesiredVelocityX + separationX;

        float currentVelocityX = m_Rigidbody.linearVelocity.x;
        float smoothedVelocityX = Mathf.MoveTowards(currentVelocityX, finalTargetVelocityX, m_GroundData.Acceleration * Time.deltaTime);

        m_Rigidbody.linearVelocity = new Vector2(smoothedVelocityX, m_Rigidbody.linearVelocity.y);
    }

    protected override void Die()
    {
        m_CurrentState = ERockGolemState.None;
        base.Die();
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (m_Collider == null) m_Collider = GetComponent<BoxCollider2D>();
        if (m_Collider == null) return;
        if (m_GroundData == null) return;

        int gizmoDir = Application.isPlaying ? m_Direction : (m_IsFacingRight ? 1 : -1);
        if (gizmoDir == 0) gizmoDir = 1;

        float extentsX = m_Collider.bounds.extents.x;
        float checkX = m_Collider.bounds.center.x + (extentsX * gizmoDir);

        Gizmos.color = Color.red;
        Vector2 cliffCheckPos = new Vector2(checkX, m_Collider.bounds.min.y);
        Gizmos.DrawLine(cliffCheckPos, cliffCheckPos + Vector2.down * m_GroundData.GroundRayLength);

        Gizmos.color = Color.blue;
        Vector2 wallCheckPos = new Vector2(checkX, m_Collider.bounds.center.y - (m_Collider.bounds.extents.y * 0.5f));
        Vector2 wallDir = gizmoDir == 1 ? Vector2.right : Vector2.left;
        Gizmos.DrawLine(wallCheckPos, wallCheckPos + wallDir * m_GroundData.WallRayLength);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, m_GroundData.SeparationRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, m_GroundData.AttackRange);
    }
#endif
}
