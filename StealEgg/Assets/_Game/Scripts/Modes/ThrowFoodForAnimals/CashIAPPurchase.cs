using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class CashIAPPurchase : MonoBehaviour
	{
		[SerializeField]
		private string _tag;

		[SerializeField]
		private double _cashAmount;

		[SerializeField]
		private Button _buyButton;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void Buy()
		{
		}

		private void ConsumePending()
		{
		}

		private void GiveCash()
		{
		}
	}
}
