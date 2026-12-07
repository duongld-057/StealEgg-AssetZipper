using UnityEngine;

public class InteractionPanelBillboard : BillboardBase
{
	protected override void Awake()
	{
		base.Awake();
	}

	protected override void PerformBillboard()
	{
		if (cameraTransform == null) return;
		Vector3 fwd = invertDirection ? -cameraTransform.forward : cameraTransform.forward;
		transform.rotation = ApplyAxisLocks(Quaternion.LookRotation(fwd, cameraTransform.up));
	}
}
