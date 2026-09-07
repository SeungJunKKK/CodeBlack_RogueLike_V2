using UnityEngine;

/// <summary>
/// 주변 적과 겹치지 않도록 밀어내는 수평 분리력을 계산한다.
/// </summary>
public class SeparationSolver
{
    private const float k_SeparationDistance = 0.01f; // 분리 거리

    private readonly Transform m_Owner;
    private readonly LayerMask m_Enemylayer;
    private readonly Collider2D[] m_NearbyEnemies = new Collider2D[10]; // 주변 적을 담을 배열

    public SeparationSolver(Transform owner, LayerMask enemylayer)
    {
        m_Owner = owner;
        m_Enemylayer = enemylayer;
    }

    public float SolveHorizontal(GroundEnemyDataSO data)
    {
        float separationForceX = 0f;
        ContactFilter2D filter = new ContactFilter2D();
        filter.useLayerMask = true;
        filter.layerMask = m_Enemylayer;
        int count = Physics2D.OverlapCircle(m_Owner.position, data.SeparationRadius, filter, m_NearbyEnemies);

        for (int i = 0; i < count; i++)
        {
            Collider2D enemy = m_NearbyEnemies[i];
            if (enemy.gameObject == m_Owner.gameObject) continue;

            Vector2 diff = m_Owner.position - enemy.transform.position;
            float distance = diff.magnitude;

            if (distance < k_SeparationDistance)
            {
                diff = new Vector2(
                    UnityEngine.Random.Range(-k_SeparationDistance, k_SeparationDistance),
                    UnityEngine.Random.Range(-k_SeparationDistance, k_SeparationDistance)
                );
                distance = diff.magnitude;
            }

            float ratio = 1f - (distance / data.SeparationRadius);
            ratio = Mathf.Clamp01(ratio);

            float pushForce = data.SeparationForce * (ratio * ratio);
            Vector2 pushVector = (diff / distance) * pushForce;
            separationForceX += pushVector.x;
        }

        return Mathf.Clamp(separationForceX, -data.MoveSpeed * 1.5f, data.MoveSpeed * 1.5f);
    }
}
