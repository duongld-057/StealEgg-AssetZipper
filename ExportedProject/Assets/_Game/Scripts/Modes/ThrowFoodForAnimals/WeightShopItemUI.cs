using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class WeightShopItemUI : MonoBehaviour
	{
		[SerializeField]
		private Image _icon;

		[SerializeField]
		private TMP_Text _nameText;

		[SerializeField]
		private TMP_Text _powerText;

		[SerializeField]
		private Button _actionButton;

		[SerializeField]
		private TMP_Text _actionButtonText;

		[SerializeField]
		[Header("Tutorial")]
		private GameObject _tutorialArrow;

		private WeightItemData _data;

		public void Configure(Image icon, TMP_Text nameText, TMP_Text powerText, Button actionButton, TMP_Text actionButtonText, GameObject tutorialArrow)
		{
		}

		public void SetTutorialArrow(bool active)
		{
		}

		public void Setup(WeightItemData data)
		{
		}

		private Color GetRarityColor(WeightRarity rarity)
		{
			return default;
		}

		public void UpdateState()
		{
		}
	}
}
