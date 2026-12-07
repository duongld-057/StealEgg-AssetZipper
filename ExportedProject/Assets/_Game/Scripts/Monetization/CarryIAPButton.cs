using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

	private void OnCarryChanged(int newCarry)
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
