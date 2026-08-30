using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Components
{
    /// <summary>
    /// 입력 수집 전담 모듈
    /// 매 프레임 입력 상태를 1회 캐싱하며, 게임 로직을 포함하지 않습니다.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class PlayerInput : MonoBehaviour
    {
        [SerializeField] private InputActionAsset m_InputActions;

        private InputAction m_Move;
        private InputAction m_Jump;
        private InputAction m_Attack;
        private InputAction m_SecondaryAttack;
        private InputAction m_UtilitySkill;
        private InputAction m_UltimateSkill;
        private InputAction m_DashCancel;

        public Vector2 Movement { get; private set; }
        public bool IsJumpPressed { get; private set; }
        public bool IsPrimaryAttackPressed { get; private set; }
        public bool IsSecondaryAttackPressed { get; private set; }
        public bool IsUtilitySkillPressed { get; private set; }
        public bool IsUltimateSkillPressed { get; private set; }
        public bool IsDashCancelPressed { get; private set; }

        private void OnEnable()
        {
            if (m_InputActions == null)
            {
                m_InputActions = InputSystem.actions; // 프로젝트 기본 에셋 폴백
            }

            if (m_InputActions == null)
            {
                Debug.LogError("[PlayerInput] InputActionAsset을 찾을 수 없습니다! 인스펙터 또는 Project Settings를 확인하세요.");
                return;
            }

            m_Move = m_InputActions.FindAction("Player/Move", true);
            m_Jump = m_InputActions.FindAction("Player/Jump", true);
            m_Attack = m_InputActions.FindAction("Player/Attack", true);
            m_SecondaryAttack = m_InputActions.FindAction("Player/SecondaryAttack", true);
            m_UtilitySkill = m_InputActions.FindAction("Player/UtilitySkill", true);
            m_UltimateSkill = m_InputActions.FindAction("Player/UltimateSkill", true);
            m_DashCancel = m_InputActions.FindAction("Player/DashCancel", true);

            m_InputActions.Enable();
        }

        private void Update()
        {
            if (m_InputActions == null)
            {
                return;
            }

            Movement = m_Move.ReadValue<Vector2>();
            IsJumpPressed = m_Jump.triggered;
            IsPrimaryAttackPressed = m_Attack.triggered;
            IsSecondaryAttackPressed = m_SecondaryAttack.triggered;
            IsUtilitySkillPressed = m_UtilitySkill.triggered;
            IsUltimateSkillPressed = m_UltimateSkill.triggered;
            IsDashCancelPressed = m_DashCancel.triggered;
        }
    }
}