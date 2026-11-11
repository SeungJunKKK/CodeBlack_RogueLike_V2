using UnityEngine;
using Player.Components;
using Player.Core;

public class EnforcerShotgunState : IState
{
    private EnforcerController m_Player;
    private float m_Duration = 0.4f; 
    private float m_Timer;

    public EnforcerShotgunState(EnforcerController player, float duration)
    {
        m_Player = player;
        m_Duration = duration;  
    }

    public void Enter()
    {
        m_Timer = 0f;
        m_Player.Rb.linearVelocity = new Vector2(0f, m_Player.Rb.linearVelocity.y);

        float attackSpeed = Mathf.Max(0.1f, m_Player.Stats.AttackSpeed.Value);
        m_Player.Anim.speed = attackSpeed;

        if (m_Player.IsDefending)
        {
            m_Player.Anim.Play("Enforcer_Shield_Attack");
        }
        else
        {
            m_Player.Anim.Play("Enforcer_Attack");
        }
        m_Player.CooldownManager.UseSkill(ESkillType.Primary_Z);
    }

    public void FireShotgun()
    {
        Vector2 shootDirection = m_Player.IsFacingRight ? Vector2.right : Vector2.left;
        bool isShootingRight = shootDirection.x > 0;
        m_Player.SpawnDustEffect(isShootingRight, EDustType.Recoil);
        Vector2 shootOrigin = m_Player.Combat.GetShootOrigin(shootDirection);

        var roll = m_Player.Combat.RollDamage(1.6f);
        RaycastHit2D[] hits = m_Player.Combat.BoxHitScan(shootOrigin, new Vector2(3f, 2.5f), shootDirection, 1.5f);

        bool hitSomething = false;
        foreach (RaycastHit2D hit in hits)
        {
            IDamageable damageable = hit.collider.GetComponent<IDamageable>();
            if (damageable != null)
            {
                Vector2 hitPoint = hit.point != Vector2.zero ? hit.point : (Vector2)hit.collider.transform.position;
                DamageInfo info = m_Player.Combat.CreateDamageInfo(roll, hitPoint, shootDirection, 0.5f);
                m_Player.Combat.ApplyDamage(damageable, info, hit.collider.gameObject);
                hitSomething = true;
            }
        }

        m_Player.PlayAddressableSFX(m_Player.Z_SFXAddress);
        if (hitSomething) m_Player.TriggerHitFeedback(shootDirection, 0.01f, 0f);
        else m_Player.TriggerHitFeedback(shootDirection, 0.005f, 0f);
    }

    public void Update()
    {
        m_Timer += Time.deltaTime;

        if (m_Timer >= m_Duration)
        {
            m_Player.ChangeState(new PlayerIdleState(m_Player));
        }
    }

    public void Exit()
    {
        m_Player.Anim.speed = 1f;
    
    }
}