using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class EggWhiteShell : MonoBehaviour
	{
		private static readonly int ColorId;

		private const float ShellInflate = 1.025f;

		private readonly List<Renderer> shellRenderers;

		private readonly List<Mesh> bakedMeshes;

		private Material material;

		private float alpha;

		private Tween alphaTween;

		public static EggWhiteShell Create(GameObject visual)
		{
			return null;
		}

		private void Build(GameObject visual)
		{
		}

		private void AddShell(Transform source, Mesh mesh)
		{
		}

		public void Flash(float peakAlpha, float duration)
		{
		}

		public void FadeTo(float targetAlpha, float duration)
		{
		}

		private void SetAlpha(float value)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
