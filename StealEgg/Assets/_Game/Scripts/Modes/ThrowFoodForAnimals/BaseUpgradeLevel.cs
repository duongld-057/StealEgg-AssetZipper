using System;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	[Serializable]
	public class BaseUpgradeLevel
	{
		[Tooltip("Цена покупки этого уровня")]
		public double price;

		[Tooltip("Слот, который открывается на этом уровне")]
		public BaseSlot slot;

		[Tooltip("Этаж, который открывается на этом уровне (опционально)")]
		public GameObject floor;
	}
}
