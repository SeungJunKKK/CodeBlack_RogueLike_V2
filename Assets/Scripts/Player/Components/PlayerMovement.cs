using UnityEngine;

namespace Player.Components
{
    /// <summary>
    /// 이동·물리 판정 전담 모듈.
    /// FSM State는 이 컴포넌트의 메서드로만 이동과 판정을 수행
    /// </summary>
    public class PlayerMovement : MonoBehaviour
    {
        private Rigidbody2D m_Rb;
        private PlayerHub m_Player;

        private readonly Vector2 m_GroundBoxSize = new Vector2(0.4f, 0.1f);
        private const float GroundCheckDistance = 0.2f;
        private const float LadderTouchRadius = 0.2f;
        private const float WallRayHeight = 0.25f;
        private const float WallRayDistance = 0.3f;

        private void Awake()
        {
            m_Rb = GetComponent<Rigidbody2D>();
            m_Player = GetComponent<PlayerHub>();
        }
        private void OnEnable()
        {
            EventBus.Subscribe<PlayerKnockbackEvent>(OnPlayerKnockback);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<PlayerKnockbackEvent>(OnPlayerKnockback);
        }

        private void FixedUpdate()
        {
            if (m_Rb.linearVelocity.y < -m_Player.MaxFallSpeed)
            {
                m_Rb.linearVelocity = new Vector2(m_Rb.linearVelocity.x, -m_Player.MaxFallSpeed);
            }
        }


        // ==========================================
        //  이동 명령
        // ==========================================

        public void SetHorizontalVelocity(float speed)
        {
            m_Rb.linearVelocity = new Vector2(speed, m_Rb.linearVelocity.y);
        }

        public void SetVerticalVelocity(float speed)
        {
            m_Rb.linearVelocity = new Vector2(0f, speed);
        }

        public void StopHorizontal()
        {
            m_Rb.linearVelocity = new Vector2(0f, m_Rb.linearVelocity.y);
        }

        public void StopAll()
        {
            m_Rb.linearVelocity = Vector2.zero;
        }

        public void ApplyJump(float jumpForce)
        {
            m_Rb.linearVelocity = new Vector2(m_Rb.linearVelocity.x, jumpForce);
        }

        public float GetVerticalVelocity()
        {
            return m_Rb.linearVelocity.y;
        }

        // ==========================================
        //  중력
        // ==========================================

        public float GetGravityScale()
        {
            return m_Rb.gravityScale;
        }

        public void DisableGravity()
        {
            m_Rb.gravityScale = 0f;
        }

        public void RestoreGravity(float gravityScale)
        {
            m_Rb.gravityScale = gravityScale;
        }

        // ==========================================
        //  지형 판정
        // ==========================================

        /// <summary>
        /// 발밑 BoxCast 바닥 판정, Jump는 includeOneWayGround=true, Fall은 통과 중일 때 false
        /// </summary>
        public bool CheckGrounded(bool includeOneWayGround)
        {
            int groundLayer = LayerMask.GetMask("Default", "Ground", "Wall");
            if (includeOneWayGround)
            {
                groundLayer |= 1 << LayerMask.NameToLayer("OneWayGround");
            }

            RaycastHit2D groundHit = Physics2D.BoxCast(
                m_Player.FeetPos.position, m_GroundBoxSize, 0f, Vector2.down, GroundCheckDistance, groundLayer);
            return groundHit.collider != null;
        }

        /// <summary>
        /// 플레이어 몸이 원웨이 플랫폼 내부에 겹쳐 있는지 판정.
        /// </summary>
        public bool IsInsideOneWayPlatform()
        {
            Collider2D playerCol = m_Player.GetComponent<Collider2D>();
            if (playerCol == null)
            {
                return false;
            }

            int oneWayLayer = LayerMask.NameToLayer("OneWayGround");
            if (oneWayLayer == -1)
            {
                return false;
            }

            int layerMask = 1 << oneWayLayer;
            Collider2D hit = Physics2D.OverlapBox(playerCol.bounds.center, playerCol.bounds.size, 0f, layerMask);
            return hit != null;
        }

        // ==========================================
        //  넉백 처리
        // ==========================================

        /// <summary>
        /// 넉백 이벤트 발생 시 실행되는 물리 반응입니다.
        /// </summary>
        private void OnPlayerKnockback(PlayerKnockbackEvent e)
        {
            if (m_Player.IsInvincible) return;

            Vector2 finalKnockback = Vector2.zero;

            if (Mathf.Abs(e.HitDirection.x) > Mathf.Abs(e.HitDirection.y))
            {
                // 좌/우 타격
                float pushDirX = Mathf.Sign(e.HitDirection.x);
                finalKnockback = new Vector2(pushDirX, 0.3f).normalized * e.KnockbackForce;
            }
            else
            {
                // 위/아래 타격
                if (e.HitDirection.y > 0)
                {
                    finalKnockback = new Vector2(0f, 1f) * e.KnockbackForce;
                }
                else
                {
                    float backwardDir = (transform.position.x > e.AttackerPosX) ? 1f : -1f;
                    finalKnockback = new Vector2(backwardDir, 0.5f).normalized * e.KnockbackForce;
                }
            }

            m_Rb.linearVelocity = Vector2.zero;
            m_Rb.AddForce(finalKnockback, ForceMode2D.Impulse);

            //Todo : 플레이어 스턴 
        }

        // ==========================================
        //  사다리 판정
        // ==========================================

        public Collider2D CheckLadderUp()
        {
            Debug.DrawRay(m_Player.transform.position, Vector2.up * m_Player.LadderCheckDistance, Color.red, 2f);
            RaycastHit2D hit = Physics2D.Raycast(m_Player.transform.position, Vector2.up, m_Player.LadderCheckDistance, m_Player.LadderLayer);
            return hit.collider;
        }

        public Collider2D CheckLadderDown()
        {
            if (m_Player.FeetPos == null) return null;
            RaycastHit2D hit = Physics2D.Raycast(m_Player.FeetPos.position, Vector2.down, m_Player.LadderCheckDistance, m_Player.LadderLayer);
            return hit.collider;
        }

        public bool IsTouchingLadder()
        {
            Vector2 centerPos = (Vector2)m_Player.transform.position + new Vector2(0f, 0.2f);
            Collider2D col = Physics2D.OverlapCircle(centerPos, LadderTouchRadius, m_Player.LadderLayer);
            if (col == null && m_Player.FeetPos != null)
            {
                col = Physics2D.OverlapCircle(m_Player.FeetPos.position, LadderTouchRadius, m_Player.LadderLayer);
            }
            return col != null;
        }

        // ==========================================
        //  대시 보조
        // ==========================================

        public bool CheckWallAhead(Vector2 direction)
        {
            int wallLayer = LayerMask.GetMask("Default", "Ground", "Wall");
            Vector2 rayStart = (Vector2)m_Player.transform.position + new Vector2(0f, WallRayHeight);
            Debug.DrawRay(rayStart, direction * WallRayDistance, Color.red);
            return Physics2D.Raycast(rayStart, direction, WallRayDistance, wallLayer);
        }

        public void ApplyDashLayer()
        {
            m_Player.gameObject.layer = LayerMask.NameToLayer("PlayerDodge");
        }

        public void RestoreOriginalLayer()
        {
            m_Player.gameObject.layer = m_Player.OriginalLayer;
        }

        // ==========================================
        //  원웨이 플랫폼 충돌 무시
        // ==========================================
        public void SetOneWayCollisionIgnored(int playerLayer, bool ignore)
        {
            int oneWayLayer = LayerMask.NameToLayer("OneWayGround");
            if (oneWayLayer != -1)
            {
                Physics2D.IgnoreLayerCollision(playerLayer, oneWayLayer, ignore);
            }
        }
    }
}