using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class GuardProceduralWalk : MonoBehaviour
	{
		[SerializeField]
		[Min(0.1f)]
		private float stepLength = 1.5f;

		[SerializeField]
		[Min(0f)]
		private float bobHeight = 0.12f;

		[SerializeField]
		[Min(0f)]
		private float swayDegrees = 6f;

		private Vector3 basePosition;
		private Quaternion baseRotation;
		private Vector3 lastPosition;
		private float phase;

		private void Awake()
		{
			basePosition = transform.localPosition;
			baseRotation = transform.localRotation;
			lastPosition = transform.parent != null ? transform.parent.position : transform.position;
		}

		private void LateUpdate()
		{
			Vector3 worldPos = transform.parent != null ? transform.parent.position : transform.position;
			float moved = Vector3.Distance(worldPos, lastPosition);
			lastPosition = worldPos;
			if (moved > 0.001f)
			{
				phase += (moved / Mathf.Max(0.1f, stepLength)) * Mathf.PI * 2f;
				float bob = Mathf.Abs(Mathf.Sin(phase)) * bobHeight;
				float sway = Mathf.Sin(phase) * swayDegrees;
				transform.localPosition = basePosition + new Vector3(0f, bob, 0f);
				transform.localRotation = baseRotation * Quaternion.Euler(0f, 0f, sway);
			}
			else
			{
				transform.localPosition = Vector3.Lerp(transform.localPosition, basePosition, Time.deltaTime * 10f);
				transform.localRotation = Quaternion.Slerp(transform.localRotation, baseRotation, Time.deltaTime * 10f);
			}
		}
	}
}
