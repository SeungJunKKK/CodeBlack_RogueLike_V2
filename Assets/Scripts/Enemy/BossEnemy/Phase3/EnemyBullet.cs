using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float m_Speed = 8f;
    [SerializeField] private float m_Damage = 10f;
    [SerializeField] private float m_LifeTime = 6f;
    private float m_BaseDamage;
    private float m_LifeTimer;

    private Vector2 m_Direction;

    public void Setup(Vector2 direction, float damageMultiplier)
    {
        m_Direction = direction.normalized;
        m_Damage = m_BaseDamage * damageMultiplier;

        // 발사 방향에 맞춰 총알 스프라이트 회전
        float angle = Mathf.Atan2(m_Direction.y, m_Direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        m_LifeTimer = 0f;
    }

    private void Awake()
    {
        m_BaseDamage = m_Damage;
    }

    private void Update()
    {
        m_LifeTimer += Time.deltaTime;
        if (m_LifeTimer >= m_LifeTime)
        {
            ReturnToPool();
            return;
        }
        transform.position += (Vector3)(m_Direction * m_Speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>() ?? collision.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(new DamageInfo { Amount = m_Damage, HitPoint = collision.bounds.center, HitDirection = m_Direction, Attacker = null });
            ReturnToPool();
        }
        else if (collision.CompareTag("Ground") || collision.CompareTag("OneWayGround")) // 지면에 닿으면 소멸
        {
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        if (TryGetComponent(out PooledObject pooledObj))
        {
            pooledObj.Return();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}