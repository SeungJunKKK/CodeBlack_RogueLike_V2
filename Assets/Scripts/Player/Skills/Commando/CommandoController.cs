using Player.Commando;
using Player.Components;
using Player.Core;
using Player.SKills.Commando;
using UnityEngine;

namespace Player.Skills.Commando
{

    public class CommandoController : PlayerHub
    {
        [Header("Item Test")] public bool IsBarrageMode = false;

        [Header("Skill Definitions(Transitional)")] [SerializeField]
        private SkillDefinition m_FireDefinition;

        [SerializeField] private SkillDefinition m_BarrageDefinition;

        public override IState GetPrimaryAttackState()
        {
            SkillDefinition definition = SkillCaster.GetDefinition(ESkillType.Primary_Z);
            if (definition != null)
            {
                return new DoubleTapState(this, definition);
            }

            return null;
        }

        public override IState GetSecondaryAttackState()
        {
            SkillDefinition definition = SkillCaster.GetDefinition(ESkillType.Secondary_X);

            if (definition != null)
            {
                return new FullMetalJacketState(this, definition);
            }

            return null;
        }

        public override IState GetUtilitySkillState()
        {
            return new PlayerDashState(this);
        }

        public override IState GetUltimateSkillState()
        {
            SkillDefinition definition = IsBarrageMode ? m_BarrageDefinition : m_FireDefinition;
            if (definition == null)
            {
                return null;
            }

            return new SuppressiveFireState(this, definition);
        }
    }
}