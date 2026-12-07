using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-90)]
public sealed class EggPermanentIAPManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CEnumerateDoubleHatchSpeedButtons_003Ed__38 : IEnumerable<Button>, IEnumerable, IEnumerator<Button>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Button _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public EggPermanentIAPManager _003C_003E4__this;

		private int _003Ci_003E5__2;

		Button IEnumerator<Button>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateDoubleHatchSpeedButtons_003Ed__38(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Button> IEnumerable<Button>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private const string DoubleIncomeSaveKey = "egg_iap_double_income";

	private const string DoubleHatchSpeedSaveKey = "egg_iap_double_hatch_speed";

	private const string DoubleIncomeFulfillmentKey = "permanent:double_income";

	private const string DoubleHatchSpeedFulfillmentKey = "permanent:double_hatch_speed";

	[Header("Unity IAP Product IDs")]
	[SerializeField]
	private string doubleIncomePurchaseTag;

	[SerializeField]
	private string doubleHatchSpeedPurchaseTag;

	[Header("Buttons")]
	[SerializeField]
	private Button doubleIncomeBuyButton;

	[Tooltip("Основная кнопка покупки X2 скорости вылупления (legacy-слот).")]
	[SerializeField]
	private Button doubleHatchSpeedBuyButton;

	[Tooltip("Дополнительные кнопки покупки X2 скорости вылупления (офферы в других панелях).")]
	[SerializeField]
	private Button[] doubleHatchSpeedBuyButtons;

	[Tooltip("Кнопка X2 скорости, которая показывается только уже платившим игрокам.")]
	[SerializeField]
	private Button payingPlayerOnlyDoubleHatchSpeedBuyButton;

	[Tooltip("Объект покупки X2 дохода. Выключается навсегда после покупки.")]
	[Header("Objects Disabled After Purchase")]
	[SerializeField]
	private GameObject doubleIncomePurchaseObject;

	[Tooltip("Объект покупки X2 скорости вылупления. Выключается навсегда после покупки.")]
	[SerializeField]
	private GameObject doubleHatchSpeedPurchaseObject;

	[Tooltip("Общий объект. Выключается, когда куплены оба инапа.")]
	[SerializeField]
	private GameObject bothPurchasesObject;

	private static bool ownershipLoaded;

	private static bool hasDoubleIncome;

	private static bool hasDoubleHatchSpeed;

	private bool incomePurchaseInProgress;

	private bool hatchSpeedPurchaseInProgress;

	public static bool HasDoubleIncome => false;

	public static bool HasDoubleHatchSpeed => false;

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

	private bool TryGrantDoubleIncome()
	{
		return false;
	}

	private bool TryGrantDoubleHatchSpeed()
	{
		return false;
	}

	private void GrantDoubleIncome()
	{
	}

	private void GrantDoubleHatchSpeed()
	{
	}

	private void UpdatePurchaseObjects()
	{
	}

	private void SetDoubleHatchSpeedButtonListeners(bool add)
	{
	}

	[IteratorStateMachine(typeof(_003CEnumerateDoubleHatchSpeedButtons_003Ed__38))]
	private IEnumerable<Button> EnumerateDoubleHatchSpeedButtons()
	{
		return null;
	}

	private static void SetPurchaseAvailable(Button button, GameObject purchaseObject, bool visible, bool interactable)
	{
	}

	private static void EnsureOwnershipLoaded()
	{
	}
}
