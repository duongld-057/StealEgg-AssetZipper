using System.Collections.Generic;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class BotNavGrid
	{
		private const float CellSize = 0.5f;

		private const float MaxStepHeight = 0.35f;

		private readonly Vector2 origin;

		private readonly int width;

		private readonly int height;

		private readonly bool[] walkable;

		private readonly float[] groundY;

		private readonly float[] gScore;

		private readonly int[] cameFrom;

		private readonly int[] visitStamp;

		private readonly int[] closedStamp;

		private readonly List<int> heap;

		private readonly float[] fScore;

		private int stamp;

		private static readonly int[] DX;

		private static readonly int[] DZ;

		private static readonly float[] Cost;

		public float ReferenceGround { get; }

		private BotNavGrid(Rect area, float referenceGround)
		{
		}

		public static BotNavGrid Bake(Rect area, float referenceGround, float agentRadius, IList<Transform> ignoreRoots)
		{
			return null;
		}

		private static bool IsIgnored(Transform target, IList<Transform> roots)
		{
			return false;
		}

		private void MarkRect(bool[] blocked, float minX, float minZ, float maxX, float maxZ)
		{
		}

		public void ForceWalkable(Vector3 point, float radius)
		{
		}

		private Vector3 CellCenter(int x, int z, float y)
		{
			return default;
		}

		private bool ToCell(Vector3 point, out int x, out int z)
		{
			x = default;
			z = default;
			return false;
		}

		public bool IsWalkable(Vector3 point)
		{
			return false;
		}

		public float GroundAt(Vector3 point)
		{
			return 0f;
		}

		public bool TryNearestWalkable(Vector3 point, out Vector3 result)
		{
			result = default;
			return false;
		}

		public bool FindPath(Vector3 from, Vector3 to, List<Vector3> path)
		{
			return false;
		}

		private bool HasLineOfSight(int a, int b)
		{
			return false;
		}

		private static float Heuristic(int x, int z, int gx, int gz)
		{
			return 0f;
		}

		private void Push(int index)
		{
		}

		private int Pop()
		{
			return 0;
		}
	}
}
