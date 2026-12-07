using System;

namespace ThrowFoodForAnimals
{
	public static class GameAds
	{
		public static bool IsInterstitialReady => false;

		public static bool IsRewardedReady => false;

		public static void ShowInterstitial(Action onAnyClose = null)
		{
		}

		public static void ShowRewarded(Action onSuccess, Action onNotReady = null, Action onAnyClose = null)
		{
		}
	}
}
