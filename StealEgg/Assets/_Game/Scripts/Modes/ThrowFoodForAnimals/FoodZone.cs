using System.Collections.Generic;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class FoodZone : MonoBehaviour
	{
		private static readonly List<FoodZone> all = new List<FoodZone>();
		private static readonly List<FoodZone> sorted = new List<FoodZone>();

		[SerializeField] private PetArea area;
		[Header("Power Requirement")]
		[SerializeField] private double requiredPower = 18.0;
		[Header("Box (локальные координаты)")]
		[SerializeField] private Vector3 center;
		[SerializeField] private Vector3 size = new Vector3(10f, 4f, 10f);
		[SerializeField] private string englishName;
		[SerializeField] private string russianName;

		public static IReadOnlyList<FoodZone> All => all;
		public static IReadOnlyList<FoodZone> SortedByDistance
		{
			get
			{
				sorted.Clear();
				sorted.AddRange(all);
				sorted.Sort((a, b) => a.StartZ.CompareTo(b.StartZ));
				return sorted;
			}
		}

		public PetArea Area => area;
		public double RequiredPower => requiredPower;
		public Vector3 Center => center;
		public Vector3 Size => size;
		public Vector3 WorldCenter => transform.TransformPoint(center);
		public float StartZ => WorldCenter.z - Mathf.Abs(size.z * transform.lossyScale.z) * 0.5f;
		public float EndZ => WorldCenter.z + Mathf.Abs(size.z * transform.lossyScale.z) * 0.5f;
		public float GroundY => WorldCenter.y - Mathf.Abs(size.y * transform.lossyScale.y) * 0.5f;
		public string DisplayName => (Application.systemLanguage == SystemLanguage.Russian && !string.IsNullOrEmpty(russianName))
			? russianName : (!string.IsNullOrEmpty(englishName) ? englishName : area.ToString());

		public PetArea ResolveArea() => area;

		private void OnEnable()
		{
			if (!all.Contains(this)) all.Add(this);
		}

		private void OnDisable()
		{
			all.Remove(this);
		}

		public bool ContainsXZ(Vector3 worldPoint) => ContainsXZ(worldPoint, 0f);

		public bool ContainsXZ(Vector3 worldPoint, float margin)
		{
			Vector3 local = transform.InverseTransformPoint(worldPoint) - center;
			return Mathf.Abs(local.x) <= size.x * 0.5f + margin && Mathf.Abs(local.z) <= size.z * 0.5f + margin;
		}
	}
}
