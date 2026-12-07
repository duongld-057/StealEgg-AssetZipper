using System;
using UnityEngine;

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

	private EggPickup stolenSource;
	private EggDefinition heldEgg;
	private PetArea heldArea;
	private float heldSizeMultiplier = 1f;
	private GameObject heldVisual;
	private bool inventorySubscribed;
	private bool hasCarryBoolParam;

	public static EggCarryController Instance { get; private set; }

	public bool IsCarryingStolenEgg => stolenSource != null && heldEgg != null;
	public bool IsHoldingInventoryEgg => stolenSource == null && heldEgg != null;
	public EggDefinition HeldEgg => heldEgg;
	public PetArea HeldArea => heldArea;
	public float HeldSizeMultiplier => heldSizeMultiplier;
	public Transform SafeBoundary => safeBoundary;

	public event Action<EggDefinition> StolenEggPickedUp;
	public event Action<EggDefinition, int> StolenEggSecured;
	public event Action StolenEggLost;

	private void Awake()
	{
		Instance = this;
		if (animator == null) animator = GetComponentInChildren<Animator>();
		if (animator != null && animator.runtimeAnimatorController != null && !string.IsNullOrEmpty(carryBoolName))
		{
			foreach (var p in animator.parameters)
			{
				if (p.name == carryBoolName && p.type == AnimatorControllerParameterType.Bool)
					hasCarryBoolParam = true;
			}
		}
	}

	private void Start()
	{
		TrySubscribeToInventory();
	}

	private void Update()
	{
		if (!inventorySubscribed) TrySubscribeToInventory();

		if (IsCarryingStolenEgg && safeBoundary != null)
		{
			if (transform.position.z <= safeBoundary.position.z)
			{
				SecureStolenEgg();
			}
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

	public bool TrySteal(EggPickup source, EggDefinition egg)
	{
		if (source == null || egg == null || IsCarryingStolenEgg) return false;
		if (EggInventory.Instance != null && !EggInventory.Instance.HasFreeSlot()) return false;

		stolenSource = source;
		heldEgg = egg;
		heldArea = source.Area;
		heldSizeMultiplier = source.SizeMultiplier;
		CreateVisual();
		SetCarryAnimation(true);
		if (EggGameHud.Instance != null) EggGameHud.Instance.SetRunning(true);
		StolenEggPickedUp?.Invoke(egg);
		return true;
	}

	public void SecureStolenEgg()
	{
		if (!IsCarryingStolenEgg) return;
		EggPickup src = stolenSource;
		EggDefinition egg = heldEgg;
		PetArea area = heldArea;
		float sz = heldSizeMultiplier;

		stolenSource = null;
		heldEgg = null;
		ClearVisual();
		SetCarryAnimation(false);
		if (EggGameHud.Instance != null)
		{
			EggGameHud.Instance.SetRunning(false);
			EggGameHud.Instance.ShowSecured(egg);
		}

		int slot = EggInventory.Instance != null ? EggInventory.Instance.TryAdd(egg, area, sz) : -1;
		if (src != null) src.CompleteDelivery();
		StolenEggSecured?.Invoke(egg, slot);
	}

	public void CaughtByGuard(EggGuard guard)
	{
		if (guard != null && ThirdPersonController.Instance != null)
		{
			ThirdPersonController.Instance.ApplyGuardKnockback(guard.KnockbackForce, guard.KnockbackUpwardForce);
			if (SpeedManager.Instance != null)
				SpeedManager.Instance.ShowGuardSpeedRewardOffer(guard.MoveSpeedPoints);
		}
		CancelStolenEgg(true);
	}

	public void ClearHandsForNight()
	{
		CancelStolenEgg(false);
	}

	private void CancelStolenEgg(bool dropAtPlayer = false)
	{
		if (!IsCarryingStolenEgg) return;
		EggPickup src = stolenSource;
		stolenSource = null;
		heldEgg = null;
		ClearVisual();
		SetCarryAnimation(false);
		if (EggGameHud.Instance != null) EggGameHud.Instance.SetRunning(false);
		if (src != null)
		{
			if (dropAtPlayer) src.DropAfterFailedTheft(transform.position);
			else src.ResetAfterFailedTheft();
		}
		StolenEggLost?.Invoke();
	}

	public bool TryConsumeSelectedEgg(out EggDefinition egg) => TryConsumeSelectedEgg(out egg, out _, out _);

	public bool TryConsumeSelectedEgg(out EggDefinition egg, out PetArea area) => TryConsumeSelectedEgg(out egg, out area, out _);

	public bool TryConsumeSelectedEgg(out EggDefinition egg, out PetArea area, out float sizeMultiplier)
	{
		egg = null;
		area = PetArea.Forest;
		sizeMultiplier = 1f;
		if (IsCarryingStolenEgg || EggInventory.Instance == null) return false;
		EggInventory.Entry sel = EggInventory.Instance.SelectedEntry;
		if (sel == null || !sel.IsEgg) return false;
		egg = sel.egg;
		area = sel.area;
		sizeMultiplier = sel.eggSizeMultiplier;
		EggInventory.Instance.RemoveQuickAt(EggInventory.Instance.SelectedIndex);
		return true;
	}

	private void OnSelectionChanged(int index)
	{
		if (IsCarryingStolenEgg) return;
		EggInventory.Entry sel = EggInventory.Instance != null ? EggInventory.Instance.SelectedEntry : null;
		if (sel != null && sel.IsEgg)
		{
			heldEgg = sel.egg;
			heldArea = sel.area;
			heldSizeMultiplier = sel.eggSizeMultiplier;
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
		if (heldVisual != null)
		{
			float s = Mathf.Clamp(heldSizeMultiplier, 0.4f, 1.5f);
			heldVisual.transform.localScale *= s;
		}
	}

	private void ClearVisual()
	{
		if (heldVisual != null)
		{
			Destroy(heldVisual);
			heldVisual = null;
		}
	}

	private void SetCarryAnimation(bool value)
	{
		if (animator != null && hasCarryBoolParam)
			animator.SetBool(carryBoolName, value);
	}
}
