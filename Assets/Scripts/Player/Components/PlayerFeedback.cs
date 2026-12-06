using Cinemachine;
using System.Collections;
using UnityEngine;

namespace Player.Components
{
    /// <summary>
    /// 플레이어 사운드·이펙트·카메라 임펄스·히트스톱을 전담하는 피드백 모듈입니다.
    /// </summary>
    public class PlayerFeedback : MonoBehaviour
    {
        private bool m_IsHitStopping = false;

        private CinemachineImpulseSource m_ImpulseSource;
        private Transform m_FeetPos;
        private string m_DustAddress;

        /// <summary>
        /// 중재자가 Awake에서 피드백에 필요한 참조를 전달합니다.
        /// </summary>
        public void Setup(CinemachineImpulseSource impulseSource, Transform feetPos, string dustAddress)
        {
            m_ImpulseSource = impulseSource;
            m_FeetPos = feetPos;
            m_DustAddress = dustAddress;
        }

        /// <summary>
        /// 어드레서블 주소로 오디오 클립을 비동기 로드하여 사운드 매니저를 통해 재생합니다.
        /// </summary>
        public void PlayAddressableSFX(string sfxAddress)
        {
            if (string.IsNullOrEmpty(sfxAddress)) return;

            AddressableManager.Instance.LoadAssetAsync<AudioClip>(sfxAddress, (clip) =>
            {
                if (clip != null)
                {
                    SoundManager.Instance.PlaySFX(clip);
                }
                else
                {
                    Debug.LogError($"[어드레서블 에러] '{sfxAddress}' 주소로 효과음을 찾을 수 없습니다!");
                }
            });
        }

        public void SpawnDustEffect(bool isFacingRight, EDustType dustType)
        {
            if (m_FeetPos == null)
            {
                Debug.LogWarning(" FeetPos가 할당되지 않았습니다 ,인스펙터를 확인하세요.");
                return;
            }

            AddressableManager.Instance.LoadAssetAsync<GameObject>(m_DustAddress, (prefab) =>
            {
                if (prefab != null)
                {
                    Vector3 spawnPos = m_FeetPos.position;
                    string animName = "";

                    switch (dustType)
                    {
                        case EDustType.Dash:
                            animName = isFacingRight ? "Dash_Right_Dust" : "Dash_Left_Dust";
                            break;
                        case EDustType.Jump:
                            animName = isFacingRight ? "Jump_Right_Dust" : "Jump_Left_Dust";
                            break;
                        case EDustType.Recoil:
                            animName = isFacingRight ? "Dash_Left_Dust" : "Dash_Right_Dust";
                            float offsetX = isFacingRight ? -0.5f : 0.5f;
                            spawnPos = new Vector3(spawnPos.x + offsetX, spawnPos.y, spawnPos.z);
                            break;
                        default:
                            throw new System.NotImplementedException($"unhandled: {dustType}");
                    }

                    GameObject dust = Instantiate(prefab, spawnPos, Quaternion.identity);
                    Animator dustAnim = dust.GetComponent<Animator>();
                    if (dustAnim != null)
                    {
                        dustAnim.Play(animName,0,0f);
                        dustAnim.Update(0f);
                    }
                    Destroy(dust, 0.5f);
                }
                else
                {
                    Debug.LogError($"[어드레서블 에러] '{m_DustAddress}' 주소로 프리팹을 찾을 수 없습니다! " +
                        $"Addressables Groups 창의 Key와 이름이 똑같은지 확인하세요.");
                }
            });
        }

        public void TriggerHitFeedback(Vector2 direction, float shakeForce, float hitStopDuration)
        {
            if (m_ImpulseSource != null)
            {
                m_ImpulseSource.GenerateImpulse(new Vector3(direction.x * shakeForce, 0f, 0f));
            }

            if (!m_IsHitStopping && hitStopDuration > 0f)
            {
                StartCoroutine(HitStopRoutine(hitStopDuration));
            }
        }

        /// <summary>
        /// 싱글 플레이 기반으로 플레이어가 공격을 맞았을 때 잠시 시간을 멈추는 효과를 발생시킵니다. (Hit Stop)
        /// 멀티 플레이에서는 사용하지 않음.
        /// </summary>
        /// <param name="duration">멈춤 지속 시간</param>
        public void TriggerHitStop(float duration = 0.05f)
        {
            if (!m_IsHitStopping && duration > 0f)
            {
                StartCoroutine(HitStopRoutine(duration));
            }
        }

        private IEnumerator HitStopRoutine(float duration)
        {
            m_IsHitStopping = true;
            Time.timeScale = 0f;
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = 1f;
            m_IsHitStopping = false;
        }
    }
}