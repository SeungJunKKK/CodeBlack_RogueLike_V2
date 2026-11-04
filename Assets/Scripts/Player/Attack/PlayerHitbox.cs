using Player.Components;
using UnityEngine;

public class PlayerHitbox : MonoBehaviour
{
    public PlayerModerator Player; 
    public float DamageMultiplier = 1.0f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();
            if (damageable != null)
            {
                var roll = Player.Combat.RollDamage(DamageMultiplier);
                Vector2 hitDirection = Player.IsFacingRight ? Vector2.right : Vector2.left;
                DamageInfo info = Player.Combat.CreateDamageInfo(roll, collision.ClosestPoint(transform.position), hitDirection, 1f);
                Player.Combat.ApplyDamage(damageable, info, collision.gameObject);
                Player.TriggerHitFeedback(hitDirection, 0.3f, 0.05f);
            }
        }
    }
}