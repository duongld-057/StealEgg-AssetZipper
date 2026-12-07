using UnityEngine;

namespace BreakAndStealAnEgg
{
	public static class EggDefinitionResolver
	{
		public static EggDefinition Resolve(string id, EggCatalog catalog)
		{
			if (string.IsNullOrEmpty(id)) return null;
			if (catalog != null)
			{
				EggDefinition found = catalog.GetById(id);
				if (found != null) return found;
			}
			EggBalanceCatalog balance = Resources.Load<EggBalanceCatalog>("BreakAndStealAnEgg/EggBalanceCatalog") ?? Resources.Load<EggBalanceCatalog>("EggBalanceCatalog");
			if (balance != null)
			{
				foreach (PetArea area in System.Enum.GetValues(typeof(PetArea)))
				{
					var list = balance.GetEggs(area);
					if (list == null) continue;
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i] != null && (list[i].Id == id || list[i].name == id))
							return list[i];
					}
				}
			}
			return null;
		}
	}
}
