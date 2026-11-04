using Player.Components;
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerClimbState : IState
{
    private PlayerModerator m_Player;
    private Collider2D m_LadderCollider;
    private float m_OriginalGravity;
    private int m_PlayerLayer;

    public PlayerClimbState(PlayerModerator player, Collider2D ladderCollider)
    {
        m_Player = player;
        m_LadderCollider = ladderCollider;
    }

    public void Enter()
    {
        m_OriginalGravity = m_Player.Movement.GetGravityScale();
        m_Player.Movement.DisableGravity();
        m_Player.Movement.StopAll();

        m_PlayerLayer = m_Player.gameObject.layer;
        m_Player.Movement.SetOneWayCollisionIgnored(m_PlayerLayer, true);

        m_Player.Anim.Play("Climb");
    }

    public void Update()
    {
        if (m_Player.Input.IsJumpPressed)
        {
            m_Player.ChangeState(new PlayerJumpState(m_Player));
            return;
        }

        float horizontalInput = m_Player.Input.Movement.x;
        if (Mathf.Abs(horizontalInput) > 0.5f)
        {
            m_Player.ChangeState(new PlayerFallState(m_Player));
            return;
        }

        if (!m_Player.Movement.IsTouchingLadder())
        {
            m_Player.ChangeState(new PlayerFallState(m_Player));
            return;
        }

        // ================= 기존 이동 로직 =================
        float verticalInput = m_Player.Input.Movement.y;
        float currentMoveSpeed = m_Player.Stats.MoveSpeed.Value > 0f ? m_Player.Stats.MoveSpeed.Value : 4f;
        float climbSpeed = currentMoveSpeed * 1.0f;
        m_Player.Movement.SetVerticalVelocity(verticalInput * climbSpeed);

        if (verticalInput != 0f)
        {
            m_Player.Anim.speed = 1f;
        }
        else
        {
            m_Player.Anim.speed = 0f;
        }
    }

    public void Exit()
    {
        m_Player.Movement.RestoreGravity(m_OriginalGravity);
        m_Player.Anim.speed = 1f;
        m_Player.Movement.SetOneWayCollisionIgnored(m_PlayerLayer, false);
    }
}