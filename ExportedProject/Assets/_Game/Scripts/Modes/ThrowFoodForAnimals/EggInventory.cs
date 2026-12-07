using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	[DefaultExecutionOrder(-100)]
	public sealed class EggInventory : MonoBehaviour
	{
		[Serializable]
		public sealed class Entry
		{
			public string petUid;
			public bool petEgg;

			public bool IsEmpty => string.IsNullOrEmpty(petUid) && !petEgg;
			public bool IsPet => !string.IsNullOrEmpty(petUid);
			public bool IsEgg => petEgg;
			public PetCollection.PetRecord Pet => IsPet && PetCollection.Instance != null ? PetCollection.Instance.Find(petUid) : null;
			public Sprite Icon
			{
				get
				{
					PetCollection.PetRecord p = Pet;
					return p != null && p.Definition != null ? p.Definition.Icon : null;
				}
			}

			public void SetPet(string uid) { petUid = uid; petEgg = false; }
			public void SetEgg() { petUid = null; petEgg = true; }
			public void CopyFrom(Entry source)
			{
				if (source == null) { Clear(); return; }
				petUid = source.petUid;
				petEgg = source.petEgg;
			}
			public void Clear() { petUid = null; petEgg = false; }
		}

		private const string QuickKey = "tfa_egg_inventory_quick_";
		private const string BackpackKey = "tfa_egg_inventory_backpack_";
		private const string SelectedKey = "tfa_egg_inventory_selected";

		[SerializeField] [Min(1f)] private int quickSlotCount = 5;
		[SerializeField] [Min(0f)] private int backpackSlotCount = 40;

		private Entry[] quickEntries;
		private Entry[] backpackEntries;
		private int selectedIndex = -1;

		public static EggInventory Instance { get; private set; }
		public int QuickSlotCount => quickEntries != null ? quickEntries.Length : Mathf.Max(1, quickSlotCount);
		public int BackpackSlotCount => backpackEntries != null ? backpackEntries.Length : Mathf.Max(0, backpackSlotCount);
		public int SelectedIndex => selectedIndex;
		public IReadOnlyList<Entry> QuickEntries => quickEntries;
		public IReadOnlyList<Entry> BackpackEntries => backpackEntries;
		public Entry SelectedEntry => (quickEntries != null && selectedIndex >= 0 && selectedIndex < quickEntries.Length) ? quickEntries[selectedIndex] : null;
		public int BackpackItemCount { get { int c = 0; if (backpackEntries != null) for (int i = 0; i < backpackEntries.Length; i++) if (!backpackEntries[i].IsEmpty) c++; return c; } }
		public int FreeSlotCount { get { int c = 0; if (quickEntries != null) for (int i = 0; i < quickEntries.Length; i++) if (quickEntries[i].IsEmpty) c++; if (backpackEntries != null) for (int i = 0; i < backpackEntries.Length; i++) if (backpackEntries[i].IsEmpty) c++; return c; } }

		public event Action InventoryChanged;
		public event Action<int> SelectionChanged;

		private void Awake()
		{
			Instance = this;
			quickEntries = CreateEntries(Mathf.Max(1, quickSlotCount));
			backpackEntries = CreateEntries(Mathf.Max(0, backpackSlotCount));
		}

		private void Start()
		{
			InventoryChanged?.Invoke();
			SelectionChanged?.Invoke(selectedIndex);
		}

		private void OnDestroy() { if (Instance == this) Instance = null; }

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

		public int TryAddPet(string petUid)
		{
			if (string.IsNullOrEmpty(petUid)) return -1;
			if (ContainsPet(petUid)) return FindQuickPetIndex(petUid);
			for (int i = 0; i < quickEntries.Length; i++)
			{
				if (quickEntries[i].IsEmpty) { quickEntries[i].SetPet(petUid); Notify(); return i; }
			}
			for (int i = 0; i < backpackEntries.Length; i++)
			{
				if (backpackEntries[i].IsEmpty) { backpackEntries[i].SetPet(petUid); Notify(); return QuickSlotCount + i; }
			}
			return -1;
		}

		public bool TryAddEgg()
		{
			for (int i = 0; i < quickEntries.Length; i++)
				if (quickEntries[i].IsEmpty) { quickEntries[i].SetEgg(); Notify(); return true; }
			return false;
		}

		public bool TryConsumeEgg()
		{
			int idx = FindQuickEggIndex();
			if (idx < 0) return false;
			RemoveQuickAt(idx);
			return true;
		}

		public int FindQuickEggIndex()
		{
			for (int i = 0; i < quickEntries.Length; i++) if (quickEntries[i].IsEgg) return i;
			return -1;
		}

		public int FindQuickPetIndex(string petUid)
		{
			for (int i = 0; i < quickEntries.Length; i++) if (quickEntries[i].petUid == petUid) return i;
			return -1;
		}

		public bool ContainsPet(string petUid)
		{
			if (FindQuickPetIndex(petUid) >= 0) return true;
			for (int i = 0; i < backpackEntries.Length; i++) if (backpackEntries[i].petUid == petUid) return true;
			return false;
		}

		public bool RemovePet(string petUid)
		{
			int qi = FindQuickPetIndex(petUid);
			if (qi >= 0) { RemoveQuickAt(qi); return true; }
			for (int i = 0; i < backpackEntries.Length; i++)
				if (backpackEntries[i].petUid == petUid) { backpackEntries[i].Clear(); Notify(); return true; }
			return false;
		}

		public void RemoveQuickAt(int index)
		{
			if (index < 0 || index >= quickEntries.Length) return;
			quickEntries[index].Clear();
			if (selectedIndex == index) selectedIndex = -1;
			Notify();
		}

		public bool SwapSelectedOrLastWithBackpack(int backpackIndex)
		{
			if (backpackIndex < 0 || backpackIndex >= backpackEntries.Length || backpackEntries[backpackIndex].IsEmpty) return false;
			int q = selectedIndex >= 0 ? selectedIndex : quickEntries.Length - 1;
			Entry tmp = new Entry();
			tmp.CopyFrom(quickEntries[q]);
			quickEntries[q].CopyFrom(backpackEntries[backpackIndex]);
			backpackEntries[backpackIndex].CopyFrom(tmp);
			selectedIndex = q;
			Notify();
			return true;
		}

		public void SelectQuickSlot(int index)
		{
			if (index < 0 || index >= quickEntries.Length || quickEntries[index].IsEmpty) { Deselect(); return; }
			selectedIndex = selectedIndex == index ? -1 : index;
			if (PetCollection.Instance != null)
				PetCollection.Instance.Select(SelectedEntry != null && SelectedEntry.IsPet ? SelectedEntry.petUid : null);
			Notify();
		}

		public void Deselect()
		{
			selectedIndex = -1;
			if (PetCollection.Instance != null) PetCollection.Instance.Select(null);
			Notify();
		}

		public void SynchronizePets(IReadOnlyList<PetCollection.PetRecord> pets)
		{
			if (pets == null) return;
			for (int i = 0; i < pets.Count; i++)
				if (!pets[i].Equipped && !ContainsPet(pets[i].Uid)) TryAddPet(pets[i].Uid);
		}

		private void Notify()
		{
			InventoryChanged?.Invoke();
			SelectionChanged?.Invoke(selectedIndex);
		}
	}
}
