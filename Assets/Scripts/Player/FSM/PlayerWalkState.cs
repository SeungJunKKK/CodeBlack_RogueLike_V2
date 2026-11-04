using Player.Components;
using UnityEngine;

public class PlayerWalkState : IState
{
    private readonly PlayerModerator m_Player;

    public PlayerWalkState(PlayerModerator player)
    {
        this.m_Player = player;
    }

    public void Enter()
    {
        if (m_Player.IsDefending)
        {
            m_Player.Anim.Play("Shield_Walk");
        }
        else
        {
            m_Player.Anim.Play("Walk");
        }
    }

    public void Update()
    {
        float verticalInput = m_Player.Input.Movement.y;
        float currentInput = m_Player.MovementInput.x;
        float targetSpeed = 0f;

        // ==========================================
        //  1. 점프 & 사다리 제한
        // ==========================================
        if (!m_Player.IsDefending)
        {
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

            if (m_Player.Input.IsJumpPressed)
            {
                m_Player.ChangeState(new PlayerJumpState(m_Player));
                return;
            }
        }

        // ==========================================
        // 2. 이동 속도 및 방향 제한 계산
        // ==========================================
        if (m_Player.IsDefending)
        {
            bool isPressingForward = (m_Player.IsFacingRight && currentInput > 0) || (!m_Player.IsFacingRight && currentInput < 0);
            if (isPressingForward)
            {
                targetSpeed = currentInput * m_Player.Stats.MoveSpeed.Value;
            }
        }
        else
        {
            targetSpeed = currentInput * m_Player.Stats.MoveSpeed.Value;
        }

        // ==========================================
        //  3. 실제 물리 이동 적용 및 Idle 상태 전환
        // ==========================================
        m_Player.Movement.SetHorizontalVelocity(targetSpeed);
        if (targetSpeed == 0f)
        {
            m_Player.ChangeState(new PlayerIdleState(m_Player));
            return;
        }

        // ==========================================
        //  4. 스킬 처리
        // ==========================================
       if(m_Player.TryHandleSkillInput())
        {
            return;
        }

    }

    public void Exit() { }
}