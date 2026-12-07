using UnityEngine;

namespace BreakAndStealAnEgg
{
	public class TutorialArrowManager : MonoBehaviour
	{
		private const string SaveKey = "tutorial_state";

		private const double SpeedShopThreshold = 233.0;

		[SerializeField]
		[Header("References")]
		private ArrowPathGenerator arrowPathGenerator;

		[SerializeField]
		private PlayerBase playerBase;

		[SerializeField]
		private SpeedUpgradeTrigger speedUpgradeTrigger;

		[SerializeField]
		[Tooltip("Объект-подсказка, который удалится при первом подборе брайнрота")]
		[Header("First Pickup Hint")]
		private GameObject firstPickupHintObject;

		[Header("Auto Find")]
		[SerializeField]
		private bool autoFindReferences;

		[Header("Debug")]
		[SerializeField]
		private TutorialState currentState;

		private Transform playerTransform;

		private BrainrotPickup currentTargetBrainrot;

		private BaseSlot lastPlacedSlot;

		private bool isInitialized;

		public static TutorialArrowManager Instance { get; private set; }

		public TutorialState CurrentState => TutorialState.GoToBrainrot;

		public bool IsCompleted => false;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void CheckAndDestroyFirstPickupHint()
		{
		}

		private void DestroyFirstPickupHint()
		{
		}

		private void OnDestroy()
		{
		}

		private void FindReferences()
		{
		}

		private void SubscribeToEvents()
		{
		}

		private void UnsubscribeFromEvents()
		{
		}

		private void OnBrainrotPickedUpEvent(BrainrotData data)
		{
		}

		private void OnBrainrotPlacedEvent(BrainrotData data, BaseSlot slot)
		{
		}

		private void InitializeState()
		{
		}

		private void Update()
		{
		}

		private void ValidateCurrentTarget()
		{
		}

		private void OnBrainrotPickedUp()
		{
		}

		private void OnBrainrotPlacedWithSlot(BaseSlot slot)
		{
		}

		private void OnMoneyCollectedEvent(double amount)
		{
		}

		private void OnMoneyCollected()
		{
		}

		private void OnSpeedPanelShown()
		{
		}

		private void SetTargetToNearestBrainrot()
		{
		}

		private void SetTargetToBase()
		{
		}

		private bool SetTargetToOccupiedSlotAndSubscribe()
		{
			return false;
		}

		private void SetTargetToSpeedShop()
		{
		}

		private void SetArrowTarget(Transform target)
		{
		}

		private void SetArrowTargetPosition(Vector3 position)
		{
		}

		private void ClearArrows()
		{
		}

		private BrainrotPickup FindNearestBrainrot()
		{
			return null;
		}

		private void SetState(TutorialState newState)
		{
		}

		private void Save()
		{
		}

		private void Load()
		{
		}

		[ContextMenu("Reset Tutorial")]
		public void ResetTutorial()
		{
		}
	}
}
