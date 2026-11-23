using Player.Components;
using Player.Core;
using UnityEngine;

public class PlayerDashState : IState
{
    private readonly PlayerHub m_Player;
    private float m_DashTimer;
    private Vector2 m_DashDirection;

    public PlayerDashState(PlayerHub player)
    {
        this.m_Player = player;
    }

    public void Enter()
    {
        m_Player.SpawnDustEffect(m_Player.IsFacingRight, EDustType.Dash);
        m_Player.Anim.Play("Dash");
        m_Player.PlayAddressableSFX(m_Player.Dash_SFXAddress);
        m_DashTimer = m_Player.DashDuration;

        float dirX = m_Player.MovementInput.x != 0 ? Mathf.Sign(m_Player.MovementInput.x) : (m_Player.IsFacingRight ? 1f : -1f);
        m_DashDirection = new Vector2(dirX, 0f);

        m_Player.IsInvincible = true;
        m_Player.Movement.ApplyDashLayer();
        m_Player.CooldownManager.UseSkill(ESkillType.Utility_C);
        m_Player.Movement.SetHorizontalVelocity(m_DashDirection.x * m_Player.DashSpeed);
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

        m_DashTimer -= Time.deltaTime;

        bool isWallAhead = m_Player.Movement.CheckWallAhead(m_DashDirection);
        if (isWallAhead)
        {
            m_Player.Movement.StopHorizontal();
        }
        else
        {
            m_Player.Movement.SetHorizontalVelocity(m_DashDirection.x * m_Player.DashSpeed);
        }

        if (m_DashTimer <= 0)
        {
            if (Mathf.Abs(m_Player.Movement.GetVerticalVelocity()) > 0.1f)
            {
                m_Player.ChangeState(new PlayerFallState(m_Player));
            }
            else if (m_Player.MovementInput.x != 0)
            {
                m_Player.ChangeState(new PlayerWalkState(m_Player));
            }
            else
            {
                m_Player.ChangeState(new PlayerIdleState(m_Player));
            }
        }
    }

    public void Exit()
    {
        m_Player.IsInvincible = false;
        m_Player.Movement.RestoreOriginalLayer();
        m_Player.Movement.StopHorizontal();
    }
}