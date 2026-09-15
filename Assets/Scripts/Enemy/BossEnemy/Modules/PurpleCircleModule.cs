using System;
using System.Collections;
using UnityEngine;

public class PurpleCircleModule : MonoBehaviour, IBossAttackModule
{
    [SerializeField] private GameObject m_PurpleCirclePrefab;
    [SerializeField] private float m_CircleSpawnInterval = 0.4f;
    [SerializeField] private float m_Duration = 4.0f;
    [SerializeField] private float m_DamageRatio = 0.7f;

    private Animator m_Animator;
    private Rigidbody2D m_Rigidbody;
    private Coroutine m_Routine;

    public bool IsRunning => m_Routine != null;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
        m_Rigidbody = GetComponent<Rigidbody2D>();
    }

    /// <summary>
    /// Executes the purple circle attack pattern, spawning circles around the player's position over time.
    /// </summary>
    /// <param name="player">The player's transform around which the circles will be spawned.</param>
    /// <param name="damage">The base damage to be applied to each circle.</param>
    /// <param name="onComplete">Callback invoked when the attack pattern is complete.</param>
    public void Execute(Transform player, float damage, Action onComplete)
    {
        Cancel();
        m_Routine = StartCoroutine(CoRoutine(player, damage, onComplete));
    }

    public void Cancel()
    {
        if (m_Routine == null)
        {
            return;
        }
        StopCoroutine(m_Routine);
        m_Routine = null;

        m_Rigidbody.bodyType = RigidbodyType2D.Dynamic;
    }

    private IEnumerator CoRoutine(Transform player, float damage, Action onComplete)
    {
        m_Rigidbody.bodyType = RigidbodyType2D.Kinematic;
        m_Rigidbody.linearVelocity = Vector2.zero;

        if (m_Animator != null)
        {
            m_Animator.Play("ShootC1");
        }
        yield return new WaitForSeconds(1.0f);

        if (m_Animator != null)
        {
            m_Animator.Play("ShootC1_2");
        }

        float elapsed = 0f;

        while (elapsed < m_Duration)
        {
            if (player != null && m_PurpleCirclePrefab != null)
            {
                Vector2 targetPos = player.GetComponent<Collider2D>() != null
                    ? player.GetComponent<Collider2D>().bounds.center
                    : player.position;

                for (int i = 0; i < 2; i++)
                {
                    GameObject circle = PoolManager.Instance.Get(m_PurpleCirclePrefab, targetPos, Quaternion.identity);
                    if (circle.TryGetComponent(out PurpleCircleEffect effect))
                    {
                        float direction = (i == 0) ? 1f : -1f;
                        effect.Setup(damage * m_DamageRatio, gameObject, direction);
                    }
                }
            }

            yield return new WaitForSeconds(m_CircleSpawnInterval);
            elapsed += m_CircleSpawnInterval;
        }

        m_Routine = null;
        onComplete?.Invoke();
    }
}
