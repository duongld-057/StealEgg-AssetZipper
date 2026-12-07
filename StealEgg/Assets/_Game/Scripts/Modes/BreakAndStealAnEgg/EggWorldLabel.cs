using TMPro;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class EggWorldLabel : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text nameText;

		[SerializeField]
		private TMP_Text timerText;

		private PlacedEgg placedEgg;
		private Camera worldCamera;
		private long lastRemainingSeconds = -1;

		public void Setup(TMP_Text eggNameText, TMP_Text eggTimerText)
		{
			nameText = eggNameText;
			timerText = eggTimerText;
		}

		public void Bind(PlacedEgg egg)
		{
			placedEgg = egg;
			lastRemainingSeconds = -1;
			RefreshText();
		}

		private void LateUpdate()
		{
			if (worldCamera == null) worldCamera = Camera.main;
			if (worldCamera != null)
				transform.rotation = Quaternion.LookRotation(worldCamera.transform.forward, worldCamera.transform.up);

			if (placedEgg != null)
			{
				long rem = placedEgg.RemainingSeconds;
				if (rem != lastRemainingSeconds)
				{
					lastRemainingSeconds = rem;
					RefreshText();
				}
			}
		}

		private bool RefreshVisibility() => true;

		private void RefreshText()
		{
			if (placedEgg == null) return;
			if (nameText != null && placedEgg.Egg != null)
				nameText.text = placedEgg.Egg.DisplayName;
			if (timerText != null)
			{
				long rem = placedEgg.RemainingSeconds;
				timerText.text = rem <= 0 ? "READY!" : $"{rem / 60:00}:{rem % 60:00}";
			}
		}
	}
}
