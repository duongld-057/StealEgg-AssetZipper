using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public class CarryIAPButton : MonoBehaviour
	{
		[Header("Settings")]
		[SerializeField]
		private int _carryAmount;

		[SerializeField]
		private string _purchaseTag;

		[Header("UI References")]
		[SerializeField]
		private Button _buyButton;

		[SerializeField]
		private TMP_Text _currentCarryText;

		[SerializeField]
		private TMP_Text _newCarryText;

		[SerializeField]
		[Header("Animation")]
		private float _punchScale;

		[SerializeField]
		private float _punchDuration;

		private Tween _scaleTween;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnCarryChanged(int newCarry)
		{
		}

		public void UpdateUI()
		{
		}

		private void OnBuyClicked()
		{
		}

		private void OnPurchaseSuccess()
		{
		}

		private void ConsumePendingPurchase()
		{
		}

		private void PlayPurchaseAnimation()
		{
		}
	}
}
