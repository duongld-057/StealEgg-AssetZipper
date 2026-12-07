namespace BreakAndStealAnEgg
{
	public static class EggPitySystem
	{
		private const string KeyPrefix = "egg_pity_";

		public static PetDefinition Roll(EggDefinition egg, PetArea area)
		{
			return null;
		}

		public static PetDefinition Roll(EggDefinition egg, PetArea area, float luck)
		{
			return null;
		}

		private static PetRarity GetForcedMinimum(EggDefinition egg, int rareMisses, int legendaryMisses, int mythicMisses)
		{
			return PetRarity.Common;
		}

		private static PetRarity GetHighestAvailableRarity(EggDefinition egg)
		{
			return PetRarity.Common;
		}

		private static bool IsEligible(EggDefinition.PetDrop drop, PetRarity forcedMinimum)
		{
			return false;
		}

		private static float GetAdjustedWeight(EggDefinition.PetDrop drop, float rareBoost, float legendaryBoost, float mythicBoost, float luck)
		{
			return 0f;
		}

		private static float GetSoftPityProgress(int misses, int hardPity)
		{
			return 0f;
		}

		private static int GetMisses(PetArea area, string rarity)
		{
			return 0;
		}

		private static void SetMisses(PetArea area, string rarity, int value)
		{
		}

		private static string GetKey(PetArea area, string rarity)
		{
			return null;
		}
	}
}
