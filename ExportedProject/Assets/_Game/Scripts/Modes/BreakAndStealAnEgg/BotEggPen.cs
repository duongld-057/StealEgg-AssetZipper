using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	public sealed class BotEggPen : MonoBehaviour
	{
		[SerializeField]
		private BoxCollider penBounds;

		[SerializeField]
		private Transform placedEggRoot;

		[SerializeField]
		private Material dirtMaterial;

		[SerializeField]
		[Min(1f)]
		private int capacity;

		[Min(0.1f)]
		[SerializeField]
		private float minimumEggSpacing;

		[Min(0f)]
		[SerializeField]
		private float boundsInset;

		[SerializeField]
		private LayerMask groundMask;

		private readonly List<BotPlacedEgg> placedEggs;

		public int Capacity => 0;

		public int Count => 0;

		public bool HasFreeSlot => false;

		public IReadOnlyList<BotPlacedEgg> PlacedEggs => null;

		public Vector3 Center => default;

		public void Setup(BoxCollider bounds, Transform root, Material dirt, int penCapacity)
		{
		}

		private void Awake()
		{
		}

		public BotPlacedEgg TryPlace(EggDefinition egg, PetArea area, float sizeMultiplier, float hatchSeconds, float progress01 = 0f)
		{
			return null;
		}

		public BotPlacedEgg GetReadyEgg()
		{
			return null;
		}

		public void Remove(BotPlacedEgg placedEgg)
		{
		}

		public bool TryGetPlacementPoint(out Vector3 point)
		{
			point = default;
			return false;
		}

		private bool IsTooClose(Vector3 candidate)
		{
			return false;
		}

		private void Compact()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
