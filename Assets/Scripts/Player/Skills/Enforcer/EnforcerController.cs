using Player.Components;
using Player.Core;

namespace Player.Skills.Enforcer
{
    public class EnforcerController : PlayerHub
    {
        public override IState GetPrimaryAttackState()
        {
            SkillDefinition definition = SkillCaster.GetDefinition(ESkillType.Primary_Z);
            if (definition != null)
            {
                return new EnforcerShotgunState(this, definition);
            }
            return null;
        }

        public override IState GetSecondaryAttackState()
        {
            SkillDefinition definition = SkillCaster.GetDefinition(ESkillType.Secondary_X);
            if (definition != null)
            {
                return new ShieldSlamState(this, definition);
            }
            return null;
        }

        public override IState GetUtilitySkillState()
        {
            SkillDefinition definition = SkillCaster.GetDefinition(ESkillType.Utility_C);
            if (definition != null)
            {
                return new EnforcerToggleShieldState(this, definition);
            }

            return null;
        }

        public override IState GetUltimateSkillState()
        {
            SkillDefinition definition = SkillCaster.GetDefinition(ESkillType.Ultimate_V);
            if (definition != null)
            {
                return new EnforcerGrenadeState(this, definition);
            } 
            return null;
        }
    }
}