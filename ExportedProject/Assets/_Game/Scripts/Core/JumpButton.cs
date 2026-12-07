using UnityEngine;
using UnityEngine.UI;

public class JumpButton : MonoBehaviour
{
	private Button jumpButtton;

	public bool WasPressed { get; private set; }

	private void Awake()
	{
		jumpButtton = GetComponent<Button>();
		if (jumpButtton != null)
		{
			jumpButtton.onClick.AddListener(() => WasPressed = true);
		}
	}

	public void ResetState()
	{
		WasPressed = false;
	}
}
