using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpeedAdButton : MonoBehaviour
{
	[Header("Settings")]
	[SerializeField]
	private int _speedAmount;

	[SerializeField]
	private float _cooldownDuration;

	[SerializeField]
	[Header("UI References")]
	private Button _adButton;

	[SerializeField]
	private TMP_Text _timerText;

	[SerializeField]
	private Image _cooldownFillImage;

	[SerializeField]
	private GameObject _readyState;

	[SerializeField]
	private GameObject _cooldownState;

	[Header("Animation")]
	[SerializeField]
	private float _punchScale;

	[SerializeField]
	private float _punchDuration;

	private float _cooldownEndTime;

	private bool _isOnCooldown;

	private Tween _scaleTween;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnAdButtonClicked()
	{
	}

	private void StartCooldown()
	{
	}

	private void SetReadyState()
	{
	}

	private void SetCooldownState()
	{
	}

	private void UpdateCooldownDisplay(float remainingTime)
	{
	}

	private void PlayPurchaseAnimation()
	{
	}
}
