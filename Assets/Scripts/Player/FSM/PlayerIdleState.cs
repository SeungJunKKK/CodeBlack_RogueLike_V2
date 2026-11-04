using Player.Components;
using UnityEngine;

public class PlayerIdleState : IState
{
    private PlayerModerator m_Player;

    public PlayerIdleState(PlayerModerator player)
    {
        this.m_Player = player;
    }

    public void Enter()
    {
        if (m_Player.IsDefending)
        {
            m_Player.Anim.Play("Shield_Idle");
        }
        else
        {
            m_Player.Anim.Play("Idle");
        }
        m_Player.Movement.StopAll();
    }

    public void Update()
    {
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

        if (m_Player.MovementInput.sqrMagnitude > 0.01f)
        {
            m_Player.ChangeState(new PlayerWalkState(m_Player));
        }

        if (m_Player.Input.IsJumpPressed)
        {
            m_Player.ChangeState(new PlayerJumpState(m_Player));
            return;
        }

        //스킬 처리
        if(m_Player.TryHandleSkillInput())
        {
            return;
        }
    }

    public void Exit()
    {
    }
}