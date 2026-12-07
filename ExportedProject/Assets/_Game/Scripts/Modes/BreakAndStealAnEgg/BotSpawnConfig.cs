using System;
using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[CreateAssetMenu(fileName = "BotSpawnConfig", menuName = "Steal an Egg/Bots/Spawn Config")]
	public sealed class BotSpawnConfig : ScriptableObject
	{
		[Serializable]
		public sealed class Entry
		{
			[Tooltip("Ник бота.")]
			public string name;

			[Tooltip("Мировая позиция базы бота (загон + точка спавна).")]
			public Vector3 basePosition;

			public Vector3 baseEulerAngles;

			[Min(1f)]
			public double speedPointsMin;

			[Min(1f)]
			public double speedPointsMax;

			[Tooltip("Зоны, где бот бьёт яйца. Пусто — любые, которые ему по скорости и по кирке.")]
			public PetArea[] allowedAreas;
		}

		public const string ResourcePath = "Bots/BotSpawnConfig";

		[Header("Spawn")]
		[SerializeField]
		private bool spawnOnStart;

		[Tooltip("Опускать базу и бота на землю лучом вниз.")]
		[SerializeField]
		private bool snapToGround;

		[SerializeField]
		private LayerMask groundMask;

		[Header("Prefabs")]
		[SerializeField]
		private GameObject basePrefab;

		[SerializeField]
		private GameObject botPrefab;

		[Header("Bots")]
		[SerializeField]
		private List<Entry> bots;

		public bool SpawnOnStart => false;

		public bool SnapToGround => false;

		public LayerMask GroundMask => default;

		public GameObject BasePrefab => null;

		public GameObject BotPrefab => null;

		public IReadOnlyList<Entry> Bots => null;

		public void SetupFromTool(GameObject baseAsset, GameObject botAsset, List<Entry> entries, bool replaceEntries)
		{
		}
	}
}
