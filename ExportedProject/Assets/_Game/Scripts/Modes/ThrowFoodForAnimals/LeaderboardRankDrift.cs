using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public static class LeaderboardRankDrift
	{
		private const string SaveKey = "leaderboard_rank_drift";

		private const float MaxDrift = 1.35f;

		private const float MinDropPerExit = 1.03f;

		private const float MaxDropPerExit = 1.09f;

		private const float RecoverySecondsPerStep = 17f;

		private static bool loaded;

		private static bool dirty;

		private static float drift;

		private static float recoveryAccumulator;

		[CompilerGenerated]
		private static Action m_Changed;

		public static float Current => 0f;

		public static event Action Changed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static long Apply(long rank)
		{
			return 0L;
		}

		public static void ApplyExitDrop()
		{
		}

		public static void Tick(float deltaSeconds)
		{
		}

		public static void Flush()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStaticState()
		{
		}

		internal static void EnsureWatcher()
		{
		}

		private static void EnsureLoaded()
		{
		}

		private static void SaveDrift()
		{
		}
	}
}
