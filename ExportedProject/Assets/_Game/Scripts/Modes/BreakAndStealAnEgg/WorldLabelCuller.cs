using System;
using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[DefaultExecutionOrder(1000)]
	public sealed class WorldLabelCuller : MonoBehaviour
	{
		public sealed class Entry
		{
			internal GameObject root;

			internal float radius;

			internal Action<bool> beforeVisibilityChange;

			internal bool visible;

			internal bool suppressed;

			public bool Suppressed
			{
				get
				{
					return false;
				}
				set
				{
				}
			}

			public float Radius
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}
		}

		private const int ChecksPerFrame = 48;

		private const float HideHysteresis = 2f;

		private static WorldLabelCuller instance;

		private readonly List<Entry> entries;

		private int cursor;

		private Camera worldCamera;

		private static WorldLabelCuller Instance => null;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetInstance()
		{
		}

		public static Entry Register(GameObject root, float radius, Action<bool> beforeVisibilityChange = null)
		{
			return null;
		}

		public static void Unregister(Entry entry)
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void Check(Entry entry)
		{
		}

		private Vector3 GetViewerPosition()
		{
			return default;
		}

		private static void Apply(Entry entry, bool visible)
		{
		}

		private static void RemoveAt(List<Entry> list, int index)
		{
		}
	}
}
