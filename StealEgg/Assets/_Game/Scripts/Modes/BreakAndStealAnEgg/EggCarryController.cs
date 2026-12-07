using System;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class EggCarryController : MonoBehaviour
	{
		[SerializeField]
		private Transform carryPoint;

		[SerializeField]
		private Animator animator;

		[SerializeField]
		private string carryBoolName;

		[SerializeField]
		private Transform safeBoundary;

		[SerializeField]
		private float backShiftPerSize;

		private WildPet carriedPet;
		private EggDefinition heldEgg;
		private PetArea heldArea;
		private float heldSizeMultiplier = 1f;
		private GameObject heldVisual;
		private bool inventorySubscribed;
		private bool hasCarryBool;

		public static EggCarryController Instance { get; private set; }
		public bool IsCarryingWildPet => carriedPet != null;
		public WildPet CarriedWildPet => carriedPet;
		public bool IsHoldingInventoryEgg => carriedPet == null && heldEgg != null;
		public EggDefinition HeldEgg => heldEgg;
		public PetArea HeldArea => heldArea;
		public float HeldSizeMultiplier => heldSizeMultiplier;
		public Transform SafeBoundary => safeBoundary;

		public event Action<WildPet> WildPetPickedUp;
		public event Action<PetCollection.PetRecord, int> WildPetSecured;
		public event Action WildPetLost;

		private void Awake()
		{
			Instance = this;
			if (animator == null) animator = GetComponentInChildren<Animator>();
			if (animator != null && animator.runtimeAnimatorController != null && !string.IsNullOrEmpty(carryBoolName))
			{
				foreach (var p in animator.parameters)
					if (p.name == carryBoolName && p.type == AnimatorControllerParameterType.Bool) hasCarryBool = true;
			}
		}

		private void Start() => TrySubscribeToInventory();

		private void Update()
		{
			if (!inventorySubscribed) TrySubscribeToInventory();
			if (IsCarryingWildPet && safeBoundary != null)
			{
				if (transform.position.z <= safeBoundary.position.z)
					SecureWildPet();
			}
		}

		private void OnDestroy()
		{
			if (EggInventory.Instance != null && inventorySubscribed)
				EggInventory.Instance.SelectionChanged -= OnSelectionChanged;
			if (Instance == this) Instance = null;
		}

		private void TrySubscribeToInventory()
		{
			if (inventorySubscribed || EggInventory.Instance == null) return;
			EggInventory.Instance.SelectionChanged += OnSelectionChanged;
			inventorySubscribed = true;
			OnSelectionChanged(EggInventory.Instance.SelectedIndex);
		}

		public bool TryPickUpWildPet(WildPet pet)
		{
			if (pet == null || IsCarryingWildPet) return false;
			carriedPet = pet;
			ClearVisual();
			Transform parent = carryPoint != null ? carryPoint : transform;
			pet.AttachToCarrier(parent, GetCarryOffset(pet));
			SetCarryAnimation(true);
			if (EggGameHud.Instance != null) EggGameHud.Instance.SetRunning(true);
			WildPetPickedUp?.Invoke(pet);
			return true;
		}

		private Vector3 GetCarryOffset(WildPet pet) => new Vector3(0f, 0f, -backShiftPerSize * (pet != null ? pet.SizeMultiplier : 1f));

		public void SecureWildPet()
		{
			if (!IsCarryingWildPet) return;
			WildPet wp = carriedPet;
			carriedPet = null;
			ReleaseHands();
			if (EggGameHud.Instance != null) EggGameHud.Instance.SetRunning(false);

			PetCollection.PetRecord rec = null;
			if (wp != null && wp.Pet != null && PetCollection.Instance != null)
			{
				rec = PetCollection.Instance.Add(wp.Pet, wp.Area, wp.SizeMultiplier, true);
				if (FloatingTextPool.Instance != null)
					FloatingTextPool.Instance.Spawn($"Secured {wp.Pet.DisplayName}!", Color.yellow);
			}
			if (wp != null) wp.Finish();
			WildPetSecured?.Invoke(rec, -1);
		}

		public void CaughtByGuard(EggGuard guard)
		{
			if (guard != null && ThirdPersonController.Instance != null)
			{
				ThirdPersonController.Instance.ApplyGuardKnockback(guard.KnockbackForce, guard.KnockbackUpwardForce);
				if (SpeedManager.Instance != null)
					SpeedManager.Instance.ShowGuardSpeedRewardOffer(guard.MoveSpeedPoints);
			}
			DropCarriedPet(transform.position);
		}

		public void HandleCarriedWildPetExpired(WildPet pet)
		{
			if (carriedPet == pet)
			{
				carriedPet = null;
				ReleaseHands();
				if (EggGameHud.Instance != null) EggGameHud.Instance.SetRunning(false);
				WildPetLost?.Invoke();
			}
		}

		private void DropCarriedPet(Vector3 position)
		{
			if (carriedPet == null) return;
			WildPet wp = carriedPet;
			carriedPet = null;
			wp.DropAt(position);
			ReleaseHands();
			if (EggGameHud.Instance != null) EggGameHud.Instance.SetRunning(false);
			WildPetLost?.Invoke();
		}

		private void ReleaseHands()
		{
			ClearVisual();
			SetCarryAnimation(false);
		}

		public bool TryConsumeSelectedEgg(out EggDefinition egg) => TryConsumeSelectedEgg(out egg, out _, out _);
		public bool TryConsumeSelectedEgg(out EggDefinition egg, out PetArea area) => TryConsumeSelectedEgg(out egg, out area, out _);

		public bool TryConsumeSelectedEgg(out EggDefinition egg, out PetArea area, out float sizeMultiplier)
		{
			egg = null; area = PetArea.Forest; sizeMultiplier = 1f;
			if (IsCarryingWildPet || EggInventory.Instance == null) return false;
			EggInventory.Entry sel = EggInventory.Instance.SelectedEntry;
			if (sel == null || !sel.IsEgg) return false;
			egg = sel.egg; area = sel.area; sizeMultiplier = sel.eggSizeMultiplier;
			EggInventory.Instance.RemoveQuickAt(EggInventory.Instance.SelectedIndex);
			return true;
		}

		private void OnSelectionChanged(int index)
		{
			if (IsCarryingWildPet) return;
			EggInventory.Entry sel = EggInventory.Instance != null ? EggInventory.Instance.SelectedEntry : null;
			if (sel != null && sel.IsEgg)
			{
				heldEgg = sel.egg; heldArea = sel.area; heldSizeMultiplier = sel.eggSizeMultiplier;
				CreateVisual();
				SetCarryAnimation(true);
			}
			else
			{
				heldEgg = null;
				ClearVisual();
				SetCarryAnimation(false);
			}
		}

		private void CreateVisual()
		{
			ClearVisual();
			if (heldEgg == null) return;
			Transform parent = carryPoint != null ? carryPoint : transform;
			heldVisual = EggVisualFactory.CreateEgg(parent, heldEgg, "HeldEggVisual", false);
		}

		private void ClearVisual()
		{
			if (heldVisual != null) { Destroy(heldVisual); heldVisual = null; }
		}

		private void SetCarryAnimation(bool value)
		{
			if (animator != null && hasCarryBool) animator.SetBool(carryBoolName, value);
		}
	}
}
