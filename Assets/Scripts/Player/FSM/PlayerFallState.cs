using Player.Components;
using UnityEngine;

public class PlayerFallState : IState
{
    private PlayerModerator m_Player;
    private int m_PlayerLayer;
    private bool m_IsPassingThrough;

    public PlayerFallState(PlayerModerator player) { this.m_Player = player; }

    public void Enter()
    {
        m_Player.Anim.Play("Jump");
        m_PlayerLayer = m_Player.gameObject.layer;

        if (m_Player.Movement.IsInsideOneWayPlatform())
        {
            m_IsPassingThrough = true;
            m_Player.Movement.SetOneWayCollisionIgnored(m_PlayerLayer, true);
        }
    }

    public void Update()
    {
        if (m_IsPassingThrough)
        {
            if (!m_Player.Movement.IsInsideOneWayPlatform())
            {
                m_IsPassingThrough = false;
                m_Player.Movement.SetOneWayCollisionIgnored(m_PlayerLayer, false);
            }
        }

        m_Player.Movement.SetHorizontalVelocity(m_Player.MovementInput.x * m_Player.Stats.MoveSpeed.Value);

        float verticalInput = m_Player.Input.Movement.y;
        if (verticalInput > 0.1f && m_Player.Movement.CheckLadderUp() != null)
        {
            m_Player.ChangeState(new PlayerClimbState(m_Player, m_Player.Movement.CheckLadderUp()));
            return;
        }
        else if (verticalInput < -0.1f && m_Player.Movement.CheckLadderDown() != null)
        {
            m_Player.ChangeState(new PlayerClimbState(m_Player, m_Player.Movement.CheckLadderDown()));
            return;
        }

        bool isGrounded = m_Player.Movement.CheckGrounded(!m_IsPassingThrough);
        if (isGrounded && m_Player.Movement.GetVerticalVelocity() <= 0.05f)
        {
            if (m_Player.MovementInput.x != 0)
            {
                m_Player.ChangeState(new PlayerWalkState(m_Player));
            }
            else
            {
                m_Player.ChangeState(new PlayerIdleState(m_Player));
            }
            return;
        }

     if(m_Player.TryHandleSkillInput())
        {
            return;
        }
    }

    public void Exit()
    {
        if (m_IsPassingThrough)
        {
            m_Player.Movement.SetOneWayCollisionIgnored(m_PlayerLayer, false);
            m_IsPassingThrough = false;
        }
    }
}