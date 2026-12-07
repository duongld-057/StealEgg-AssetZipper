using UnityEngine;

public sealed class BotPetActor : MonoBehaviour
{
	private PetDefinition definition;

	private BotPetPen pen;

	private Vector3 target;

	private bool hasTarget;

	private float idleTimer;

	public PetDefinition Definition => null;

	public void Setup(PetDefinition petDefinition, BotPetPen owner, float sizeMultiplier)
	{
	}

	private void Update()
	{
	}

	private void PickNextTarget()
	{
	}
}
