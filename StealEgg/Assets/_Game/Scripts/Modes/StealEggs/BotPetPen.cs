using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class BotPetPen : MonoBehaviour
{
	[SerializeField]
	private BoxCollider penBounds;

	[SerializeField]
	private Transform petRoot;

	[SerializeField]
	[Min(1f)]
	private int capacity;

	[SerializeField]
	[Min(0f)]
	private float boundsInset;

	[SerializeField]
	private LayerMask groundMask;

	private readonly List<BotPetActor> actors;

	public int Capacity => 0;

	public int Count => 0;

	public bool HasFreeSlot => false;

	public Vector3 Center => default;

	public void Setup(BoxCollider bounds, Transform root, int penCapacity)
	{
	}

	private void Awake()
	{
	}

	public bool TryAdd(PetDefinition pet, float sizeMultiplier)
	{
		return false;
	}

	public bool TryRemoveOne(out PetDefinition sold)
	{
		sold = null;
		return false;
	}

	public Vector3 GetRandomWorldPoint(float y)
	{
		return default;
	}

	private float GroundY()
	{
		return 0f;
	}

	private void Compact()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}
}
