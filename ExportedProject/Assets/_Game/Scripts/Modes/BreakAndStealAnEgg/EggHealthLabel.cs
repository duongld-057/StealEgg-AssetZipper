using TMPro;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class EggHealthLabel : MonoBehaviour
	{
		private const float ShowDetailsDistance = 6f;

		private const float ShowDetailsAfterHitSeconds = 3f;

		private EggPickup egg;

		private EggLabelView view;

		private WorldLabelCuller.Entry cullEntry;

		private float lastHitTime;

		private bool? lastRussian;

		private long lastHealth;

		private float lastLuck;

		private bool detailsVisible;

		private bool chargeMode;

		public static EggHealthLabel Create(EggPickup owner, float height)
		{
			return null;
		}

		public void SetHeight(float height)
		{
		}

		public void SetSuppressed(bool suppressed)
		{
		}

		public void NotifyHit()
		{
		}

		public void EnterChargeMode()
		{
		}

		private void OnVisibilityChanging(bool visible)
		{
		}

		private void EnsureView()
		{
		}

		private void ApplyChargeLayout()
		{
		}

		private void LateUpdate()
		{
		}

		private bool IsPlayerClose()
		{
			return false;
		}

		private void Refresh(bool force)
		{
		}

		private static void SetText(TMP_Text text, string value)
		{
		}

		private static void SetActive(Component component, bool active)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
