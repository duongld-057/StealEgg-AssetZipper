using System;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	[DisallowMultipleComponent]
	public sealed class LeaderboardRankDriftWatcher : MonoBehaviour
	{
		private const double MinBackgroundSeconds = 90.0;

		private static LeaderboardRankDriftWatcher instance;

		private DateTime? backgroundStartUtc;

		public static void EnsureInstance()
		{
		}

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void OnApplicationPause(bool paused)
		{
		}

		private void OnApplicationQuit()
		{
		}
	}
}
