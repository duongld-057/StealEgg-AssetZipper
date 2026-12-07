using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public sealed class AdminAbuseEventController : MonoBehaviour
{
	[Tooltip("Полностью отключает Admin Abuse: ивент не запускается, дорожка и таймеры скрыты")]
	[SerializeField]
	private bool disableAdminAbuse;

	[SerializeField]
	private TreadmillStation eventTreadmill;

	[SerializeField]
	private TMP_Text boostGrowText;

	[SerializeField]
	private TMP_Text speedBoostText;

	[Header("Event Extension")]
	[SerializeField]
	private Transform extensionPanel;

	[SerializeField]
	private Button closeExtensionButton;

	[SerializeField]
	private Button extendRewardedButton;

	private Tween panelTween;

	private DateTime nextOccurrenceUtc;

	private int displayedSeconds;

	private int lastEnteredFrame;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	private void OnApplicationFocus(bool hasFocus)
	{
	}

	private void OnApplicationPause(bool paused)
	{
	}

	private void OnGameEntered()
	{
	}

	private void Refresh()
	{
	}

	private void OpenExtensionPanel()
	{
	}

	private void CloseExtensionPanel()
	{
	}

	private void ExtendWithRewarded()
	{
	}
}
