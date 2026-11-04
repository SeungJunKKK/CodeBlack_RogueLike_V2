using Player.Components;
using System; 
using UnityEngine;

public class LaserCollision : MonoBehaviour
{
    private float m_BeamDamage;
    [SerializeField] private float m_DamageInterval = 0.08f;

    public Action OnDamageTick;

    private float m_DamageTimer = 0f;
    private bool m_IsPlayerInside = false;
    private PlayerModerator m_TargetPlayer;

    public void SetDamage(float damage) => m_BeamDamage = damage;

    private void OnEnable()
    {
        m_IsPlayerInside = false;
        m_DamageTimer = 0f;
        m_TargetPlayer = null;
    }

    private void Update()
    {
        if (m_IsPlayerInside && m_TargetPlayer != null)
        {
            m_DamageTimer += Time.deltaTime;
            if (m_DamageTimer >= m_DamageInterval)
            {
                m_DamageTimer = 0f;
                m_TargetPlayer.TakeDamage(new DamageInfo
                {
                    Amount = m_BeamDamage,
                    HitPoint = m_TargetPlayer.transform.position,
                    HitDirection = transform.up,
                    Attacker = null,
                });

                OnDamageTick?.Invoke();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerModerator player = collision.GetComponent<PlayerModerator>() ?? collision.GetComponentInParent<PlayerModerator>();
        if (player != null)
        {
            m_IsPlayerInside = true;
            m_TargetPlayer = player;
            m_DamageTimer = m_DamageInterval;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerModerator player = collision.GetComponent<PlayerModerator>() ?? collision.GetComponentInParent<PlayerModerator>();
        if (player != null && player == m_TargetPlayer)
        {
            m_IsPlayerInside = false;
            m_TargetPlayer = null;
            m_DamageTimer = 0f;
        }
    }
}