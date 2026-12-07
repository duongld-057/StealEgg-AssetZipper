using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class LuckyBlockManager : MonoBehaviour
	{
		private const string SaveKey = "LuckyBlockCount";

		private const string SaveKeyPendingCount = "LuckyBlockPendingCount";

		private const string SaveKeyPendingPrefix = "LuckyBlockPending_";

		private const string SaveKeyFirstTimeOpened = "LuckyBlockFirstTimeOpened";

		private const string SaveKeyPityPrefix = "LuckyBlockPity_";

		private const string SaveKeyPityCount = "LuckyBlockPityCount";

		private const string SaveKeyTotalOpenings = "LuckyBlockTotalOpenings";

		[SerializeField]
		private int _initialCount;

		private int _count;

		private bool _hasOpenedBefore;

		private int _totalOpenings;

		private List<PendingBrainrotData> _pendingBrainrots;

		private Dictionary<string, int> _pityCounters;

		[CompilerGenerated]
		private Action<int> m_OnCountChanged;

		public static LuckyBlockManager Instance { get; private set; }

		public int TotalOpenings => 0;

		public int Count => 0;

		public bool HasOpenedBefore => false;

		public bool IsFirstTimeOpening => false;

		public event Action<int> OnCountChanged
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

		public void IncrementTotalOpenings()
		{
		}

		private void LoadTotalOpenings()
		{
		}

		public void Add(int amount)
		{
		}

		public bool Use()
		{
			return false;
		}

		public bool HasAny()
		{
			return false;
		}

		private void Save()
		{
		}

		private void Load()
		{
		}

		public void ClearSaves()
		{
		}

		public void MarkAsOpened()
		{
		}

		private void LoadFirstTimeFlag()
		{
		}

		public string AddPendingBrainrot(string brainrotName, Vector3 position)
		{
			return null;
		}

		public void RemovePendingBrainrotById(string id)
		{
		}

		public void ClearAllPendingBrainrots()
		{
		}

		public bool HasPendingBrainrots()
		{
			return false;
		}

		public List<PendingBrainrotData> GetPendingBrainrots()
		{
			return null;
		}

		private void SavePendingBrainrots()
		{
		}

		private void LoadPendingBrainrots()
		{
		}

		public int GetPityCounter(string brainrotName)
		{
			return 0;
		}

		public void ResetPityCounter(string brainrotName)
		{
		}

		public void SetPityCounter(string brainrotName, int value)
		{
		}

		public void ClearAllPityCounters()
		{
		}

		private void SavePityCounters()
		{
		}

		private void LoadPityCounters()
		{
		}
	}
}
