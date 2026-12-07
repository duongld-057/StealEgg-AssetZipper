using UnityEngine;

public interface IInput
{
	Vector2 GetMovementInput();

	bool IsJumpPressed();

	void UpdateCamera(Transform cameraTransform);
}
