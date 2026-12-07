using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	public sealed class BotPickaxe : MonoBehaviour
	{
		[Header("Animation")]
		[SerializeField]
		private Animator animator;

		[SerializeField]
		private string swingTrigger;

		[SerializeField]
		private string swingLayerName;

		[SerializeField]
		[Min(0.1f)]
		private float swingDuration;

		[Tooltip("Момент удара от начала замаха")]
		[Min(0f)]
		[SerializeField]
		private float hitDelay;

		[Min(0.1f)]
		[SerializeField]
		private float layerBlendSpeed;

		[Min(0.1f)]
		[SerializeField]
		[Header("Hit")]
		private float swingCooldown;

		[Min(0.1f)]
		[SerializeField]
		[Tooltip("Сколько метров от края яйца кирка ещё достаёт")]
		private float reach;

		private static PlayerPickaxeVisuals playerVisuals;

		private PickaxeDefinition definition;

		private GameObject model;

		private bool equipped;

		private float nextSwingTime;

		private float swingEndTime;

		private int swingLayerIndex;

		private bool hasSwingTrigger;

		private EggPickup pendingTarget;

		private float pendingHitTime;

		private bool hitPending;

		public PickaxeDefinition Definition => null;

		public long HitPower => 0L;

		public float SwingCooldown => 0f;

		public float Reach => 0f;

		public bool IsEquipped => false;

		public bool CanSwing => false;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
		}

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public static List<PickaxeDefinition> GetCatalog()
		{
			return null;
		}

		public void SetPickaxe(PickaxeDefinition pickaxe)
		{
		}

		public void Equip()
		{
		}

		public void Holster()
		{
		}

		public bool TrySwing(EggPickup target)
		{
			return false;
		}

		public bool IsInReach(EggPickup egg, float distance)
		{
			return false;
		}

		private void RebuildModel()
		{
		}

		private Transform FindMatchingBone(Transform playerRoot, Transform sourceBone)
		{
			return null;
		}

		private static string GetRelativePath(Transform root, Transform target)
		{
			return null;
		}

		private void SetModelVisible(bool visible)
		{
		}

		private void ResolveAnimator()
		{
		}

		private void UpdateLayerWeight()
		{
		}
	}
}
