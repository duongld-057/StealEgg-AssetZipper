using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class WildPet : InteractionTrigger
	{
		private static readonly List<WildPet> active = new List<WildPet>();

		private PetDefinition pet;
		private PetArea area;
		private float sizeMultiplier = 1f;
		private EggTier sourceTier;
		private EggGuard guard;
		private Transform worldParent;
		private float expiresAt;
		private Transform visualRoot;
		private WildPetLabel label;
		private float visualTop = 1.2f;
		private bool carried;
		private bool finished;
		private bool botLoot;
		private Tween idleTween;
		private Tween finishTween;
		private GameObject sparkleEffect;

		public static IReadOnlyList<WildPet> Active => active;
		public PetDefinition Pet => pet;
		public PetArea Area => area;
		public float SizeMultiplier => sizeMultiplier;
		public EggTier SourceTier => sourceTier;
		public EggGuard Guard => guard;
		public bool IsCarried => carried;
		public bool IsAvailable => !carried && !finished;
		public bool IsBotLoot => botLoot;
		public float RemainingSeconds => Mathf.Max(0f, expiresAt - Time.time);
		public float VisualTop => visualTop;
		public double IncomePerSecond => pet != null ? pet.IncomePerSecond * EggSizeSystem.GetStatMultiplier(sizeMultiplier) : 0.0;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetRegistry() => active.Clear();

		public static WildPet Create(Transform parent, Vector3 position, PetDefinition definition, PetArea petArea, float size, EggTier tier, EggGuard owner, float lifetimeSeconds, float revealHeight = -1f)
		{
			GameObject go = new GameObject(definition != null ? $"WildPet_{definition.DisplayName}" : "WildPet");
			if (parent != null) go.transform.SetParent(parent, true);
			go.transform.position = position;

			WildPet wp = go.AddComponent<WildPet>();
			wp.pet = definition;
			wp.area = petArea;
			wp.sizeMultiplier = EggSizeSystem.Clamp(size);
			wp.sourceTier = tier;
			wp.guard = owner;
			wp.worldParent = parent;
			wp.expiresAt = Time.time + Mathf.Max(10f, lifetimeSeconds);
			wp.detectionRadius = 3f;
			wp.autoFindPlayer = true;
			wp.characterName = definition != null ? $"Grab {definition.DisplayName}" : "Grab Pet";
			wp.price = 0;

			GameObject vis = PetVisualFactory.Create(go.transform, definition, "WildPetVisual", wp.sizeMultiplier);
			if (vis != null) wp.visualRoot = vis.transform;

			active.Add(wp);
			return wp;
		}

		private void OnDestroy()
		{
			active.Remove(this);
		}

		protected override void Update()
		{
			if (finished) return;
			if (Time.time >= expiresAt)
			{
				if (carried && EggCarryController.Instance != null)
					EggCarryController.Instance.HandleCarriedWildPetExpired(this);
				Finish();
				return;
			}
			if (carried) return;
			if (visualRoot != null)
				visualRoot.Rotate(0f, 45f * Time.deltaTime, 0f);
			base.Update();
		}

		public override void OnInteractionCompleted()
		{
			if (!IsAvailable || EggCarryController.Instance == null) return;
			if (EggCarryController.Instance.TryPickUpWildPet(this))
			{
				if (InteractionPanel.Instance != null && InteractionPanel.Instance.IsActiveForTrigger(this))
					InteractionPanel.Instance.Hide();
				if (guard != null && ThirdPersonController.Instance != null)
					guard.Alert(ThirdPersonController.Instance.transform);
				base.OnInteractionCompleted();
			}
		}

		public void AttachToCarrier(Transform carrierPoint, Vector3 offset)
		{
			carried = true;
			transform.SetParent(carrierPoint, false);
			transform.localPosition = offset;
			transform.localRotation = Quaternion.identity;
		}

		public void DropAt(Vector3 position)
		{
			carried = false;
			transform.SetParent(worldParent, true);
			transform.position = position;
		}

		public void Finish()
		{
			if (finished) return;
			finished = true;
			active.Remove(this);
			Destroy(gameObject);
		}
	}
}
