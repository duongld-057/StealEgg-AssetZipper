using DG.Tweening;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class ThrowTutorial : MonoBehaviour
	{
		private enum Step
		{
			Throw = 0,
			PlaceAnimal = 1,
			BuyBar = 2,
			StepOnCircle = 3,
			Train = 4,
			PressStop = 5,
			BuyFood = 6,
			ThrowAgain = 7,
			Done = 8
		}

		private const string StepKey = "throw_tutorial_v2_step";

		private const string LegacyStepKey = "throw_tutorial_step";

		private const int LegacyDone = 3;

		private const int LevelsToTrain = 4;

		private static ThrowTutorial instance;

		[SerializeField]
		private Transform worldMarker;

		[SerializeField]
		private RectTransform uiPointer;

		private Step step;

		private int trainStartLevel;

		private RectTransform overlay;

		private Vector2 pointerSize;

		private Tween pointerTween;

		private Transform worldTarget;

		private Vector3 worldTargetOffset;

		private RectTransform uiTarget;

		private Transform arrowTarget;

		private bool arrowsShown;

		private bool placingAnimal;

		private Transform penFocus;

		private Vector3 penFingerPoint;

		private int slotFingerIndex;

		public static bool IsDone => false;

		public static void EnsureRunning()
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

		private void SkipCompletedSteps()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnAimingStarted()
		{
		}

		private void OnAnimalCollected(PetCollection.PetRecord record)
		{
		}

		private void OnPetPlaced(PetCollection.PetRecord record)
		{
		}

		private void SetStep(Step value)
		{
		}

		private void Save()
		{
		}

		private void Apply()
		{
		}

		private void UpdateVisibility()
		{
		}

		private void RefreshFoodShopPointer()
		{
		}

		private bool UpdatePlacementFingers(bool busy)
		{
			return false;
		}

		private void FacePen()
		{
		}

		private static int FindAnimalSlot()
		{
			return 0;
		}

		private static void ShowSlotFinger(int slotIndex)
		{
		}

		private void UpdateWorldMarker()
		{
		}

		private void UpdateUiPointer(bool busy, bool showPen)
		{
		}

		private bool TryGetPointerScreenPosition(bool showPen, out Vector2 screen)
		{
			screen = default;
			return false;
		}

		private static bool HasAnimalInHand()
		{
			return false;
		}

		private static FoodItemData NextFood()
		{
			return null;
		}

		private static bool OwnsNewFood()
		{
			return false;
		}
	}
}
