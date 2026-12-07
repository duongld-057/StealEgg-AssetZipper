using System;
using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[CreateAssetMenu(fileName = "EggBalanceCatalog", menuName = "Egg Game/Egg Balance Catalog")]
	public sealed class EggBalanceCatalog : ScriptableObject
	{
		[Serializable]
		public sealed class ZoneEggPool
		{
			[SerializeField]
			private PetArea area;

			[SerializeField]
			private List<EggDefinition> eggs;

			public PetArea Area => area;

			public IReadOnlyList<EggDefinition> Eggs => eggs;
		}

		[SerializeField]
		private List<ZoneEggPool> zones;

		public IReadOnlyList<EggDefinition> GetEggs(PetArea area)
		{
			if (zones == null) return null;
			for (int i = 0; i < zones.Count; i++)
			{
				if (zones[i] != null && zones[i].Area == area)
					return zones[i].Eggs;
			}
			return null;
		}
	}
}
