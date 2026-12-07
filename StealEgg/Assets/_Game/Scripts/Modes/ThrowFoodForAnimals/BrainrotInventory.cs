using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	[DefaultExecutionOrder(-100)]
	public class BrainrotInventory : MonoBehaviour
	{
		[Serializable]
		public sealed class InventoryEntry
		{
			public BrainrotData data;

			public int level;

			public void Set(BrainrotData brainrotData, int upgradeLevel)
			{
			}

			public void Clear()
			{
			}
		}

		private const string QuickSaveKeyPrefix = "inv_brainrot_";

		private const string BackpackSaveKeyPrefix = "backpack_brainrot_";

		private const string LevelSuffix = "_level";

		[Min(1f)]
		[SerializeField]
		private int inventorySize;

		[SerializeField]
		[Min(0f)]
		private int backpackSize;

		[SerializeField]
		private BrainrotDatabase database;

		private InventoryEntry[] entries;

		private InventoryEntry[] backpackEntries;

		private int selectedIndex;

		[CompilerGenerated]
		private Action m_OnInventoryChanged;

		[CompilerGenerated]
		private Action<int> m_OnSelectionChanged;

		public static BrainrotInventory Instance { get; private set; }

		public int Size => 0;

		public int BackpackSize => 0;

		public int SelectedIndex => 0;

		public IReadOnlyList<InventoryEntry> Entries => null;

		public IReadOnlyList<InventoryEntry> BackpackEntries => null;

		public int BackpackItemCount => 0;

		public InventoryEntry SelectedEntry => null;

		public event Action OnInventoryChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<int> OnSelectionChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private static InventoryEntry[] CreateEntries(int count)
		{
			return null;
		}

		public bool IsEmpty(int index)
		{
			return false;
		}

		public InventoryEntry GetEntry(int index)
		{
			return null;
		}

		public bool IsBackpackEmpty(int index)
		{
			return false;
		}

		public InventoryEntry GetBackpackEntry(int index)
		{
			return null;
		}

		public bool HasFreeSlot()
		{
			return false;
		}

		public int FirstFreeIndex()
		{
			return 0;
		}

		public int FirstFreeBackpackIndex()
		{
			return 0;
		}

		public int TryAdd(BrainrotData data, int level = 1)
		{
			return 0;
		}

		public void RemoveAt(int index)
		{
		}

		public bool SwapSelectedOrLastWithBackpack(int backpackIndex)
		{
			return false;
		}

		public bool SwapQuickWithBackpack(int quickIndex, int backpackIndex)
		{
			return false;
		}

		public void SelectSlot(int index)
		{
		}

		public void Deselect()
		{
		}

		private void CompactQuickSlots()
		{
		}

		private void PullFirstBackpackItemIntoQuickSlots()
		{
		}

		private void SaveAndNotify()
		{
		}

		private void Save()
		{
		}

		private static void SaveEntries(InventoryEntry[] source, string prefix)
		{
		}

		private void Load()
		{
		}

		private void LoadEntries(InventoryEntry[] target, string prefix)
		{
		}
	}
}
