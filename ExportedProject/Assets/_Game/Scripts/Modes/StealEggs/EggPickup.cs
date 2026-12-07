using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class EggPickup : InteractionTrigger
{
	[SerializeField]
	private EggDefinition egg;

	[SerializeField]
	private GameObject visualRoot;

	[SerializeField]
	private EggGuard guard;

	[SerializeField]
	private int guardSlotIndex;

	[SerializeField]
	private PetArea petArea;

	[SerializeField]
	[Range(0.4f, 3f)]
	private float sizeMultiplier = 1f;

	[Min(0f)]
	[SerializeField]
	private float respawnDelay = 4f;

	private static readonly List<EggPickup> spawned = new List<EggPickup>();
	private bool available = true;
	private bool reservedByBot;
	private GameObject nest;
	private Vector3 homePosition;
	private Coroutine respawnRoutine;

	public static IReadOnlyList<EggPickup> Spawned => spawned;
	public EggDefinition Egg => egg;
	public PetArea Area => petArea;
	public float SizeMultiplier => EggSizeSystem.Clamp(sizeMultiplier);
	public bool IsAvailable => available;
	public EggGuard Guard => guard;
	public bool IsFreeForBot => available && !reservedByBot;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetRegistry() => spawned.Clear();

	private void Awake()
	{
		homePosition = transform.position;
		if (!spawned.Contains(this)) spawned.Add(this);
	}

	private void OnDestroy()
	{
		spawned.Remove(this);
	}

	public bool TryReserveForBot()
	{
		if (!IsFreeForBot) return false;
		reservedByBot = true;
		return true;
	}

	public void CancelBotReservation() => reservedByBot = false;

	public bool BotSteal(IGuardVictim thief)
	{
		if (!available) return false;
		SetAvailable(false);
		reservedByBot = false;
		if (guard != null && thief != null) guard.Alert(thief.Transform, thief);
		return true;
	}

	public void CompleteBotDelivery() => CompleteDelivery();
	public void CancelBotTheft() => ResetAfterFailedTheft();

	public void Setup(EggDefinition definition, EggGuard assignedGuard, int slotIndex, float instanceSize)
	{
		egg = definition;
		guard = assignedGuard;
		guardSlotIndex = slotIndex;
		petArea = assignedGuard != null ? assignedGuard.Area : (definition != null ? definition.Area : PetArea.Forest);
		sizeMultiplier = EggSizeSystem.Clamp(instanceSize);
		homePosition = transform.position;
		characterName = definition != null ? definition.DisplayName : "Egg";
		price = 0;
		CreateVisual();
		SetAvailable(true);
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
			if (vis != null) vis.transform.localScale *= Mathf.Clamp(sizeMultiplier, 0.6f, 2f);
		}
	}

	protected override void Start()
	{
		base.Start();
		if (egg != null)
		{
			characterName = egg.DisplayName;
			if (visualRoot == null || visualRoot.transform.childCount == 0) CreateVisual();
		}
	}

	protected override void Update()
	{
		if (!available)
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
		if (!available || egg == null || EggCarryController.Instance == null) return;
		if (EggCarryController.Instance.TrySteal(this, egg))
		{
			SetAvailable(false);
			if (InteractionPanel.Instance != null && InteractionPanel.Instance.IsActiveForTrigger(this))
				InteractionPanel.Instance.Hide();
			if (guard != null && ThirdPersonController.Instance != null)
				guard.Alert(ThirdPersonController.Instance.transform);
			base.OnInteractionCompleted();
		}
	}

	public void CompleteDelivery()
	{
		if (guard != null && guard.HandleEggDelivered(this, guardSlotIndex))
			return;
		if (respawnRoutine != null) StopCoroutine(respawnRoutine);
		respawnRoutine = StartCoroutine(RespawnRoutine());
	}

	public void ResetAfterFailedTheft()
	{
		transform.position = homePosition;
		SetAvailable(true);
		if (guard != null) guard.ReturnToPost();
	}

	public void DropAfterFailedTheft(Vector3 worldPosition)
	{
		ResetAfterFailedTheft();
	}

	private IEnumerator RespawnRoutine()
	{
		yield return new WaitForSeconds(respawnDelay > 0f ? respawnDelay : 4f);
		transform.position = homePosition;
		SetAvailable(true);
		respawnRoutine = null;
	}

	private void SetAvailable(bool value)
	{
		available = value;
		if (visualRoot != null) visualRoot.SetActive(value);
	}
}
