using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[DefaultExecutionOrder(-80)]
	public sealed class PetCollection : MonoBehaviour
	{
		public sealed class PetRecord
		{
			public string Uid { get; internal set; }
			public PetDefinition Definition { get; internal set; }
			public PetArea Area { get; internal set; }
			public float SizeMultiplier { get; internal set; } = 1f;
			public bool Equipped { get; internal set; }
			public Vector3 LocalPosition { get; internal set; }
			public double IncomePerSecond => Definition != null ? Definition.IncomePerSecond * EggSizeSystem.GetStatMultiplier(SizeMultiplier) : 0.0;
		}

		private const string CountKey = "bsae_pet_collection_count";
		private const string EntryPrefix = "bsae_pet_collection_";
		private const string SelectedKey = "bsae_pet_collection_selected";

		[SerializeField]
		private PetCatalog catalog;

		private readonly List<PetRecord> pets = new List<PetRecord>();
		private readonly HashSet<string> discoveredIds = new HashSet<string>();
		private string selectedUid;
		private float incomeTimer;
		private PetIndexProgress indexProgress;

		public static PetCollection Instance { get; private set; }
		public IReadOnlyList<PetRecord> Pets => pets;
		public PetRecord SelectedPet => Find(selectedUid);
		public string SelectedUid => selectedUid;
		public int DiscoveredPetCount => discoveredIds.Count;

		public double EquippedIncomePerSecond
		{
			get
			{
				double total = 0.0;
				for (int i = 0; i < pets.Count; i++)
					if (pets[i].Equipped) total += pets[i].IncomePerSecond;
				return total;
			}
		}

		public event Action Changed;
		public event Action<PetRecord> SelectionChanged;
		public event Action<PetRecord, int> PetAdded;
		public event Action IncomeTick;
		public event Action IndexChanged;

		public bool HasDiscovered(PetDefinition definition) => definition != null && discoveredIds.Contains(definition.Id);

		public static PetCollection EnsureInstance()
		{
			if (Instance != null) return Instance;
			Instance = FindFirstObjectByType<PetCollection>();
			if (Instance == null)
			{
				GameObject go = new GameObject("[PetCollection]");
				Instance = go.AddComponent<PetCollection>();
			}
			return Instance;
		}

		private void Awake()
		{
			Instance = this;
			if (catalog == null) catalog = Resources.Load<PetCatalog>("BreakAndStealAnEgg/PetCatalog") ?? Resources.Load<PetCatalog>("PetCatalog");
			Load();
		}

		private void Update()
		{
			incomeTimer += Time.deltaTime;
			if (incomeTimer >= 1f)
			{
				incomeTimer -= 1f;
				double income = EquippedIncomePerSecond;
				if (income > 0.0 && CashManager.Instance != null)
				{
					CashManager.Instance.Add(income);
					IncomeTick?.Invoke();
				}
			}
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}

		public PetRecord Add(PetDefinition definition, PetArea area, bool select = true)
		{
			return Add(definition, area, EggSizeSystem.RollRandomSize(), select);
		}

		public PetRecord Add(PetDefinition definition, PetArea area, float sizeMultiplier, bool select = true)
		{
			if (definition == null) return null;
			PetRecord rec = new PetRecord
			{
				Uid = Guid.NewGuid().ToString("N"),
				Definition = definition,
				Area = area,
				SizeMultiplier = EggSizeSystem.Clamp(sizeMultiplier),
				Equipped = false
			};
			pets.Add(rec);
			bool isNew = discoveredIds.Add(definition.Id);
			if (isNew) NotifyIndexChanged();

			if (EggInventory.Instance != null)
				EggInventory.Instance.TryAddPet(rec.Uid);

			if (select) selectedUid = rec.Uid;
			Save();
			PetAdded?.Invoke(rec, pets.Count - 1);
			Changed?.Invoke();
			if (select) SelectionChanged?.Invoke(rec);
			return rec;
		}

		private void NotifyIndexChanged() => IndexChanged?.Invoke();

		public PetRecord Find(string uid)
		{
			if (string.IsNullOrEmpty(uid)) return null;
			for (int i = 0; i < pets.Count; i++)
				if (pets[i].Uid == uid) return pets[i];
			return null;
		}

		public bool Select(string uid)
		{
			if (selectedUid == uid) return true;
			selectedUid = uid;
			PlayerPrefs.SetString(SelectedKey, selectedUid ?? "");
			SelectionChanged?.Invoke(SelectedPet);
			return true;
		}

		public bool Remove(string uid)
		{
			PetRecord rec = Find(uid);
			if (rec == null) return false;
			pets.Remove(rec);
			if (selectedUid == uid) selectedUid = null;
			if (EggInventory.Instance != null) EggInventory.Instance.RemovePet(uid);
			Save();
			Changed?.Invoke();
			SelectionChanged?.Invoke(SelectedPet);
			return true;
		}

		public bool Equip(string uid, Vector3 localPosition)
		{
			PetRecord rec = Find(uid);
			if (rec == null) return false;
			rec.Equipped = true;
			rec.LocalPosition = localPosition;
			if (selectedUid == uid) selectedUid = null;
			if (EggInventory.Instance != null) EggInventory.Instance.RemovePet(uid);
			Save();
			Changed?.Invoke();
			SelectionChanged?.Invoke(SelectedPet);
			return true;
		}

		public bool Unequip(string uid, bool select)
		{
			PetRecord rec = Find(uid);
			if (rec == null || !rec.Equipped) return false;
			rec.Equipped = false;
			if (EggInventory.Instance != null) EggInventory.Instance.TryAddPet(uid);
			if (select) selectedUid = uid;
			Save();
			Changed?.Invoke();
			if (select) SelectionChanged?.Invoke(rec);
			return true;
		}

		public void RefreshIncomeMultiplier() => Changed?.Invoke();

		public void EquipBest(int capacity, Func<int, Vector3> placementProvider)
		{
			var sorted = new List<PetRecord>(pets);
			sorted.Sort((a, b) => b.IncomePerSecond.CompareTo(a.IncomePerSecond));
			for (int i = 0; i < sorted.Count; i++)
			{
				bool shouldEquip = i < capacity;
				sorted[i].Equipped = shouldEquip;
				if (shouldEquip && placementProvider != null)
					sorted[i].LocalPosition = placementProvider(i);
			}
			if (EggInventory.Instance != null) EggInventory.Instance.SynchronizePets(pets);
			Save();
			Changed?.Invoke();
		}

		private void Save()
		{
			PlayerPrefs.SetInt(CountKey, pets.Count);
			for (int i = 0; i < pets.Count; i++)
			{
				PetRecord r = pets[i];
				if (r.Definition == null) continue;
				string line = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3:R}|{4}|{5:R}|{6:R}|{7:R}",
					r.Uid, r.Definition.Id, (int)r.Area, r.SizeMultiplier, r.Equipped ? 1 : 0,
					r.LocalPosition.x, r.LocalPosition.y, r.LocalPosition.z);
				PlayerPrefs.SetString(EntryPrefix + i, line);
			}
			PlayerPrefs.SetString(SelectedKey, selectedUid ?? "");
			PlayerPrefs.Save();
		}

		private void Load()
		{
			pets.Clear();
			int count = PlayerPrefs.GetInt(CountKey, 0);
			for (int i = 0; i < count; i++)
			{
				string raw = PlayerPrefs.GetString(EntryPrefix + i, "");
				if (string.IsNullOrEmpty(raw)) continue;
				string[] p = raw.Split('|');
				if (p.Length < 8) continue;
				PetDefinition def = PetDefinitionResolver.Resolve(p[1], catalog);
				if (def == null) continue;
				PetRecord rec = new PetRecord
				{
					Uid = p[0],
					Definition = def,
					Area = (PetArea)int.Parse(p[2], CultureInfo.InvariantCulture),
					SizeMultiplier = float.Parse(p[3], CultureInfo.InvariantCulture),
					Equipped = p[4] == "1",
					LocalPosition = new Vector3(
						float.Parse(p[5], CultureInfo.InvariantCulture),
						float.Parse(p[6], CultureInfo.InvariantCulture),
						float.Parse(p[7], CultureInfo.InvariantCulture))
				};
				pets.Add(rec);
				discoveredIds.Add(def.Id);
			}
			selectedUid = PlayerPrefs.GetString(SelectedKey, "");
		}
	}
}
