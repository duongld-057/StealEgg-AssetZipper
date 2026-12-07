using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class LuckyBlockInventorySlot : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("Изображение Lucky Block (включается если есть хотя бы один)")]
		[Header("UI References")]
		private GameObject _luckyBlockImage;

		[SerializeField]
		[Tooltip("Текст с количеством Lucky Blocks")]
		private TMP_Text _countText;

		[SerializeField]
		[Tooltip("Подпись горячей клавиши Lucky Block")]
		private TMP_Text _hotkeyText;

		[SerializeField]
		[Tooltip("Кнопка для открытия Lucky Block (опционально, можно использовать весь слот)")]
		private Button _openButton;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnCountChanged(int newCount)
		{
		}

		public void OnOpenClicked()
		{
		}

		private void UpdateUI(int count)
		{
		}

		private void SetVisible(bool visible)
		{
		}
	}
}
