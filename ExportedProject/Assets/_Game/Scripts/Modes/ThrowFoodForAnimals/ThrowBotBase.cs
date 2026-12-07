using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class ThrowBotBase : MonoBehaviour
	{
		private readonly List<ThrowBotPenPet> pets;

		private IReadOnlyList<GameObject> barSources;

		private Vector3[] barScales;

		private Transform barModelsRoot;

		private GameObject activeBar;

		private TMP_Text barLabel;

		private TMP_Text signLabel;

		private Bounds penBounds;

		private float barModelHeight;

		private float clipGripHeight;

		public Vector3 PenCenter { get; private set; }

		public float GroundY { get; set; }

		public Vector3 PenEntrance { get; private set; }

		public Transform BarHang { get; private set; }

		public Transform BarExit { get; private set; }

		public Vector3 ShopPoint { get; private set; }

		public Vector3 ShopFacePoint { get; private set; }

		public float ThrowX { get; private set; }

		public IReadOnlyList<ThrowBotPenPet> Pets => null;

		public Bounds PenBounds => default;

		public static ThrowBotBase Build(Transform parent, ThrowBotSettings settings, ThrowBotSettings.BaseEntry entry, int index)
		{
			return null;
		}

		private static GameObject CloneInactive(GameObject source, Transform parent)
		{
			return null;
		}

		private static void RestoreBatchedMeshes(Transform clone, Transform prefab)
		{
		}

		private static Transform FindSame(Transform target, Transform root, Transform otherRoot)
		{
			return null;
		}

		private static void StripGameplay(GameObject target)
		{
		}

		public static TextMeshPro CreateWorldText(string name, Transform parent, Vector3 position, float size)
		{
			return null;
		}

		public void SetOwnerName(string owner)
		{
		}

		public void SetBar(WeightItemData data)
		{
		}

		public float GripOffset(Vector3 feet)
		{
			return 0f;
		}

		public Vector3 RandomPenPoint()
		{
			return default;
		}

		public ThrowBotPenPet AddPet(ThrowBot.Pet pet, Vector3 position, int capacity, out ThrowBot.Pet removed)
		{
			removed = null;
			return null;
		}
	}
}
