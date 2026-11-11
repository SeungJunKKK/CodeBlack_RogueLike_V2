using Player.Components;
using Player.Core;
using Player.FSM;
using UnityEngine;

public class CommandoUltimateState : PlayerAttackState
{
    public CommandoUltimateState(PlayerHub player, float duration)
        : base(player, "V_Ultimate", duration, ESkillType.Ultimate_V) { }

    protected override void ExecuteShoot()
    {

    }
}