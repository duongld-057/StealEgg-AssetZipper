using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	public static class WorldLabelKit
	{
		private static TMP_FontAsset cachedFont;

		private static Material cachedOutlineMaterial;

		private static bool fontResolved;

		public const string OutlineMaterialResource = "WorldLabelOutline";

		public static TMP_FontAsset Font => null;

		public static Canvas CreateCanvas(Transform parent, string name, Vector2 size, float worldScale)
		{
			return null;
		}

		public static TextMeshProUGUI CreateText(RectTransform parent, string name, float y, float height, float fontSize, Color color)
		{
			return null;
		}

		public static Image CreateImage(RectTransform parent, string name, Vector2 anchoredPosition, Vector2 size, Color color)
		{
			return null;
		}

		public static Image CreateBar(RectTransform parent, string name, float y, Vector2 size, Color fillColor, out RectTransform barRoot)
		{
			barRoot = null;
			return null;
		}

		public static void SetBarFill(Image fill, float fullWidth, float normalized)
		{
		}

		public static void ResetCache()
		{
		}

		private static void ResolveFont()
		{
		}

		public static Material CreateOutlineMaterial(TMP_Text sample = null)
		{
			return null;
		}
	}
}
