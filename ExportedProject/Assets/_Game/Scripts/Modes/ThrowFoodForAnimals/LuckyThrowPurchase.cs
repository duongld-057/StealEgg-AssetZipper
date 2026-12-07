using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class LuckyThrowPurchase : MonoBehaviour
	{
		private const string CreditKey = "lucky_throw_credits";

		private const string SingleCreditKey = "lucky_throw_single_credits";

		private const string RewardCreditKey = "lucky_throw_reward_credits";

		private const string CompletedThrowsKey = "lucky_throw_completed_throws";

		private const string LegacyPackTag = "superLuckyThrow5";

		[SerializeField]
		private Button buyButton;

		[SerializeField]
		private string purchaseTag;

		[Tooltip("Пачка удачных бросков с главного экрана (LuckyShotsOffer).")]
		[SerializeField]
		private string packTag;

		[SerializeField]
		[Min(1f)]
		private int packSize;

		private int credits;

		private bool purchasing;

		private bool offerVisible;

		private int closedFrame;

		private ThrowController controller;

		[CompilerGenerated]
		private Action m_PackPurchased;

		public static LuckyThrowPurchase Instance { get; private set; }

		public bool HasCredit => false;

		internal bool HasSingleCredit => false;

		internal bool HasRewardCredit => false;

		public bool IsPurchasing => false;

		public string PackTag => null;

		public int PackSize => 0;

		public bool BlocksThrowInput => false;

		internal event Action PackPurchased
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		public void ShowOffer(bool visible)
		{
		}

		private void OnThrowCompleted()
		{
		}

		private void Update()
		{
		}

		private void RefreshOffer()
		{
		}

		public bool IsButtonInput(Vector2 position)
		{
			return false;
		}

		private void Buy()
		{
		}

		public void BuyPack()
		{
		}

		private void ClosePurchase()
		{
		}

		private void GrantSingleCredit()
		{
		}

		private void GrantCredit(int amount, bool paid = true)
		{
		}

		public void ConsumeCredit()
		{
		}

		internal void ConsumeCredit(bool singlePurchase, bool rewarded)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
