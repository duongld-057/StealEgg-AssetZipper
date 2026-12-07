using UnityEngine;

namespace ThrowFoodForAnimals
{
	public static class PetVisualFactory
	{
		public static GameObject Create(Transform parent, PetDefinition definition, string objectName = "PetVisual", float sizeMultiplier = 0.4f)
		{
			GameObject visual;
			if (definition != null && definition.WorldPrefab != null)
			{
				visual = Object.Instantiate(definition.WorldPrefab, parent);
				visual.name = objectName;
			}
			else
			{
				visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
				visual.name = objectName;
				visual.transform.SetParent(parent, false);
			}
			visual.transform.localPosition = Vector3.zero;
			visual.transform.localRotation = Quaternion.identity;
			float scale = (definition != null ? definition.VisualScale : 1f) * Mathf.Clamp(sizeMultiplier <= 0f ? 1f : sizeMultiplier, 0.4f, 3f);
			visual.transform.localScale = Vector3.one * scale;

			foreach (var col in visual.GetComponentsInChildren<Collider>(true)) Remove(col);
			foreach (var rb in visual.GetComponentsInChildren<Rigidbody>(true)) Remove(rb);
			return visual;
		}

		private static void Remove(Object target)
		{
			if (target == null) return;
			if (Application.isPlaying) Object.Destroy(target);
			else Object.DestroyImmediate(target);
		}
	}
}
