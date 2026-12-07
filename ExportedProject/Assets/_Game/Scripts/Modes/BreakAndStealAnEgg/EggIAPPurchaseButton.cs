using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	[DefaultExecutionOrder(-80)]
	[DisallowMultipleComponent]
	public sealed class EggIAPPurchaseButton : MonoBehaviour
	{
		private const string DeferredRewardKeyPrefix = "egg_iap_deferred_reward_";

		[Tooltip("ID товара Unity IAP (старые теги MirraSDK тоже принимаются).")]
		[SerializeField]
		[Header("Purchase")]
		[InspectorName("Purchase ID")]
		private string purchaseTag;

		[SerializeField]
		[Tooltip("Яйцо, которое игрок получает за покупку.")]
		[Header("Reward")]
		private EggDefinition egg;

		[SerializeField]
		[Min(1f)]
		[InspectorName("Egg Amount")]
		[Tooltip("Количество яиц за одну покупку.")]
		private int amount;

		[Header("UI")]
		[SerializeField]
		[InspectorName("Purchase Button")]
		[Tooltip("Кнопка, запускающая покупку.")]
		private Button buyButton;

		private Tween punchTween;

		private EggInventory subscribedInventory;

		private bool purchaseInProgress;

		private bool deferredDeliveryInProgress;

		private string FulfillmentKey => null;

		private int RewardAmount => 0;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void Buy()
		{
		}

		private bool TryGrant()
		{
			return false;
		}

		private void GrantOrDefer(int count)
		{
		}

		private void AddDeferredRewards(int count)
		{
		}

		private void DeliverDeferredRewards()
		{
		}

		private void SubscribeToInventory()
		{
		}

		private void OnInventoryChanged()
		{
		}

		private void RefreshButtonState()
		{
		}

		private bool ValidateConfiguration(bool logErrors)
		{
			return false;
		}

		private string GetDeferredRewardKey()
		{
			return null;
		}

		private void PlayPurchaseAnimation()
		{
		}

		private void OnValidate()
		{
		}
	}
}
