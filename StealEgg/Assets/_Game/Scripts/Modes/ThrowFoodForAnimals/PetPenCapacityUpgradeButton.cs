using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	[DisallowMultipleComponent]
	public sealed class PetPenCapacityUpgradeButton : MonoBehaviour
	{
		[SerializeField]
		[Header("UI")]
		private Button buyButton;

		[SerializeField]
		private TMP_Text priceText;

		[SerializeField]
		[Header("Prices (+1 place for each purchase)")]
		private double[] prices;

		private PetPen subscribedPen;

		private void Start()
		{
			if (buyButton == null) buyButton = GetComponent<Button>();
			if (buyButton != null) buyButton.onClick.AddListener(OnClick);
			subscribedPen = PetPen.Instance != null ? PetPen.Instance : FindFirstObjectByType<PetPen>();
			if (subscribedPen != null) subscribedPen.CapacityChanged += OnCapacityChanged;
			if (CashManager.Instance != null) CashManager.Instance.OnCashChanged += OnCashChanged;
			Refresh();
		}

		private void OnDestroy()
		{
			if (subscribedPen != null) subscribedPen.CapacityChanged -= OnCapacityChanged;
			if (CashManager.Instance != null) CashManager.Instance.OnCashChanged -= OnCashChanged;
		}

		private void OnCapacityChanged(int _) => Refresh();
		private void OnCashChanged(double _) => Refresh();

		private void OnClick()
		{
			if (subscribedPen == null || prices == null) return;
			int idx = subscribedPen.PurchasedCapacityUpgrades;
			if (idx >= prices.Length) return;
			double price = prices[idx];
			if (CashManager.Instance != null && !CashManager.Instance.TrySpend(price)) return;
			subscribedPen.IncreaseCapacity();
			Refresh();
		}

		private void Refresh()
		{
			if (subscribedPen == null || prices == null) return;
			int idx = subscribedPen.PurchasedCapacityUpgrades;
			bool maxed = idx >= prices.Length;
			if (priceText != null)
				priceText.text = maxed ? "MAX" : "$" + NumberFormatter.Format(prices[idx]);
			if (buyButton != null)
				buyButton.interactable = !maxed && (CashManager.Instance == null || CashManager.Instance.Cash >= prices[idx]);
		}

		public int CurrentUpgradeIndex => subscribedPen != null ? subscribedPen.PurchasedCapacityUpgrades : 0;
		public bool IsMaxLevel => prices == null || CurrentUpgradeIndex >= prices.Length;
		public double CurrentPrice => (!IsMaxLevel && prices != null) ? prices[CurrentUpgradeIndex] : 0.0;
	}
}
