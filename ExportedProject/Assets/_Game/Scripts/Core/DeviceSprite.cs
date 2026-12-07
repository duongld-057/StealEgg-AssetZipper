using UnityEngine;
using UnityEngine.UI;

public class DeviceSprite : MonoBehaviour
{
	[SerializeField]
	private Image spriteImage;

	[SerializeField]
	private Sprite mobileSprite;

	[SerializeField]
	private Sprite pcSprite;

	private void Start()
	{
		if (spriteImage == null) spriteImage = GetComponent<Image>();
		if (spriteImage == null) return;
		Sprite target = Application.isMobilePlatform ? mobileSprite : pcSprite;
		if (target != null) spriteImage.sprite = target;
	}
}
