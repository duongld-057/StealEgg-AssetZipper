using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterController))]
public sealed class BotAgent : MonoBehaviour
{
	[Header("Refs")]
	[SerializeField]
	private Animator animator;

	[SerializeField]
	private Transform carryPoint;

	[SerializeField]
	private PlayerTrailVisuals trailVisuals;

	[SerializeField]
	[Header("Movement")]
	[Min(1f)]
	private double speedPoints;

	[Min(0f)]
	[SerializeField]
	private float rotationSpeed;

	[Min(0f)]
	[SerializeField]
	private float accelerationTime;

	[SerializeField]
	private float gravity;

	[Header("Obstacle Avoidance")]
	[SerializeField]
	private LayerMask obstacleMask;

	[SerializeField]
	[Min(0.1f)]
	private float probeDistance;

	[Min(0.05f)]
	[SerializeField]
	private float probeRadius;

	[Min(0.1f)]
	[SerializeField]
	private float stuckTime;

	[SerializeField]
	[Header("Animator")]
	private string horizontalSpeedParam;

	[SerializeField]
	private string verticalSpeedParam;

	[SerializeField]
	private string groundedParam;

	[SerializeField]
	private string carryBoolParam;

	[SerializeField]
	private string fallingStateName;

	[SerializeField]
	private string groundedStateName;

	private CharacterController controller;

	private readonly RaycastHit[] probeHits;

	private Vector3 destination;

	private bool hasDestination;

	private float currentMoveSpeed;

	private Vector3 velocity;

	private bool isGrounded;

	private bool knockbackActive;

	private bool leftGroundAfterKnockback;

	private bool runInPlace;

	private Vector3 runInPlaceAnchor;

	private Vector3 runInPlaceForward;

	private Vector3 lastStuckSample;

	private float stuckTimer;

	private float sidestepUntil;

	private float sidestepSign;

	private GameObject heldVisual;

	public double SpeedPoints
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public float MoveSpeed => 0f;

	public bool IsStunned => false;

	public bool HasDestination => false;

	public Transform CarryPoint => null;

	public int TrailVisualCount => 0;

	private void Awake()
	{
	}

	public void AddSpeedPoints(double amount)
	{
	}

	public void SetDestination(Vector3 worldPoint)
	{
	}

	public void Stop()
	{
	}

	public float DistanceTo(Vector3 worldPoint)
	{
		return 0f;
	}

	public bool HasArrived(float arriveDistance)
	{
		return false;
	}

	public void BeginRunInPlace(Vector3 anchorPosition, Vector3 forward)
	{
	}

	public void EndRunInPlace()
	{
	}

	public void FaceTowards(Vector3 worldPoint)
	{
	}

	public void ApplyKnockback(Vector3 fromPosition, float horizontalForce, float upwardForce)
	{
	}

	public void EquipTrailVisual(int visualIndex)
	{
	}

	public void ShowEgg(EggDefinition egg, float sizeMultiplier)
	{
	}

	public void ShowPet(PetDefinition pet, float sizeMultiplier)
	{
	}

	public void ClearHands()
	{
	}

	private void Update()
	{
	}

	private void UpdateKnockback()
	{
	}

	private void UpdateRunInPlace()
	{
	}

	private void UpdateWalking()
	{
	}

	private Vector3 AvoidObstacles(Vector3 direction)
	{
		return default;
	}

	private bool IsDirectionFree(Vector3 direction)
	{
		return false;
	}

	private void UpdateStuckDetection()
	{
	}

	private void SetCarryAnimation(bool value)
	{
	}

	private void SetFloat(string param, float value)
	{
	}

	private void SetBool(string param, bool value)
	{
	}
}
