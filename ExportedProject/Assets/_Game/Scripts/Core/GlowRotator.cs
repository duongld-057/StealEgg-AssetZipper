using DG.Tweening;
using UnityEngine;

public class GlowRotator : MonoBehaviour
{
	[SerializeField]
	private float rotationSpeed = 30f;

	[SerializeField]
	private Ease ease;

	[SerializeField]
	private LoopType loopType;

	private void Start()
	{
	}

	private void Update()
	{
		float speed = Mathf.Abs(rotationSpeed) > 0.001f ? rotationSpeed : 30f;
		transform.Rotate(0f, 0f, -speed * Time.unscaledDeltaTime);
	}
}
