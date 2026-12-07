using UnityEngine;

namespace Tools
{
	public static class SkipSplash
	{
		private const int FallbackDelayMs = 250;

		private static int stopped;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
		private static void BeforeSplashScreen()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void BeforeSceneLoad()
		{
		}

		private static void StopOnce()
		{
		}

		private static void FallbackStop(object delay)
		{
		}
	}
}
