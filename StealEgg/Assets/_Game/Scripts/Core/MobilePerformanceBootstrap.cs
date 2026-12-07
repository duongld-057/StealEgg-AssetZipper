using UnityEngine;

public static class MobilePerformanceBootstrap
{
	private const int LowEndShortSide = 720;

	private const int DefaultShortSide = 1080;

	private const int LowEndMemoryMb = 3072;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Apply()
	{
	}

	private static void LimitRenderResolution()
	{
	}

	private static bool IsLowEndDevice()
	{
		return false;
	}
}
