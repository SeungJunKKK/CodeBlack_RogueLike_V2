using System;
using System.Collections;
using UnityEngine;

public class TeleportSlashModule : MonoBehaviour, IBossAttackModule
{
    [SerializeField] private LayerMask m_GroundLayer;
    [SerializeField] private float m_TeleportHeight = 2.5f;
    [SerializeField] private float m_RayLength = 20f;
    [SerializeField] private float m_LerpDuration = 0.35f;
    [SerializeField] private TrailRenderer m_TrailRenderer;

    private Animator m_Animator;
    private Rigidbody2D m_Rigidbody;
    private Collider2D m_Collider;
    private Coroutine m_Routine;

    public bool IsRunning => m_Routine != null;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
        m_Rigidbody = GetComponent<Rigidbody2D>();
        m_Collider = GetComponent<Collider2D>();
    }

    public void Execute(Transform target, string clipName, Action onComplete)
    {
        Cancel();
        m_Routine = StartCoroutine(CoRoutine(target, clipName, onComplete));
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
        if (m_TrailRenderer != null)
        {
            m_TrailRenderer.emitting = false;
        }
    }

    private IEnumerator CoRoutine(Transform target, string clipName, Action onComplete)
    {
        m_Rigidbody.bodyType = RigidbodyType2D.Kinematic;
        m_Rigidbody.linearVelocity = Vector2.zero;
        
        if (m_TrailRenderer != null)
        {
            m_TrailRenderer.emitting = true;
        }
        transform.position = new Vector2(
            target.position.x, 
            target.position.y + m_TeleportHeight);

        if (m_Animator != null)
        {
            m_Animator.Play(clipName, -1, 0f);
        }

        float targetY = target.position.y;
        RaycastHit2D hit = Physics2D.Raycast(
            new Vector2(target.position.x, transform.position.y), 
            Vector2.down, 
            m_RayLength, 
            m_GroundLayer);
        
        if (hit.collider != null)
        {
            targetY = hit.point.y + m_Collider.bounds.extents.y;
        }
        
        Vector2 targetPos = new Vector2(target.position.x, targetY);
        float elapsed = 0f;

        while (elapsed < m_LerpDuration)
        {
            elapsed += Time.deltaTime;
            Vector3 nextPos = Vector3.Lerp(transform.position, targetPos, elapsed / m_LerpDuration);
            if (nextPos.y < targetY)
            {
                nextPos.y = targetY;
            }
            transform.position = nextPos;
            yield return null;
        }
        transform.position = targetPos;

        m_Routine = null;
        onComplete?.Invoke();
    }
}
