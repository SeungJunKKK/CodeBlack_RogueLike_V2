using Player.Components;
using UnityEngine;

namespace Player.Skills
{
    /// <summary>
    /// 스킬 실행 로직만 담당하는 모듈 기반 클래스입니다.
    /// 슬롯 정보와 수치는 SkillDefinition이 소유합니다.
    /// </summary>
    public abstract class PlayerSkillModule : MonoBehaviour
    {
        protected PlayerHub m_Hub;
        protected SkillDefinition m_Definition;

        public SkillDefinition Definition => m_Definition;

        /// <summary>
        /// 허브와 스킬 정의를 주입받습니다.
        /// </summary>
        public void Initialize(PlayerHub hub, SkillDefinition definition)
        {
            m_Hub = hub;
            m_Definition = definition;
            OnInitialize();
        }

        /// <summary>
        /// 이 스킬에 해당하는 FSM 상태를 생성합니다.
        /// </summary>
        public abstract IState CreateState();

        /// <summary>
        /// 모듈 초기화 , 필요한 모듈만 오버라이드합니다.
        /// </summary>
        protected virtual void OnInitialize()
        {
        }
    }
}