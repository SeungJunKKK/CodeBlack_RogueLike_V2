namespace Player.Skills.Enforcer
{
    /// <summary>
    /// 엔포서 Z 스킬 Shotgun 실행 모듈
    /// 슬롯과 수치는 SkillDefinition이 소유
    /// </summary>
    public class EnforcerShotgunModule : PlayerSkillModule
    {
        public override IState CreateState()
        {
            return new EnforcerShotgunState(m_Hub, m_Definition);
        }
    }
}