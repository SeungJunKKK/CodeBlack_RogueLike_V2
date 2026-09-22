using System.Collections.Generic;
using UnityEngine;

public class BossSummonModule : MonoBehaviour
{
    [SerializeField] private ProvidenceUmbraAI m_UmbraPrefab;
    [SerializeField] private GameObject m_SanctuaryGuardPrefab;
    [SerializeField] private LayerMask m_GroundLayer;

    [Header("Umbra")]
    [SerializeField] private float m_UmbraDamageMultiplier = 0.8f;

    [Header("Guard Spawn")]
    [SerializeField] private float[] m_GuardOffsets = {-3f, 3f};
    [SerializeField] private float m_RayStartHeight = 2f;
    [SerializeField] private float m_RayLength = 25f;

    private ProvidenceUmbraAI m_SpawnedUmbra;
    private readonly List<GameObject> m_SpawnedGuards = new List<GameObject>();
    
    public void SummonAll(Transform player)
    {
        if (m_UmbraPrefab != null && m_SpawnedUmbra == null)
        {
            m_SpawnedUmbra = Instantiate(m_UmbraPrefab, transform.position, Quaternion.identity);
        }
        if (m_SpawnedUmbra != null)
        {
            m_SpawnedUmbra.ActivateUmbra(player, m_UmbraDamageMultiplier);
        }
        if (m_SanctuaryGuardPrefab != null)
        {
            SpawnSanctuaryGuards(player);
        }
    }

    public void DespawnUmbra()
    {
        if (m_SpawnedUmbra != null)
        {
            m_SpawnedUmbra.DeactivateUmbra();
        }
    }

    private void SpawnSanctuaryGuards(Transform player)
    {
        // 기존에 혹시 살아있는 수호자가 있다면 정리
        foreach (var guard in m_SpawnedGuards)
        {
            if (guard != null) Destroy(guard);
        }
        m_SpawnedGuards.Clear();

        float[] offsets = m_GuardOffsets;
        var difficulty = DifficultyManager.Instance;
        float coeff = difficulty != null ? difficulty.EnemyMultiplier : 1f; 

        foreach (float offset in offsets)
        {
            Vector2 rayStartPos = new Vector2(transform.position.x + offset, transform.position.y + m_RayStartHeight);

            RaycastHit2D hit = Physics2D.Raycast(rayStartPos, Vector2.down, m_RayLength, m_GroundLayer);

            Vector3 spawnPos = new Vector3(rayStartPos.x, transform.position.y, transform.position.z);

            // 수호자 생성
            GameObject guardObj = Instantiate(m_SanctuaryGuardPrefab, spawnPos, Quaternion.identity);

            if (hit.collider != null && guardObj.TryGetComponent(out Collider2D guardCol))
            {
                spawnPos = new Vector3(rayStartPos.x, hit.point.y, transform.position.z);
                guardObj.transform.position = new Vector3(guardObj.transform.position.x, hit.point.y + guardCol.bounds.extents.y, guardObj.transform.position.z);
            }

            if (guardObj.TryGetComponent(out SanctuaryGuardAI guardAI))
            {
                guardAI.InitGuard(player, coeff);
            }
            m_SpawnedGuards.Add(guardObj);
        }
    }
}
