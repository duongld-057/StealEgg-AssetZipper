using UnityEngine;

namespace BreakAndStealAnEgg
{
	public static class EggVisualFactory
	{
		public static float GetTopLocalY(Transform relativeTo, GameObject visual, float fallback = 1.2f)
		{
			if (relativeTo == null || visual == null) return fallback;
			Renderer[] rends = visual.GetComponentsInChildren<Renderer>(true);
			if (rends.Length == 0) return fallback;
			Bounds b = rends[0].bounds;
			for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
			Vector3 topLocal = relativeTo.InverseTransformPoint(new Vector3(b.center.x, b.max.y, b.center.z));
			return topLocal.y > 0.1f ? topLocal.y : fallback;
		}

		public static GameObject CreateEgg(Transform parent, EggDefinition definition, string objectName = "EggVisual", bool alignBottomToParent = false)
		{
			GameObject visual;
			if (definition != null && definition.WorldPrefab != null)
			{
				visual = Object.Instantiate(definition.WorldPrefab, parent);
				visual.name = objectName;
			}
			else
			{
				visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				visual.name = objectName;
				visual.transform.SetParent(parent, false);
				visual.transform.localScale = new Vector3(0.6f, 0.8f, 0.6f);
			}
			visual.transform.localPosition = Vector3.zero;
			visual.transform.localRotation = Quaternion.identity;

			foreach (var col in visual.GetComponentsInChildren<Collider>(true)) Remove(col);
			foreach (var rb in visual.GetComponentsInChildren<Rigidbody>(true)) Remove(rb);

			if (alignBottomToParent && parent != null)
				AlignBottomToLocalGround(parent, visual.transform);

			return visual;
		}

		public static GameObject CreateDirt(Transform parent, Material material)
		{
			GameObject dirt = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
			dirt.name = "DirtMound";
			dirt.transform.SetParent(parent, false);
			dirt.transform.localPosition = new Vector3(0f, 0.03f, 0f);
			dirt.transform.localScale = new Vector3(1.1f, 0.05f, 1.1f);
			Collider col = dirt.GetComponent<Collider>();
			if (col != null) Remove(col);
			if (material != null)
			{
				Renderer r = dirt.GetComponent<Renderer>();
				if (r != null) r.sharedMaterial = material;
			}
			return dirt;
		}

		private static void Remove(Object target)
		{
			if (target == null) return;
			if (Application.isPlaying) Object.Destroy(target);
			else Object.DestroyImmediate(target);
		}

		private static void AlignBottomToLocalGround(Transform relativeTo, Transform visual)
		{
			Renderer[] rends = visual.GetComponentsInChildren<Renderer>(true);
			if (rends.Length == 0) return;
			Bounds b = rends[0].bounds;
			for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
			float deltaY = relativeTo.position.y - b.min.y;
			visual.position += new Vector3(0f, deltaY, 0f);
		}
	}
}
