using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Purchasing;

[DefaultExecutionOrder(-990)]
public sealed class UnityIAPService : MonoBehaviour
{
	private sealed class ProductSpec
	{
		public readonly string InternalId;

		public readonly string GooglePlayId;

		public readonly string LegacyInternalId;

		public readonly string LegacyGooglePlayId;

		public readonly ProductType Type;

		public ProductSpec(string legacyInternalId, string legacyGooglePlayId, ProductType type)
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInitializeStore_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public UnityIAPService _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string RouteKeyPrefix = "unity_iap.route.";

	private const string ProcessedKeyPrefix = "unity_iap.processed.";

	private const string RevenueReportedKeyPrefix = "unity_iap.firebase_revenue_reported.";

	private const string AdjustRevenueReportedKeyPrefix = "unity_iap.adjust_revenue_reported.";

	public const string ProductIdPrefix = "steal_an_egg_";

	public const string NoAdsProductId = "steal_an_egg_no_ads";

	private const float PendingRetryInterval = 1f;

	private static readonly ProductSpec[] ProductCatalog;

	private static UnityIAPService instance;

	private static Action productsUpdated;

	private readonly Dictionary<string, ProductSpec> productSpecs;

	private readonly Dictionary<string, string> productAliases;

	private readonly Dictionary<string, Dictionary<string, List<Func<bool>>>> fulfillmentHandlers;

	private readonly Dictionary<string, PendingOrder> pendingOrders;

	private readonly HashSet<string> ownedNonConsumables;

	private readonly HashSet<string> purchasesInProgress;

	private readonly Dictionary<string, Action> purchaseErrorCallbacks;

	private readonly HashSet<string> waitingForHandlerLogged;

	private StoreController storeController;

	private bool productsReady;

	private bool productFetchInProgress;

	private float nextPendingRetryTime;

	public static bool IsReady => false;

	public static event Action ProductsUpdated
	{
		add
		{
		}
		remove
		{
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStaticState()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Bootstrap()
	{
	}

	private static UnityIAPService EnsureInstance()
	{
		return null;
	}

	private void Awake()
	{
	}

	[AsyncStateMachine(typeof(_003CInitializeStore_003Ed__32))]
	private void InitializeStore()
	{
	}

	public static void RegisterFulfillment(string productId, string fulfillmentKey, Func<bool> handler)
	{
	}

	public static void UnregisterFulfillment(string productId, string fulfillmentKey, Func<bool> handler)
	{
	}

	public static bool Purchase(string productId, string fulfillmentKey, Action onError = null)
	{
		return false;
	}

	public static bool TryGetLocalizedPrice(string productId, out string localizedPrice)
	{
		localizedPrice = null;
		return false;
	}

	public static bool TryGetMultipliedPrice(string productId, int multiplier, out string price)
	{
		price = null;
		return false;
	}

	public static bool TryGetPrice(string productId, out decimal price, out string currency)
	{
		price = 0m;
		currency = null;
		return false;
	}

	public static string GetCanonicalProductId(string productId)
	{
		return null;
	}

	private bool PurchaseInternal(string productId, string fulfillmentKey, Action onError)
	{
		return false;
	}

	private void OnStoreConnected()
	{
	}

	private void OnStoreDisconnected(StoreConnectionFailureDescription failure)
	{
	}

	private void OnProductsFetched(List<Product> products)
	{
	}

	private void OnProductsFetchFailed(ProductFetchFailed failure)
	{
	}

	private void OnPurchasesFetched(Orders orders)
	{
	}

	private void OnPurchasesFetchFailed(PurchasesFetchFailureDescription failure)
	{
	}

	private void OnPurchasePending(PendingOrder order)
	{
	}

	private void OnPurchaseConfirmed(Order order)
	{
	}

	private void OnPurchaseFailed(FailedOrder order)
	{
	}

	private void OnPurchaseDeferred(DeferredOrder order)
	{
	}

	private void QueuePendingOrder(PendingOrder order)
	{
	}

	private void ProcessPendingOrders()
	{
	}

	private static void ApplyAdsEntitlement(string productId)
	{
	}

	private bool TryFulfill(string productId, string fulfillmentKey)
	{
		return false;
	}

	private bool TryInvokeHandler(Func<bool> handler, string productId, string fulfillmentKey)
	{
		return false;
	}

	private void NotifyEntitlement(string productId)
	{
	}

	private bool TryGetOnlyFulfillmentKey(string productId, out string fulfillmentKey)
	{
		fulfillmentKey = null;
		return false;
	}

	private void ConfirmAndRemove(string orderKey, PendingOrder order, string productId)
	{
	}

	private void ClearPurchaseState(string productId, bool invokeError)
	{
	}

	private List<ProductDefinition> BuildProductDefinitions()
	{
		return null;
	}

	private Product FindProduct(string productId)
	{
		return null;
	}

	private string NormalizeProductId(string productId)
	{
		return null;
	}

	private static Product GetFirstProduct(Order order)
	{
		return null;
	}

	private static string GetOrderKey(PendingOrder order, string productId)
	{
		return null;
	}

	private static void ReportPurchaseRevenueIfNeeded(Order order, Product product)
	{
	}

	private static void ReportAdjustRevenueIfNeeded(Order order, Product product)
	{
	}

	private static bool WasProcessed(PendingOrder order)
	{
		return false;
	}

	private static void MarkProcessed(PendingOrder order)
	{
	}

	private static string StableHash(string value)
	{
		return null;
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
	}
}
