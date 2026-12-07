using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ThrowFoodForAnimals
{
	[DefaultExecutionOrder(-20)]
	public sealed class PetPen : MonoBehaviour
	{
		private const string CapacityUpgradeLevelSaveKey = "tfa_tfa_pet_pen_capacity_upgrade_level";

		[SerializeField]
		private BoxCollider penBounds;

		[SerializeField]
		private Transform petRoot;

		[SerializeField]
		private Camera worldCamera;

		[SerializeField]
		private LayerMask placementMask = ~0;

		[SerializeField]
		[Min(1f)]
		private int capacity = 5;

		[Min(0f)]
		[SerializeField]
		private float boundsInset = 0.5f;

		[Header("Income Popup")]
		[SerializeField]
		private PetIncomePopup incomeTextPrefab;

		[SerializeField]
		private PetWorldLabel petWorldLabelPrefab;

		[SerializeField]
		[Min(0.1f)]
		private float incomePopupMaxDistance = 40f;

		private readonly Dictionary<string, PetActor> actors = new Dictionary<string, PetActor>();
		private PetCollection collection;
		private int purchasedCapacityUpgrades;

		public static PetPen Instance { get; private set; }
		public int Capacity => Mathf.Max(1, capacity) + purchasedCapacityUpgrades;
		public int PurchasedCapacityUpgrades => purchasedCapacityUpgrades;
		public int EquippedCount => actors.Count;

		public event Action<int> CapacityChanged;
		public event Action<PetCollection.PetRecord> PetPlaced;

		private void Awake()
		{
			Instance = this;
			if (penBounds == null) penBounds = GetComponent<BoxCollider>();
			if (petRoot == null) petRoot = transform;
			if (petWorldLabelPrefab == null) petWorldLabelPrefab = Resources.Load<PetWorldLabel>("ThrowFoodForAnimals/PetWorldLabel") ?? Resources.Load<PetWorldLabel>("PetWorldLabel");
			purchasedCapacityUpgrades = PlayerPrefs.GetInt(CapacityUpgradeLevelSaveKey, 0);
		}

		private void Start()
		{
			collection = PetCollection.EnsureInstance();
			if (collection != null)
			{
				collection.Changed += Refresh;
				Refresh();
			}
		}

		private void OnDestroy()
		{
			if (collection != null) collection.Changed -= Refresh;
			if (Instance == this) Instance = null;
		}

		private void Update()
		{
			if (collection == null || collection.SelectedPet == null || collection.SelectedPet.Equipped) return;
			if (TryGetPlacementPointer(out Vector2 pos))
				TryPlaceSelectedPet(pos);
		}

		public bool Unequip(string uid) => collection != null && collection.Unequip(uid, false);

		public void EquipBest()
		{
			if (collection != null)
				collection.EquipBest(Capacity, GetBestLocalPosition);
		}

		public bool IncreaseCapacity()
		{
			purchasedCapacityUpgrades++;
			PlayerPrefs.SetInt(CapacityUpgradeLevelSaveKey, purchasedCapacityUpgrades);
			PlayerPrefs.Save();
			CapacityChanged?.Invoke(Capacity);
			return true;
		}

		public Vector3 GetRandomWorldPoint(float y)
		{
			if (penBounds == null) return new Vector3(transform.position.x, y, transform.position.z);
			Bounds b = penBounds.bounds;
			float inset = Mathf.Min(boundsInset, Mathf.Min(b.extents.x, b.extents.z) * 0.5f);
			return new Vector3(
				UnityEngine.Random.Range(b.min.x + inset, b.max.x - inset),
				y,
				UnityEngine.Random.Range(b.min.z + inset, b.max.z - inset));
		}

		public PetWorldLabel CreateWorldLabel(Transform parent)
		{
			if (petWorldLabelPrefab == null) petWorldLabelPrefab = Resources.Load<PetWorldLabel>("ThrowFoodForAnimals/PetWorldLabel") ?? Resources.Load<PetWorldLabel>("PetWorldLabel");
			return petWorldLabelPrefab != null ? Instantiate(petWorldLabelPrefab, parent) : null;
		}

		private void TryPlaceSelectedPet(Vector2 screenPosition)
		{
			if (EquippedCount >= Capacity) return;
			Camera cam = worldCamera != null ? worldCamera : Camera.main;
			if (cam == null || penBounds == null) return;
			Ray ray = cam.ScreenPointToRay(screenPosition);
			if (!penBounds.Raycast(ray, out RaycastHit hit, 200f)) return;
			Vector3 worldPos = hit.point;
			worldPos.y = penBounds.bounds.min.y;
			Vector3 localPos = petRoot.InverseTransformPoint(worldPos);
			PetCollection.PetRecord pet = collection.SelectedPet;
			if (pet != null && collection.Equip(pet.Uid, localPos))
				PetPlaced?.Invoke(pet);
		}

		private void Refresh()
		{
			if (collection == null) return;
			var keep = new HashSet<string>();
			var list = collection.Pets;
			for (int i = 0; i < list.Count; i++)
			{
				PetCollection.PetRecord rec = list[i];
				if (!rec.Equipped) continue;
				keep.Add(rec.Uid);
				if (!actors.ContainsKey(rec.Uid))
				{
					GameObject go = new GameObject($"Pet_{rec.Definition.DisplayName}");
					go.transform.SetParent(petRoot, false);
					go.transform.localPosition = rec.LocalPosition;
					PetActor actor = go.AddComponent<PetActor>();
					actor.Setup(rec, this);
					actors[rec.Uid] = actor;
				}
			}

			var toRemove = new List<string>();
			foreach (var kv in actors)
				if (!keep.Contains(kv.Key)) toRemove.Add(kv.Key);
			for (int i = 0; i < toRemove.Count; i++)
			{
				if (actors[toRemove[i]] != null) Destroy(actors[toRemove[i]].gameObject);
				actors.Remove(toRemove[i]);
			}
		}

		private Vector3 GetBestLocalPosition(int index)
		{
			Vector3 world = GetRandomWorldPoint(penBounds != null ? penBounds.bounds.min.y : transform.position.y);
			return petRoot != null ? petRoot.InverseTransformPoint(world) : world;
		}

		private bool ContainsXZ(Vector3 point)
		{
			if (penBounds == null) return true;
			Bounds b = penBounds.bounds;
			return point.x >= b.min.x && point.x <= b.max.x && point.z >= b.min.z && point.z <= b.max.z;
		}

		private static bool TryGetPlacementPointer(out Vector2 screenPosition)
		{
			screenPosition = default;
			if (Input.GetMouseButtonDown(0))
			{
				if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
					return false;
				screenPosition = Input.mousePosition;
				return true;
			}
			return false;
		}

		public BoxCollider Bounds => penBounds;
		public void CelebrateHatch(PetCollection.PetRecord record) { }
		public void SetPetsHidden(bool hidden) { foreach (var kv in actors) if (kv.Value != null) kv.Value.gameObject.SetActive(!hidden); }
		public bool TryPlaceAt(PetCollection.PetRecord pet, Vector3 worldPos) { if (pet == null || collection == null) return false; Vector3 lp = petRoot != null ? petRoot.InverseTransformPoint(worldPos) : worldPos; return collection.Equip(pet.Uid, lp); }
	}
}
