using UnityEngine;

[DefaultExecutionOrder(100)]
public sealed class EggTutorialManager : MonoBehaviour
{
	private const string StageKey = "egg_tutorial_stage_v1";

	private const string EggIdKey = "egg_tutorial_egg_id_v1";

	private const string EggAreaKey = "egg_tutorial_egg_area_v1";

	private const string EggSizeKey = "egg_tutorial_egg_size_v1";

	private const string EggSlotKey = "egg_tutorial_egg_slot_v1";

	private const string ReadyAtKey = "egg_tutorial_ready_at_v1";

	private const string PickupHintDismissedKey = "egg_tutorial_pickup_hint_dismissed_v1";

	private const string PetUidKey = "egg_tutorial_pet_uid_v1";

	private const string PetSlotKey = "egg_tutorial_pet_slot_v1";

	[SerializeField]
	[Header("Main References")]
	private ArrowPathGenerator arrowPathGenerator;

	[SerializeField]
	private Transform player;

	[SerializeField]
	private ThirdPersonController playerController;

	[SerializeField]
	private EggCarryController eggCarrier;

	[SerializeField]
	private EggPen eggPen;

	[SerializeField]
	private PetPen petPen;

	[SerializeField]
	private EggHatchPanel hatchPanel;

	[SerializeField]
	private CameraOrbit cameraOrbit;

	[SerializeField]
	private TreadmillUpgradePanel treadmillUpgrade;

	[SerializeField]
	private TreadmillStation treadmill;

	[Header("First Egg Pickup Hint")]
	[SerializeField]
	[Tooltip("Объект включён до первого поднятия яйца и выключается сразу после поднятия")]
	private GameObject firstEggPickupHintObject;

	[SerializeField]
	[Header("World Points")]
	[Tooltip("Точка безопасной зоны, к которой ведут стрелки после кражи")]
	private Transform safeZonePoint;

	[SerializeField]
	[Tooltip("Точка у входа в загон. При достижении этой точки стрелки выключаются")]
	private Transform penEntrancePoint;

	[SerializeField]
	[Tooltip("Центр загона, в сторону которого камера облетает игрока")]
	private Transform penCameraFocusPoint;

	[Tooltip("Точка в центре загона, на которую проецируется UI-палец установки")]
	[SerializeField]
	private Transform penPlacementPoint;

	[Min(0.1f)]
	[SerializeField]
	[Header("Pen Arrival And Camera")]
	private float penEntranceReachDistance;

	[Min(0.01f)]
	[SerializeField]
	private float cameraOrbitDuration;

	[Range(0f, 70f)]
	[SerializeField]
	private float cameraOrbitPitch;

	[Min(0.01f)]
	[SerializeField]
	private float playerTurnDuration;

	[Tooltip("RectTransform-контейнер пальца. Если не назначен, создаётся копия визуала пальца панели яиц")]
	[Header("Pen Placement Finger")]
	[SerializeField]
	private RectTransform penPlacementFinger;

	[SerializeField]
	private Vector3 penPlacementWorldOffset;

	[SerializeField]
	private Vector2 penPlacementScreenOffset;

	[Min(1f)]
	[SerializeField]
	[Header("Hatching")]
	private float firstEggHatchSeconds;

	[SerializeField]
	[Header("Treadmill Purchase")]
	[Min(0f)]
	private double cashThreshold;

	[Tooltip("Объекты-подсказки, которые включаются при накоплении нужной суммы и выключаются после покупки")]
	[SerializeField]
	private GameObject[] treadmillPurchaseHintObjects;

	[Header("Runtime / Debug")]
	[SerializeField]
	private EggTutorialStage currentStage;

	[SerializeField]
	private string trackedEggId;

	[SerializeField]
	private PetArea trackedEggArea;

	[SerializeField]
	private float trackedEggSize;

	[SerializeField]
	private int trackedQuickSlot;

	[SerializeField]
	private long trackedReadyAt;

	[SerializeField]
	private bool firstEggPickupHintDismissed;

	[SerializeField]
	private string trackedPetUid;

	[SerializeField]
	private int trackedPetQuickSlot;

	private EggPickup arrowEggTarget;

	private PlacedEgg trackedPlacedEgg;

	private bool subscribed;

	private bool placementFingerRequested;

	private float nextGuidanceRefreshTime;

	private float selectedEggMissingSince;

	private float selectedPetMissingSince;

	private float waitingForPetSince;

	public static EggTutorialManager Instance { get; private set; }

	public EggTutorialStage CurrentStage => EggTutorialStage.FindEgg;

	public bool IsCompleted => false;

	public bool IsFirstHatchEgg(PlacedEgg placedEgg)
	{
		return false;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	internal static void EnsureRuntimeInstance()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void ResolveReferences()
	{
	}

	private void Subscribe()
	{
	}

	private void Unsubscribe()
	{
	}

	private void ReconcileLoadedState()
	{
	}

	private void UpdateFindEgg()
	{
	}

	private void UpdateCarryEgg()
	{
	}

	private void UpdatePenApproach()
	{
	}

	private void UpdateSelectEgg()
	{
	}

	private void UpdatePlaceEgg()
	{
	}

	private void UpdateWaitForEgg()
	{
	}

	private void UpdateOpenHatchPanel()
	{
	}

	private void UpdateOpenReadyEgg()
	{
	}

	private void UpdateWaitForHatchedPet()
	{
	}

	private void UpdateSelectPet()
	{
	}

	private void UpdatePlacePet()
	{
	}

	private void OnStolenEggPickedUp(EggDefinition egg)
	{
	}

	private void OnStolenEggSecured(EggDefinition egg, int slot)
	{
	}

	private void OnStolenEggLost()
	{
	}

	private void OnInventorySelectionChanged(int index)
	{
	}

	private void OnEggPlaced(PlacedEgg placedEgg)
	{
	}

	private void OnHatchPanelOpened()
	{
	}

	private void OnAnyEggOpeningStarted(PlacedEgg openedEgg)
	{
	}

	private void OnPetAdded(PetCollection.PetRecord pet, int slot)
	{
	}

	private void OnPetPlaced(PetCollection.PetRecord pet)
	{
	}

	private void OnCashChanged(double cash)
	{
	}

	private void OnTreadmillUnlocked()
	{
	}

	private void OnTreadmillPlayerAttached(TreadmillStation station)
	{
	}

	private void SetStage(EggTutorialStage newStage)
	{
	}

	private void ApplyStagePresentation()
	{
	}

	private void ClearAllPresentation()
	{
	}

	private void SetFirstEggPickupHintVisible(bool visible)
	{
	}

	private void SetArrowToNearestEgg()
	{
	}

	private void SetArrowTarget(Transform target)
	{
	}

	private void ClearArrows()
	{
	}

	private void ShowTrackedInventoryFinger()
	{
	}

	private void ShowTrackedPetInventoryFinger()
	{
	}

	private static void HideAllInventoryFingers()
	{
	}

	private void EnsurePlacementFinger()
	{
	}

	private void SetPlacementFingerVisible(bool visible)
	{
	}

	private void UpdatePlacementFingerPosition()
	{
	}

	private void SetPurchaseHintsVisible(bool visible)
	{
	}

	private EggInventory.Entry FindInventoryEgg(bool allowAny, out int slot)
	{
		slot = default;
		return null;
	}

	private bool MatchesTrackedEgg(EggInventory.Entry entry)
	{
		return false;
	}

	private PlacedEgg FindPlacedEgg(bool allowAny, bool readyOnly)
	{
		return null;
	}

	private PlacedEgg FindReadyEgg()
	{
		return null;
	}

	private PetCollection.PetRecord FindTrackedPet(bool allowAny)
	{
		return null;
	}

	private void CapturePet(PetCollection.PetRecord pet, int slot = -1)
	{
	}

	private void DeselectTrackedPet()
	{
	}

	private void ClearTrackedPet()
	{
	}

	private void CaptureEgg(EggDefinition egg, PetArea area, float size, int slot)
	{
	}

	private void CapturePlacedEgg(PlacedEgg placedEgg)
	{
	}

	private void ClearTrackedEgg()
	{
	}

	private bool HasEnoughCash()
	{
		return false;
	}

	private static float HorizontalSqrDistance(Vector3 a, Vector3 b)
	{
		return 0f;
	}

	private void Save()
	{
	}

	private void Load()
	{
	}

	[ContextMenu("Reset Egg Tutorial")]
	public void ResetTutorial()
	{
	}
}
