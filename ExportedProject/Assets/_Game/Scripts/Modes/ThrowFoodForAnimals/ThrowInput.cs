using UnityEngine;

namespace ThrowFoodForAnimals
{
	public static class ThrowInput
	{
		public static bool PointerDown(out Vector2 position, bool ignoreUi = true)
		{
			position = default;
			return false;
		}
	}
}
