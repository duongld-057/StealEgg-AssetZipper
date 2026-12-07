using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	[DefaultExecutionOrder(-90)]
	public sealed class EggPermanentIAPManager : MonoBehaviour
	{
		private const string DoubleIncomeSaveKey = "egg_iap_double_income";

		private const string DoubleHatchSpeedSaveKey = "egg_iap_double_hatch_speed";

		private const string DoublePickaxeSpeedSaveKey = "egg_iap_double_pickaxe_speed";

		private const string DoubleIncomeFulfillmentKey = "permanent:double_income";

		private const string DoubleHatchSpeedFulfillmentKey = "permanent:double_hatch_speed";

		private const string DoublePickaxeSpeedFulfillmentKey = "permanent:double_pickaxe_speed";

		[Header("Unity IAP Product IDs")]
		[SerializeField]
		private string doubleIncomePurchaseTag;

		[SerializeField]
		private string doubleHatchSpeedPurchaseTag;

		[SerializeField]
		private string doublePickaxeSpeedPurchaseTag;

		[Header("Buttons")]
		[SerializeField]
		private Button doubleIncomeBuyButton;

		[SerializeField]
		private Button[] doubleHatchSpeedBuyButtons;

		[SerializeField]
		private Button payingPlayerOnlyDoubleHatchSpeedBuyButton;

		[SerializeField]
		private Button doublePickaxeSpeedBuyButton;

		[SerializeField]
		[Header("Objects Disabled After Purchase")]
		[Tooltip("Объект покупки X2 дохода. Выключается навсегда после покупки.")]
		private GameObject doubleIncomePurchaseObject;

		[Tooltip("Объект покупки X2 скорости вылупления. Выключается навсегда после покупки.")]
		[SerializeField]
		private GameObject doubleHatchSpeedPurchaseObject;

		[SerializeField]
		[Tooltip("Общий объект. Выключается, когда куплены оба инапа.")]
		private GameObject bothPurchasesObject;

		[SerializeField]
		[Tooltip("Объект покупки X2 скорости удара киркой. Выключается навсегда после покупки.")]
		private GameObject doublePickaxeSpeedPurchaseObject;

		private static bool ownershipLoaded;

		private static bool hasDoubleIncome;

		private static bool hasDoubleHatchSpeed;

		private static bool hasDoublePickaxeSpeed;

		private bool incomePurchaseInProgress;

		private bool hatchSpeedPurchaseInProgress;

		private bool pickaxeSpeedPurchaseInProgress;

		public static bool HasDoubleIncome => false;

		public static bool HasDoubleHatchSpeed => false;

		public static bool HasDoublePickaxeSpeed => false;

		public static float PickaxeSpeedMultiplier => 0f;

		public static double ApplyIncomeMultiplier(double income)
		{
			return 0.0;
		}

		public static int GetHatchDurationSeconds(float baseDurationSeconds)
		{
			return 0;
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

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void BuyDoubleIncome()
		{
		}

		private void BuyDoubleHatchSpeed()
		{
		}

		private void BuyDoublePickaxeSpeed()
		{
		}

		private bool TryGrantDoubleIncome()
		{
			return false;
		}

		private bool TryGrantDoubleHatchSpeed()
		{
			return false;
		}

		private bool TryGrantDoublePickaxeSpeed()
		{
			return false;
		}

		private void GrantDoubleIncome()
		{
		}

		private void GrantDoubleHatchSpeed()
		{
		}

		private void GrantDoublePickaxeSpeed()
		{
		}

		private void UpdatePurchaseObjects()
		{
		}

		private static void SetPurchaseAvailable(Button button, GameObject purchaseObject, bool visible, bool interactable)
		{
		}

		private void SetDoubleHatchSpeedButtonListeners(bool add)
		{
		}

		private static void EnsureOwnershipLoaded()
		{
		}
	}
}
