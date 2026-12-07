using UnityEngine;

namespace BreakAndStealAnEgg
{
	public static class GameText
	{
		public static bool IsRussian => false;

		public static string AutoSwing => null;

		public static string Pickaxe => null;

		public static string InventoryFull => null;

		public static string Pick(string english, string russian)
		{
			return null;
		}

		public static string TierName(EggTier tier)
		{
			return null;
		}

		public static string RarityName(PetRarity rarity)
		{
			return null;
		}

		public static Color TierColor(EggTier tier)
		{
			return default;
		}

		public static Color RarityColor(PetRarity rarity)
		{
			return default;
		}

		public static string Health(int current, int max)
		{
			return null;
		}

		public static string Health(long current, long max)
		{
			return null;
		}

		public static string Luck(float luck)
		{
			return null;
		}

		public static string IncomePerSecond(double income)
		{
			return null;
		}

		public static string Seconds(int seconds)
		{
			return null;
		}
	}
}
