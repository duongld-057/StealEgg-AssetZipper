using UnityEngine;

public class SimpleBillboard : BillboardBase
{
	public enum BillboardMode
	{
		LookAtCamera = 0,
		CameraForward = 1,
		VerticalOnly = 2
	}

	[SerializeField]
	[Header("Режим Billboard")]
	private BillboardMode mode;

	[SerializeField]
	[Header("Скрытие по дистанции")]
	private bool hideByDistance;

	[SerializeField]
	private float maxVisibleDistance = 50f;

	[SerializeField]
	private bool disableGameObjectInsteadOfRenderer;

	[SerializeField]
	private GameObject targetObjectToDisable;

	private Renderer[] renderers;

	private bool isVisible = true;

	protected override void Awake()
	{
		base.Awake();
		renderers = GetComponentsInChildren<Renderer>(true);
	}

	protected override void PerformBillboard()
	{
		UpdateVisibility();
		if (!isVisible) return;

		Quaternion rot = mode switch
		{
			BillboardMode.LookAtCamera => CalculateLookAtRotation(),
			BillboardMode.CameraForward => CalculateCameraForwardRotation(),
			BillboardMode.VerticalOnly => CalculateVerticalOnlyRotation(),
			_ => CalculateCameraForwardRotation()
		};
		transform.rotation = ApplyAxisLocks(rot);
	}

	private Quaternion CalculateLookAtRotation()
	{
		Vector3 dir = GetDirectionToCamera();
		if (dir.sqrMagnitude < 0.0001f) return transform.rotation;
		return Quaternion.LookRotation(dir);
	}

	private Quaternion CalculateCameraForwardRotation()
	{
		if (cameraTransform == null) return transform.rotation;
		Vector3 fwd = invertDirection ? -cameraTransform.forward : cameraTransform.forward;
		return Quaternion.LookRotation(fwd, cameraTransform.up);
	}

	private Quaternion CalculateVerticalOnlyRotation()
	{
		Vector3 dir = GetDirectionToCamera();
		dir.y = 0f;
		if (dir.sqrMagnitude < 0.0001f) return transform.rotation;
		return Quaternion.LookRotation(dir);
	}

	private void UpdateVisibility()
	{
		if (!hideByDistance || cameraTransform == null || maxVisibleDistance <= 0f) return;
		float sqrDist = (cameraTransform.position - transform.position).sqrMagnitude;
		bool shouldShow = sqrDist <= maxVisibleDistance * maxVisibleDistance;
		if (shouldShow != isVisible)
			SetVisibility(shouldShow);
	}

	private void SetVisibility(bool visible)
	{
		isVisible = visible;
		if (disableGameObjectInsteadOfRenderer)
			SetGameObjectEnabled(visible);
		else
			SetRenderersEnabled(visible);
	}

	private void SetRenderersEnabled(bool enabled)
	{
		if (renderers == null) return;
		for (int i = 0; i < renderers.Length; i++)
		{
			if (renderers[i] != null) renderers[i].enabled = enabled;
		}
	}

	private void SetGameObjectEnabled(bool enabled)
	{
		GameObject target = targetObjectToDisable != null ? targetObjectToDisable : null;
		if (target != null && target != gameObject)
			target.SetActive(enabled);
	}
}
