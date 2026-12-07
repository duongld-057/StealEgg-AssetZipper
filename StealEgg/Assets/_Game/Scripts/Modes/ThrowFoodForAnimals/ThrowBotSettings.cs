using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	[CreateAssetMenu(fileName = "ThrowBotSettings", menuName = "Throw Game/Bot Settings")]
	public sealed class ThrowBotSettings : ScriptableObject
	{
		[Serializable]
		public sealed class BaseEntry
		{
			[Tooltip("Центр загона бота (мировые координаты, Y берётся с загона игрока).")]
			public Vector3 penCenter;

			[Tooltip("X точки на зоне броска, откуда бот кидает еду.")]
			public float throwX;
		}

		public const string ResourcePath = "Bots/ThrowBotSettings";

		[SerializeField]
		private bool spawnOnStart;

		[Header("Bases")]
		[SerializeField]
		private List<BaseEntry> bases;

		[Tooltip("Турник бота: сдвиг от центра загона наружу (от центра карты) и вперёд к дорожке.")]
		[SerializeField]
		private Vector2 barOffset;

		[Tooltip("Магазин еды бота: сдвиг от центра загона внутрь (к игроку) и вперёд к дорожке.")]
		[SerializeField]
		private Vector2 shopOffset;

		[Tooltip("Префаб магазина еды (FoodShopStand.prefab). Стойка в сцене статически батчится, её копия не рисуется.")]
		[SerializeField]
		private GameObject foodShopPrefab;

		[SerializeField]
		[Header("Names")]
		private string[] nicknames;

		[Tooltip("Имена ботов при русском языке игры — только кириллица.")]
		[SerializeField]
		private string[] nicknamesRu;

		[SerializeField]
		[Range(0.6f, 1.2f)]
		[Header("Behaviour")]
		private float moveSpeedFactor;

		[SerializeField]
		private Vector2 workoutSeconds;

		[SerializeField]
		[Tooltip("Насколько точно бот попадает по шкале силы (0..1 — доля максимального бонуса).")]
		private Vector2 sliderSkill;

		[Range(0f, 1f)]
		[SerializeField]
		[Tooltip("Шанс просто зайти к магазину, даже если на новую еду не хватает.")]
		private float browseShopChance;

		[Min(0f)]
		[SerializeField]
		[Tooltip("Множитель дохода питомцев бота — чтобы боты не отставали от игрока.")]
		private float incomeMultiplier;

		[Tooltip("Множитель опыта за подтягивание у бота.")]
		[SerializeField]
		[Min(0f)]
		private float workoutMultiplier;

		[Range(1f, 12f)]
		[SerializeField]
		private int maxPetsInPen;

		[SerializeField]
		[Tooltip("Стартовая сила бота = сила игрока × случайное из диапазона.")]
		[Header("Start progress (relative to the player)")]
		private Vector2 startPowerFactor;

		[SerializeField]
		private Vector2Int startPets;

		public bool SpawnOnStart => false;

		public IReadOnlyList<BaseEntry> Bases => null;

		public Vector2 BarOffset => default;

		public Vector2 ShopOffset => default;

		public GameObject FoodShopPrefab => null;

		public IReadOnlyList<string> Nicknames => null;

		public float MoveSpeedFactor => 0f;

		public Vector2 WorkoutSeconds => default;

		public Vector2 SliderSkill => default;

		public float BrowseShopChance => 0f;

		public float IncomeMultiplier => 0f;

		public float WorkoutMultiplier => 0f;

		public int MaxPetsInPen => 0;

		public Vector2 StartPowerFactor => default;

		public Vector2Int StartPets => default;

		public static ThrowBotSettings Load()
		{
			return null;
		}
	}
}
