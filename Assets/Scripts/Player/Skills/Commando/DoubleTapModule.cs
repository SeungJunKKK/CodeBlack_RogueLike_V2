using Player.Commando;
using Player.Components;
using Player.SKills.Commando;

namespace Player.Skills.Commando
{
    /// <summary>
    /// 커맨도 Z 스킬 DoubleTap 실행 모듈입니다.
    /// 슬롯과 수치는 SkillDefinition이 소유합니다.
    /// </summary>
    public class DoubleTapModule : PlayerSkillModule
    {
        public override IState CreateState()
        {
            return new DoubleTapState(m_Hub, m_Definition);
        }
    }
}