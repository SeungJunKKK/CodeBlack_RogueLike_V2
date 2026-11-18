
namespace Player.Skills.Enforcer
{
    /// <summary>
    /// 엔포서 V 스킬 Grenade 실행 모듈
    /// 투사체 프리팹과 데미지 배율은 SkillDefinition이 소유
    /// </summary>
    public class GrenadeModule : PlayerSkillModule
    {
        public override IState CreateState()
        {
            return new EnforcerGrenadeState(m_Hub, m_Definition);
        }
    }
}