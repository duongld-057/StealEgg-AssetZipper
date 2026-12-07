using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	[DefaultExecutionOrder(-90)]
	public sealed class EggPermanentIAPManager : MonoBehaviour
	{
		private const string DoubleIncomeSaveKey = "egg_iap_double_income";

		private const string DoublePowerSaveKey = "iap_double_power";

		[SerializeField]
		[Header("MirraSDK Purchase Tags")]
		private string doubleIncomePurchaseTag;

		[SerializeField]
		private string doublePowerPurchaseTag;

		[SerializeField]
		[Header("Buttons")]
		private Button doubleIncomeBuyButton;

		[SerializeField]
		[FormerlySerializedAs("doubleHatchSpeedBuyButtons")]
		private Button[] doublePowerBuyButtons;

		[Tooltip("Карточка X2 дохода в магазине. Выключается навсегда после покупки.")]
		[SerializeField]
		[Header("Objects Disabled After Purchase")]
		private GameObject doubleIncomePurchaseObject;

		[FormerlySerializedAs("doubleHatchSpeedPurchaseObject")]
		[Tooltip("Карточка X2 силы тренировки в магазине. Выключается навсегда после покупки.")]
		[SerializeField]
		private GameObject doublePowerPurchaseObject;

		[Tooltip("Общий объект с обеими карточками. Выключается, когда куплены оба инапа.")]
		[SerializeField]
		private GameObject bothPurchasesObject;

		[Tooltip("Когда куплен один из двух инапов, оставшуюся карточку ставить по центру общего объекта.")]
		[SerializeField]
		private bool centerRemainingCard;

		private static bool ownershipLoaded;

		private static bool hasDoubleIncome;

		private static bool hasDoublePower;

		private bool incomePurchaseInProgress;

		private bool powerPurchaseInProgress;

		private RectTransform incomeCardRect;

		private RectTransform powerCardRect;

		private Vector2 incomeCardPosition;

		private Vector2 powerCardPosition;

		public static bool HasDoubleIncome => false;

		public static bool HasDoublePower => false;

		public static double ApplyIncomeMultiplier(double income)
		{
			return 0.0;
		}

		public static double ApplyPowerMultiplier(double power)
		{
			return 0.0;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStaticState()
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void BuyDoubleIncome()
		{
		}

		private void BuyDoublePower()
		{
		}

		private void ConsumePendingPurchases()
		{
		}

		private void GrantDoubleIncome()
		{
		}

		private void GrantDoublePower()
		{
		}

		private void UpdatePurchaseObjects()
		{
		}

		private void CacheCardPositions()
		{
		}

		private void UpdateCardPositions(bool incomePurchased, bool powerPurchased)
		{
		}

		private static Vector2 CenteredPosition(RectTransform card, Vector2 original)
		{
			return default;
		}

		private static void SetPurchaseAvailable(Button button, GameObject purchaseObject, bool visible, bool interactable)
		{
		}

		private void SetDoublePowerButtonListeners(bool add)
		{
		}

		private static void EnsureOwnershipLoaded()
		{
		}
	}
}
