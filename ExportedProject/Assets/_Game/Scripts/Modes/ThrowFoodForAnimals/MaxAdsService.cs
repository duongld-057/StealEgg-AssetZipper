using System;

namespace ThrowFoodForAnimals
{
	public static class MaxAdsService
	{
		public static float TopBannerInsetScreenPixels => 0f;

		public static bool IsInterstitialReady => false;

		public static bool IsRewardedReady => false;

		public static bool AreAllAdsRemoved => false;

		public static bool IsInterstitialRemoved => false;

		public static bool ShowInterstitial(Action onClosed = null)
		{
			return false;
		}

		public static bool ShowRewarded(Action onRewarded, Action onClosed = null, Action onUnavailable = null)
		{
			return false;
		}

		public static void DisableInterstitialForever()
		{
		}

		public static void RemoveAllAdsForever()
		{
		}
	}
}
