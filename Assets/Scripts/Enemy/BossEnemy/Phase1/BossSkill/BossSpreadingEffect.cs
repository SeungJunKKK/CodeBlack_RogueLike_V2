using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(Animator))]
public class BossSpreadingEffect : MonoBehaviour
{
    [SerializeField] private float m_LifeTime = 0.6f;
    private float m_LifeTimer;
    private float m_Damage;
    private int m_Direction;
    private GameObject m_Attacker;
    private bool m_IsInitialized = false;

    private Animator m_Animator;

    private Collider2D m_Collider;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
        m_Collider = GetComponent<Collider2D>();
    }

    public void Setup(float damage, int direction, GameObject attacker, bool isBigPillar)
    {
        m_Collider.enabled = true;
        m_LifeTimer = 0f;
        m_Damage = damage;
        m_Direction = direction;
        m_Attacker = attacker;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;

        if (isBigPillar)
        {
            m_Animator.Play("BigWave");
        }
        else
        {
            m_Animator.Play("SmallWave");
        }

        m_IsInitialized = true;
    }

    private void Update()
    {
        if (!m_IsInitialized) return;

        m_LifeTimer += Time.deltaTime;
        if (m_LifeTimer >= m_LifeTime)
        {
            ReturnToPool();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!m_IsInitialized) return;

        PlayerController player = collision.GetComponent<PlayerController>() ?? collision.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(new DamageInfo
            {
                Amount = m_Damage,
                HitPoint = collision.bounds.center,
                HitDirection = new Vector2(m_Direction, 0.0f),
                Attacker = m_Attacker
            });
            m_Collider.enabled = false;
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