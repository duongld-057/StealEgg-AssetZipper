using System.Collections.Generic;

namespace ThrowFoodForAnimals
{
	public static class GameAnalytics
	{
		private const string SaveKeyPickupCount = "analytics_pickup_count";

		private const string SaveKeyFirstSpeedShop = "analytics_first_speed_shop";

		private static int _pickupCount;

		private static bool _firstSpeedShopSent;

		private const string SaveKeyFirstFusePanel = "analytics_first_fuse_panel";

		private static bool _firstFusePanelSent;

		private const string SaveKeyGuardPassedPrefix = "analytics_guard_passed_";

		private static readonly HashSet<PetArea> _passedGuards;

		private static bool _passedGuardsLoaded;

		public static int PickupCount
		{
			get
			{
				return 0;
			}
			private set
			{
			}
		}

		public static bool FirstSpeedShopSent
		{
			get
			{
				return false;
			}
			private set
			{
			}
		}

		public static bool FirstFusePanelSent
		{
			get
			{
				return false;
			}
			private set
			{
			}
		}

		private static PetArea[] GuardAreas => null;

		public static void ReportBrainrotPickup(string brainrotName)
		{
		}

		public static void ReportFirstSpeedShopOpen()
		{
		}

		public static void ReportSpeedUpgrade(double speedValue)
		{
		}

		public static void ReportBaseUpgrade(int upgradeLevel)
		{
		}

		public static void ReportFirstFusePanelOpen()
		{
		}

		public static void ReportStartFuse()
		{
		}

		public static void ReportFinishFuse(string rarityName)
		{
		}

		public static void ReportTrailPurchase(int trailNumber)
		{
		}

		public static bool IsGuardPassed(PetArea guardArea)
		{
			return false;
		}

		public static void ReportGuardPassed(PetArea guardArea)
		{
		}

		private static void LoadPassedGuards()
		{
		}

		private static string GetGuardPassedSaveKey(PetArea guardArea)
		{
			return null;
		}

		public static void ReportAnimalCaught(PetArea zone, PetRarity rarity, PetMutation mutation)
		{
		}

		public static void ReportTreadmillUpgrade(int upgradeLevel)
		{
		}

		public static void ResetAnalyticsData()
		{
		}
	}
}
