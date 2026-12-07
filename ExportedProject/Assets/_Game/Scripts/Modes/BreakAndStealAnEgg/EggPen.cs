using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BreakAndStealAnEgg
{
	public sealed class EggPen : MonoBehaviour
	{
		private readonly struct SavedEggData
		{
			public readonly string id;
			public readonly Vector3 localPosition;
			public readonly PetArea area;
			public readonly long hatchReadyUnixSeconds;
			public readonly float sizeMultiplier;
			public readonly long adminAbuseBoostEndUtcTicks;

			public SavedEggData(string savedId, Vector3 savedLocalPosition, PetArea savedArea, long savedReadyTime, float savedSizeMultiplier, long savedAdminAbuseBoostEndUtcTicks)
			{
				id = savedId;
				localPosition = savedLocalPosition;
				area = savedArea;
				hatchReadyUnixSeconds = savedReadyTime;
				sizeMultiplier = savedSizeMultiplier;
				adminAbuseBoostEndUtcTicks = savedAdminAbuseBoostEndUtcTicks;
			}
		}

		private const string SaveCountKey = "bsae_bsae_egg_pen_placed_count";
		private const string SaveEntryPrefix = "bsae_bsae_egg_pen_placed_";

		[SerializeField]
		private BoxCollider penBounds;

		[SerializeField]
		private Camera worldCamera;

		[SerializeField]
		private Transform placedEggRoot;

		[SerializeField]
		private Material dirtMaterial;

		[SerializeField]
		private EggCatalog catalog;

		[SerializeField]
		private EggWorldLabel eggWorldLabelPrefab;

		[SerializeField]
		private LayerMask placementMask = ~0;

		[SerializeField]
		[Min(0.1f)]
		private float minimumEggSpacing = 1.2f;

		private readonly List<Vector3> placedPositions = new List<Vector3>();
		private readonly List<PlacedEgg> placedEggs = new List<PlacedEgg>();
		private readonly List<SavedEggData> unresolvedEggs = new List<SavedEggData>();

		public IReadOnlyList<PlacedEgg> PlacedEggs => placedEggs;
		public Vector3 PlacementCenter => penBounds != null ? penBounds.bounds.center : transform.position;
		public Camera WorldCamera => worldCamera != null ? worldCamera : Camera.main;

		public event Action EggsChanged;
		public event Action<PlacedEgg> EggPlaced;

		public void Setup(BoxCollider bounds, Camera cameraToUse, Transform root, Material dirt, EggWorldLabel worldLabelPrefab = null)
		{
			penBounds = bounds;
			worldCamera = cameraToUse;
			placedEggRoot = root;
			dirtMaterial = dirt;
			if (worldLabelPrefab != null) eggWorldLabelPrefab = worldLabelPrefab;
		}

		private void Awake()
		{
			if (penBounds == null) penBounds = GetComponent<BoxCollider>();
			if (placedEggRoot == null) placedEggRoot = transform;
			if (eggWorldLabelPrefab == null) eggWorldLabelPrefab = Resources.Load<EggWorldLabel>("BreakAndStealAnEgg/EggWorldLabel") ?? Resources.Load<EggWorldLabel>("EggWorldLabel");
			LoadPlacedEggs();
		}

		private void Update()
		{
			if (EggCarryController.Instance == null || !EggCarryController.Instance.IsHoldingInventoryEgg)
				return;

			if (TryGetPlacementPointer(out Vector2 screenPos))
			{
				TryPlaceSelectedEgg(screenPos);
			}
		}

		private void OnEnable() { }
		private void OnDisable() { }
		private void ApplyAdminAbuseGrowthBoostToPlacedEggs() { }

		private bool TryGetPlacementPointer(out Vector2 screenPosition)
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

		private void TryPlaceSelectedEgg(Vector2 screenPosition)
		{
			Camera cam = WorldCamera;
			if (cam == null || penBounds == null) return;
			Ray ray = cam.ScreenPointToRay(screenPosition);
			if (!penBounds.Raycast(ray, out RaycastHit hit, 200f)) return;
			Vector3 worldPos = hit.point;
			worldPos.y = penBounds.bounds.min.y;

			if (!EggCarryController.Instance.TryConsumeSelectedEgg(out EggDefinition def, out PetArea area, out float sizeMult))
				return;

			long readyAt = EggGameTime.CurrentUnixSeconds + (long)Mathf.Max(3f, def.HatchDurationSeconds);
			PlacedEgg placed = PlacedEgg.Create(this, placedEggRoot, worldPos, def, area, dirtMaterial, readyAt, sizeMult);
			if (placed != null)
			{
				RegisterPlacedEgg(placed);
				SavePlacedEggs();
				EggPlaced?.Invoke(placed);
				EggsChanged?.Invoke();
			}
		}

		public void OpenPlacedEgg(PlacedEgg placedEgg)
		{
			if (placedEgg == null) return;
			placedEggs.Remove(placedEgg);
			RebuildPlacedPositions();
			SavePlacedEggs();
			EggsChanged?.Invoke();
		}

		public EggWorldLabel CreateWorldLabel(Transform parent)
		{
			if (eggWorldLabelPrefab == null) eggWorldLabelPrefab = Resources.Load<EggWorldLabel>("BreakAndStealAnEgg/EggWorldLabel") ?? Resources.Load<EggWorldLabel>("EggWorldLabel");
			return eggWorldLabelPrefab != null ? Instantiate(eggWorldLabelPrefab, parent) : null;
		}

		public void ApplyDoubleHatchSpeedToPlacedEggs()
		{
			for (int i = 0; i < placedEggs.Count; i++)
			{
				if (placedEggs[i] != null) placedEggs[i].ApplyDoubleHatchSpeed();
			}
			SavePlacedEggs();
		}

		private void RegisterPlacedEgg(PlacedEgg placedEgg)
		{
			if (placedEgg != null && !placedEggs.Contains(placedEgg))
			{
				placedEggs.Add(placedEgg);
				RebuildPlacedPositions();
			}
		}

		private void RebuildPlacedPositions()
		{
			placedPositions.Clear();
			for (int i = 0; i < placedEggs.Count; i++)
			{
				if (placedEggs[i] != null) placedPositions.Add(placedEggs[i].transform.position);
			}
		}

		internal void SavePlacedEggs()
		{
			PlayerPrefs.SetInt(SaveCountKey, placedEggs.Count);
			for (int i = 0; i < placedEggs.Count; i++)
			{
				PlacedEgg e = placedEggs[i];
				if (e != null && e.Egg != null)
				{
					WriteSavedEgg(i, e.Egg.Id, e.transform.localPosition, e.Area, e.HatchReadyUnixSeconds, e.SizeMultiplier, e.AdminAbuseBoostEndUtcTicks);
				}
			}
			PlayerPrefs.Save();
		}

		private static void WriteSavedEgg(int index, string id, Vector3 localPosition, PetArea area, long hatchReadyUnixSeconds, float sizeMultiplier, long adminAbuseBoostEndUtcTicks)
		{
			string val = string.Format(CultureInfo.InvariantCulture, "{0}|{1:R}|{2:R}|{3:R}|{4}|{5}|{6:R}|{7}",
				id, localPosition.x, localPosition.y, localPosition.z, (int)area, hatchReadyUnixSeconds, sizeMultiplier, adminAbuseBoostEndUtcTicks);
			PlayerPrefs.SetString(SaveEntryPrefix + index, val);
		}

		private void LoadPlacedEggs()
		{
			int count = PlayerPrefs.GetInt(SaveCountKey, 0);
			for (int i = 0; i < count; i++)
			{
				string raw = PlayerPrefs.GetString(SaveEntryPrefix + i, "");
				if (string.IsNullOrEmpty(raw)) continue;
				string[] p = raw.Split('|');
				if (p.Length < 7) continue;
				EggDefinition def = EggDefinitionResolver.Resolve(p[0], catalog);
				if (def == null) continue;
				float x = float.Parse(p[1], CultureInfo.InvariantCulture);
				float y = float.Parse(p[2], CultureInfo.InvariantCulture);
				float z = float.Parse(p[3], CultureInfo.InvariantCulture);
				PetArea area = (PetArea)int.Parse(p[4], CultureInfo.InvariantCulture);
				long readyAt = long.Parse(p[5], CultureInfo.InvariantCulture);
				float sz = float.Parse(p[6], CultureInfo.InvariantCulture);
				Vector3 worldPos = placedEggRoot != null ? placedEggRoot.TransformPoint(new Vector3(x, y, z)) : new Vector3(x, y, z);
				PlacedEgg pe = PlacedEgg.Create(this, placedEggRoot, worldPos, def, area, dirtMaterial, readyAt, sz);
				if (pe != null) RegisterPlacedEgg(pe);
			}
		}

		private bool ContainsXZ(Vector3 point)
		{
			if (penBounds == null) return true;
			Bounds b = penBounds.bounds;
			return point.x >= b.min.x && point.x <= b.max.x && point.z >= b.min.z && point.z <= b.max.z;
		}

		private void OnDrawGizmosSelected()
		{
			if (penBounds != null)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawWireCube(penBounds.bounds.center, penBounds.bounds.size);
			}
		}
	}
}
