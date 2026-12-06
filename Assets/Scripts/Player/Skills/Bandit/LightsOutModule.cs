namespace Player.Skills.Bandit
{
    /// <summary>
    /// 밴딧 궁극기 소등/암살 모듈. 로직만 담당하고 수치는 정의에서 수신합니다.
    /// </summary>
    public class LightsOutModule : PlayerSkillModule
    {
        // AI작성: 자비스 프로토콜 (핵심 알고리즘/디버깅 기여 50% 이상)
        public override IState CreateState()
        {
            return new LightsOutState(m_Hub, m_Definition);
        }
    }
}