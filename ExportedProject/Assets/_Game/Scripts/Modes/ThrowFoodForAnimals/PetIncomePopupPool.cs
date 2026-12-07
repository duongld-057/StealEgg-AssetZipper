using System.Collections.Generic;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	[DefaultExecutionOrder(-70)]
	public sealed class PetIncomePopupPool : MonoBehaviour
	{
		[SerializeField]
		private PetIncomePopup popupPrefab;

		[Min(1f)]
		[SerializeField]
		private int poolSize;

		[SerializeField]
		private Transform poolRoot;

		[Min(0.1f)]
		[SerializeField]
		private float maxEffectDistance;

		private readonly List<PetIncomePopup> popups;

		private int nextPopupIndex;

		private Transform playerTransform;

		private bool initialized;

		public static PetIncomePopupPool Instance { get; private set; }

		public int PoolSize => 0;

		public static PetIncomePopupPool EnsureInstance(PetIncomePopup prefab = null, float effectDistance = 15f)
		{
			return null;
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void Show(Vector3 worldPosition, double incomePerSecond)
		{
		}

		public void Configure(PetIncomePopup prefab, float effectDistance)
		{
		}

		private void Prewarm()
		{
		}

		private PetIncomePopup GetPopup()
		{
			return null;
		}

		public bool IsPlayerInRange(Vector3 worldPosition)
		{
			return false;
		}

		private void RebuildPool()
		{
		}

		private static void Release(PetIncomePopup popup)
		{
		}
	}
}
