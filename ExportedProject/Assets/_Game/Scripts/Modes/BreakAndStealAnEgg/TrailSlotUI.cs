using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	public sealed class TrailSlotUI : MonoBehaviour
	{
		[SerializeField]
		[Header("Texts")]
		private TMP_Text _trailNameText;

		[SerializeField]
		private TMP_Text _rarityText;

		[SerializeField]
		private TMP_Text _cashPriceText;

		[SerializeField]
		private TMP_Text _iapPriceText;

		[SerializeField]
		private TMP_Text _speedMultiplierText;

		[Header("Images")]
		[SerializeField]
		private Image _trailImage;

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

		[SerializeField]
		[Header("Localized Button Text")]
		private string _speedFormatRu = "x{0} скорость";

		[SerializeField]
		private string _speedFormatEn = "x{0} Speed";

		[SerializeField]
		private string _equipTextRu = "Надеть";

		[SerializeField]
		private string _equipTextEn = "Equip";

		[SerializeField]
		private string _unequipTextRu = "Снять";

		[SerializeField]
		private string _unequipTextEn = "Unequip";

		private TrailDefinition _trail;
		private TrailManager _trailManager;
		private CashManager _subscribedCashManager;
		private bool _iapPriceWarningShown;

		private bool IsRussian => Application.systemLanguage == SystemLanguage.Russian;

		private void Awake()
		{
			if (_iapButton != null) _iapButton.onClick.AddListener(OnIapButtonClicked);
			if (_cashButton != null) _cashButton.onClick.AddListener(OnCashButtonClicked);
			if (_equipButton != null) _equipButton.onClick.AddListener(OnEquipButtonClicked);
		}

		private void OnEnable()
		{
			SubscribeToCash();
			Refresh();
		}

		private void OnDisable() => UnsubscribeFromCash();

		private void OnDestroy()
		{
			UnsubscribeFromCash();
			UnsubscribeFromTrailManager();
		}

		public void Bind(TrailDefinition trail, TrailManager trailManager)
		{
			UnsubscribeFromTrailManager();
			_trail = trail;
			_trailManager = trailManager;
			if (_trailManager != null) _trailManager.StateChanged += Refresh;
			Refresh();
		}

		public void Refresh()
		{
			if (_trail == null) return;
			bool ru = IsRussian;
			if (_trailNameText != null) _trailNameText.text = _trail.GetLocalizedName(ru);
			if (_rarityText != null) _rarityText.text = _trail.GetLocalizedRarity(ru);
			if (_cashPriceText != null) _cashPriceText.text = "$" + NumberFormatter.Format(_trail.CashPrice);
			if (_speedMultiplierText != null)
			{
				string fmt = ru ? _speedFormatRu : _speedFormatEn;
				_speedMultiplierText.text = string.IsNullOrEmpty(fmt) ? $"x{FormatMultiplier(_trail.TreadmillSpeedMultiplier)}" : string.Format(fmt, FormatMultiplier(_trail.TreadmillSpeedMultiplier));
			}
			if (_trailImage != null) { _trailImage.sprite = _trail.Icon; _trailImage.enabled = _trail.Icon != null; }
			if (_backgroundImage != null) _backgroundImage.color = _trail.BackgroundColor;
			if (_gradientImage != null) _gradientImage.color = _trail.GradientColor;

			bool owned = _trailManager != null && _trailManager.IsOwned(_trail);
			bool equipped = _trailManager != null && _trailManager.IsEquipped(_trail);
			RefreshButtons(ru, owned, equipped);
		}

		private void RefreshButtons(bool isRussian, bool isOwned, bool isEquipped)
		{
			if (_cashButton != null)
			{
				_cashButton.gameObject.SetActive(!isOwned);
				_cashButton.interactable = CashManager.Instance == null || CashManager.Instance.Cash >= _trail.CashPrice;
			}
			if (_iapButton != null) _iapButton.gameObject.SetActive(!isOwned);
			if (_equipButton != null)
			{
				_equipButton.gameObject.SetActive(isOwned);
				if (_equipButtonText != null)
					_equipButtonText.text = isEquipped ? (isRussian ? _unequipTextRu : _unequipTextEn) : (isRussian ? _equipTextRu : _equipTextEn);
			}
		}

		private void RefreshIapPrice() { }
		private void OnIapButtonClicked() { if (_trailManager != null) _trailManager.PurchaseForIap(_trail); }
		private void OnCashButtonClicked() { if (_trailManager != null) _trailManager.TryPurchaseForCash(_trail); }
		private void OnEquipButtonClicked() { if (_trailManager != null) _trailManager.ToggleEquip(_trail); }

		private void SubscribeToCash()
		{
			if (_subscribedCashManager != null) return;
			_subscribedCashManager = CashManager.Instance;
			if (_subscribedCashManager != null) _subscribedCashManager.OnCashChanged += OnCashChanged;
		}

		private void UnsubscribeFromCash()
		{
			if (_subscribedCashManager != null)
			{
				_subscribedCashManager.OnCashChanged -= OnCashChanged;
				_subscribedCashManager = null;
			}
		}

		private void UnsubscribeFromTrailManager()
		{
			if (_trailManager != null) _trailManager.StateChanged -= Refresh;
		}

		private void OnCashChanged(double cash) => Refresh();
		private static string FormatMultiplier(float multiplier) => multiplier.ToString("0.##");

		public TrailDefinition Trail => _trail;
		public RectTransform CashButtonRect => _cashButton != null ? _cashButton.GetComponent<RectTransform>() : null;
	}
}
