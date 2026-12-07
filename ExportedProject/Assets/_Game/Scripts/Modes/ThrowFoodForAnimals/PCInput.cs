using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class PCInput : IInput
	{
		public Vector2 GetMovementInput()
		{
			float h = Input.GetAxisRaw("Horizontal");
			float v = Input.GetAxisRaw("Vertical");
			if (MobileInput.Instance != null)
			{
				Vector2 m = MobileInput.Instance.GetMovementInput();
				if (Mathf.Abs(h) < 0.01f && Mathf.Abs(v) < 0.01f && m.sqrMagnitude > 0.01f)
					return m;
			}
			return new Vector2(h, v);
		}

		public bool IsJumpPressed()
		{
			if (Input.GetKeyDown(KeyCode.Space)) return true;
			return MobileInput.Instance != null && MobileInput.Instance.IsJumpPressed();
		}

		public void UpdateCamera(Transform camera)
		{
		}
	}
}
