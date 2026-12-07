using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class WorldPopup : MonoBehaviour
	{
		private static readonly Stack<WorldPopup> pool;

		private static Transform poolRoot;

		private Canvas canvas;

		private TextMeshProUGUI text;

		private Sequence sequence;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetPool()
		{
		}

		public static void Spawn(Vector3 worldPosition, string value, Color color, float fontSize = 64f, float rise = 1.1f, float duration = 0.8f)
		{
		}

		private static WorldPopup Get()
		{
			return null;
		}

		private void Play(Vector3 worldPosition, string value, Color color, float fontSize, float rise, float duration)
		{
		}

		private void LateUpdate()
		{
		}

		private void Release()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
