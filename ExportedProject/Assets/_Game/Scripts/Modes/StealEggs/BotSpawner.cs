using System.Collections.Generic;
using UnityEngine;

public static class BotSpawner
{
	private const string RootName = "Bots (Runtime)";

	private static readonly List<BotBrain> spawnedBots;

	private static bool alreadySpawned;

	public static IReadOnlyList<BotBrain> SpawnedBots => null;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	internal static void AutoSpawn()
	{
	}

	private static void ForgetDestroyedBots()
	{
	}

	public static IReadOnlyList<BotBrain> SpawnAll(BotSpawnConfig config)
	{
		return null;
	}

	private static BotBrain SpawnOne(BotSpawnConfig config, BotSpawnConfig.Entry entry, Transform root)
	{
		return null;
	}

	private static Vector3 Resolve(BotSpawnConfig config, Vector3 position)
	{
		return default;
	}
}
