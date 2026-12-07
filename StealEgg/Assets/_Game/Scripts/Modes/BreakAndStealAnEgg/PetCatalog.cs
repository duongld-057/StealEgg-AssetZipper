using System;
using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[CreateAssetMenu(fileName = "PetCatalog", menuName = "Egg Game/Pet Catalog")]
	public sealed class PetCatalog : ScriptableObject
	{
		[SerializeField]
		private List<PetDefinition> pets;

		public IReadOnlyList<PetDefinition> Pets => pets;

		public PetDefinition GetById(string id)
		{
			if (string.IsNullOrEmpty(id) || pets == null) return null;
			for (int i = 0; i < pets.Count; i++)
			{
				if (pets[i] != null && (string.Equals(pets[i].Id, id, StringComparison.OrdinalIgnoreCase) || string.Equals(pets[i].name, id, StringComparison.OrdinalIgnoreCase)))
					return pets[i];
			}
			return null;
		}

		public float VisualScaleMultiplier => 1f;
	}
}
