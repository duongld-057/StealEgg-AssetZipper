using System;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class FlyingFood : MonoBehaviour
	{
		[SerializeField]
		private Vector3 spinSpeed;

		[SerializeField]
		[Tooltip("Гравитация в фазе свободного падения после окончания параболы")]
		private float fallGravity;

		[SerializeField]
		private float maxFallTime;

		private Vector3 origin;

		private Vector3 target;

		private float archHeight;

		private float flightTime;

		private float elapsed;

		private bool launched;

		private bool consumed;

		private bool falling;

		private Vector3 fallVelocity;

		private float fallElapsed;

		private FoodZone currentZone;

		private Transform visual;

		private Action<FoodZone> onZoneEntered;

		private Action<Vector3, FoodZone> onLanded;

		public FoodZone CurrentZone => null;

		public Vector3 Velocity { get; private set; }

		public void Launch(Transform foodVisual, Vector3 from, Vector3 to, float time, float arch, Action<FoodZone> zoneEntered, Action<Vector3, FoodZone> landed)
		{
		}

		public void Launch(Transform foodVisual, Vector3 from, Vector3 to, float time, float arch, Action<FoodZone> zoneEntered, Action<Vector3, FoodZone> landed, bool lucky)
		{
		}

		private void CreateTrail(bool lucky)
		{
		}

		private void Update()
		{
		}

		private void UpdateArc()
		{
		}

		private void UpdateFall()
		{
		}

		private void UpdateHoverZone()
		{
		}

		private bool TryLand(Vector3 prevPos, Vector3 newPos)
		{
			return false;
		}

		private void Land(Vector3 point, FoodZone zone)
		{
		}

		public Transform DetachVisual()
		{
			return null;
		}
	}
}
