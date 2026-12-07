using UnityEngine;

namespace BreakAndStealAnEgg
{
	[RequireComponent(typeof(CharacterController))]
	public class ThirdPersonController : MonoBehaviour
	{
		[SerializeField]
		private float moveSpeed = 6f;

		[SerializeField]
		private float rotationSpeed = 12f;

		[SerializeField]
		private float jumpForce = 7f;

		[SerializeField]
		private float gravity = -20f;

		[SerializeField]
		private Transform cameraTransform;

		[SerializeField]
		private Animator animator;

		[SerializeField]
		[Header("Movement Acceleration")]
		[Min(0f)]
		private float accelerationTime = 0.15f;

		[Header("Guard Hit Effects")]
		[Min(0f)]
		[SerializeField]
		private float cameraShakeDuration = 0.25f;

		[SerializeField]
		[Min(0f)]
		private float cameraShakeIntensity = 0.35f;

		[SerializeField]
		private string fallingStateName;

		[SerializeField]
		private string groundedStateName;

		private CharacterController controller;

		private Vector3 velocity;

		private float currentMoveSpeed;

		private bool isGrounded;

		private IInput input;

		private bool isGuardKnockbackActive;

		private bool hasLeftGroundAfterKnockback;

		private Vector3 startPosition;

		private Quaternion startRotation;

		private TreadmillStation treadmill;

		private Transform treadmillAnchor;

		private float treadmillFreeUntil;

		private bool guidedFacingActive;

		private float guidedFacingElapsed;

		private float guidedFacingDuration;

		private Quaternion guidedFacingStart;

		private Quaternion guidedFacingTarget;

		private bool hasSpeedParam;
		private bool hasGroundedParam;
		private bool hasIsRunningParam;
		private bool hasVelocityYParam;
		private bool hasRunAnimSpeedParam;
		private string speedParamName;
		private string velocityYParamName;

		public static ThirdPersonController Instance { get; private set; }

		public float MoveSpeed => moveSpeed;

		public float CurrentMoveSpeed => currentMoveSpeed;

		public bool IsGrounded => isGrounded;

		public bool IsLockedOnTreadmill => treadmill != null;

		public bool IsOnAdminAbuseTreadmill => treadmill != null && treadmill.IsAdminAbuseTreadmill;

		public bool CanAttachToTreadmill => treadmill == null && !isGuardKnockbackActive && Time.time >= treadmillFreeUntil;

		private void Awake()
		{
			Instance = this;
			controller = GetComponent<CharacterController>();
			if (animator == null) animator = GetComponentInChildren<Animator>();
			if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
			startPosition = transform.position;
			startRotation = transform.rotation;
			input = new PCInput();

			if (moveSpeed <= 0.1f) moveSpeed = 6f;
			if (rotationSpeed <= 0.1f) rotationSpeed = 12f;
			if (jumpForce <= 0.1f) jumpForce = 7f;
			if (gravity >= -0.1f) gravity = -20f;

			CacheAnimatorParams();
		}

		private void CacheAnimatorParams()
		{
			if (animator == null || animator.runtimeAnimatorController == null) return;
			foreach (var p in animator.parameters)
			{
				if (p.type == AnimatorControllerParameterType.Float && (p.name == "HorizontalSpeed" || p.name == "Speed" || p.name == "MoveSpeed" || p.name == "speed"))
				{
					hasSpeedParam = true;
					speedParamName = p.name;
				}
				else if (p.type == AnimatorControllerParameterType.Bool && (p.name == "IsGrounded" || p.name == "Grounded" || p.name == "isGrounded"))
				{
					hasGroundedParam = true;
				}
				else if (p.type == AnimatorControllerParameterType.Bool && (p.name == "IsRunning" || p.name == "Run" || p.name == "isRunning"))
				{
					hasIsRunningParam = true;
				}
				else if (p.type == AnimatorControllerParameterType.Float && (p.name == "VerticalSpeed" || p.name == "VelocityY"))
				{
					hasVelocityYParam = true;
					velocityYParamName = p.name;
				}
				else if (p.type == AnimatorControllerParameterType.Float && p.name == "RunAnimSpeed")
				{
					hasRunAnimSpeedParam = true;
				}
			}
		}

		public void TeleportToStart()
		{
			if (treadmill != null) DetachFromTreadmill(0.5f);
			isGuardKnockbackActive = false;
			velocity = Vector3.zero;
			currentMoveSpeed = 0f;
			if (controller != null) controller.enabled = false;
			transform.SetPositionAndRotation(startPosition, startRotation);
			if (controller != null) controller.enabled = true;
		}

		public void ApplyGuardKnockback(float horizontalForce, float upwardForce)
		{
			if (treadmill != null) DetachFromTreadmill(1f);
			isGuardKnockbackActive = true;
			hasLeftGroundAfterKnockback = false;
			Vector3 back = -transform.forward;
			back.y = 0f;
			if (back.sqrMagnitude < 0.01f) back = Vector3.back;
			back.Normalize();
			velocity = back * horizontalForce + Vector3.up * upwardForce;
			if (CameraOrbit.Instance != null && cameraShakeDuration > 0f)
				CameraOrbit.Instance.Shake(cameraShakeDuration, cameraShakeIntensity);
			PlayGuardKnockbackAnimation();
		}

		public void SetMoveSpeed(float speed)
		{
			moveSpeed = Mathf.Max(0.5f, speed);
		}

		public void FaceTowards(Transform worldPoint, float duration)
		{
			if (worldPoint == null) return;
			Vector3 dir = worldPoint.position - transform.position;
			dir.y = 0f;
			if (dir.sqrMagnitude < 0.001f) return;
			guidedFacingActive = true;
			guidedFacingElapsed = 0f;
			guidedFacingDuration = Mathf.Max(0.05f, duration);
			guidedFacingStart = transform.rotation;
			guidedFacingTarget = Quaternion.LookRotation(dir.normalized);
		}

		public bool IsOnTreadmill(TreadmillStation station) => treadmill != null && treadmill == station;

		public void AttachToTreadmill(TreadmillStation station)
		{
			if (station == null) return;
			treadmill = station;
			treadmillAnchor = station.RunAnchor != null ? station.RunAnchor : station.transform;
			velocity = Vector3.zero;
		}

		public void DetachFromTreadmill(float freeSeconds)
		{
			TreadmillStation old = treadmill;
			treadmill = null;
			treadmillAnchor = null;
			treadmillFreeUntil = Time.time + Mathf.Max(0.1f, freeSeconds);
			if (old != null) old.OnPlayerDetached();
		}

		private void Update()
		{
			if (cameraTransform == null && Camera.main != null)
				cameraTransform = Camera.main.transform;

			if (guidedFacingActive)
				UpdateGuidedFacing();

			if (isGuardKnockbackActive)
				UpdateGuardKnockback();
			else if (treadmill != null)
				UpdateOnTreadmill();
			else
				UpdateFreeMovement();
		}

		private void UpdateGuidedFacing()
		{
			guidedFacingElapsed += Time.deltaTime;
			float t = Mathf.Clamp01(guidedFacingElapsed / guidedFacingDuration);
			transform.rotation = Quaternion.Slerp(guidedFacingStart, guidedFacingTarget, t);
			if (t >= 1f) guidedFacingActive = false;
		}

		private void UpdateGuardKnockback()
		{
			velocity.y += gravity * Time.deltaTime;
			if (controller != null && controller.enabled)
				controller.Move(velocity * Time.deltaTime);

			isGrounded = controller != null && controller.isGrounded;
			if (!isGrounded)
				hasLeftGroundAfterKnockback = true;
			else if (hasLeftGroundAfterKnockback && velocity.y <= 0f)
				FinishGuardKnockback();
		}

		private void FinishGuardKnockback()
		{
			isGuardKnockbackActive = false;
			velocity = Vector3.zero;
			PlayGroundedAnimation();
		}

		private void PlayGuardKnockbackAnimation()
		{
			if (animator != null && !string.IsNullOrEmpty(fallingStateName))
				animator.Play(fallingStateName);
		}

		private void PlayGroundedAnimation()
		{
			if (animator != null && !string.IsNullOrEmpty(groundedStateName))
				animator.Play(groundedStateName);
		}

		private void UpdateFreeMovement()
		{
			if (controller == null || !controller.enabled) return;

			isGrounded = controller.isGrounded;
			if (isGrounded && velocity.y < 0f)
				velocity.y = -2f;

			Vector2 moveInput = input != null ? input.GetMovementInput() : Vector2.zero;
			Vector3 moveDir = Vector3.zero;
			if (moveInput.sqrMagnitude > 0.001f)
			{
				Vector3 camFwd = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
				Vector3 camRight = cameraTransform != null ? cameraTransform.right : Vector3.right;
				camFwd.y = 0f;
				camRight.y = 0f;
				camFwd.Normalize();
				camRight.Normalize();
				moveDir = (camFwd * moveInput.y + camRight * moveInput.x);
				if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();
			}

			float targetSpeed = moveDir.magnitude * moveSpeed;
			float accel = accelerationTime > 0.01f ? (moveSpeed / accelerationTime) : 999f;
			currentMoveSpeed = Mathf.MoveTowards(currentMoveSpeed, targetSpeed, accel * Time.deltaTime);

			if (moveDir.sqrMagnitude > 0.001f && !guidedFacingActive)
			{
				Quaternion targetRot = Quaternion.LookRotation(moveDir);
				transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
			}

			if (isGrounded && input != null && input.IsJumpPressed())
			{
				velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
			}

			velocity.y += gravity * Time.deltaTime;
			Vector3 horizontal = moveDir.sqrMagnitude > 0.001f ? moveDir.normalized * currentMoveSpeed : Vector3.zero;
			controller.Move((horizontal + new Vector3(0f, velocity.y, 0f)) * Time.deltaTime);

			UpdateAnimator(currentMoveSpeed > 0.1f ? currentMoveSpeed : 0f, isGrounded);
		}

		private void UpdateOnTreadmill()
		{
			if (treadmill == null || !treadmill.gameObject.activeInHierarchy)
			{
				DetachFromTreadmill(0.2f);
				return;
			}

			if (input != null && input.IsJumpPressed())
			{
				float freeSec = treadmill.JumpOffFreeSeconds > 0f ? treadmill.JumpOffFreeSeconds : 0.8f;
				DetachFromTreadmill(freeSec);
				velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
				return;
			}

			// Also allow pressing S / Backwards to step off easily on PC
			Vector2 moveIn = input != null ? input.GetMovementInput() : Vector2.zero;
			if (moveIn.y < -0.7f)
			{
				DetachFromTreadmill(treadmill.JumpOffFreeSeconds > 0f ? treadmill.JumpOffFreeSeconds : 0.8f);
				return;
			}

			if (treadmillAnchor != null && controller != null && controller.enabled)
			{
				float snap = treadmill.SnapLerp > 0f ? treadmill.SnapLerp : 10f;
				Vector3 targetPos = treadmillAnchor.position;
				targetPos.y = transform.position.y;
				Vector3 delta = Vector3.Lerp(transform.position, targetPos, snap * Time.deltaTime) - transform.position;
				delta.y = -2f * Time.deltaTime;
				controller.Move(delta);
				transform.rotation = Quaternion.Slerp(transform.rotation, treadmillAnchor.rotation, rotationSpeed * Time.deltaTime);
			}

			currentMoveSpeed = moveSpeed;
			isGrounded = true;
			UpdateAnimator(moveSpeed, true);
		}

		private void UpdateAnimator(float speed, bool grounded)
		{
			if (animator == null) return;
			if (hasSpeedParam) animator.SetFloat(speedParamName, speed);
			if (hasIsRunningParam) animator.SetBool("IsRunning", speed > 0.1f);
			if (hasGroundedParam) animator.SetBool("IsGrounded", grounded);
			if (hasVelocityYParam) animator.SetFloat(velocityYParamName, velocity.y);
			if (hasRunAnimSpeedParam) animator.SetFloat("RunAnimSpeed", Mathf.Clamp(speed / 6f, 1f, 2.5f));
		}
	}
}
