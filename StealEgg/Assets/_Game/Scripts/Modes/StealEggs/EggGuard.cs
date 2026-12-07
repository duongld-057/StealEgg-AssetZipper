using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class EggGuard : MonoBehaviour
{
	[Header("Area")]
	[SerializeField]
	private PetArea petArea;

	[SerializeField]
	[Min(1f)]
	[Header("Speed")]
	private double moveSpeedPoints = 25.0;

	[SerializeField]
	[Min(1f)]
	private float fastApproachSpeedMultiplier = 1.4f;

	[Min(0f)]
	[SerializeField]
	private float fastApproachDistance = 12f;

	[Min(0.01f)]
	[SerializeField]
	private float minimumChaseSpeedAdvantage = 0.5f;

	[Header("Reaction")]
	[SerializeField]
	[Min(0f)]
	private float wakeUpDelay = 0.35f;

	[Min(0.1f)]
	[SerializeField]
	[Header("Movement")]
	private float rotationSpeed = 10f;

	[SerializeField]
	[Min(0.1f)]
	private float hitRadius = 1.6f;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private GameObject sleepingIndicator;

	[SerializeField]
	private GameObject alertIndicator;

	[Header("Player Knockback")]
	[Min(0f)]
	[SerializeField]
	private float knockbackForce = 12f;

	[Min(0.1f)]
	[SerializeField]
	private float knockbackUpwardForce = 6f;

	[Header("Egg Slots")]
	[SerializeField]
	private EggPickup eggPickupPrefab;

	[SerializeField]
	private Transform[] eggSlots;

	[SerializeField]
	private EggDefinition[] eggPool;

	[SerializeField]
	private bool generateEggsOnStart = true;

	private Transform target;
	private Vector3 homePosition;
	private Quaternion homeRotation;
	private bool returning;
	private bool chasing;
	private bool fastApproaching;
	private Coroutine wakeUpRoutine;
	private EggPickup[] spawnedEggs;
	private IGuardVictim victim;
	private bool zoneBoundsResolved;
	private bool hasZoneBounds;
	private float zoneMinZ;
	private float zoneMaxZ;

	private float MoveSpeed => SpeedManager.GetActualSpeedForPoints(moveSpeedPoints);

	public IReadOnlyList<Transform> EggSlots => eggSlots;
	public IReadOnlyList<EggDefinition> EggPool => eggPool;
	public EggPickup EggPickupPrefab => eggPickupPrefab;
	public PetArea Area => petArea;
	public double MoveSpeedPoints => moveSpeedPoints;
	public float KnockbackForce => knockbackForce > 0f ? knockbackForce : 12f;
	public float KnockbackUpwardForce => knockbackUpwardForce > 0f ? knockbackUpwardForce : 6f;
	public bool IsBusy => chasing || wakeUpRoutine != null;
	public IGuardVictim Victim => victim;

	private void Awake()
	{
		homePosition = transform.position;
		homeRotation = transform.rotation;
		if (animator == null) animator = GetComponentInChildren<Animator>();
		ApplyBalancedEggPool();
		SetAlertVisual(false);
	}

	private void ApplyBalancedEggPool()
	{
		EggBalanceCatalog balance = Resources.Load<EggBalanceCatalog>("EggBalanceCatalog");
		if (balance == null) return;
		var balanced = balance.GetEggs(petArea);
		if (balanced != null && balanced.Count > 0)
		{
			eggPool = new EggDefinition[balanced.Count];
			for (int i = 0; i < balanced.Count; i++) eggPool[i] = balanced[i];
		}
	}

	private void Start()
	{
		if (generateEggsOnStart) GenerateEggs();
	}

	private void Update()
	{
		if (chasing && target != null)
		{
			if (EggCarryController.Instance != null && target == EggCarryController.Instance.transform && !EggCarryController.Instance.IsCarryingStolenEgg)
			{
				ReturnToPost();
				return;
			}
			if (IsOutsideOwnZone(target.position))
			{
				ReturnToPost();
				return;
			}

			float speed = GetChaseSpeed();
			MoveTowards(target.position, speed);

			Vector3 diff = target.position - transform.position;
			diff.y = 0f;
			float hitR = hitRadius > 0.2f ? hitRadius : 1.6f;
			if (diff.sqrMagnitude <= hitR * hitR)
			{
				if (victim != null)
					victim.OnCaughtByGuard(this);
				else if (EggCarryController.Instance != null)
					EggCarryController.Instance.CaughtByGuard(this);
				ReturnToPost();
			}
		}
		else if (returning)
		{
			MoveTowards(homePosition, MoveSpeed * 1.2f);
			Vector3 d = homePosition - transform.position;
			d.y = 0f;
			if (d.sqrMagnitude < 0.05f)
			{
				transform.position = homePosition;
				transform.rotation = homeRotation;
				returning = false;
				SetMoving(0f);
				SetAlertVisual(false);
			}
		}
	}

	public void Alert(Transform player)
	{
		Alert(player, null);
	}

	public void Alert(Transform thief, IGuardVictim guardVictim)
	{
		if (thief == null) return;
		target = thief;
		victim = guardVictim;
		returning = false;
		SetAlertVisual(true);
		CancelWakeUp();
		if (wakeUpDelay > 0.01f)
			wakeUpRoutine = StartCoroutine(WakeUpAfterDelay());
		else
			chasing = true;
	}

	public void ReturnToPost()
	{
		CancelWakeUp();
		chasing = false;
		target = null;
		victim = null;
		returning = true;
		SetAlertVisual(false);
	}

	public bool IsOutsideOwnZone(Vector3 worldPosition)
	{
		if (EggCarryController.Instance != null && EggCarryController.Instance.SafeBoundary != null)
		{
			if (worldPosition.z <= EggCarryController.Instance.SafeBoundary.position.z)
				return true;
		}
		return false;
	}

	public void SetupEggSpawning(EggPickup pickupPrefab, Transform[] slots, EggDefinition[] pool)
	{
		eggPickupPrefab = pickupPrefab;
		eggSlots = slots;
		eggPool = pool;
	}

	[ContextMenu("Generate Eggs")]
	public void GenerateEggs()
	{
		ClearSpawnedEggs();
		if (eggSlots == null || eggSlots.Length == 0 || eggPool == null || eggPool.Length == 0) return;
		spawnedEggs = new EggPickup[eggSlots.Length];
		for (int i = 0; i < eggSlots.Length; i++)
		{
			EggDefinition def = eggPool[Random.Range(0, eggPool.Length)];
			SpawnEgg(i, def);
		}
	}

	public void RefreshEggs() => GenerateEggs();

	public bool HandleEggDelivered(EggPickup pickup, int slotIndex)
	{
		if (eggPool == null || eggPool.Length == 0 || eggSlots == null || slotIndex < 0 || slotIndex >= eggSlots.Length)
			return false;
		EggDefinition next = eggPool[Random.Range(0, eggPool.Length)];
		pickup.Setup(next, this, slotIndex, EggSizeSystem.RollRandomSize());
		return true;
	}

	private void ClearSpawnedEggs()
	{
		if (spawnedEggs == null) return;
		for (int i = 0; i < spawnedEggs.Length; i++)
		{
			if (spawnedEggs[i] != null) Destroy(spawnedEggs[i].gameObject);
		}
		spawnedEggs = null;
	}

	private void SpawnEgg(int slotIndex, EggDefinition definition)
	{
		if (eggSlots == null || slotIndex < 0 || slotIndex >= eggSlots.Length || eggSlots[slotIndex] == null) return;
		EggPickup pickup;
		if (eggPickupPrefab != null)
		{
			pickup = Instantiate(eggPickupPrefab, eggSlots[slotIndex].position, eggSlots[slotIndex].rotation);
		}
		else
		{
			GameObject go = new GameObject($"EggPickup_{slotIndex}");
			go.transform.SetPositionAndRotation(eggSlots[slotIndex].position, eggSlots[slotIndex].rotation);
			pickup = go.AddComponent<EggPickup>();
		}
		pickup.Setup(definition, this, slotIndex, EggSizeSystem.RollRandomSize());
		if (spawnedEggs != null && slotIndex < spawnedEggs.Length)
			spawnedEggs[slotIndex] = pickup;
	}

	private IEnumerator WakeUpAfterDelay()
	{
		yield return new WaitForSeconds(wakeUpDelay);
		chasing = true;
		wakeUpRoutine = null;
	}

	private float GetChaseSpeed()
	{
		float speed = MoveSpeed;
		if (victim != null && moveSpeedPoints >= victim.SpeedPoints)
			speed = Mathf.Max(speed, victim.ActualSpeed + minimumChaseSpeedAdvantage);
		else if (SpeedManager.Instance != null && moveSpeedPoints >= SpeedManager.Instance.SpeedPoints)
			speed = Mathf.Max(speed, SpeedManager.Instance.ActualSpeed + minimumChaseSpeedAdvantage);
		return speed;
	}

	private void CancelWakeUp()
	{
		if (wakeUpRoutine != null)
		{
			StopCoroutine(wakeUpRoutine);
			wakeUpRoutine = null;
		}
	}

	private void ResolveZoneBounds() { zoneBoundsResolved = true; }

	private void MoveTowards(Vector3 destination, float speed, float maxDistance = float.PositiveInfinity)
	{
		Vector3 dir = destination - transform.position;
		dir.y = 0f;
		float dist = dir.magnitude;
		if (dist < 0.01f) { SetMoving(0f); return; }
		dir /= dist;
		float step = Mathf.Min(dist, speed * Time.deltaTime, maxDistance);
		transform.position += dir * step;
		Quaternion targetRot = Quaternion.LookRotation(dir);
		transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, (rotationSpeed > 0f ? rotationSpeed : 10f) * Time.deltaTime);
		SetMoving(speed);
	}

	private void SetMoving(float speed)
	{
		if (animator == null || animator.runtimeAnimatorController == null) return;
		foreach (var p in animator.parameters)
		{
			if (p.type == AnimatorControllerParameterType.Float && (p.name == "HorizontalSpeed" || p.name == "Speed" || p.name == "MoveSpeed"))
				animator.SetFloat(p.name, speed);
			else if (p.type == AnimatorControllerParameterType.Bool && (p.name == "IsRunning" || p.name == "IsChasing"))
				animator.SetBool(p.name, speed > 0.1f);
		}
	}

	private void SetAlertVisual(bool alerted)
	{
		if (sleepingIndicator != null) sleepingIndicator.SetActive(!alerted);
		if (alertIndicator != null) alertIndicator.SetActive(alerted);
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(transform.position, hitRadius > 0f ? hitRadius : 1.6f);
	}
}
