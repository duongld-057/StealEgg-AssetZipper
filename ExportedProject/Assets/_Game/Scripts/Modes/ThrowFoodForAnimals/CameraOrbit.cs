using UnityEngine;
using UnityEngine.EventSystems;

namespace ThrowFoodForAnimals
{
	public class CameraOrbit : MonoBehaviour
	{
		[SerializeField]
		private Transform target;

		[SerializeField]
		private Vector3 offset = new Vector3(0f, 2f, 0f);

		[SerializeField]
		private float distance = 7f;

		[SerializeField]
		private float xSpeed = 200f;

		[SerializeField]
		private float ySpeed = 120f;

		[SerializeField]
		private float minY = -10f;

		[SerializeField]
		private float maxY = 75f;

		private float yaw;

		private float pitch = 20f;

		private float shakeTimeRemaining;

		private float shakeDuration;

		private float shakeIntensity;

		private bool guidedOrbitActive;

		private float guidedOrbitElapsed;

		private float guidedOrbitDuration;

		private float guidedOrbitStartYaw;

		private float guidedOrbitStartPitch;

		private float guidedOrbitTargetYaw;

		private float guidedOrbitTargetPitch;

		private int cameraTouchId = -1;

		public static CameraOrbit Instance { get; private set; }

		private void Awake()
		{
			Instance = this;
			Vector3 angles = transform.eulerAngles;
			yaw = angles.y;
			pitch = angles.x;
			if (pitch > 180f) pitch -= 360f;
			pitch = Mathf.Clamp(pitch, minY, maxY);
			if (distance < 0.5f) distance = 7f;
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}

		public void Shake(float duration, float intensity)
		{
			shakeDuration = Mathf.Max(0.01f, duration);
			shakeTimeRemaining = shakeDuration;
			shakeIntensity = intensity;
		}

		public void OrbitToward(Transform worldPoint, float duration, float targetPitch = 20f)
		{
			if (worldPoint == null || target == null) return;
			Vector3 dir = worldPoint.position - target.position;
			dir.y = 0f;
			if (dir.sqrMagnitude < 0.001f) return;
			guidedOrbitActive = true;
			guidedOrbitElapsed = 0f;
			guidedOrbitDuration = Mathf.Max(0.05f, duration);
			guidedOrbitStartYaw = yaw;
			guidedOrbitStartPitch = pitch;
			guidedOrbitTargetYaw = Quaternion.LookRotation(dir).eulerAngles.y;
			guidedOrbitTargetPitch = Mathf.Clamp(targetPitch, minY, maxY);
		}

		private void LateUpdate()
		{
			if (target == null)
			{
				if (ThirdPersonController.Instance != null)
					target = ThirdPersonController.Instance.transform;
				else
					return;
			}

			if (guidedOrbitActive)
				UpdateGuidedOrbit();
			else if (Application.isMobilePlatform && Input.touchCount > 0)
				HandleMobileInput();
			else
				HandleInput();

			Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
			Vector3 focus = target.position + offset;
			Vector3 pos = focus - (rot * Vector3.forward) * distance + GetShakeOffset();
			transform.SetPositionAndRotation(pos, rot);
		}

		private void UpdateGuidedOrbit()
		{
			guidedOrbitElapsed += Time.deltaTime;
			float t = Mathf.Clamp01(guidedOrbitElapsed / guidedOrbitDuration);
			yaw = Mathf.LerpAngle(guidedOrbitStartYaw, guidedOrbitTargetYaw, t);
			pitch = Mathf.Lerp(guidedOrbitStartPitch, guidedOrbitTargetPitch, t);
			if (t >= 1f) guidedOrbitActive = false;
		}

		private Vector3 GetShakeOffset()
		{
			if (shakeTimeRemaining <= 0f) return Vector3.zero;
			shakeTimeRemaining -= Time.deltaTime;
			float decay = Mathf.Clamp01(shakeTimeRemaining / Mathf.Max(0.01f, shakeDuration));
			return Random.insideUnitSphere * (shakeIntensity * decay);
		}

		private void HandleInput()
		{
			// Right-click drag or Q/E keys to orbit camera cleanly without locking cursor over UI
			if (Input.GetMouseButton(1))
			{
				yaw += Input.GetAxis("Mouse X") * (xSpeed > 0f ? xSpeed : 200f) * 0.02f;
				pitch -= Input.GetAxis("Mouse Y") * (ySpeed > 0f ? ySpeed : 120f) * 0.02f;
				pitch = Mathf.Clamp(pitch, minY, maxY);
			}
			else if (Input.GetMouseButton(0) && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
			{
				yaw += Input.GetAxis("Mouse X") * (xSpeed > 0f ? xSpeed : 200f) * 0.015f;
				pitch -= Input.GetAxis("Mouse Y") * (ySpeed > 0f ? ySpeed : 120f) * 0.015f;
				pitch = Mathf.Clamp(pitch, minY, maxY);
			}
			if (Input.GetKey(KeyCode.Q)) yaw -= 90f * Time.deltaTime;
			if (Input.GetKey(KeyCode.E)) yaw += 90f * Time.deltaTime;
		}

		private void HandleMobileInput()
		{
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (cameraTouchId == -1)
				{
					if (touch.phase == TouchPhase.Began && touch.position.x > Screen.width * 0.4f)
					{
						if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject(touch.fingerId))
							cameraTouchId = touch.fingerId;
					}
				}
				else if (touch.fingerId == cameraTouchId)
				{
					if (touch.phase == TouchPhase.Moved)
					{
						yaw += touch.deltaPosition.x * 0.25f;
						pitch -= touch.deltaPosition.y * 0.2f;
						pitch = Mathf.Clamp(pitch, minY, maxY);
					}
					else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
					{
						cameraTouchId = -1;
					}
				}
			}
		}
	}
}
