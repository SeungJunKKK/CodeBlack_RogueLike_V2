using Player.Components;
using UnityEngine;

public class PlayerAnimationRelay : MonoBehaviour
{
    private PlayerModerator m_Player;

    private void Awake()
    {
        m_Player = GetComponentInParent<PlayerModerator>();
    }

    public void OnSkillActionTrigger()
    {
        if (m_Player != null)
        {
            m_Player.OnSkillActionTrigger();
        }
    }
}