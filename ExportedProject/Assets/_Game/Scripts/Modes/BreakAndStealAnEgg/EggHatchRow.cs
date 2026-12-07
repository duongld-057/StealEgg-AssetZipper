using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public sealed class EggHatchRow : MonoBehaviour
	{
		[SerializeField]
		private Button openButton;

		[SerializeField]
		private Button skipTime;

		[SerializeField]
		private TMP_Text skipTimeText;

		[SerializeField]
		private Image eggIcon;

		[SerializeField]
		private TMP_Text timerText;

		[SerializeField]
		private GameObject tutorialFinger;

		private PlacedEgg placedEgg;
		private long lastRemainingSeconds = -1;

		public PlacedEgg PlacedEgg => placedEgg;

		public event Action<EggHatchRow> Opened;

		private void Awake()
		{
			RegisterButton();
		}

		public void SetTutorialFingerVisible(bool visible)
		{
			if (tutorialFinger != null) tutorialFinger.SetActive(visible);
		}

		private void OnDestroy() { }

		private void Update()
		{
			if (placedEgg == null) return;
			long rem = placedEgg.RemainingSeconds;
			if (rem != lastRemainingSeconds)
			{
				lastRemainingSeconds = rem;
				RefreshState(rem);
			}
		}

		public void Setup(Button button, Image icon, TMP_Text timer)
		{
			openButton = button;
			eggIcon = icon;
			timerText = timer;
			RegisterButton();
		}

		public void Setup(Button button, Button skipButton, TMP_Text skipText, Image icon, TMP_Text timer)
		{
			openButton = button;
			skipTime = skipButton;
			skipTimeText = skipText;
			eggIcon = icon;
			timerText = timer;
			RegisterButton();
		}

		public void Bind(PlacedEgg egg)
		{
			placedEgg = egg;
			lastRemainingSeconds = -1;
			if (eggIcon != null && egg != null && egg.Egg != null)
			{
				eggIcon.sprite = egg.Egg.Icon;
				eggIcon.enabled = egg.Egg.Icon != null;
			}
			if (egg != null) RefreshState(egg.RemainingSeconds);
		}

		public void Unbind()
		{
			placedEgg = null;
			lastRemainingSeconds = -1;
		}

		private void RefreshState(long remainingSeconds)
		{
			bool ready = remainingSeconds <= 0;
			if (timerText != null) timerText.text = ready ? "READY" : FormatTime(remainingSeconds);
			if (openButton != null) openButton.interactable = ready;
			if (skipTime != null) skipTime.gameObject.SetActive(!ready);
			if (skipTimeText != null && !ready) skipTimeText.text = GetSkipTimeText(remainingSeconds);
		}

		private void OpenEgg()
		{
			if (placedEgg != null && placedEgg.TryOpen())
				Opened?.Invoke(this);
		}

		private void SkipHatchTime()
		{
			if (placedEgg == null) return;
			placedEgg.SetHatchReadyTime(EggGameTime.CurrentUnixSeconds);
			RefreshState(0);
		}

		private void RegisterButton()
		{
			if (openButton != null)
			{
				openButton.onClick.RemoveListener(OpenEgg);
				openButton.onClick.AddListener(OpenEgg);
			}
			if (skipTime != null)
			{
				skipTime.onClick.RemoveListener(SkipHatchTime);
				skipTime.onClick.AddListener(SkipHatchTime);
			}
		}

		private bool IsTutorialHatchEgg() => false;
		private static long GetSkipSeconds(long remainingSeconds) => remainingSeconds;
		private static string GetSkipTimeText(long remainingSeconds) => "SKIP";
		private static string FormatTime(long totalSeconds) => $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
	}
}
