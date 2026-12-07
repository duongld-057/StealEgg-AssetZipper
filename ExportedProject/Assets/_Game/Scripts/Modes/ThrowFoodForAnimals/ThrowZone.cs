using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ThrowFoodForAnimals
{
	public sealed class ThrowZone : MonoBehaviour
	{
		[SerializeField] private Vector3 size = new Vector3(8f, 4f, 4f);
		[SerializeField] private Transform launchPoint;
		[SerializeField] private Transform returnPoint;
		[SerializeField] private Transform aimTarget;

		private bool playerInside;
		private float nextThrowTime;

		public static ThrowZone Instance { get; private set; }
		public Transform LaunchPoint => launchPoint != null ? launchPoint : transform;
		public Transform ReturnPoint => returnPoint != null ? returnPoint : transform;
		public Transform AimTarget => aimTarget;
		public Vector3 Size => size;

		private void Awake() => Instance = this;
		private void OnDestroy() { if (Instance == this) Instance = null; }

		private void Update()
		{
			if (ThirdPersonController.Instance == null) return;
			bool inside = Contains(ThirdPersonController.Instance.transform.position);
			if (inside && !playerInside)
			{
				playerInside = true;
				if (FloatingTextPool.Instance != null)
					FloatingTextPool.Instance.Spawn("Throw Zone: Press [F] or Click to Throw Food!", Color.cyan);
			}
			else if (!inside && playerInside)
			{
				playerInside = false;
			}

			if (playerInside && Time.time >= nextThrowTime)
			{
				bool trigger = Input.GetKeyDown(KeyCode.F) || (Input.GetMouseButtonDown(0) && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()));
				if (trigger)
				{
					nextThrowTime = Time.time + 1.2f;
					PerformThrow();
				}
			}
		}

		private void PerformThrow()
		{
			double power = ThrowPowerManager.Instance != null ? ThrowPowerManager.Instance.CurrentPower : 18.0;
			var zones = FoodZone.SortedByDistance;
			FoodZone reached = null;
			for (int i = 0; i < zones.Count; i++)
			{
				if (zones[i] != null && power >= zones[i].RequiredPower)
					reached = zones[i];
			}
			if (reached == null && zones.Count > 0) reached = zones[0];

			PetArea area = reached != null ? reached.Area : PetArea.Forest;
			PetCatalog catalog = Resources.Load<PetCatalog>("ThrowFoodForAnimals/PetCatalog") ?? Resources.Load<PetCatalog>("PetCatalog");
			PetDefinition reward = null;
			if (catalog != null && catalog.Pets != null && catalog.Pets.Count > 0)
			{
				var matching = new List<PetDefinition>();
				for (int i = 0; i < catalog.Pets.Count; i++)
					if (catalog.Pets[i] != null && catalog.Pets[i].Area == area) matching.Add(catalog.Pets[i]);
				reward = matching.Count > 0 ? matching[Random.Range(0, matching.Count)] : catalog.Pets[Random.Range(0, catalog.Pets.Count)];
			}

			if (reward != null && PetCollection.Instance != null)
			{
				PetCollection.Instance.Add(reward, area, EggSizeSystem.RollRandomSize(), true);
				string zoneName = reached != null ? reached.DisplayName : area.ToString();
				if (FloatingTextPool.Instance != null)
					FloatingTextPool.Instance.Spawn($"Thrown to {zoneName}! Caught {reward.DisplayName}!", Color.yellow);
			}
		}

		public bool Contains(Vector3 worldPoint)
		{
			Vector3 local = transform.InverseTransformPoint(worldPoint);
			Vector3 sz = size.sqrMagnitude > 0.1f ? size : new Vector3(8f, 4f, 4f);
			return Mathf.Abs(local.x) <= sz.x * 0.5f && Mathf.Abs(local.z) <= sz.z * 0.5f;
		}

		public Vector3 GetLaunchPosition(Vector3 playerPosition) => LaunchPoint.position;
		public Vector3 GetStepBackPosition(Vector3 playerPosition) => ReturnPoint.position;
	}
}
