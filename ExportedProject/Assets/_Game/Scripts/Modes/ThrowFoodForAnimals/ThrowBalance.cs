using System.Collections.Generic;

namespace ThrowFoodForAnimals
{
	public static class ThrowBalance
	{
		public const int MaxSliderBonus = 20;

		public const float LuckyThrowMultiplier = 100f;

		public const double LuckyThrowIncomeMultiplier = 2.0 / 3.0;

		public const float LuckPerZone = 3f;

		private const float MinimumDistance = 6f;

		private static readonly float[] RarityWeights;

		private const float LuckRarityExponent = 0.25f;

		private static readonly int[][] RewardedLuckyWeights4;

		private static readonly int[][] RewardedLuckyWeights3;

		public static double SliderBonus(double power, float slider01)
		{
			return 0.0;
		}

		public static float ComputeTargetZ(double power, float originZ)
		{
			return 0f;
		}

		public static float LuckAt(float z)
		{
			return 0f;
		}

		public static PetDefinition RollPet(PetCatalog catalog, PetArea area, float luck, out PetRarity rarity)
		{
			rarity = default;
			return null;
		}

		public static PetDefinition RollPet(PetCatalog catalog, FoodZone zone, PetArea area, float luck, out PetRarity rarity)
		{
			rarity = default;
			return null;
		}

		public static PetDefinition RollLuckyPet(PetCatalog catalog, FoodZone zone, PetArea area, float luck)
		{
			return null;
		}

		internal static PetDefinition RollRewardedLuckyPet(PetCatalog catalog, FoodZone zone, PetArea area, int previousRewards)
		{
			return null;
		}

		private static PetDefinition RollFromPool(IEnumerable<PetDefinition> candidates, float luck, out PetRarity rarity)
		{
			rarity = default;
			return null;
		}

		public static float RollSize(float luck)
		{
			return 0f;
		}

		public static PetMutation RollMutation(float luck)
		{
			return PetMutation.None;
		}
	}
}
