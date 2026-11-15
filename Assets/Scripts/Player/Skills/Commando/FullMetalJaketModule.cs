using Player.Commando;

namespace Player.Skills.Commando
{
    /// <summary>
    /// 커맨도 X 스킬 FullMetalJacket 실행 모듈
    /// 슬롯과 수치는 SkillDefinition이 소유
    /// </summary>
    public class FullMetalJacketModule : PlayerSkillModule
    {
        public override IState CreateState()
        {
            return new FullMetalJacketState(m_Hub, m_Definition);
        }
    }
}