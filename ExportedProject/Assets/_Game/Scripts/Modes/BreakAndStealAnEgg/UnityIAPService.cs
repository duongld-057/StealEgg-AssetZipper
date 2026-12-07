using System;
using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public static class UnityIAPService
	{
		public const string ProductIdPrefix = "steal_an_egg_";

		public const string NoAdsProductId = "steal_an_egg_no_ads";

		private const string KeyPrefix = "bsae_";

		private static readonly string[,] Catalog;

		private static readonly Dictionary<string, string> map;

		private static readonly Dictionary<Func<bool>, Func<bool>> wrappers;

		public static bool IsReady => false;

		public static event Action ProductsUpdated
		{
			add
			{
			}
			remove
			{
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
		}

		private static void BuildMap()
		{
		}

		public static string GetCanonicalProductId(string productId)
		{
			return null;
		}

		public static void RegisterFulfillment(string productId, string fulfillmentKey, Func<bool> handler)
		{
		}

		public static void UnregisterFulfillment(string productId, string fulfillmentKey, Func<bool> handler)
		{
		}

		public static bool Purchase(string productId, string fulfillmentKey, Action onError = null)
		{
			return false;
		}

		public static bool TryGetLocalizedPrice(string productId, out string localizedPrice)
		{
			localizedPrice = null;
			return false;
		}

		public static bool TryGetMultipliedPrice(string productId, int multiplier, out string price)
		{
			price = null;
			return false;
		}
	}
}
