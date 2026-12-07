using System;
using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[CreateAssetMenu(fileName = "EggCatalog", menuName = "Egg Game/Egg Catalog")]
	public sealed class EggCatalog : ScriptableObject
	{
		[SerializeField]
		private List<EggDefinition> eggs;

		public IReadOnlyList<EggDefinition> Eggs => eggs;

		public EggDefinition GetById(string id)
		{
			if (string.IsNullOrEmpty(id) || eggs == null) return null;
			for (int i = 0; i < eggs.Count; i++)
			{
				if (eggs[i] != null && (string.Equals(eggs[i].Id, id, StringComparison.OrdinalIgnoreCase) || string.Equals(eggs[i].name, id, StringComparison.OrdinalIgnoreCase)))
					return eggs[i];
			}
			return null;
		}
	}
}
