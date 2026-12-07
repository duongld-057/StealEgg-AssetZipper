using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class EggGuard : MonoBehaviour
	{
		private enum State { Patrol, React, Chase, Return }

		[Header("Area")]
		[SerializeField] private PetArea petArea;

		[Header("Speed")]
		[SerializeField] private double moveSpeedPoints = 25.0;
		[SerializeField] private float fastApproachSpeedMultiplier = 1.4f;
		[SerializeField] private float fastApproachDistance = 12f;
		[SerializeField] private float minimumChaseSpeedAdvantage = 0.5f;

		[Header("Reaction")]
		[SerializeField] private float reactionDelay = 0.35f;
		[SerializeField] private float patrolSpeed = 2.5f;
		[SerializeField] private float detectionRadius = 10f;
		[SerializeField] private float pickupAlertRadius = 20f;
		[SerializeField] private float zoneEdgePadding = 1f;

		[Header("Movement")]
		[SerializeField] private float rotationSpeed = 10f;
		[SerializeField] private float hitRadius = 1.6f;
		[SerializeField] private Animator animator;
		[SerializeField] private float walkAnimationSpeed = 1f;
		[SerializeField] private GameObject sleepingIndicator;
		[SerializeField] private GameObject alertIndicator;

		[Header("Player Knockback")]
		[SerializeField] private float knockbackForce = 12f;
		[SerializeField] private float knockbackUpwardForce = 6f;

		[Header("Egg Slots")]
		[SerializeField] private EggPickup eggPickupPrefab;
		[SerializeField] private Transform[] eggSlots;
		[SerializeField] private EggDefinition[] eggPool;
		[SerializeField] private bool generateEggsOnStart = true;
		[SerializeField] private int minEggCount = 3;
		[SerializeField] private int maxEggCount = 6;
		[SerializeField] private float eggSpacing = 3f;
		[SerializeField] private float replaceDelay = 5f;
		[SerializeField] private BoxCollider spawnArea;
		[SerializeField] private LayerMask groundMask = ~0;
		[SerializeField] private float tutorialEggEntranceOffset;
		[SerializeField] private float wildPetLifetime = 30f;
		[SerializeField] private float wildPetLifetimePerZone;

		private readonly List<EggPickup> eggs = new List<EggPickup>();
		private readonly List<WildPet> wildPets = new List<WildPet>();
		private EggPickup tutorialEgg;
		private WildPet tutorialPet;
		private State state = State.Patrol;
		private Transform target;
		private IGuardVictim victim;
		private Vector3 homePosition;
		private Quaternion homeRotation;
		private Coroutine reactionRoutine;

		private float MoveSpeed => SpeedManager.GetActualSpeedForPoints(moveSpeedPoints);
		public PetArea Area => petArea;
		public double MoveSpeedPoints => moveSpeedPoints;
		public float KnockbackForce => knockbackForce > 0f ? knockbackForce : 12f;
		public float KnockbackUpwardForce => knockbackUpwardForce > 0f ? knockbackUpwardForce : 6f;
		public bool IsBusy => state == State.Chase || state == State.React;
		public IGuardVictim Victim => victim;

		private void Awake()
		{
			homePosition = transform.position;
			homeRotation = transform.rotation;
			if (animator == null) animator = GetComponentInChildren<Animator>();
			EggBalanceCatalog balance = Resources.Load<EggBalanceCatalog>("BreakAndStealAnEgg/EggBalanceCatalog") ?? Resources.Load<EggBalanceCatalog>("EggBalanceCatalog");
			if (balance != null)
			{
				var list = balance.GetEggs(petArea);
				if (list != null && list.Count > 0)
				{
					eggPool = new EggDefinition[list.Count];
					for (int i = 0; i < list.Count; i++) eggPool[i] = list[i];
				}
			}
			SetAlertVisual(false);
		}

		private void Start()
		{
			if (generateEggsOnStart) GenerateEggs();
		}

		private void Update()
		{
			if (state == State.Chase && target != null)
			{
				if (EggCarryController.Instance != null && target == EggCarryController.Instance.transform && !EggCarryController.Instance.IsCarryingWildPet)
				{
					ReturnToPost();
					return;
				}
				if (EggCarryController.Instance != null && EggCarryController.Instance.SafeBoundary != null && target.position.z <= EggCarryController.Instance.SafeBoundary.position.z)
				{
					ReturnToPost();
					return;
				}

				float spd = MoveSpeed;
				if (SpeedManager.Instance != null && moveSpeedPoints >= SpeedManager.Instance.SpeedPoints)
					spd = Mathf.Max(spd, SpeedManager.Instance.ActualSpeed + minimumChaseSpeedAdvantage);

				MoveTowards(target.position, spd);
				Vector3 diff = target.position - transform.position;
				diff.y = 0f;
				float hr = hitRadius > 0.2f ? hitRadius : 1.6f;
				if (diff.sqrMagnitude <= hr * hr)
				{
					if (victim != null) victim.OnCaughtByGuard(this);
					else if (EggCarryController.Instance != null) EggCarryController.Instance.CaughtByGuard(this);
					ReturnToPost();
				}
			}
			else if (state == State.Return)
			{
				MoveTowards(homePosition, MoveSpeed * 1.2f);
				Vector3 d = homePosition - transform.position;
				d.y = 0f;
				if (d.sqrMagnitude < 0.05f)
				{
					transform.SetPositionAndRotation(homePosition, homeRotation);
					state = State.Patrol;
					SetMoving(0f);
					SetAlertVisual(false);
				}
			}
		}

		public void Alert(Transform thief, IGuardVictim guardVictim = null)
		{
			if (thief == null) return;
			target = thief;
			victim = guardVictim;
			SetAlertVisual(true);
			if (reactionRoutine != null) StopCoroutine(reactionRoutine);
			if (reactionDelay > 0.01f)
			{
				state = State.React;
				reactionRoutine = StartCoroutine(StartChaseAfterReaction());
			}
			else
			{
				state = State.Chase;
			}
		}

		public void ReturnToPost()
		{
			if (reactionRoutine != null) { StopCoroutine(reactionRoutine); reactionRoutine = null; }
			target = null;
			victim = null;
			state = State.Return;
			SetAlertVisual(false);
		}

		public void GenerateEggs()
		{
			if (eggPool == null || eggPool.Length == 0) return;
			if (eggSlots != null && eggSlots.Length > 0)
			{
				for (int i = 0; i < eggSlots.Length; i++)
				{
					if (eggSlots[i] != null) SpawnEggAt(eggSlots[i].position, eggSlots[i].rotation);
				}
			}
			else if (spawnArea != null)
			{
				int count = Mathf.Clamp(minEggCount > 0 ? minEggCount : 4, 1, 12);
				Bounds b = spawnArea.bounds;
				for (int i = 0; i < count; i++)
				{
					Vector3 pos = new Vector3(Random.Range(b.min.x + 1f, b.max.x - 1f), b.min.y, Random.Range(b.min.z + 1f, b.max.z - 1f));
					SpawnEggAt(pos, Quaternion.identity);
				}
			}
		}

		private void SpawnEggAt(Vector3 pos, Quaternion rot)
		{
			if (eggPool == null || eggPool.Length == 0) return;
			EggPickup pickup;
			if (eggPickupPrefab != null)
				pickup = Instantiate(eggPickupPrefab, pos, rot);
			else
			{
				GameObject go = new GameObject("BreakableEgg");
				go.transform.SetPositionAndRotation(pos, rot);
				pickup = go.AddComponent<EggPickup>();
			}
			EggDefinition def = eggPool[Random.Range(0, eggPool.Length)];
			pickup.Setup(def, this, EggSizeSystem.RollRandomSize());
			pickup.Broken += OnEggBroken;
			eggs.Add(pickup);
		}

		private void OnEggBroken(EggPickup egg, WildPet wild)
		{
			eggs.Remove(egg);
			if (wild != null) wildPets.Add(wild);
			StartCoroutine(ReplaceAfterDelay(egg != null ? egg.transform.position : homePosition));
		}

		private IEnumerator ReplaceAfterDelay(Vector3 pos)
		{
			yield return new WaitForSeconds(replaceDelay > 0.5f ? replaceDelay : 5f);
			SpawnEggAt(pos, Quaternion.identity);
		}

		private IEnumerator StartChaseAfterReaction()
		{
			yield return new WaitForSeconds(reactionDelay);
			state = State.Chase;
			reactionRoutine = null;
		}

		private void MoveTowards(Vector3 destination, float speed)
		{
			Vector3 dir = destination - transform.position;
			dir.y = 0f;
			float dist = dir.magnitude;
			if (dist < 0.01f) { SetMoving(0f); return; }
			dir /= dist;
			transform.position += dir * Mathf.Min(dist, speed * Time.deltaTime);
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), (rotationSpeed > 0f ? rotationSpeed : 10f) * Time.deltaTime);
			SetMoving(speed);
		}

		private void SetMoving(float speed)
		{
			if (animator == null || animator.runtimeAnimatorController == null) return;
			foreach (var p in animator.parameters)
			{
				if (p.type == AnimatorControllerParameterType.Float && (p.name == "HorizontalSpeed" || p.name == "Speed" || p.name == "MoveSpeed"))
					animator.SetFloat(p.name, speed);
			}
		}

		private void SetAlertVisual(bool alerted)
		{
			if (sleepingIndicator != null) sleepingIndicator.SetActive(!alerted);
			if (alertIndicator != null) alertIndicator.SetActive(alerted);
		}
	}
}
