using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public class CashIAPPurchase : MonoBehaviour
	{
		[SerializeField]
		private string _tag;

		[SerializeField]
		private double _cashAmount;

		[SerializeField]
		private Button _buyButton;

		private string FulfillmentKey => null;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void Buy()
		{
		}

		private bool TryGiveCash()
		{
			return false;
		}
	}
}
