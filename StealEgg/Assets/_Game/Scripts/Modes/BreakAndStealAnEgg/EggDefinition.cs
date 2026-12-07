using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace BreakAndStealAnEgg
{
	[CreateAssetMenu(fileName = "EggDefinition", menuName = "Egg Game/Egg Definition")]
	public sealed class EggDefinition : ScriptableObject
	{
		[Serializable]
		public sealed class PetDrop
		{
			[SerializeField]
			private PetDefinition pet;

			[Min(0f)]
			[SerializeField]
			private float weight = 1f;

			public PetDefinition Pet => pet;

			public float Weight => weight;
		}

		[SerializeField]
		private string id;

		[FormerlySerializedAs("displayName")]
		[SerializeField]
		private string displayNameEn;

		[SerializeField]
		private string displayNameRu;

		[SerializeField]
		private PetArea area;

		[SerializeField]
		private EggTier tier;

		[Min(1f)]
		[SerializeField]
		private float hatchDurationSeconds = 10f;

		[Min(0f)]
		[SerializeField]
		private int rarePityAfter;

		[Min(0f)]
		[SerializeField]
		private int legendaryPityAfter;

		[Min(0f)]
		[SerializeField]
		private int mythicPityAfter;

		[SerializeField]
		private Sprite icon;

		[SerializeField]
		private GameObject worldPrefab;

		[SerializeField]
		private List<PetDrop> petDrops;

		public string Id => string.IsNullOrEmpty(id) ? name : id;

		public string DisplayName
		{
			get
			{
				if (Application.systemLanguage == SystemLanguage.Russian && !string.IsNullOrEmpty(displayNameRu))
					return displayNameRu;
				return !string.IsNullOrEmpty(displayNameEn) ? displayNameEn : name;
			}
		}

		public string DisplayNameEn => !string.IsNullOrEmpty(displayNameEn) ? displayNameEn : name;

		public string DisplayNameRu => !string.IsNullOrEmpty(displayNameRu) ? displayNameRu : DisplayNameEn;

		public PetArea Area => area;

		public EggTier Tier => tier;

		public float HatchDurationSeconds => Mathf.Max(1f, hatchDurationSeconds);

		public int RarePityAfter => rarePityAfter;

		public int LegendaryPityAfter => legendaryPityAfter;

		public int MythicPityAfter => mythicPityAfter;

		public Sprite Icon => icon;

		public GameObject WorldPrefab => worldPrefab;

		public IReadOnlyList<PetDrop> PetDrops => petDrops;

		public PetDefinition RollPet() => RollPet(area);

		public PetDefinition RollPet(PetArea sourceArea)
		{
			if (petDrops != null && petDrops.Count > 0)
			{
				float total = 0f;
				for (int i = 0; i < petDrops.Count; i++)
				{
					if (petDrops[i] != null && petDrops[i].Pet != null)
						total += Mathf.Max(0f, petDrops[i].Weight);
				}
				if (total > 0f)
				{
					float roll = UnityEngine.Random.Range(0f, total);
					float acc = 0f;
					for (int i = 0; i < petDrops.Count; i++)
					{
						if (petDrops[i] == null || petDrops[i].Pet == null) continue;
						acc += Mathf.Max(0f, petDrops[i].Weight);
						if (roll <= acc) return petDrops[i].Pet;
					}
				}
				for (int i = 0; i < petDrops.Count; i++)
				{
					if (petDrops[i] != null && petDrops[i].Pet != null)
						return petDrops[i].Pet;
				}
			}

			PetCatalog catalog = Resources.Load<PetCatalog>("BreakAndStealAnEgg/PetCatalog") ?? Resources.Load<PetCatalog>("PetCatalog");
			if (catalog != null && catalog.Pets != null && catalog.Pets.Count > 0)
			{
				var matching = new List<PetDefinition>();
				for (int i = 0; i < catalog.Pets.Count; i++)
				{
					if (catalog.Pets[i] != null && catalog.Pets[i].Area == sourceArea)
						matching.Add(catalog.Pets[i]);
				}
				if (matching.Count > 0)
					return matching[UnityEngine.Random.Range(0, matching.Count)];
				return catalog.Pets[UnityEngine.Random.Range(0, catalog.Pets.Count)];
			}
			return null;
		}
	}
}
