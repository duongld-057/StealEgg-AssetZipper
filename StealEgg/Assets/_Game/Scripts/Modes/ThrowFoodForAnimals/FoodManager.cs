using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class FoodManager : MonoBehaviour
	{
		private const string OwnedKey = "owned_foods";

		private const string EquippedKey = "equipped_food";

		[CompilerGenerated]
		private Action m_OnFoodChanged;

		private readonly HashSet<string> owned;

		public static FoodManager Instance { get; private set; }

		public IReadOnlyList<FoodItemData> Foods => null;

		public FoodItemData CurrentFood { get; private set; }

		public event Action OnFoodChanged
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

		public bool IsOwned(FoodItemData food)
		{
			return false;
		}

		public bool TryBuyAndEquip(FoodItemData food)
		{
			return false;
		}

		public void Grant(FoodItemData food)
		{
		}

		private void Equip(FoodItemData food)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
