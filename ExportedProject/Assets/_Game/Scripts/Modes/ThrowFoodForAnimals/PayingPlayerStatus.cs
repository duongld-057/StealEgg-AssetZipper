using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public static class PayingPlayerStatus
	{
		private const string SaveKey = "iap_has_made_purchase";

		private static bool isLoaded;

		private static bool isPayingPlayer;

		[CompilerGenerated]
		private static Action m_Changed;

		public static bool IsPayingPlayer => false;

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

		public static void MarkAsPaying()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStaticState()
		{
		}

		private static void EnsureLoaded()
		{
		}
	}
}
