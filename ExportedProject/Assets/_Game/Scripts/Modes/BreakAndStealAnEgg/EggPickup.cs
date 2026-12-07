using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class EggPickup : MonoBehaviour
	{
		private enum BreakState
		{
			Intact = 0,
			Charging = 1,
			Popped = 2
		}

		[SerializeField]
		private EggDefinition egg;

		[SerializeField]
		private GameObject visualRoot;

		[SerializeField]
		private EggGuard guard;

		[SerializeField]
		private PetArea petArea;

		[SerializeField]
		[Range(0.4f, 3f)]
		private float sizeMultiplier = 1f;

		[Range(0.4f, 3f)]
		[SerializeField]
		private float nestReferenceEggSize = 1f;

		private static readonly List<EggPickup> spawned = new List<EggPickup>();
		private bool reservedByBot;
		private bool brokenByBot;
		private bool isTutorialEgg;
		private BreakState state = BreakState.Intact;
		private long maxHealth = 5;
		private long health = 5;
		private float startLuck;
		private float chargeProgress;
		private int chargeHits;
		private float visualTop = 1.5f;
		private Transform visualTransform;
		private EggWhiteShell whiteShell;
		private EggHealthLabel healthLabel;
		private Tween hitTween;
		private Tween popTween;
		private GameObject chargeRays;
		private GameObject chargeSparkle;
		private Transform nest;
		private Vector3 nestBaseScale;
		private Vector3 nestBasePosition;

		public static IReadOnlyList<EggPickup> Spawned => spawned;
		public EggDefinition Egg => egg;
		public PetArea Area => petArea;
		public float SizeMultiplier => EggSizeSystem.Clamp(sizeMultiplier);
		public bool IsAvailable => state == BreakState.Intact;
		public EggGuard Guard => guard;
		public long Health => health;
		public long MaxHealth => maxHealth;
		public bool IsDamaged => health < maxHealth;
		public bool IsTutorialEgg => isTutorialEgg;
		public bool IsCharging => state == BreakState.Charging;
		public float CurrentLuck => startLuck;
		public float Radius => 1f * SizeMultiplier;
		public Vector3 TopPoint => transform.position + Vector3.up * visualTop;
		private Vector3 CenterPoint => transform.position + Vector3.up * (visualTop * 0.5f);
		public bool CanBeHit => state != BreakState.Popped;
		public bool IsFreeForBot => IsAvailable && !reservedByBot;

		public event Action<EggPickup, WildPet> Broken;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetRegistry() => spawned.Clear();

		private void Awake()
		{
			if (!spawned.Contains(this)) spawned.Add(this);
		}

		private void OnDestroy()
		{
			spawned.Remove(this);
		}

		public void Setup(EggDefinition definition, EggGuard assignedGuard, float instanceSize)
		{
			egg = definition;
			guard = assignedGuard;
			petArea = assignedGuard != null ? assignedGuard.Area : (definition != null ? definition.Area : PetArea.Forest);
			sizeMultiplier = EggSizeSystem.Clamp(instanceSize);
			state = BreakState.Intact;
			long tierMult = definition != null ? ((int)definition.Tier + 1) * 3L : 3L;
			long areaMult = ((int)petArea + 1) * 2L;
			maxHealth = Math.Max(3L, tierMult * areaMult);
			health = maxHealth;
			CreateVisual();
		}

		public void MakeTutorialEgg(long tutorialHealth)
		{
			isTutorialEgg = true;
			maxHealth = Math.Max(1L, tutorialHealth);
			health = maxHealth;
		}

		private void CreateVisual()
		{
			if (visualRoot != null)
			{
				for (int i = visualRoot.transform.childCount - 1; i >= 0; i--)
					Destroy(visualRoot.transform.GetChild(i).gameObject);
			}
			else
			{
				visualRoot = new GameObject("VisualRoot");
				visualRoot.transform.SetParent(transform, false);
			}
			if (egg != null)
			{
				GameObject vis = EggVisualFactory.CreateEgg(visualRoot.transform, egg, "EggMesh", true);
				if (vis != null)
				{
					vis.transform.localScale *= Mathf.Clamp(sizeMultiplier, 0.6f, 2f);
					visualTransform = vis.transform;
					visualTop = EggVisualFactory.GetTopLocalY(transform, vis, 1.5f);
				}
			}
		}

		private void OnValidate() { }
		private void FitNestToEgg() { }

		public bool TakeHit(int damage) => TakeHit((long)damage, transform.position, false);
		public bool TakeHit(int damage, Vector3 attackerPosition) => TakeHit((long)damage, attackerPosition, false);
		public bool TakeHit(long damage, Vector3 attackerPosition) => TakeHit(damage, attackerPosition, false);

		public bool TakeHit(long damage, Vector3 attackerPosition, bool byBot)
		{
			if (!CanBeHit) return false;
			long dmg = Math.Max(1L, damage);
			health = Math.Max(0L, health - dmg);

			if (FloatingTextPool.Instance != null && !byBot)
				FloatingTextPool.Instance.Spawn($"-{NumberFormatter.Format(dmg)} ({health}/{maxHealth})", Color.white);

			if (visualTransform != null)
				StartCoroutine(HitPunchRoutine());

			if (health <= 0L && state == BreakState.Intact)
			{
				brokenByBot = byBot;
				state = BreakState.Charging;
				StartCoroutine(ChargeAndPop());
			}
			return true;
		}

		private IEnumerator HitPunchRoutine()
		{
			if (visualTransform == null) yield break;
			Vector3 baseScale = visualTransform.localScale;
			visualTransform.localScale = baseScale * 0.88f;
			yield return new WaitForSeconds(0.07f);
			if (visualTransform != null) visualTransform.localScale = baseScale;
		}

		private IEnumerator ChargeAndPop()
		{
			float elapsed = 0f;
			while (elapsed < 0.35f)
			{
				elapsed += Time.deltaTime;
				if (visualTransform != null)
					visualTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(elapsed * 45f) * 14f);
				yield return null;
			}
			Pop(null, 1f);
		}

		private void Pop(EggBreakEffects fx, float effectSize)
		{
			state = BreakState.Popped;
			PetDefinition reward = egg != null ? egg.RollPet(petArea) : null;
			WildPet wild = null;
			if (reward != null)
			{
				wild = WildPet.Create(transform.parent, transform.position, reward, petArea, sizeMultiplier, egg != null ? egg.Tier : EggTier.Common, guard, 30f);
			}
			Broken?.Invoke(this, wild);
			Destroy(gameObject);
		}

		private Vector3 GetImpactPoint(Vector3 attackerPosition) => CenterPoint;
		private float GetEffectSize() => SizeMultiplier;
		private void PlayHitFeedback(EggBreakEffects fx) { }
		private void ShakeCameraIfNear(EggBreakEffects fx) { }
		public bool TryReserveForBot() { if (!IsFreeForBot) return false; reservedByBot = true; return true; }
		public void CancelBotReservation() => reservedByBot = false;
	}
}
