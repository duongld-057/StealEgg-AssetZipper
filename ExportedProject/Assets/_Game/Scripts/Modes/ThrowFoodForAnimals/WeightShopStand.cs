using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class WeightShopStand : InteractionTrigger
	{
		[Min(0.5f)]
		[SerializeField]
		private float radius;

		[SerializeField]
		private TMP_Text _priceLabel;

		[Tooltip("Высота панели взаимодействия над площадкой, если PanelPoint не задан")]
		[SerializeField]
		private float _panelHeight;

		[Header("IAP")]
		[SerializeField]
		[Tooltip("Тег инапа (например upPullupbar); пусто — покупка за игровые деньги")]
		private string _iapTag;

		[SerializeField]
		[Tooltip("Текст цены с InAppText; прячется на максимальном уровне")]
		private GameObject _iapPriceLabel;

		private WeightItemData _nextEquipment;

		private bool _wasInside;

		private bool _purchaseInProgress;

		private bool _unlocked;

		public bool IsIap => false;

		internal WeightItemData NextEquipment => null;

		public override string ActionLabel => null;

		public override string ValueLabel => null;

		protected override void Start()
		{
		}

		private void OnDestroy()
		{
		}

		protected override void Update()
		{
		}

		private void OnDisable()
		{
		}

		public override void OnInteractionCompleted()
		{
		}

		private void RefreshOffer(WeightItemData current)
		{
		}

		private void SetUnlocked(bool unlocked)
		{
		}

		private void RefreshPrice(double cash)
		{
		}

		private void BuyUpgrade()
		{
		}

		private void BuyForIap()
		{
		}

		private void ConsumePendingPurchase()
		{
		}

		private void GrantNextUpgrade()
		{
		}
	}
}
