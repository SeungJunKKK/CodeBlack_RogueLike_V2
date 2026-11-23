namespace Player.Skills.Enforcer
{
    /// <summary>
    /// 엔포서 C 스킬 ToggleShield 실행 모듈입니다.
    /// 방패 자세 스탯 수정자와 사운드는 SkillDefinition이 소유합니다.
    /// </summary>
    public class ToggleShieldModule : PlayerSkillModule
    {
        public override IState CreateState()
        {
            return new EnforcerToggleShieldState(m_Hub, m_Definition);
        }
    }
}