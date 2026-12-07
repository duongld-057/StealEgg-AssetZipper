using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	public sealed class PickaxeSlotUI : MonoBehaviour
	{
		[Header("Texts")]
		[SerializeField]
		private TMP_Text _pickaxeNameText;

		[SerializeField]
		private TMP_Text _rarityText;

		[SerializeField]
		private TMP_Text _cashPriceText;

		[SerializeField]
		private TMP_Text _iapPriceText;

		[SerializeField]
		private TMP_Text _powerText;

		[Header("Images")]
		[SerializeField]
		private Image _pickaxeImage;

		[SerializeField]
		private Image _backgroundImage;

		[SerializeField]
		private Image _gradientImage;

		[Header("Buttons")]
		[SerializeField]
		private Button _iapButton;

		[SerializeField]
		private Button _cashButton;

		[SerializeField]
		private Button _equipButton;

		[SerializeField]
		private TMP_Text _equipButtonText;

		[Header("Localized Button Text")]
		[SerializeField]
		private string _powerFormatRu = "Сила: {0}";

		[SerializeField]
		private string _powerFormatEn = "Power: {0}";

		[SerializeField]
		private string _equipTextRu = "Выбрать";

		[SerializeField]
		private string _equipTextEn = "Equip";

		[SerializeField]
		private string _unequipTextRu = "Выбрано";

		[SerializeField]
		private string _unequipTextEn = "Equipped";

		[SerializeField]
		private string _equippedTextRu = "Выбрано";

		[SerializeField]
		private string _equippedTextEn = "Equipped";

		private PickaxeDefinition _pickaxe;
		private PickaxeManager _pickaxeManager;

		private bool IsRussian => Application.systemLanguage == SystemLanguage.Russian;

		private void Awake()
		{
			if (_cashButton != null) _cashButton.onClick.AddListener(() => _pickaxeManager?.TryPurchaseForCash(_pickaxe));
			if (_iapButton != null) _iapButton.onClick.AddListener(() => _pickaxeManager?.PurchaseForIap(_pickaxe));
			if (_equipButton != null) _equipButton.onClick.AddListener(() => _pickaxeManager?.ToggleEquip(_pickaxe));
		}

		private void OnDestroy()
		{
			if (_pickaxeManager != null) _pickaxeManager.StateChanged -= Refresh;
		}

		public void Bind(PickaxeDefinition pickaxe, PickaxeManager manager)
		{
			if (_pickaxeManager != null) _pickaxeManager.StateChanged -= Refresh;
			_pickaxe = pickaxe;
			_pickaxeManager = manager;
			if (_pickaxeManager != null) _pickaxeManager.StateChanged += Refresh;
			Refresh();
		}

		public void Refresh()
		{
			if (_pickaxe == null) return;
			bool ru = IsRussian;
			if (_pickaxeNameText != null) _pickaxeNameText.text = _pickaxe.GetLocalizedName(ru);
			if (_rarityText != null) _rarityText.text = _pickaxe.GetLocalizedRarity(ru);
			if (_cashPriceText != null) _cashPriceText.text = "$" + NumberFormatter.Format(_pickaxe.CashPrice);
			if (_powerText != null)
			{
				string fmt = ru ? _powerFormatRu : _powerFormatEn;
				_powerText.text = string.IsNullOrEmpty(fmt) ? $"Power: {NumberFormatter.Format(_pickaxe.Power)}" : string.Format(fmt, NumberFormatter.Format(_pickaxe.Power));
			}
			if (_pickaxeImage != null) { _pickaxeImage.sprite = _pickaxe.Icon; _pickaxeImage.enabled = _pickaxe.Icon != null; }
			if (_backgroundImage != null) _backgroundImage.color = _pickaxe.BackgroundColor;
			if (_gradientImage != null) _gradientImage.color = _pickaxe.GradientColor;

			bool owned = _pickaxeManager != null && _pickaxeManager.IsOwned(_pickaxe);
			bool equipped = _pickaxeManager != null && _pickaxeManager.IsEquipped(_pickaxe);
			if (_cashButton != null)
			{
				_cashButton.gameObject.SetActive(!owned);
				_cashButton.interactable = CashManager.Instance == null || CashManager.Instance.Cash >= _pickaxe.CashPrice;
			}
			if (_iapButton != null) _iapButton.gameObject.SetActive(!owned);
			if (_equipButton != null)
			{
				_equipButton.gameObject.SetActive(owned);
				_equipButton.interactable = !equipped;
				if (_equipButtonText != null)
					_equipButtonText.text = equipped ? (ru ? _equippedTextRu : _equippedTextEn) : (ru ? _equipTextRu : _equipTextEn);
			}
		}
	}
}
