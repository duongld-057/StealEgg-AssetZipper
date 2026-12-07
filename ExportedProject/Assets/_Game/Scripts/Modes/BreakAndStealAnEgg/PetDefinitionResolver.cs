using UnityEngine;

namespace BreakAndStealAnEgg
{
	public static class PetDefinitionResolver
	{
		private static PetCatalog cachedCatalog;

		public static PetDefinition Resolve(string id, PetCatalog catalog = null)
		{
			if (string.IsNullOrEmpty(id)) return null;
			if (catalog != null)
			{
				PetDefinition found = catalog.GetById(id);
				if (found != null) return found;
			}
			if (cachedCatalog == null) cachedCatalog = Resources.Load<PetCatalog>("BreakAndStealAnEgg/PetCatalog") ?? Resources.Load<PetCatalog>("PetCatalog");
			return cachedCatalog != null ? cachedCatalog.GetById(id) : null;
		}
	}
}
