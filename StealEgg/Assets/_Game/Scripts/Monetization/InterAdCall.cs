using TMPro;
using UnityEngine;

public class InterAdCall : MonoBehaviour
{
	public static InterAdCall Instance;

	[SerializeField]
	private GameObject _warningPanel;

	[SerializeField]
	private TMP_Text _warningText;

	[SerializeField]
	private int countdownSeconds;

	[SerializeField]
	private bool pauseDuringCountdown;

	[SerializeField]
	private int _intersInterval;

	private float _adTime;

	private bool _isCounting;

	private float _endTime;

	private float _timeScaleBeforePause;

	private bool _pausedForAd;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void Show()
	{
	}

	private void ResumeAfterAd()
	{
	}

	private void OnDestroy()
	{
	}
}
