using Player.Components;
using Player.Core;

namespace Player.Skills.Commando
{
    public class CommandoController : PlayerHub
    {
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
            SkillDefinition definition = SkillCaster.GetDefinition(ESkillType.Ultimate_V);
            if (definition != null)
            {
                return new SuppressiveFireState(this, definition);
            }
            return null;
        }
    }
}