using Player.Commando;
using Player.Components;
using Player.Core;
using Player.SKills;
using Player.SKills.Commando;
using UnityEngine;

namespace Player.Skills.Commando
{
    
public class CommandoController : PlayerHub
{
    [Header("Item Test")]
    public bool IsBarrageMode = false;

    public override IState GetPrimaryAttackState()
    {
        SkillDefinition definition = SkillCaster.GetDefinition(ESkillType.Primary_Z);
        if (definition == null)
        {
            return null;
        }
        return new DoubleTapState(this, definition);
    }
    public override IState GetSecondaryAttackState()
    {
        float duration = 0.417f / Stats.AttackSpeed.Value;
        return new FullMetalJacketState(this, duration);
    }
    
    public override IState GetUtilitySkillState()
    {
        return new PlayerDashState(this);
    }

    public override IState GetUltimateSkillState()
    {
        if (IsBarrageMode)
        {
            float duration = 1.5f / Stats.AttackSpeed.Value;
            return new SuppressiveBarrageState(this, duration);
        }
        else
        {
            float duration = 1.0f / Stats.AttackSpeed.Value;
            return new SuppressiveFireState(this, duration);
        }
    }
    }
}
