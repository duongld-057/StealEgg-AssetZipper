using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace BreakAndStealAnEgg
{
	public class BrainrotSpawnZone : MonoBehaviour
	{
		[SerializeField]
		[Header("Zone Settings")]
		[Tooltip("Смещение зоны относительно позиции объекта")]
		protected Vector3 zoneOffset;

		[Tooltip("Размеры зоны спавна")]
		[SerializeField]
		protected Vector3 zoneSize;

		[Tooltip("Y позиция для спавна брайнротов")]
		[SerializeField]
		protected float spawnY;

		[Header("Spawn Settings")]
		[Tooltip("База данных брайнротов")]
		[SerializeField]
		protected BrainrotDatabase database;

		[SerializeField]
		[Tooltip("Редкость брайнротов в этой зоне")]
		protected BrainrotRarity rarity;

		[SerializeField]
		[Tooltip("Максимальное количество брайнротов в зоне")]
		protected int maxBrainrots;

		[Tooltip("Список брайнротов, которых НЕ нужно спавнить в этой зоне")]
		[SerializeField]
		protected List<BrainrotData> excludedBrainrots;

		[Header("Spawn Timing")]
		[Tooltip("Минимальный интервал между спавнами (сек)")]
		[SerializeField]
		protected float spawnIntervalMin;

		[SerializeField]
		[Tooltip("Максимальный интервал между спавнами (сек)")]
		protected float spawnIntervalMax;

		[SerializeField]
		[Tooltip("Время жизни брайнрота (сек)")]
		[Header("Brainrot Lifetime")]
		protected float brainrotLifetime;

		[Header("Online Illusion")]
		[Tooltip("Минимальный процент заполнения при старте (0-1)")]
		[SerializeField]
		[Range(0f, 1f)]
		protected float initialFillMin;

		[Tooltip("Максимальный процент заполнения при старте (0-1)")]
		[SerializeField]
		[Range(0f, 1f)]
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
