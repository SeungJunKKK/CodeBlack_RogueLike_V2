using Player.Components;
using Player.Skills;
using UnityEngine;

public class EnforcerToggleShieldState : IState
{
    private PlayerHub m_Player;
    private readonly SkillDefinition m_Definition;
    private readonly float m_Duration;
    private float m_Timer;

    public EnforcerToggleShieldState(PlayerHub player, SkillDefinition definition)
    {
        m_Player = player;
        m_Definition = definition;
        m_Duration = definition.BaseDuration;
    }

    public void Enter()
    {
        m_Timer = 0f;
        m_Player.Rb.linearVelocity = new Vector2(0f, m_Player.Rb.linearVelocity.y);
        if (m_Player.IsDefending)
        {
            m_Player.Anim.Play(m_Definition.AltAnimationName);
            ToggleShieldStance();
        }
        else
        {
            m_Player.Anim.Play(m_Definition.AnimationName);
            string sfxAddress = string.IsNullOrEmpty(m_Definition.SFXAddress) ? m_Player.C_SFXAddress : m_Definition.SFXAddress;
            m_Player.PlayAddressableSFX(sfxAddress);
            ToggleShieldStance();
        }
        m_Player.CooldownManager.UseSkill(m_Definition.SlotType, m_Definition.CooldownOverride);
    }

    public void Update()
    {
        m_Timer += Time.deltaTime;
        if (m_Timer >= m_Duration)
        {
            if (m_Player.MovementInput.x != 0)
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
    }

    private void ToggleShieldStance()
    {
        m_Player.IsDefending = !m_Player.IsDefending;
        if (m_Player.IsDefending)
        {
            Debug.Log("<color=green>[엔포서] 방어 자세 ON: 방향 고정, 이속 감소, 공속 증가.</color>");
            m_Player.Stats.MoveSpeed.AddModifier(new StatModifier(m_Definition.MoveSpeedModifier, m_Definition.MoveSpeedModType, m_Definition.ModifierSource));
            m_Player.Stats.AttackSpeed.AddModifier(new StatModifier(m_Definition.AttackSpeedModifier, m_Definition.AttackSpeedModType, m_Definition.ModifierSource));
        }
        else
        {
            Debug.Log("<color=blue>[엔포서] 방어 자세 OFF: 스탯 원상 복구, 방향 고정 해제.</color>");
            m_Player.Stats.MoveSpeed.RemoveAllModifiersFromSource(m_Definition.ModifierSource);
            m_Player.Stats.AttackSpeed.RemoveAllModifiersFromSource(m_Definition.ModifierSource);
        }
    }
}