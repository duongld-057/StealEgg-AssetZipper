using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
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

		[SerializeField]
		[Header("Event Extension")]
		private Transform extensionPanel;

		[SerializeField]
		private Button closeExtensionButton;

		[SerializeField]
		private Button extendRewardedButton;

		private Tween panelTween;

		private DateTime nextOccurrenceUtc;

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
}
