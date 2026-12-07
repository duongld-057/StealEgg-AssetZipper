using TMPro;
using UnityEngine;

namespace BreakAndStealAnEgg
{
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
		[Tooltip("Объект включён до первого поднятия яйца и выключается сразу после поднятия")]
		[SerializeField]
		private GameObject firstEggPickupHintObject;

		[SerializeField]
		[Header("First Egg")]
		[Tooltip("Пока игрок не разбил первое яйцо, у входа в эту зону (по центру) стоит лёгкое яйцо случайного вида из её пула")]
		private PetArea firstEggArea;

		[Min(1f)]
		[SerializeField]
		private int firstEggHealth;

		[SerializeField]
		[Tooltip("Точка безопасной зоны, к которой ведут стрелки после кражи")]
		[Header("World Points")]
		private Transform safeZonePoint;

		[Tooltip("Точка у входа в загон. При достижении этой точки стрелки выключаются")]
		[SerializeField]
		private Transform penEntrancePoint;

		[Tooltip("Центр загона, в сторону которого камера облетает игрока")]
		[SerializeField]
		private Transform penCameraFocusPoint;

		[Tooltip("Точка в центре загона, на которую проецируется UI-палец установки")]
		[SerializeField]
		private Transform penPlacementPoint;

		[SerializeField]
		[Header("Pen Arrival And Camera")]
		[Min(0.1f)]
		private float penEntranceReachDistance;

		[SerializeField]
		[Min(0.01f)]
		private float cameraOrbitDuration;

		[Range(0f, 70f)]
		[SerializeField]
		private float cameraOrbitPitch;

		[Min(0.01f)]
		[SerializeField]
		private float playerTurnDuration;

		[Header("Pen Placement Finger")]
		[SerializeField]
		[Tooltip("RectTransform-контейнер пальца. Если не назначен, создаётся копия визуала пальца панели яиц")]
		private RectTransform penPlacementFinger;

		[SerializeField]
		private Vector3 penPlacementWorldOffset;

		[SerializeField]
		private Vector2 penPlacementScreenOffset;

		[Header("Hatching")]
		[SerializeField]
		[Min(1f)]
		private float firstEggHatchSeconds;

		[Min(0f)]
		[SerializeField]
		[Header("Treadmill Purchase")]
		private double cashThreshold;

		[Tooltip("Объекты-подсказки, которые включаются при накоплении нужной суммы и выключаются после покупки")]
		[SerializeField]
		private GameObject[] treadmillPurchaseHintObjects;

		[SerializeField]
		[Header("Runtime / Debug")]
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

		private WildPet arrowPetTarget;

		private PlacedEgg trackedPlacedEgg;

		private EggGuard firstEggGuard;

		private bool subscribed;

		private bool placementFingerRequested;

		private RectTransform purchaseButtonTarget;

		private TMP_Text purchaseObjectiveText;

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

		private void OnWildPetPickedUp(WildPet pet)
		{
		}

		private void OnWildPetSecured(PetCollection.PetRecord pet, int slot)
		{
		}

		private void OnWildPetLost()
		{
		}

		private bool HasUnplacedTrackedPet()
		{
			return false;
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

		private EggPickup EnsureFirstEgg()
		{
			return null;
		}

		private EggGuard ResolveFirstEggGuard()
		{
			return null;
		}

		private WildPet FindNearestWildPet()
		{
			return null;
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

		private void SetPurchaseFingerTarget(RectTransform target)
		{
		}

		private void UpdatePurchaseFingerPosition()
		{
		}

		private void UpdatePickaxePurchaseFinger()
		{
		}

		private void UpdateTrailPurchaseFinger()
		{
		}

		private Transform FindNearestPickaxeShop()
		{
			return null;
		}

		private Transform FindNearestTrailShop()
		{
			return null;
		}

		private PickaxeDefinition FindTutorialPickaxe()
		{
			return null;
		}

		private TrailDefinition FindTutorialTrail()
		{
			return null;
		}

		private static bool HasPurchasedPickaxe()
		{
			return false;
		}

		private static bool HasPurchasedTrail()
		{
			return false;
		}

		private bool CanAffordTutorialPickaxe()
		{
			return false;
		}

		private bool CanAffordTutorialTrail()
		{
			return false;
		}

		private void UpdatePurchaseObjectiveText()
		{
		}

		private void EnsurePurchaseObjectiveText()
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
}
