using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	[SerializeField]
	private float handleRange = 1f;

	[SerializeField]
	private float deadZone = 0f;

	[SerializeField]
	private AxisOptions axisOptions = AxisOptions.Both;

	[SerializeField]
	private bool snapX;

	[SerializeField]
	private bool snapY;

	[SerializeField]
	protected RectTransform background;

	[SerializeField]
	private RectTransform handle;

	private RectTransform baseRect;

	private Canvas canvas;

	private Camera cam;

	private Vector2 input = Vector2.zero;

	public float Horizontal => snapX ? SnapFloat(input.x, AxisOptions.Horizontal) : input.x;

	public float Vertical => snapY ? SnapFloat(input.y, AxisOptions.Vertical) : input.y;

	public Vector2 Direction => new Vector2(Horizontal, Vertical);

	public float HandleRange
	{
		get => handleRange;
		set => handleRange = Mathf.Abs(value);
	}

	public float DeadZone
	{
		get => deadZone;
		set => deadZone = Mathf.Abs(value);
	}

	public AxisOptions AxisOptions
	{
		get => axisOptions;
		set => axisOptions = value;
	}

	public bool SnapX
	{
		get => snapX;
		set => snapX = value;
	}

	public bool SnapY
	{
		get => snapY;
		set => snapY = value;
	}

	protected virtual void Start()
	{
		baseRect = GetComponent<RectTransform>();
		canvas = GetComponentInParent<Canvas>();
		if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera)
			cam = canvas.worldCamera;

		Vector2 center = new Vector2(0.5f, 0.5f);
		if (background != null) background.pivot = center;
		if (handle != null)
		{
			handle.anchorMin = center;
			handle.anchorMax = center;
			handle.pivot = center;
			handle.anchoredPosition = Vector2.zero;
		}
	}

	public virtual void OnPointerDown(PointerEventData eventData)
	{
		OnDrag(eventData);
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (background == null) return;
		cam = (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera) ? canvas.worldCamera : null;
		Vector2 position = RectTransformUtility.WorldToScreenPoint(cam, background.position);
		Vector2 radius = background.sizeDelta * 0.5f;
		if (radius.x < 1f) radius.x = 1f;
		if (radius.y < 1f) radius.y = 1f;
		float scale = canvas != null ? canvas.scaleFactor : 1f;
		input = (eventData.position - position) / (radius * scale);
		FormatInput();
		HandleInput(input.magnitude, input.normalized, radius, cam);
		if (handle != null)
			handle.anchoredPosition = input * radius * handleRange;
	}

	protected virtual void HandleInput(float magnitude, Vector2 normalised, Vector2 radius, Camera cam)
	{
		if (magnitude > deadZone)
		{
			if (magnitude > 1f)
				input = normalised;
		}
		else
		{
			input = Vector2.zero;
		}
	}

	private void FormatInput()
	{
		if (axisOptions == AxisOptions.Horizontal)
			input = new Vector2(input.x, 0f);
		else if (axisOptions == AxisOptions.Vertical)
			input = new Vector2(0f, input.y);
	}

	private float SnapFloat(float value, AxisOptions snapAxis)
	{
		if (value == 0f) return value;
		if (axisOptions == AxisOptions.Both)
		{
			float angle = Vector2.Angle(input, Vector2.up);
			if (snapAxis == AxisOptions.Horizontal)
				return (angle < 22.5f || angle > 157.5f) ? 0f : (value > 0f ? 1f : -1f);
			if (snapAxis == AxisOptions.Vertical)
				return (angle > 67.5f && angle < 112.5f) ? 0f : (value > 0f ? 1f : -1f);
			return value;
		}
		return value > 0f ? 1f : (value < 0f ? -1f : 0f);
	}

	public virtual void OnPointerUp(PointerEventData eventData)
	{
		input = Vector2.zero;
		if (handle != null)
			handle.anchoredPosition = Vector2.zero;
	}

	protected Vector2 ScreenPointToAnchoredPosition(Vector2 screenPosition)
	{
		if (baseRect == null) baseRect = GetComponent<RectTransform>();
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect, screenPosition, cam, out Vector2 localPoint))
		{
			Vector2 pivotOffset = baseRect.pivot * baseRect.sizeDelta;
			return localPoint - (background != null ? background.anchorMax * baseRect.sizeDelta : Vector2.zero) + pivotOffset;
		}
		return Vector2.zero;
	}
}
