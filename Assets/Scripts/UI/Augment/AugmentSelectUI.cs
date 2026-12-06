using System.Collections.Generic;
using Managers;
using UnityEngine;
using Player.Components;

namespace UI.Augment
{
    /// <summary>
    /// 증강 선택창. 매니저의 선택지 제시 이벤트를 받아 카드를 채우고 선택 결과를 전달합니다.
    /// 스크립트는 항상 활성화된 오브젝트에 두고 Panel 참조만 토글합니다.
    /// </summary>
    public class AugmentSelectUI : MonoBehaviour
    {
        [SerializeField] private GameObject m_Panel;
        [SerializeField] private List<AugmentCardUI> m_Cards = new List<AugmentCardUI>();

        private PlayerAugmentManager m_Manager;

        // AI작성: Qwen
        /// <summary>카드 클릭 시 매니저에 선택을 전달합니다.</summary>
        public void OnCardClicked(int index)
        {
            if (m_Manager != null)
            {
                m_Manager.SelectAugment(index);
            }
        }

        private void Start()
        {
            m_Panel.SetActive(false);
            if (m_Cards.Count == 0)
            {
                Debug.LogError("[증강 UI] 카드가 연결되지 않았습니다. 선택창에서 진행할 수 없습니다.");
            }
        }

        private void Update()
        {
            if (m_Manager == null)
            {
                TryBindManager();
            }
        }

        private void OnDisable()
        {
            if (m_Manager != null)
            {
                m_Manager.ChoicesOfferedEvent -= OnChoicesOffered;
                m_Manager.SelectionCompletedEvent -= OnSelectionCompleted;
            }
        }

        // AI작성: Qwen
        private void TryBindManager()
        {
            PlayerHub hub = FindAnyObjectByType<PlayerHub>();
            if (hub == null)
            {
                return;
            }

            PlayerAugmentManager manager = hub.GetComponent<PlayerAugmentManager>();
            if (manager == null)
            {
                return;
            }

            m_Manager = manager;
            m_Manager.ChoicesOfferedEvent += OnChoicesOffered;
            m_Manager.SelectionCompletedEvent += OnSelectionCompleted;
            if (m_Manager.IsSelecting)
            {
                OnChoicesOffered(m_Manager.CurrentChoices);
            }
        }

        // AI작성: Qwen
        private void OnChoicesOffered(IReadOnlyList<AugmentDefinition> choices)
        {
            m_Panel.SetActive(true);
            if (choices.Count > m_Cards.Count)
            {
                Debug.LogWarning($"[증강 UI] 선택지 {choices.Count}개 > 카드 {m_Cards.Count}개. 초과분은 표시되지 않습니다.");
            }

            for (int i = 0; i < m_Cards.Count; i++)
            {
                bool hasChoice = i < choices.Count;
                m_Cards[i].gameObject.SetActive(hasChoice);
                if (hasChoice)
                {
                    m_Cards[i].Setup(choices[i], i, this);
                }
            }
        }

        private void OnSelectionCompleted()
        {
            m_Panel.SetActive(false);
        }
    }
}