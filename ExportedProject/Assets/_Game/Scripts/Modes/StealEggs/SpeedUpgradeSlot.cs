using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpeedUpgradeSlot : MonoBehaviour
{
	[SerializeField]
	[Header("Settings")]
	private int _speedAmount;

	[SerializeField]
	[Header("UI References")]
	private TMP_Text _currentSpeedText;

	[SerializeField]
	private TMP_Text _newSpeedText;

	[SerializeField]
	private TMP_Text _priceText;

	[SerializeField]
	private Button _buyButton;

	[SerializeField]
	private Image _buttonImage;

	[Header("Animation")]
	[SerializeField]
	private float _punchScale;

	[SerializeField]
	private float _punchDuration;

	[Header("Colors")]
	[SerializeField]
	private Color _affordableColor;

	[SerializeField]
	private Color _unaffordableColor;

	private Tween _scaleTween;

	public int SpeedAmount => 0;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnSpeedChanged(double newSpeed)
	{
	}

	private void OnCashChanged(double newCash)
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

	public void SetSpeedAmount(int amount)
	{
	}
}
