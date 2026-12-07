using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class BotPetActor : MonoBehaviour
	{
		[SerializeField]
		private float movementSmoothTime;

		[SerializeField]
		private float turnSpeed;

		[SerializeField]
		private float arrivalDistance;

		[SerializeField]
		private float walkBobHeight;

		[SerializeField]
		private float walkBobFrequency;

		[SerializeField]
		private float walkSwayAngle;

		private PetDefinition definition;

		private float size;

		private BotPetPen pen;

		private Vector3 target;

		private Vector3 movementVelocity;

		private bool hasTarget;

		private float idleTimer;

		private float gaitPhase;

		private float movementBlend;

		private Transform petVisual;

		private Vector3 visualLocalPosition;

		private Quaternion visualLocalRotation;

		public PetDefinition Definition => null;

		public float SizeMultiplier => 0f;

		public double IncomePerSecond => 0.0;

		public void Setup(PetDefinition petDefinition, BotPetPen owner, float sizeMultiplier)
		{
		}

		private void Update()
		{
		}

		private void PickNextTarget()
		{
		}

		private void UpdateBodyMotion(float normalizedSpeed)
		{
		}
	}
}
