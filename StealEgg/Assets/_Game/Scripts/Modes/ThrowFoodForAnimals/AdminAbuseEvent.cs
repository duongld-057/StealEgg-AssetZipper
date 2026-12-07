using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public static class AdminAbuseEvent
	{
		private const string OccurrenceSaveKey = "admin_abuse_occurrence_utc_ticks";

		private const string EndSaveKey = "admin_abuse_event_end_utc_ticks";

		private const double DurationMinutes = 8.0;

		public const double PowerMultiplier = 4.0;

		public const float PetRarityLuckMultiplier = 2f;

		public const double PetIncomeMultiplier = 2.0;

		private static bool loaded;

		private static bool wasActive;

		private static long lastOccurrenceTicks;

		private static DateTime endsAtUtc;

		[CompilerGenerated]
		private static Action m_Started;

		[CompilerGenerated]
		private static Action m_Ended;

		public static bool Disabled { get; internal set; }

		public static bool IsActive => false;

		public static double RemainingSeconds => 0.0;

		public static DateTime EndsAtUtc => default;

		public static event Action Started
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

		public static event Action Ended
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

		public static double ApplyPowerMultiplier(double power)
		{
			return 0.0;
		}

		public static float ApplyPetRarityLuck(float luck)
		{
			return 0f;
		}

		public static double ApplyPetIncomeMultiplier(double income)
		{
			return 0.0;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetState()
		{
		}

		internal static void OnGameEntered(DateTime utcNow, TimeZoneInfo timeZone)
		{
		}

		internal static void Refresh(DateTime utcNow)
		{
		}

		internal static void Extend(DateTime utcNow)
		{
		}

		internal static long GetBoostedHatchRemainingSeconds(long remainingSeconds, long boostSeconds)
		{
			return 0L;
		}

		private static void EnsureLoaded()
		{
		}
	}
}
