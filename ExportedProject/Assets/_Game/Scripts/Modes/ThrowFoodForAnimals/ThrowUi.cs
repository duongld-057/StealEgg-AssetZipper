using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThrowFoodForAnimals
{
	public static class ThrowUi
	{
		public static readonly Color Outline;

		private static Canvas overlayCanvas;

		private static Sprite capsule;

		private static Sprite vignette;

		private static Sprite softDot;

		private static Sprite barGradient;

		private static Sprite rays;

		private static Sprite triangle;

		public static Canvas OverlayCanvas => null;

		public static Sprite Capsule => null;

		public static Sprite Vignette => null;

		public static Sprite SoftDot => null;

		public static Sprite BarGradient => null;

		public static Sprite Rays => null;

		public static Sprite TriangleDown => null;

		public static bool IsRussian => false;

		public static Canvas FindHudCanvas()
		{
			return null;
		}

		public static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta)
		{
			return null;
		}

		public static RectTransform CreateCentered(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
		{
			return null;
		}

		public static Image CreateImage(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color, Sprite sprite = null)
		{
			return null;
		}

		public static TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, Vector2 anchor, Vector2 position, Vector2 rectSize, Color color, float outline = 0.25f)
		{
			return null;
		}

		public static Button CreateButton(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color, string text, float fontSize = 34f)
		{
			return null;
		}

		public static void Stretch(RectTransform rect, float inset = 0f)
		{
		}

		public static string RarityName(PetRarity rarity)
		{
			return null;
		}

		private static float EdgeDistance(Vector2 p, Vector2 from, Vector2 to)
		{
			return 0f;
		}

		public static Image CreateCapsule(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color)
		{
			return null;
		}

		public static VertexGradient Gradient(Color top, Color bottom)
		{
			return default;
		}

		public static string Loc(string en, string ru)
		{
			return null;
		}

		public static Color RarityColor(PetRarity rarity)
		{
			return default;
		}
	}
}
