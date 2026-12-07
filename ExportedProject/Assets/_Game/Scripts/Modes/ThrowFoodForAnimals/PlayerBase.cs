using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace ThrowFoodForAnimals
{
	[DefaultExecutionOrder(0)]
	public class PlayerBase : MonoBehaviour
	{
		[CompilerGenerated]
		private Action<BrainrotData, BaseSlot> m_OnBrainrotPlacedEvent;

		private const string SaveKeyPrefix = "base_slot_";

		private const string SaveKeyMoney = "_money";

		private const string SaveKeyLevel = "_level";

		[Tooltip("Начальные слоты (доступны с самого начала)")]
		[Header("Slots")]
		[SerializeField]
		private BaseSlot[] initialSlots;

		private List<BaseSlot> slots;

		[Header("Database")]
		[Tooltip("База данных брайнротов для загрузки сохранений")]
		[SerializeField]
		private BrainrotDatabase database;

		[Tooltip("Размер зоны обнаружения игрока (куб)")]
		[SerializeField]
		[Header("Detection")]
		private Vector3 detectionBoxSize;

		[Tooltip("Офсет зоны обнаружения относительно позиции базы")]
		[SerializeField]
		private Vector3 detectionBoxOffset;

		[SerializeField]
		private string playerTag;

		[SerializeField]
		[Header("Income Settings")]
		[Tooltip("Интервал начисления дохода в секундах")]
		private float incomeInterval;

		[Header("Events")]
		[SerializeField]
		private UnityEvent<BrainrotData> onBrainrotPlaced;

		private float incomeTimer;

		private Transform playerTransform;

		private PlayerBrainrotCarrier playerCarrier;

		private bool slotsInitialized;

		public double TotalIncomePerSecond => 0.0;

		public double TotalAccumulatedMoney => 0.0;

		public int OccupiedSlotsCount => 0;

		public int TotalSlotsCount => 0;

		public event Action<BrainrotData, BaseSlot> OnBrainrotPlacedEvent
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

		public List<BrainrotData> GetOccupiedBrainrots()
		{
			return null;
		}

		private void Start()
		{
		}

		private void EnsureSlotsInitialized()
		{
		}

		public void RegisterSlot(BaseSlot slot)
		{
		}

		public void ClearUpgradeSlots()
		{
		}

		private void SubscribeToSlotEvents()
		{
		}

		public void OnSlotBrainrotSold(BrainrotData data)
		{
		}

		private void Update()
		{
		}

		private void CheckPlayerEntry()
		{
		}

		public bool TryPlaceBrainrot(PlayerBrainrotCarrier carrier)
		{
			return false;
		}

		public void NotifyBrainrotPlaced(BrainrotData data, BaseSlot slot)
		{
		}

		public BaseSlot GetFreeSlot()
		{
			return null;
		}

		private void UpdateIncome()
		{
		}

		public void SetPlayer(Transform player)
		{
		}

		private string GetSlotKey(BaseSlot slot)
		{
			return null;
		}

		public void Save()
		{
		}

		public void Load()
		{
		}

		private void MigrateLegacySaves()
		{
		}

		public void ClearSaves()
		{
		}

		private void OnApplicationPause(bool pauseStatus)
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
