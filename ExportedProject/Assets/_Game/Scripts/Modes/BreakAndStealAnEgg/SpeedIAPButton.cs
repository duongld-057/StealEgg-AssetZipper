using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public class SpeedIAPButton : MonoBehaviour
	{
		[SerializeField]
		[Header("Settings")]
		private int _speedAmount;

		[SerializeField]
		private string _purchaseTag;

		[SerializeField]
		[Header("UI References")]
		private Button _buyButton;

		[SerializeField]
		private TMP_Text _currentSpeedText;

		[SerializeField]
		private TMP_Text _newSpeedText;

		[Header("Animation")]
		[SerializeField]
		private float _punchScale;

		[SerializeField]
		private float _punchDuration;

		private Tween _scaleTween;

		private string FulfillmentKey => null;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnSpeedChanged(double newSpeed)
		{
		}

		public void UpdateUI()
		{
		}

		private void OnBuyClicked()
		{
		}

		private bool TryGrantPurchase()
		{
			return false;
		}

		private void PlayPurchaseAnimation()
		{
		}
	}
}
