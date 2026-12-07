using UnityEngine;
using UnityEngine.Events;

namespace BreakAndStealAnEgg
{
	public class BrainrotPickup : InteractionTrigger
	{
		[Header("Brainrot Data")]
		[SerializeField]
		private BrainrotData brainrotData;

		[SerializeField]
		[Header("Despawn Settings")]
		private float despawnTime;

		[SerializeField]
		private bool enableDespawn;

		[Header("UI")]
		[SerializeField]
		private BrainrotInfoUI infoUI;

		[Header("Pickup Events")]
		[SerializeField]
		private UnityEvent onPickedUp;

		[SerializeField]
		private UnityEvent onDespawned;

		private float remainingTime;

		private bool isPickedUp;

		public BrainrotData Data => null;

		public float RemainingTime => 0f;

		public bool IsPickedUp => false;

		protected override void Start()
		{
		}

		protected override void Update()
		{
		}

		private bool CanPlayerPickUpMore()
		{
			return false;
		}

		public override void OnInteractionCompleted()
		{
		}

		protected virtual void OnPickedUp()
		{
		}

		private void Despawn()
		{
		}

		public void SetBrainrotData(BrainrotData data, float despawnDuration = 30f)
		{
		}

		public void SetRemainingTime(float time)
		{
		}

		public void DisableDespawn()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
