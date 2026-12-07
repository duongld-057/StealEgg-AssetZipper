using System;
using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[DefaultExecutionOrder(-100)]
	public sealed class EggInventory : MonoBehaviour
	{
		[Serializable]
		public sealed class Entry
		{
			public EggDefinition egg;
			public string petUid;
			public PetArea area;
			public float eggSizeMultiplier = 1f;

			public bool IsEmpty => egg == null && string.IsNullOrEmpty(petUid);
			public bool IsEgg => egg != null;
			public bool IsPet => !string.IsNullOrEmpty(petUid);
			public PetCollection.PetRecord Pet => IsPet && PetCollection.Instance != null ? PetCollection.Instance.Find(petUid) : null;
			public Sprite Icon
			{
				get
				{
					if (IsEgg) return egg.Icon;
					PetCollection.PetRecord p = Pet;
					return p != null && p.Definition != null ? p.Definition.Icon : null;
				}
			}

			public void Set(EggDefinition value, PetArea petArea = PetArea.Forest, float sizeMultiplier = 0.4f)
			{
				egg = value;
				petUid = null;
				area = petArea;
				eggSizeMultiplier = EggSizeSystem.Clamp(sizeMultiplier);
			}

			public void SetPet(string uid)
			{
				egg = null;
				petUid = uid;
			}

			public void CopyFrom(Entry source)
			{
				if (source == null) { Clear(); return; }
				egg = source.egg;
				petUid = source.petUid;
				area = source.area;
				eggSizeMultiplier = source.eggSizeMultiplier;
			}

			public void Clear()
			{
				egg = null;
				petUid = null;
				area = PetArea.Forest;
				eggSizeMultiplier = 1f;
			}
		}

		private const string QuickKey = "bsae_egg_inventory_quick_";
		private const string BackpackKey = "bsae_egg_inventory_backpack_";
		private const string SelectedKey = "bsae_egg_inventory_selected";

		[SerializeField]
		[Min(1f)]
		private int quickSlotCount = 5;

		[Min(0f)]
		[SerializeField]
		private int backpackSlotCount = 40;

		[SerializeField]
		private EggCatalog catalog;

		private Entry[] quickEntries;
		private Entry[] backpackEntries;
		private int selectedIndex = -1;

		public static EggInventory Instance { get; private set; }

		public int QuickSlotCount => quickEntries != null ? quickEntries.Length : Mathf.Max(1, quickSlotCount);
		public int BackpackSlotCount => backpackEntries != null ? backpackEntries.Length : Mathf.Max(0, backpackSlotCount);
		public int SelectedIndex => selectedIndex;
		public EggCatalog Catalog => catalog;
		public IReadOnlyList<Entry> QuickEntries => quickEntries;
		public IReadOnlyList<Entry> BackpackEntries => backpackEntries;
		public Entry SelectedEntry => (quickEntries != null && selectedIndex >= 0 && selectedIndex < quickEntries.Length) ? quickEntries[selectedIndex] : null;

		public int BackpackItemCount
		{
			get
			{
				if (backpackEntries == null) return 0;
				int c = 0;
				for (int i = 0; i < backpackEntries.Length; i++) if (!backpackEntries[i].IsEmpty) c++;
				return c;
			}
		}

		public int FreeSlotCount
		{
			get
			{
				int c = 0;
				if (quickEntries != null) for (int i = 0; i < quickEntries.Length; i++) if (quickEntries[i].IsEmpty) c++;
				if (backpackEntries != null) for (int i = 0; i < backpackEntries.Length; i++) if (backpackEntries[i].IsEmpty) c++;
				return c;
			}
		}

		public event Action InventoryChanged;
		public event Action<int> SelectionChanged;

		private void Awake()
		{
			Instance = this;
			quickEntries = CreateEntries(Mathf.Max(1, quickSlotCount));
			backpackEntries = CreateEntries(Mathf.Max(0, backpackSlotCount));
			Load();
		}

		private void Start()
		{
			SynchronizePetSelection();
			InventoryChanged?.Invoke();
			SelectionChanged?.Invoke(selectedIndex);
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}

		private static Entry[] CreateEntries(int count)
		{
			Entry[] arr = new Entry[count];
			for (int i = 0; i < count; i++) arr[i] = new Entry();
			return arr;
		}

		public Entry GetQuickEntry(int index) => (quickEntries != null && index >= 0 && index < quickEntries.Length) ? quickEntries[index] : null;
		public Entry GetBackpackEntry(int index) => (backpackEntries != null && index >= 0 && index < backpackEntries.Length) ? backpackEntries[index] : null;
		public bool IsQuickEmpty(int index) { Entry e = GetQuickEntry(index); return e == null || e.IsEmpty; }
		public bool IsBackpackEmpty(int index) { Entry e = GetBackpackEntry(index); return e == null || e.IsEmpty; }
		public bool HasFreeSlot() => FreeSlotCount > 0;

		public int TryAdd(EggDefinition egg, PetArea area = PetArea.Forest, float sizeMultiplier = -1f)
		{
			if (egg == null) return -1;
			float sz = sizeMultiplier > 0f ? EggSizeSystem.Clamp(sizeMultiplier) : EggSizeSystem.RollRandomSize();
			int qi = FirstFreeQuickIndex();
			if (qi >= 0)
			{
				quickEntries[qi].Set(egg, area, sz);
				if (selectedIndex < 0) selectedIndex = qi;
				SaveAndNotify();
				return qi;
			}
			int bi = FirstFreeBackpackIndex();
			if (bi >= 0)
			{
				backpackEntries[bi].Set(egg, area, sz);
				SaveAndNotify();
				return QuickSlotCount + bi;
			}
			return -1;
		}

		public int TryAddPet(string petUid)
		{
			if (string.IsNullOrEmpty(petUid)) return -1;
			if (ContainsPet(petUid)) return FindQuickPetIndex(petUid);
			int qi = FirstFreeQuickIndex();
			if (qi >= 0)
			{
				quickEntries[qi].SetPet(petUid);
				SaveAndNotify();
				return qi;
			}
			int bi = FirstFreeBackpackIndex();
			if (bi >= 0)
			{
				backpackEntries[bi].SetPet(petUid);
				SaveAndNotify();
				return QuickSlotCount + bi;
			}
			return -1;
		}

		public int FindQuickPetIndex(string petUid)
		{
			if (quickEntries == null || string.IsNullOrEmpty(petUid)) return -1;
			for (int i = 0; i < quickEntries.Length; i++)
				if (quickEntries[i].petUid == petUid) return i;
			return -1;
		}

		public bool ContainsPet(string petUid) => FindQuickPetIndex(petUid) >= 0 || FindBackpackPetIndex(petUid) >= 0;

		public bool RemovePet(string petUid)
		{
			if (string.IsNullOrEmpty(petUid)) return false;
			int qi = FindQuickPetIndex(petUid);
			if (qi >= 0)
			{
				RemoveQuickAt(qi);
				return true;
			}
			int bi = FindBackpackPetIndex(petUid);
			if (bi >= 0)
			{
				backpackEntries[bi].Clear();
				SaveAndNotify();
				return true;
			}
			return false;
		}

		public void RemoveQuickAt(int index)
		{
			if (quickEntries == null || index < 0 || index >= quickEntries.Length) return;
			quickEntries[index].Clear();
			CompactQuickSlots();
			PullBackpackIntoQuickSlot();
			if (selectedIndex >= 0 && IsQuickEmpty(selectedIndex))
				selectedIndex = FirstOccupiedQuickIndex();
			SaveAndNotify();
		}

		public bool SwapSelectedOrLastWithBackpack(int backpackIndex)
		{
			if (backpackEntries == null || backpackIndex < 0 || backpackIndex >= backpackEntries.Length) return false;
			if (backpackEntries[backpackIndex].IsEmpty) return false;
			int targetQuick = FirstFreeQuickIndex();
			if (targetQuick < 0) targetQuick = selectedIndex >= 0 ? selectedIndex : quickEntries.Length - 1;
			Entry tmp = new Entry();
			tmp.CopyFrom(quickEntries[targetQuick]);
			quickEntries[targetQuick].CopyFrom(backpackEntries[backpackIndex]);
			backpackEntries[backpackIndex].CopyFrom(tmp);
			selectedIndex = targetQuick;
			SaveAndNotify();
			return true;
		}

		public void SelectQuickSlot(int index)
		{
			if (quickEntries == null || index < 0 || index >= quickEntries.Length) return;
			if (quickEntries[index].IsEmpty)
			{
				Deselect();
				return;
			}
			if (selectedIndex == index)
			{
				Deselect();
				return;
			}
			selectedIndex = index;
			SynchronizePetSelection();
			SaveAndNotify();
		}

		public void Deselect()
		{
			if (selectedIndex == -1) return;
			selectedIndex = -1;
			SynchronizePetSelection();
			SaveAndNotify();
		}

		private int FirstFreeQuickIndex()
		{
			for (int i = 0; i < quickEntries.Length; i++) if (quickEntries[i].IsEmpty) return i;
			return -1;
		}

		private int FirstFreeBackpackIndex()
		{
			for (int i = 0; i < backpackEntries.Length; i++) if (backpackEntries[i].IsEmpty) return i;
			return -1;
		}

		private int FirstOccupiedQuickIndex()
		{
			for (int i = 0; i < quickEntries.Length; i++) if (!quickEntries[i].IsEmpty) return i;
			return -1;
		}

		private int FindBackpackPetIndex(string petUid)
		{
			if (backpackEntries == null || string.IsNullOrEmpty(petUid)) return -1;
			for (int i = 0; i < backpackEntries.Length; i++)
				if (backpackEntries[i].petUid == petUid) return i;
			return -1;
		}

		private void CompactQuickSlots()
		{
			int write = 0;
			for (int read = 0; read < quickEntries.Length; read++)
			{
				if (!quickEntries[read].IsEmpty)
				{
					if (write != read)
					{
						quickEntries[write].CopyFrom(quickEntries[read]);
						quickEntries[read].Clear();
					}
					write++;
				}
			}
		}

		private void PullBackpackIntoQuickSlot()
		{
			int freeQ = FirstFreeQuickIndex();
			int occB = FirstOccupiedBackpackIndex();
			if (freeQ >= 0 && occB >= 0)
			{
				quickEntries[freeQ].CopyFrom(backpackEntries[occB]);
				backpackEntries[occB].Clear();
			}
		}

		public void SynchronizePets(IReadOnlyList<PetCollection.PetRecord> pets)
		{
			if (pets == null) return;
			var allowed = new HashSet<string>();
			for (int i = 0; i < pets.Count; i++)
			{
				if (pets[i] != null && !pets[i].Equipped)
					allowed.Add(pets[i].Uid);
			}
			bool changed = RemoveInvalidPetEntries(quickEntries, allowed, true) | RemoveInvalidPetEntries(backpackEntries, allowed, false);
			foreach (string uid in allowed)
			{
				if (!ContainsPet(uid))
				{
					TryAddPet(uid);
					changed = true;
				}
			}
			if (changed) SaveAndNotify();
		}

		private bool RemoveInvalidPetEntries(Entry[] entries, HashSet<string> allowedPetUids, bool quickSlots)
		{
			bool changed = false;
			if (entries == null) return false;
			for (int i = 0; i < entries.Length; i++)
			{
				if (entries[i].IsPet && !allowedPetUids.Contains(entries[i].petUid))
				{
					entries[i].Clear();
					changed = true;
				}
			}
			if (changed && quickSlots) CompactQuickSlots();
			return changed;
		}

		private int FirstOccupiedBackpackIndex()
		{
			for (int i = 0; i < backpackEntries.Length; i++) if (!backpackEntries[i].IsEmpty) return i;
			return -1;
		}

		private void SynchronizePetSelection()
		{
			if (PetCollection.Instance == null) return;
			Entry sel = SelectedEntry;
			if (sel != null && sel.IsPet)
				PetCollection.Instance.Select(sel.petUid);
			else
				PetCollection.Instance.Select(null);
		}

		private void SaveAndNotify()
		{
			Save();
			InventoryChanged?.Invoke();
			SelectionChanged?.Invoke(selectedIndex);
		}

		private void Save()
		{
			for (int i = 0; i < quickEntries.Length; i++)
				PlayerPrefs.SetString(QuickKey + i, SerializeEntry(quickEntries[i]));
			for (int i = 0; i < backpackEntries.Length; i++)
				PlayerPrefs.SetString(BackpackKey + i, SerializeEntry(backpackEntries[i]));
			PlayerPrefs.SetInt(SelectedKey, selectedIndex);
			PlayerPrefs.Save();
		}

		private void Load()
		{
			for (int i = 0; i < quickEntries.Length; i++)
				DeserializeEntry(PlayerPrefs.GetString(QuickKey + i, ""), quickEntries[i]);
			for (int i = 0; i < backpackEntries.Length; i++)
				DeserializeEntry(PlayerPrefs.GetString(BackpackKey + i, ""), backpackEntries[i]);
			selectedIndex = PlayerPrefs.GetInt(SelectedKey, -1);
			if (selectedIndex < 0 || selectedIndex >= quickEntries.Length || quickEntries[selectedIndex].IsEmpty)
				selectedIndex = -1;
		}

		private static string SerializeEntry(Entry e)
		{
			if (e == null || e.IsEmpty) return "";
			if (e.IsEgg) return $"E|{e.egg.Id}|{(int)e.area}|{e.eggSizeMultiplier:R}";
			if (e.IsPet) return $"P|{e.petUid}";
			return "";
		}

		private void DeserializeEntry(string data, Entry target)
		{
			target.Clear();
			if (string.IsNullOrEmpty(data)) return;
			string[] parts = data.Split('|');
			if (parts.Length >= 2 && parts[0] == "E")
			{
				EggDefinition def = EggDefinitionResolver.Resolve(parts[1], catalog);
				if (def != null)
				{
					PetArea a = parts.Length >= 3 && int.TryParse(parts[2], out int ai) ? (PetArea)ai : def.Area;
					float sz = parts.Length >= 4 && float.TryParse(parts[3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s) ? s : 1f;
					target.Set(def, a, sz);
				}
			}
			else if (parts.Length >= 2 && parts[0] == "P")
			{
				target.SetPet(parts[1]);
			}
		}
	}
}
