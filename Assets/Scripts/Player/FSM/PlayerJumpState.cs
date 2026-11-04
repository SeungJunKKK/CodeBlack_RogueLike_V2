using Player.Components;
using UnityEngine;

public class PlayerJumpState : IState
{
    private PlayerModerator m_Player;

    public PlayerJumpState(PlayerModerator player) { this.m_Player = player; }

    public void Enter()
    {
        m_Player.SpawnDustEffect(m_Player.IsFacingRight, EDustType.Jump);
        m_Player.Anim.Play("Jump");
        m_Player.PlayAddressableSFX(m_Player.Jump_SFXAddress);
        m_Player.Movement.ApplyJump(m_Player.JumpForce);
    }

    public void Update()
    {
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

        bool isGrounded = m_Player.Movement.CheckGrounded(true);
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

    public void Exit() { }
}