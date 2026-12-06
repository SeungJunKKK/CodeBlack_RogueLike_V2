using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Augment
{
    /// <summary>
    /// 증강 선택 카드 1장 : 아이콘 ,이름, 설명을 표시하고 클릭 시 적용
    /// </summary>
    public class AugmentCardUI :MonoBehaviour
    {
        [SerializeField] private Image m_Icon;
        [SerializeField] private TMP_Text m_NameText;
        [SerializeField] private TMP_Text m_DescText;
        [SerializeField] private Button m_Button;

        public void Setup(AugmentDefinition augment, int index, AugmentSelectUI owner)
        {
            m_Icon.sprite = augment.Icon;
            if (augment != null)
            {
            m_Icon.gameObject.SetActive(true);
            }
            m_NameText.text = augment.AugmentName;
            m_DescText.text = augment.Description;
            m_Button.onClick.RemoveAllListeners();
            m_Button.onClick.AddListener(() => owner.OnCardClicked(index));
        }
    }
}