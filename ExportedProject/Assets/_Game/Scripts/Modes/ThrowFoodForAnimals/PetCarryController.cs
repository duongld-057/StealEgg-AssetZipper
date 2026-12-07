using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class PetCarryController : MonoBehaviour
	{
		[SerializeField]
		private Transform carryPoint;

		[SerializeField]
		private Animator animator;

		[SerializeField]
		private string carryBoolName;

		private PetCollection collection;
		private GameObject heldVisual;
		private bool hasCarryBool;

		public static PetCarryController Instance { get; private set; }
		public bool HasSelectedPet => SelectedPet != null;
		public PetCollection.PetRecord SelectedPet => collection != null ? collection.SelectedPet : null;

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

		private void Start()
		{
			collection = PetCollection.EnsureInstance();
			if (collection != null)
			{
				collection.SelectionChanged += OnSelectionChanged;
				OnSelectionChanged(collection.SelectedPet);
			}
		}

		private void OnDestroy()
		{
			if (collection != null) collection.SelectionChanged -= OnSelectionChanged;
			if (Instance == this) Instance = null;
		}

		public bool Select(string uid) => collection != null && collection.Select(uid);
		public void Deselect() { if (collection != null) collection.Select(null); }
		public bool LoseSelectedPet() => HasSelectedPet && collection.Remove(SelectedPet.Uid);

		private void OnSelectionChanged(PetCollection.PetRecord pet)
		{
			if (heldVisual != null)
			{
				Destroy(heldVisual);
				heldVisual = null;
			}
			if (pet != null && pet.Definition != null && !pet.Equipped)
			{
				Transform parent = carryPoint != null ? carryPoint : transform;
				heldVisual = PetVisualFactory.Create(parent, pet.Definition, "HeldPetVisual", Mathf.Min(pet.SizeMultiplier, 1.2f));
				SetCarryAnimation(true);
			}
			else
			{
				SetCarryAnimation(false);
			}
		}

		private void SetCarryAnimation(bool value)
		{
			if (animator != null && hasCarryBool)
				animator.SetBool(carryBoolName, value);
		}

		public bool HasSelectedEgg => EggInventory.Instance != null && EggInventory.Instance.SelectedEntry != null && EggInventory.Instance.SelectedEntry.IsEgg;
	}
}
