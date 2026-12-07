using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class WeightShopUI : MonoBehaviour
	{
		[CompilerGenerated]
		private static Action m_OnShopOpened;

		[SerializeField]
		[Header("Prefabs & Containers")]
		private WeightShopItemUI _itemPrefab;

		[SerializeField]
		private Transform _itemsContainer;

		private List<WeightShopItemUI> _itemUIs;

		public static WeightShopUI Instance { get; private set; }

		public static event Action OnShopOpened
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

		public void Configure(WeightShopItemUI itemPrefab, Transform itemsContainer)
		{
		}

		private void OnEnable()
		{
		}

		public void OpenShop()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void GenerateItems()
		{
		}

		private void HandleWeightUpdate(WeightItemData data)
		{
		}

		public void SetFirstItemTutorialArrow(bool active)
		{
		}

		public void UpdateAllItemStates()
		{
		}
	}
}
