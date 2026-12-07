using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public sealed class ThrowFlightHud : MonoBehaviour
	{
		[SerializeField]
		private RectTransform root;

		[SerializeField]
		private TextMeshProUGUI luckValue;

		[SerializeField]
		private TextMeshProUGUI luckCaption;

		[SerializeField]
		private Image luckBackground;

		[SerializeField]
		private Image zoneStrip;

		[SerializeField]
		private CanvasGroup zoneGroup;

		[SerializeField]
		private TextMeshProUGUI zoneLabel;

		[SerializeField]
		private RectTransform luckyClover;

		private float shownLuck;

		private FoodZone currentZone;

		public static ThrowFlightHud Create()
		{
			return null;
		}

		public void Show()
		{
		}

		public void Show(bool lucky)
		{
		}

		public void Hide()
		{
		}

		public void ShowRevealCounter(float duration)
		{
		}

		public void SetLuck(float luck)
		{
		}

		public void SetZone(FoodZone zone)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
