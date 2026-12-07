using UnityEngine;

namespace ThrowFoodForAnimals
{
	[RequireComponent(typeof(Canvas))]
	[DefaultExecutionOrder(-10)]
	public sealed class BannerSafeArea : MonoBehaviour
	{
		[SerializeField]
		private RectTransform[] resizeFromTop;

		[SerializeField]
		private RectTransform[] keepBelowTop;

		public static float TopInset(Canvas canvas)
		{
			return 0f;
		}
	}
}
