namespace Player.Skills
{
    /// <summary>
    /// 대시 실행 모듈입니다. 캐릭터 공용
    /// 대시 속도/지속시간/사운드는 허브의 이동 설정을 사용
    /// </summary>
    public class DashModule : PlayerSkillModule
    {
        public override IState CreateState()
        {
            return new PlayerDashState(m_Hub);
        }
    }
}