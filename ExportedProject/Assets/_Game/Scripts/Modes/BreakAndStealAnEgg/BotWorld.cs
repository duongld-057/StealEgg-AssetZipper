using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public static class BotWorld
	{
		private const float RefreshInterval = 8f;

		private static readonly List<TrailShopTrigger> trailShops;

		private static readonly List<PickaxeShopTrigger> pickaxeShops;

		private static readonly List<PetSellZone> sellZones;

		private static readonly List<BotExitZone> exitZones;

		private static float nextRefreshTime;

		private static bool hasScanned;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
		}

		public static EggPickup FindBreakTarget(BotBrain bot, IReadOnlyList<PetArea> allowedAreas, float maxGuardSpeedRatio, float guardTierTolerance, float maxBreakSeconds)
		{
			return null;
		}

		private static bool IsEligible(EggPickup pickup, BotBrain bot, IReadOnlyList<PetArea> allowedAreas, float maxGuardSpeedRatio, float maxBreakSeconds)
		{
			return false;
		}

		public static TrailShopTrigger FindTrailShop()
		{
			return null;
		}

		public static PickaxeShopTrigger FindPickaxeShop()
		{
			return null;
		}

		public static PetSellZone FindSellZone()
		{
			return null;
		}

		public static BotExitZone FindExitZone(Vector3 from)
		{
			return null;
		}

		private static bool IsAreaAllowed(IReadOnlyList<PetArea> allowedAreas, PetArea area)
		{
			return false;
		}

		private static void Refresh()
		{
		}
	}
}
