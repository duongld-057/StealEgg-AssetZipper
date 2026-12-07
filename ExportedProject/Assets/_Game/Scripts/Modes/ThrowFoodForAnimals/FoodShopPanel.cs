using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class FoodShopPanel : MonoBehaviour
	{
		public sealed class Card
		{
			public FoodItemData Food;

			public RectTransform Root;

			public Image Back;

			public GameObject Selected;

			public Image Icon;

			public TMP_Text Name;

			public TMP_Text Rarity;

			public TMP_Text Tier;

			public Button Buy;

			public Image BuyGlow;

			public TMP_Text BuyLabel;

			public Button BuyIap;

			public InAppText IapPrice;

			public Button Equip;

			public Image EquipGlow;

			public TMP_Text EquipLabel;

			public static Card Bind(RectTransform root, FoodItemData food)
			{
				return null;
			}

			public void Fill()
			{
			}

			public void Show(bool owned, bool selected, bool affordable)
			{
			}
		}

		private const float CardSpacing = 16f;

		public static readonly Color CashBase;

		public static readonly Color CashGlow;

		public static readonly Color PoorBase;

		public static readonly Color PoorGlow;

		public static readonly Color IapBase;

		public static readonly Color IapGlow;

		public static readonly Color EquippedBase;

		public static readonly Color EquippedGlow;

		[SerializeField]
		private RectTransform panel;

		[SerializeField]
		private Button closeButton;

		[SerializeField]
		[Tooltip("Карточка-образец: клонируется под каждую еду каталога.")]
		private RectTransform cardTemplate;

		private readonly List<Card> cards;

		private ScrollRect scroll;

		private RectTransform content;

		private bool purchaseInProgress;

		public static FoodShopPanel Instance { get; private set; }

		public bool IsOpen => false;

		private void Awake()
		{
		}

		private void BuildCards()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void OnCashChanged(double cash)
		{
		}

		private void Refresh()
		{
		}

		private void BuyForRealMoney(FoodItemData food)
		{
		}

		private void ConsumePendingPurchases()
		{
		}

		private static void Grant(FoodItemData food)
		{
		}

		public RectTransform GetBuyButton(FoodItemData food)
		{
			return null;
		}

		public void Show()
		{
		}

		private void ScrollToNextPurchase()
		{
		}

		public void Hide()
		{
		}
	}
}
