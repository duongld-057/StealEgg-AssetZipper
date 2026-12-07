using TMPro;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class WildPetLabel : MonoBehaviour
	{
		public const string ResourcePath = "WildPetLabel";

		[SerializeField]
		[Header("Texts")]
		private TMP_Text timerText;

		[SerializeField]
		private TMP_Text incomeText;

		[SerializeField]
		private TMP_Text nameText;

		[SerializeField]
		private TMP_Text rarityText;

		[Header("Timer")]
		[Tooltip("С какого остатка секунд таймер становится крупнее")]
		[SerializeField]
		[Min(0f)]
		private float urgentSeconds;

		[Min(1f)]
		[SerializeField]
		[Tooltip("Во сколько раз увеличивается шрифт таймера в последние секунды")]
		private float urgentFontMultiplier;

		[Header("Colors")]
		[Tooltip("Красить текст редкости в цвет редкости (GameText.RarityColor)")]
		[SerializeField]
		private bool colorRarityText;

		private WildPet wildPet;

		private WorldLabelCuller.Entry cullEntry;

		private Vector3 baseScale;

		private float timerBaseFontSize;

		private int lastSeconds;

		private bool? lastRussian;

		public static WildPetLabel Create(WildPet owner, float height)
		{
			return null;
		}

		public static WildPetLabel BuildDefault(Transform parent)
		{
			return null;
		}

		public void SetSuppressed(bool suppressed)
		{
		}

		public void PlayReveal(float delay)
		{
		}

		public void ResetScale()
		{
		}

		private void OnDestroy()
		{
		}

		private void LateUpdate()
		{
		}

		private void Refresh(bool force)
		{
		}

		private static void SetText(TMP_Text text, string value)
		{
		}
	}
}
