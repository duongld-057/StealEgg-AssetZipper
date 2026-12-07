using System;

namespace BreakAndStealAnEgg
{
	public static class MirraAds
	{
		public static bool IsEnabled => false;

		public static bool IsInterstitialReady => false;

		public static void InvokeRewarded(Action onSuccess)
		{
		}

		public static void InvokeInterstitial(Action onAnyClose)
		{
		}
	}
}
