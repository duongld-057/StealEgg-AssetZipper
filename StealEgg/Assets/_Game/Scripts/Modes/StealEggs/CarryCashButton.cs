using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CarryCashButton : MonoBehaviour
{
	[Header("UI References")]
	[SerializeField]
	private Button _buyButton;

	[SerializeField]
	private TMP_Text _priceText;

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

	private void PlayPurchaseAnimation()
	{
	}
}
