using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class FoodFollowCamera : MonoBehaviour
	{
		[SerializeField]
		private Vector3 followOffset;

		[SerializeField]
		private float positionLerp;

		[SerializeField]
		private float rotationLerp;

		[SerializeField]
		private float lookAhead;

		private Camera targetCamera;

		private CameraOrbit orbit;

		private Transform followTarget;

		private Vector3 lastTargetPos;

		private Vector3 velocity;

		private bool framing;

		private Vector3 framePosition;

		private Vector3 frameLookAt;

		private float shakeTimer;

		private float shakeDuration;

		private float shakeStrength;

		private Vector3 appliedShake;

		public bool IsActive => false;

		public void Begin(Camera cam, Transform target)
		{
		}

		public void Frame(Vector3 position, Vector3 lookAt)
		{
		}

		public void SetFrameLookAt(Vector3 lookAt)
		{
		}

		public void Follow(Transform target)
		{
		}

		public void SetPose(Vector3 position, Vector3 lookAt, bool unblock = true)
		{
		}

		public void Shake(float duration, float strength)
		{
		}

		public void End()
		{
		}

		private static Vector3 Unblock(Vector3 from, Vector3 desired)
		{
			return default;
		}

		private void LateUpdate()
		{
		}
	}
}
