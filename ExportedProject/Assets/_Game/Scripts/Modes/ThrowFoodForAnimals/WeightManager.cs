using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class WeightManager : MonoBehaviour
	{
		[SerializeField]
		private WeightItemData[] _allWeights;

		[SerializeField]
		private WeightItemData _defaultWeight;

		private HashSet<string> _boughtWeights;

		private WeightItemData _currentWeight;

		[CompilerGenerated]
		private Action<WeightItemData> m_OnWeightEquipped;

		[CompilerGenerated]
		private Action<WeightItemData> m_OnWeightBought;

		private const string BOUGHT_WEIGHTS_KEY = "bought_weights_list";

		private const string EQUIPPED_WEIGHT_KEY = "equipped_weight_id";

		public static WeightManager Instance { get; private set; }

		public WeightItemData[] AllWeights => null;

		public WeightItemData DefaultWeight => null;

		public WeightItemData CurrentWeight
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public event Action<WeightItemData> OnWeightEquipped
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

		public event Action<WeightItemData> OnWeightBought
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

		public bool IsWeightBought(string weightId)
		{
			return false;
		}

		public bool TryBuyWeight(WeightItemData weight)
		{
			return false;
		}

		public void TryBuyIapWeight(IAPWeightItemData weight)
		{
		}

		public void GrantWeight(WeightItemData weight)
		{
		}

		public void EquipWeight(WeightItemData weight)
		{
		}

		public void UnequipWeight()
		{
		}

		public WeightItemData GetWeightById(string id)
		{
			return null;
		}

		private void SaveBoughtWeights()
		{
		}

		private void SaveEquippedWeight()
		{
		}

		private void Load()
		{
		}

		private void ConsumePendingIapWeights()
		{
		}

		[ContextMenu("Reset Save")]
		public void ResetSave()
		{
		}
	}
}
