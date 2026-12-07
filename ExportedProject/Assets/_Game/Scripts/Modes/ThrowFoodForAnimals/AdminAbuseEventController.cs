using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	[DefaultExecutionOrder(-100)]
	public sealed class AdminAbuseEventController : MonoBehaviour
	{
		[Tooltip("Полностью отключает Admin Abuse: ивент не запускается, таймеры скрыты")]
		[SerializeField]
		private bool disableAdminAbuse;

		[Tooltip("Необязательный объект, который виден только во время ивента.")]
		[SerializeField]
		private GameObject eventObject;

		[Header("Boost Timers")]
		[SerializeField]
		[FormerlySerializedAs("boostGrowText")]
		[Tooltip("Таймер буста силы (x4)")]
		private TMP_Text boostPowerText;

		[Tooltip("Таймер буста удачи на редкого пета (x2)")]
		[SerializeField]
		private TMP_Text boostLuckyText;

		[Tooltip("Таймер буста дохода питомцев (x2)")]
		[SerializeField]
		private TMP_Text boostMoneyText;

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

		private static void RefreshTimer(TMP_Text text, bool active, string timer)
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
