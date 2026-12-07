using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class PetMutationVisual : MonoBehaviour
	{
		private static readonly int ColorId;

		private static readonly int BaseColorId;

		private static readonly int MainTexId;

		private PetMutation mutation;

		private Renderer[] renderers;

		private MaterialPropertyBlock block;

		public static void Apply(GameObject visual, PetMutation value)
		{
		}

		private void Tint()
		{
		}
	}
}
