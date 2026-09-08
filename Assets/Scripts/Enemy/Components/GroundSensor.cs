using UnityEngine;

/// <summary>
/// 지상 몬스터의 바닥 / 절벽 / 벽 감지를 전담한다.
/// </summary>
public class GroundSensor
{
    private const float k_GroundCheckDistance = 0.1f;   // 바닥 감지 거리
    private const float k_ClearanceMargin = 0.9f;      // 정점의 90% 지점을 검사

    private readonly Collider2D m_Collider;
    private readonly LayerMask m_GroundLayer;
    private readonly float m_Skin;

    public bool IsGrounded { get; private set; }
    public bool IsGroundAhead { get; private set; }
    public bool IsWallAhead { get; private set; }
    public bool IsWallTooHigh { get; private set; }

    public GroundSensor(Collider2D collider, LayerMask groundLayer, float skin = 0f)
    {
        m_Collider = collider;
        m_GroundLayer = groundLayer;
        m_Skin = skin;
    }

    public void Tick(int direction, GroundEnemyDataSO data, float maxJumpHeight)
    {
        float extentX = m_Collider.bounds.extents.x;
        float checkX = m_Collider.bounds.center.x + (extentX * direction);

        Vector2 bottomCenter = new Vector2(m_Collider.bounds.center.x, m_Collider.bounds.min.y + m_Skin);
        IsGrounded = Physics2D.Raycast(bottomCenter, Vector2.down, k_GroundCheckDistance + m_Skin, m_GroundLayer);

        Vector2 cliffCheckPos = new Vector2(checkX, m_Collider.bounds.min.y + m_Skin);
        IsGroundAhead = Physics2D.Raycast(cliffCheckPos, Vector2.down, data.GroundRayLength + m_Skin, m_GroundLayer);

        Vector2 wallCheckPos = new Vector2(checkX, m_Collider.bounds.center.y - (m_Collider.bounds.extents.y * 0.5f));
        Vector2 wallDir = direction == 1 ? Vector2.right : Vector2.left;
        IsWallAhead = Physics2D.Raycast(wallCheckPos, wallDir, data.WallRayLength, m_GroundLayer);

        if (IsWallAhead)
        {
            float probeY = m_Collider.bounds.min.y + maxJumpHeight * k_ClearanceMargin;
            IsWallTooHigh = Physics2D.Raycast(new Vector2(checkX, probeY), wallDir, data.WallRayLength, m_GroundLayer);
        }
        else
        {
            IsWallTooHigh = false;
        }
    }
}