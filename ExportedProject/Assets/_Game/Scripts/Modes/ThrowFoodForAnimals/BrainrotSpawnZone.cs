using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ThrowFoodForAnimals
{
	public class BrainrotSpawnZone : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("Смещение зоны относительно позиции объекта")]
		[Header("Zone Settings")]
		protected Vector3 zoneOffset;

		[SerializeField]
		[Tooltip("Размеры зоны спавна")]
		protected Vector3 zoneSize;

		[SerializeField]
		[Tooltip("Y позиция для спавна брайнротов")]
		protected float spawnY;

		[Header("Spawn Settings")]
		[SerializeField]
		[Tooltip("База данных брайнротов")]
		protected BrainrotDatabase database;

		[SerializeField]
		[Tooltip("Редкость брайнротов в этой зоне")]
		protected BrainrotRarity rarity;

		[SerializeField]
		[Tooltip("Максимальное количество брайнротов в зоне")]
		protected int maxBrainrots;

		[SerializeField]
		[Tooltip("Список брайнротов, которых НЕ нужно спавнить в этой зоне")]
		protected List<BrainrotData> excludedBrainrots;

		[Header("Spawn Timing")]
		[Tooltip("Минимальный интервал между спавнами (сек)")]
		[SerializeField]
		protected float spawnIntervalMin;

		[SerializeField]
		[Tooltip("Максимальный интервал между спавнами (сек)")]
		protected float spawnIntervalMax;

		[Header("Brainrot Lifetime")]
		[SerializeField]
		[Tooltip("Время жизни брайнрота (сек)")]
		protected float brainrotLifetime;

		[Range(0f, 1f)]
		[SerializeField]
		[Tooltip("Минимальный процент заполнения при старте (0-1)")]
		[Header("Online Illusion")]
		protected float initialFillMin;

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("Максимальный процент заполнения при старте (0-1)")]
		protected float initialFillMax;

		[Tooltip("Минимальное оставшееся время для начальных брайнротов")]
		[SerializeField]
		protected float initialTimeMin;

		[Tooltip("Максимальное оставшееся время для начальных брайнротов")]
		[SerializeField]
		protected float initialTimeMax;

		[Header("Events")]
		[SerializeField]
		protected UnityEvent<BrainrotPickup> onBrainrotSpawned;

		[SerializeField]
		protected UnityEvent<BrainrotPickup> onBrainrotRemoved;

		protected List<BrainrotPickup> activePickups;

		protected float nextSpawnTime;

		protected bool isInitialized;

		protected Transform playerTransform;

		public int ActiveCount => 0;

		public int MaxCount => 0;

		public BrainrotRarity Rarity => BrainrotRarity.Common;

		protected virtual void Start()
		{
		}

		protected virtual void Update()
		{
		}

		protected virtual void InitializeZone()
		{
		}

		protected virtual BrainrotPickup SpawnBrainrot(float lifetime)
		{
			return null;
		}

		protected Vector3 GetRandomPositionInZone()
		{
			return default;
		}

		protected void SetNextSpawnTime()
		{
		}

		protected void CleanupDestroyedPickups()
		{
		}

		protected bool IsExcluded(BrainrotData data)
		{
			return false;
		}

		public void ForceSpawn()
		{
		}

		public virtual void ClearAll()
		{
		}

		protected virtual void OnDrawGizmosSelected()
		{
		}
	}
}
