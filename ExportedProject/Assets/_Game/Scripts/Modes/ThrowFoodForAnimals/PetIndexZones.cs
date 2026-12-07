using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class PetIndexZones : ScriptableObject
	{
		[Serializable]
		public struct Entry
		{
			public string zone;

			public PetArea area;

			public string nameEn;

			public string nameRu;

			public Sprite banner;

			public string DisplayName => null;

			public bool Contains(PetDefinition pet)
			{
				return false;
			}
		}

		[SerializeField]
		private Entry[] entries;

		public IReadOnlyList<Entry> Entries => null;
	}
}
