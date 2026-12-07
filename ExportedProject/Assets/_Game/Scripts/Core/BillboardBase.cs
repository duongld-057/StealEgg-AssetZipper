using UnityEngine;

public abstract class BillboardBase : MonoBehaviour
{
	[Header("Настройки камеры")]
	[SerializeField]
	protected Camera targetCamera;

	[SerializeField]
	protected bool useMainCamera = true;

	[SerializeField]
	[Header("Оси поворота")]
	protected bool lockX;

	[SerializeField]
	protected bool lockY;

	[SerializeField]
	protected bool lockZ;

	[Header("Дополнительные настройки")]
	[SerializeField]
	protected bool invertDirection;

	protected Transform cameraTransform;

	protected Vector3 initialRotation;

	protected virtual void Awake()
	{
		initialRotation = transform.eulerAngles;
		InitializeCamera();
	}

	protected virtual void Start()
	{
		if (cameraTransform == null) InitializeCamera();
	}

	protected virtual void LateUpdate()
	{
		if (cameraTransform == null)
		{
			InitializeCamera();
			if (cameraTransform == null) return;
		}
		PerformBillboard();
	}

	protected virtual void InitializeCamera()
	{
		if (targetCamera == null || useMainCamera)
		{
			Camera main = Camera.main;
			if (main != null) targetCamera = main;
		}
		if (targetCamera != null)
			cameraTransform = targetCamera.transform;
	}

	protected abstract void PerformBillboard();

	protected Vector3 GetDirectionToCamera()
	{
		if (cameraTransform == null) return Vector3.forward;
		Vector3 dir = cameraTransform.position - transform.position;
		return invertDirection ? -dir : dir;
	}

	protected Quaternion ApplyAxisLocks(Quaternion rotation)
	{
		Vector3 euler = rotation.eulerAngles;
		if (lockX) euler.x = initialRotation.x;
		if (lockY) euler.y = initialRotation.y;
		if (lockZ) euler.z = initialRotation.z;
		return Quaternion.Euler(euler);
	}

	public virtual void SetTargetCamera(Camera camera)
	{
		targetCamera = camera;
		cameraTransform = camera != null ? camera.transform : null;
	}

	public Camera GetTargetCamera() => targetCamera;
}
