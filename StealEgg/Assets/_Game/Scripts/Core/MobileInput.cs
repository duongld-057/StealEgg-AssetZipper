using UnityEngine;

public class MobileInput : MonoBehaviour, IInput
{
	[SerializeField]
	private FloatingJoystick joystick;

	[SerializeField]
	private JumpButton jumpButton;

	public static MobileInput Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public Vector2 GetMovementInput()
	{
		if (joystick != null)
		{
			Vector2 joy = joystick.Direction;
			if (joy.sqrMagnitude > 0.001f) return joy;
		}
		// Fallback to keyboard in Editor/Desktop
		return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
	}

	public bool IsJumpPressed()
	{
		if (jumpButton != null && jumpButton.WasPressed)
		{
			jumpButton.ResetState();
			return true;
		}
		return Input.GetKeyDown(KeyCode.Space);
	}

	public void UpdateCamera(Transform cameraTransform)
	{
	}
}
