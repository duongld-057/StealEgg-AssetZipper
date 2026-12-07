using UnityEngine;

namespace ThrowFoodForAnimals
{
	[RequireComponent(typeof(CharacterController))]
	public class ThirdPersonController : MonoBehaviour
	{
		private const float RunAnimReferenceSpeed = 6f;
		private const float RunAnimSpeedGain = 1.2f;
		private const float RunAnimMaxMultiplier = 2f;

		[SerializeField] private float moveSpeed = 7f;
		[SerializeField] private float rotationSpeed = 12f;
		[SerializeField] private float jumpForce = 7f;
		[SerializeField] private float gravity = -20f;
		[SerializeField] private Transform cameraTransform;
		[SerializeField] private Animator animator;
		[SerializeField] [Min(0f)] private float accelerationTime = 0.15f;

		private CharacterController controller;
		private Vector3 velocity;
		private float currentMoveSpeed;
		private bool isGrounded;
		private IInput input;
		private Vector3 startPosition;
		private Quaternion startRotation;
		private bool guidedFacingActive;
		private float guidedFacingElapsed;
		private float guidedFacingDuration;
		private Quaternion guidedFacingStart;
		private Quaternion guidedFacingTarget;
		private Vector2 lastMoveInput;
		private bool hasSpeedParam;
		private string speedParamName;
		private bool hasVelocityYParam;
		private string velocityYParamName;
		private bool hasRunAnimSpeedParam;
		private bool hasIsRunningParam;
		private bool hasGroundedParam;

		public static ThirdPersonController Instance { get; private set; }
		public bool IsMovementLocked { get; set; }
		public Animator Animator => animator;
		public Vector3 AnimatorRestPosition { get; private set; }
		public Quaternion AnimatorRestRotation { get; private set; }
		public float MoveSpeed => moveSpeed;
		public float CurrentMoveSpeed => currentMoveSpeed;
		public bool IsGrounded => isGrounded;
		public Vector2 MovementInput => lastMoveInput;

		private void Awake()
		{
			Instance = this;
			controller = GetComponent<CharacterController>();
			if (animator == null) animator = GetComponentInChildren<Animator>();
			if (animator != null)
			{
				AnimatorRestPosition = animator.transform.localPosition;
				AnimatorRestRotation = animator.transform.localRotation;
				if (animator.runtimeAnimatorController != null)
				{
					foreach (var p in animator.parameters)
					{
						if (p.type == AnimatorControllerParameterType.Float && (p.name == "HorizontalSpeed" || p.name == "Speed" || p.name == "MoveSpeed" || p.name == "speed"))
						{
							hasSpeedParam = true;
							speedParamName = p.name;
						}
						else if (p.type == AnimatorControllerParameterType.Float && (p.name == "VerticalSpeed" || p.name == "VelocityY"))
						{
							hasVelocityYParam = true;
							velocityYParamName = p.name;
						}
						else if (p.type == AnimatorControllerParameterType.Float && p.name == "RunAnimSpeed")
							hasRunAnimSpeedParam = true;
						else if (p.type == AnimatorControllerParameterType.Bool && (p.name == "IsRunning" || p.name == "Run"))
							hasIsRunningParam = true;
						else if (p.type == AnimatorControllerParameterType.Bool && (p.name == "IsGrounded" || p.name == "Grounded"))
							hasGroundedParam = true;
					}
				}
			}
			if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
			startPosition = transform.position;
			startRotation = transform.rotation;
			input = new PCInput();
			if (moveSpeed <= 0.1f) moveSpeed = 7f;
			if (rotationSpeed <= 0.1f) rotationSpeed = 12f;
			if (jumpForce <= 0.1f) jumpForce = 7f;
			if (gravity >= -0.1f) gravity = -20f;
		}

		public void TeleportToStart() => Teleport(startPosition, startRotation);

		public void Teleport(Vector3 position, Quaternion rotation)
		{
			velocity = Vector3.zero;
			currentMoveSpeed = 0f;
			if (controller != null) controller.enabled = false;
			transform.SetPositionAndRotation(position, rotation);
			if (controller != null) controller.enabled = true;
		}

		public void FaceTowards(Transform worldPoint, float duration)
		{
			if (worldPoint != null) FaceDirection(worldPoint.position - transform.position, duration);
		}

		public void FaceDirection(Vector3 direction, float duration)
		{
			direction.y = 0f;
			if (direction.sqrMagnitude < 0.001f) return;
			guidedFacingActive = true;
			guidedFacingElapsed = 0f;
			guidedFacingDuration = Mathf.Max(0.05f, duration);
			guidedFacingStart = transform.rotation;
			guidedFacingTarget = Quaternion.LookRotation(direction.normalized);
		}

		private void Update()
		{
			if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
			if (guidedFacingActive) UpdateGuidedFacing();
			if (!IsMovementLocked) UpdateMovement();
			else
			{
				currentMoveSpeed = 0f;
				if (animator != null)
				{
					if (hasSpeedParam) animator.SetFloat(speedParamName, 0f);
					if (hasIsRunningParam) animator.SetBool("IsRunning", false);
				}
			}
		}

		private void UpdateGuidedFacing()
		{
			guidedFacingElapsed += Time.deltaTime;
			float t = Mathf.Clamp01(guidedFacingElapsed / guidedFacingDuration);
			transform.rotation = Quaternion.Slerp(guidedFacingStart, guidedFacingTarget, t);
			if (t >= 1f) guidedFacingActive = false;
		}

		private void UpdateMovement()
		{
			if (controller == null || !controller.enabled) return;
			isGrounded = controller.isGrounded;
			if (isGrounded && velocity.y < 0f) velocity.y = -2f;

			lastMoveInput = input != null ? input.GetMovementInput() : Vector2.zero;
			Vector3 moveDir = Vector3.zero;
			if (lastMoveInput.sqrMagnitude > 0.001f)
			{
				Vector3 camFwd = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
				Vector3 camRight = cameraTransform != null ? cameraTransform.right : Vector3.right;
				camFwd.y = 0f; camRight.y = 0f;
				camFwd.Normalize(); camRight.Normalize();
				moveDir = camFwd * lastMoveInput.y + camRight * lastMoveInput.x;
				if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();
			}

			float targetSpd = moveDir.magnitude * moveSpeed;
			float accel = accelerationTime > 0.01f ? moveSpeed / accelerationTime : 999f;
			currentMoveSpeed = Mathf.MoveTowards(currentMoveSpeed, targetSpd, accel * Time.deltaTime);

			if (moveDir.sqrMagnitude > 0.001f && !guidedFacingActive)
				transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDir), rotationSpeed * Time.deltaTime);

			if (isGrounded && input != null && input.IsJumpPressed())
				velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);

			velocity.y += gravity * Time.deltaTime;
			Vector3 horiz = moveDir.sqrMagnitude > 0.001f ? moveDir.normalized * currentMoveSpeed : Vector3.zero;
			controller.Move((horiz + new Vector3(0f, velocity.y, 0f)) * Time.deltaTime);

			if (animator != null)
			{
				if (hasSpeedParam) animator.SetFloat(speedParamName, currentMoveSpeed);
				if (hasVelocityYParam) animator.SetFloat(velocityYParamName, velocity.y);
				if (hasRunAnimSpeedParam) animator.SetFloat("RunAnimSpeed", GetRunAnimationSpeed(currentMoveSpeed));
				if (hasIsRunningParam) animator.SetBool("IsRunning", currentMoveSpeed > 0.1f);
				if (hasGroundedParam) animator.SetBool("IsGrounded", isGrounded);
			}
		}

		public static float GetRunAnimationSpeed(float speed)
		{
			return Mathf.Clamp(1f + ((speed - RunAnimReferenceSpeed) / RunAnimReferenceSpeed) * RunAnimSpeedGain, 0.7f, RunAnimMaxMultiplier);
		}
	}
}
