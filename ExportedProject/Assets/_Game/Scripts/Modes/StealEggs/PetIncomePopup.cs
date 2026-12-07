using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

public sealed class PetIncomePopup : MonoBehaviour
{
	[SerializeField]
	private TMP_Text incomeText;

	[Min(0.05f)]
	[SerializeField]
	private float lifetime;

	[SerializeField]
	[Min(0f)]
	private float riseDistance;

	[SerializeField]
	[Min(0f)]
	private float fadeDelay;

	private Sequence sequence;

	private Action<PetIncomePopup> onFinished;

	private Camera worldCamera;

	public bool IsPlaying { get; private set; }

	public void Setup(TMP_Text value)
	{
	}

	public void Play(Vector3 worldPosition, double incomePerSecond, Action<PetIncomePopup> finished)
	{
	}

	private void LateUpdate()
	{
	}

	private void FaceCamera()
	{
	}

	private void Finish()
	{
	}

	private void StopAnimation()
	{
	}

	private void OnDisable()
	{
	}
}
