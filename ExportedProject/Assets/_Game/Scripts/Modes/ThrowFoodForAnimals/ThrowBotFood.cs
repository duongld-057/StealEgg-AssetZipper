using System;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class ThrowBotFood : MonoBehaviour
	{
		private static Material trailMaterial;

		private Vector3 origin;

		private Vector3 target;

		private float duration;

		private float arch;

		private float elapsed;

		private Action<Vector3> landed;

		private Transform visual;

		private readonly Vector3 spin;

		public static ThrowBotFood Launch(Transform foodVisual, Vector3 from, Vector3 to, float time, float archHeight, Action<Vector3> onLanded)
		{
			return null;
		}

		public Transform DetachVisual()
		{
			return null;
		}

		private void Update()
		{
		}
	}
}
