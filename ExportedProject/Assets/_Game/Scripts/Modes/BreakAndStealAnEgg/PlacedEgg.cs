using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class PlacedEgg : InteractionTrigger
	{
		[SerializeField]
		private EggDefinition egg;

		[SerializeField]
		private PetArea petArea;

		[SerializeField]
		private EggPen owner;

		[SerializeField]
		private Transform shakeTarget;

		[SerializeField]
		private long hatchReadyUnixSeconds;

		[SerializeField]
		private long adminAbuseBoostEndUtcTicks;

		[Range(0.4f, 3f)]
		[SerializeField]
		private float sizeMultiplier = 1f;

		[SerializeField]
		private float firstShakeDelay = 0.2f;

		[SerializeField]
		private float shakeInterval = 2f;

		[SerializeField]
		private float shakeDuration = 0.4f;

		[SerializeField]
		private float shakeAngle = 10f;

		private Tween shakeTween;
		private Tween revealTween;
		private EggWorldLabel worldLabel;
		private bool isOpening;
		private bool wasReady;
		private long lastDisplayedRemaining = -1;

		public EggDefinition Egg => egg;
		public PetArea Area => petArea;
		public long HatchReadyUnixSeconds => hatchReadyUnixSeconds;
		public long AdminAbuseBoostEndUtcTicks => adminAbuseBoostEndUtcTicks;
		public float SizeMultiplier => EggSizeSystem.Clamp(sizeMultiplier);
		public bool IsOpening => isOpening;
		public long RemainingSeconds => Math.Max(0L, hatchReadyUnixSeconds - EggGameTime.CurrentUnixSeconds);
		public bool IsReady => RemainingSeconds <= 0L;

		public static event Action<PlacedEgg> AnyOpeningStarted;

		public static PlacedEgg Create(Transform parent, Vector3 position, EggDefinition definition, Material dirtMaterial)
		{
			return Create(null, parent, position, definition, definition != null ? definition.Area : PetArea.Forest, dirtMaterial, 0L, 1f, 0L);
		}

		public static PlacedEgg Create(EggPen pen, Transform parent, Vector3 position, EggDefinition definition, PetArea area, Material dirtMaterial, long readyAtUnixSeconds = 0L, float sizeMultiplier = 0.4f)
		{
			return Create(pen, parent, position, definition, area, dirtMaterial, readyAtUnixSeconds, sizeMultiplier, 0L);
		}

		internal static PlacedEgg Create(EggPen pen, Transform parent, Vector3 position, EggDefinition definition, PetArea area, Material dirtMaterial, long readyAtUnixSeconds, float sizeMultiplier, long adminAbuseBoostEndUtcTicks)
		{
			GameObject go = new GameObject(definition != null ? $"PlacedEgg_{definition.DisplayName}" : "PlacedEgg");
			if (parent != null) go.transform.SetParent(parent, true);
			go.transform.position = position;

			PlacedEgg pe = go.AddComponent<PlacedEgg>();
			pe.egg = definition;
			pe.petArea = area;
			pe.owner = pen;
			pe.sizeMultiplier = EggSizeSystem.Clamp(sizeMultiplier);
			pe.hatchReadyUnixSeconds = readyAtUnixSeconds > 0L ? readyAtUnixSeconds : EggGameTime.CurrentUnixSeconds + (long)(definition != null ? definition.HatchDurationSeconds : 10f);
			pe.adminAbuseBoostEndUtcTicks = adminAbuseBoostEndUtcTicks;
			pe.detectionRadius = 3f;
			pe.autoFindPlayer = true;
			pe.characterName = pe.GetInteractionName();

			EggVisualFactory.CreateDirt(go.transform, dirtMaterial);
			GameObject vis = EggVisualFactory.CreateEgg(go.transform, definition, "EggVisual", true);
			if (vis != null)
			{
				vis.transform.localScale *= Mathf.Clamp(pe.sizeMultiplier, 0.6f, 2f);
				pe.shakeTarget = vis.transform;
			}

			if (pen != null)
			{
				pe.worldLabel = pen.CreateWorldLabel(go.transform);
				if (pe.worldLabel != null)
				{
					pe.worldLabel.transform.localPosition = new Vector3(0f, EggVisualFactory.GetTopLocalY(go.transform, vis, 1.4f) + 0.4f, 0f);
					pe.worldLabel.Bind(pe);
				}
			}

			return pe;
		}

		public void SetOwner(EggPen pen) => owner = pen;

		public void SetHatchReadyTime(long unixSeconds)
		{
			hatchReadyUnixSeconds = unixSeconds;
			if (owner != null) owner.SavePlacedEggs();
		}

		public void ApplyDoubleHatchSpeed()
		{
			long rem = RemainingSeconds;
			if (rem > 1L)
			{
				hatchReadyUnixSeconds = EggGameTime.CurrentUnixSeconds + rem / 2L;
			}
		}

		internal bool ApplyAdminAbuseGrowthBoost() => false;

		protected override void Start()
		{
			base.Start();
			characterName = GetInteractionName();
		}

		protected override void Update()
		{
			if (isOpening) return;

			if (IsReady && !wasReady)
			{
				wasReady = true;
				BeginShaking();
			}
			if (wasReady && shakeTarget != null)
			{
				float wobble = Mathf.Sin(Time.time * 8f) * shakeAngle;
				shakeTarget.localRotation = Quaternion.Euler(0f, 0f, wobble);
			}

			if (!IsReady)
			{
				if (playerInside)
				{
					playerInside = false;
					OnPlayerExit();
				}
				return;
			}
			base.Update();
		}

		public override void OnInteractionCompleted()
		{
			TryOpen();
		}

		public bool TryOpen()
		{
			if (isOpening || !IsReady || egg == null) return false;
			isOpening = true;
			if (InteractionPanel.Instance != null && InteractionPanel.Instance.IsActiveForTrigger(this))
				InteractionPanel.Instance.Hide();
			AnyOpeningStarted?.Invoke(this);
			PetDefinition reward = egg.RollPet(petArea);
			StartCoroutine(RevealPet(reward));
			return true;
		}

		private IEnumerator RevealPet(PetDefinition reward)
		{
			float elapsed = 0f;
			Vector3 baseScale = shakeTarget != null ? shakeTarget.localScale : Vector3.one;
			while (elapsed < 0.45f)
			{
				elapsed += Time.deltaTime;
				if (shakeTarget != null)
				{
					float t = elapsed / 0.45f;
					shakeTarget.localScale = baseScale * (1f + Mathf.Sin(t * Mathf.PI) * 0.35f);
					shakeTarget.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 40f) * 18f);
				}
				yield return null;
			}

			if (reward != null && PetCollection.Instance != null)
			{
				PetCollection.Instance.Add(reward, petArea, sizeMultiplier, true);
				if (FloatingTextPool.Instance != null)
					FloatingTextPool.Instance.Spawn($"Hatched {reward.DisplayName}!", Color.yellow);
			}

			if (owner != null) owner.OpenPlacedEgg(this);
			Destroy(gameObject);
		}

		private void OnDestroy()
		{
			if (InteractionPanel.Instance != null && InteractionPanel.Instance.IsActiveForTrigger(this))
				InteractionPanel.Instance.Hide();
		}

		private void BeginShaking() { }

		private string GetInteractionName() => egg != null ? $"Hatch {egg.DisplayName}" : "Hatch Egg";
	}
}
