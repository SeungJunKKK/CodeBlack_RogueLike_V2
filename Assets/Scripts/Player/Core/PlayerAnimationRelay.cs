using Player.Components;
using UnityEngine;

namespace Player.Core
{
    public class PlayerAnimationRelay : MonoBehaviour
    {
        private PlayerHub m_Player;

        private void Awake()
        {
            m_Player = GetComponentInParent<PlayerHub>();
        }

        public void OnSkillActionTrigger()
        {
            if (m_Player != null)
            {
                m_Player.OnSkillActionTrigger();
            }
        }
    }
}
