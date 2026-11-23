using Player.Components;
using UnityEngine;

namespace Player.Core
{
    public class PlayerAnimationReceiver : MonoBehaviour
    {
        private PlayerHub m_Player;
        private PlayerInventory m_Inventory;

        private void Awake()
        {
            m_Player = GetComponentInParent<PlayerHub>();
            m_Inventory = GetComponentInParent<PlayerInventory>();
        }

        public void EnableActionCancel()
        {
            if (m_Player != null)
            {
                m_Player.EnableActionCancel();
            }
        }

        public void OnSkillActionTrigger()
        {
            if (m_Player != null)
            {
                m_Player.OnSkillActionTrigger();
            }
        }

        public void EnableHitbox()
        {
            if (m_Player != null) m_Player.EnableHitbox();
        }

        public void DisableHitbox()
        {
            if (m_Player != null) m_Player.DisableHitbox();
        }

        public void FireBasicAttackEvent()
        {
            if (m_Inventory != null)
            {
                m_Inventory.OnBasicAttackTrigger();
            }
            else
            {
                Debug.LogWarning("<color=red>[경고] 부모 오브젝트에서 PlayerInventory를 찾을 수 없습니다!</color>");
            }
        }

        public void TriggerAttackEvent()
        {
            if (m_Player != null)
            {
                m_Player.OnSkillActionTrigger();
            }
        }

    }
}