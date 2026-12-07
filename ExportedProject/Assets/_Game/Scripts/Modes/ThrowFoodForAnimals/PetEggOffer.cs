using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	[CreateAssetMenu(fileName = "PetEggOffer", menuName = "Throw Game/Pet Egg Offer")]
	public sealed class PetEggOffer : ScriptableObject
	{
		[Serializable]
		public sealed class Drop
		{
			public PetDefinition pet;

			[Min(1f)]
			[Tooltip("Доход питомца в процентах от лучшего животного игрока (300 = в 3 раза больше).")]
			public int percentOfBest;

			[Min(0f)]
			[Tooltip("Вес выпадения относительно остальных.")]
			public float weight;
		}

		[Serializable]
		public sealed class Pity
		{
			[Tooltip("Гарантируется питомец этой редкости или выше.")]
			public PetRarity rarity;

			[Tooltip("Номер яйца подряд без такой редкости, на котором она выпадет гарантированно.")]
			[Min(2f)]
			public int guaranteedAt;

			[Tooltip("Во сколько раз (сверх обычного) растёт шанс к порогу. Рост начинается с 60% порога.")]
			[Min(0f)]
			public float softBoost;
		}

		public const double MinimumBaseline = 10.0;

		private const string PityKey = "pet_egg_pity_";

		private static PetEggOffer instance;

		[SerializeField]
		private string nameEn;

		[SerializeField]
		private string nameRu;

		[SerializeField]
		private GameObject eggPrefab;

		[SerializeField]
		private Sprite icon;

		[Tooltip("Наибольший габарит яйца на земле, м.")]
		[SerializeField]
		[Min(0.2f)]
		private float worldSize;

		[SerializeField]
		[Header("MirraSDK Purchase Tags")]
		private string buyOneTag;

		[SerializeField]
		private string buyThreeTag;

		[SerializeField]
		private string buyTenTag;

		[Header("Drops")]
		[Tooltip("Что может выпасть. Порядок = порядок ячеек в карточке магазина (до 6).")]
		[SerializeField]
		private List<Drop> drops;

		[Header("Pity")]
		[SerializeField]
		private List<Pity> pity;

		public static PetEggOffer Instance => null;

		public string DisplayName => null;

		public string NameEn => null;

		public string NameRu => null;

		public GameObject EggPrefab => null;

		public Sprite Icon => null;

		public float WorldSize => 0f;

		public string BuyOneTag => null;

		public string BuyThreeTag => null;

		public string BuyTenTag => null;

		public IReadOnlyList<Drop> Drops => null;

		public int MaxPercent => 0;

		public Drop Roll()
		{
			return null;
		}

		private static bool IsValid(Drop drop)
		{
			return false;
		}

		private static float SoftProgress(int misses, int guaranteedAt)
		{
			return 0f;
		}

		public static double IncomeFor(Drop drop)
		{
			return 0.0;
		}
	}
}
