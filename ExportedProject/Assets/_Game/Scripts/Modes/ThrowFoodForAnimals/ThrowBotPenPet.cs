using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class ThrowBotPenPet : MonoBehaviour
	{
		private const float BobHeight = 0.04f;

		private const float BobFrequency = 8f;

		private const float SwayAngle = 3f;

		private ThrowBotBase owner;

		private Transform visual;

		private Vector3 visualPosition;

		private Quaternion visualRotation;

		private Renderer[] renderers;

		private Vector3 target;

		private float idleTimer;

		private float phase;

		private float speed;

		private bool moving;

		public ThrowBot.Pet Data { get; private set; }

		public static ThrowBotPenPet Create(ThrowBotBase owner, ThrowBot.Pet pet, Vector3 position)
		{
			return null;
		}

		private void Update()
		{
		}

		private bool IsVisible()
		{
			return false;
		}
	}
}
