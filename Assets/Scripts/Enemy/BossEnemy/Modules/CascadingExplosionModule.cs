using System.Collections;
using UnityEngine;

public class CascadingExplosionModule : MonoBehaviour, IBossAttackModule
{
    [SerializeField] private GameObject m_ExplosionPrefab;
    [SerializeField] private float m_ExplosionStep = 1.2f;
    [SerializeField] private float m_ExplosionStepDelay = 0.06f;
    [SerializeField] private LayerMask m_GroundLayer;
    [SerializeField] private LayerMask m_TargetLayer;
    [SerializeField] private int m_MaxStep = 20;
    [SerializeField] private float m_StartOffset = 1.5f;

    private Coroutine m_Right;
    private Coroutine m_Left;

    public bool IsRunning => m_Left != null || m_Right != null;

    public void Execute(float damage)
    {
        Cancel();
        m_Right = StartCoroutine(CoWave(1f, damage));
        m_Left = StartCoroutine(CoWave(-1f, damage));
    }

    public void Cancel()
    {
        if (m_Right != null)
        {
            StopCoroutine(m_Right);
            m_Right = null;
        }
        if (m_Left != null)
        {
            StopCoroutine(m_Left);
            m_Left = null;
        }
    }

    private IEnumerator CoWave(float waveDirection, float damage)
    {
        float currentX = transform.position.x + (waveDirection * m_StartOffset);
        bool isHitWall = false;
        
        int currentStep = 0;

        while (!isHitWall && currentStep < m_MaxStep)
        {
            float groundY = transform.position.y;
            RaycastHit2D groundHit = Physics2D.Raycast(
                new Vector2(currentX, transform.position.y + 1f),
                Vector2.down,
                5f,
                m_GroundLayer
            );

            if (groundHit.collider != null)
            {
                groundY = groundHit.point.y;
            }

            RaycastHit2D wallHit = Physics2D.Raycast(
                new Vector2(currentX, groundY + 0.5f),
                Vector2.right * waveDirection,
                m_ExplosionStep,
                m_GroundLayer
            );
            if (wallHit.collider != null && !wallHit.collider.isTrigger)
            {
                isHitWall = true;
                break;
            }
            
            Vector2 checkCenter = new Vector2(currentX, groundY + 1f);
            Vector2 checkSize = new Vector2(m_ExplosionStep, 3f);
            Collider2D playerHit = Physics2D.OverlapBox(
                checkCenter,
                checkSize,
                0f,
                m_TargetLayer
            );

            if (playerHit != null)
            {
                SpawnExplosionEffect(currentX, groundY, waveDirection, true, damage);
                break;
            }

            SpawnExplosionEffect(currentX, groundY, waveDirection, false, damage);

            currentX += waveDirection * m_ExplosionStep;
            ++currentStep;
            yield return new WaitForSeconds(m_ExplosionStepDelay);
        }

        if (waveDirection > 0f)
        {
            m_Right = null;
        }
        else
        {
            m_Left = null;
        }
    }

    private void SpawnExplosionEffect(float x, float y, float dir, bool isBigPillar, float damage)
    {
        if (m_ExplosionPrefab == null)
        {
            return;
        }

        GameObject fx = PoolManager.Instance.Get(
            m_ExplosionPrefab, 
            new Vector2(x, y), 
            Quaternion.identity
            );

        if (fx.TryGetComponent(out BossSpreadingEffect effect))
        {
            float dmg = isBigPillar ? damage * 1.5f : damage * 0.8f;
            effect.Setup(dmg, (int)dir, gameObject, isBigPillar);
        }
    }
}
