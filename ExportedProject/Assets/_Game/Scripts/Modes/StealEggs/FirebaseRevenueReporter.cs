using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Firebase;
using Firebase.Analytics;
using UnityEngine;

[DefaultExecutionOrder(-1100)]
public sealed class FirebaseRevenueReporter : MonoBehaviour
{
	private enum RevenueEventType
	{
		Purchase = 0,
		Custom = 1
	}

	private sealed class RevenueEvent
	{
		public RevenueEventType Type;

		public double Value;

		public string Currency;

		public string TransactionId;

		public string ProductId;

		public string ProductName;

		public string Store;

		public string EventName;

		public KeyValuePair<string, object>[] CustomParameters;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInitializeFirebase_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public FirebaseRevenueReporter _003C_003E4__this;

		private TaskAwaiter<DependencyStatus> _003C_003Eu__1;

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

	private const int MaximumPendingEvents = 256;

	private static readonly object QueueLock;

	private static readonly Queue<RevenueEvent> PendingEvents;

	private static FirebaseRevenueReporter instance;

	private static bool firebaseReady;

	private static int droppedEventCount;

	private bool initializationInProgress;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStaticState()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Bootstrap()
	{
	}

	private void Awake()
	{
	}

	[AsyncStateMachine(typeof(_003CInitializeFirebase_003Ed__12))]
	private void InitializeFirebase()
	{
	}

	public static void ReportPurchase(string transactionId, string productId, string productName, decimal localizedPrice, string currency, string store)
	{
	}

	public static void ReportCustomEvent(string eventName, KeyValuePair<string, object>[] parameters)
	{
	}

	private static void Enqueue(RevenueEvent revenueEvent)
	{
	}

	private void Update()
	{
	}

	private static bool TryDequeue(out RevenueEvent revenueEvent)
	{
		revenueEvent = null;
		return false;
	}

	private static void SendPurchase(RevenueEvent revenueEvent)
	{
	}

	private static void SendCustom(RevenueEvent revenueEvent)
	{
	}

	private static Parameter CreateParameter(string name, object value)
	{
		return null;
	}

	private static void AddMoneyParameters(List<Parameter> parameters, RevenueEvent revenueEvent)
	{
	}

	private static string Normalize(string value, string fallback)
	{
		return null;
	}

	private static string NormalizeCurrency(string currency)
	{
		return null;
	}

	private void OnDestroy()
	{
	}
}
