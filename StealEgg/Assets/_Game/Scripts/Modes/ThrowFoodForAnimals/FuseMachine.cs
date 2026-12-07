using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class FuseMachine : MonoBehaviour
	{
		private const string SaveKeyPrefix = "FuseMachine_";

		private const int SlotCount = 4;

		[Header("Configuration")]
		[SerializeField]
		private string _machineId;

		[SerializeField]
		private Transform _resultSpawnPoint;

		[SerializeField]
		private Transform _machineModel;

		[SerializeField]
		private GameObject _uiRoot;

		[SerializeField]
		[Header("Visuals")]
		private List<TMP_Text> _worldTimerTexts;

		[SerializeField]
		private float _jumpPower;

		[SerializeField]
		private float _jumpDuration;

		private BrainrotData[] _slots;

		private bool _isFusing;

		private DateTime _fuseEndTime;

		private BrainrotData _pendingResult;

		[CompilerGenerated]
		private Action m_OnStateChanged;

		[SerializeField]
		private BrainrotDatabase _database;

		public BrainrotData[] Slots => null;

		public bool IsFusing => false;

		public bool IsFull => false;

		public bool IsEmpty => false;

		public event Action OnStateChanged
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

		private void Start()
		{
		}

		private void Update()
		{
		}

		public bool TryAddIngredient(BrainrotData data)
		{
			return false;
		}

		public BrainrotData RemoveIngredient(int index)
		{
			return null;
		}

		public int GetFilledCount()
		{
			return 0;
		}

		public BrainrotData GetSlot(int index)
		{
			return null;
		}

		public BrainrotData[] GetSlots()
		{
			return null;
		}

		public void StartFusion()
		{
		}

		private TimeSpan GetFusionDuration(BrainrotRarity rarity)
		{
			return default;
		}

		public TimeSpan GetRemainingTime()
		{
			return default;
		}

		public TimeSpan GetEstimatedDuration()
		{
			return default;
		}

		public void ReduceFusionTime(TimeSpan reduction)
		{
		}

		private void CheckFusionComplete()
		{
		}

		private void FinishFusion()
		{
		}

		private void SpawnResult()
		{
		}

		private void UpdateVisuals()
		{
		}

		private void UpdateTimerVisuals()
		{
		}

		private void SaveState()
		{
		}

		private void LoadState()
		{
		}
	}
}
