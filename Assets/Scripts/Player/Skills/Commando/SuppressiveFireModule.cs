using Player.Commando;

namespace Player.Skills.Commando
{
    /// <summary>
    /// 커맨도 V 스킬 SuppressiveFire / SuppressiveBarrage 공용 실행 모듈
    /// 두 스킬은 동일 로직이며 (넉백,데미지,애니메이션 다름)SkillDefinitiond으로 구분
    /// </summary>
    public class SuppressiveFireModule : PlayerSkillModule
    {
        public override IState CreateState()
        {
            return new SuppressiveFireState(m_Hub, m_Definition);
        }
    }
}