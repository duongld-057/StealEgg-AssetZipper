using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ModeSelectScreen : MonoBehaviour
{
	[Serializable]
	public sealed class ModeCard
	{
		public string sceneName;

		public Button playButton;

		public TMP_Text onlineText;
	}

	[SerializeField]
	private ModeCard[] cards;

	[SerializeField]
	private TMP_Text totalOnlineText;

	[SerializeField]
	private Button closeButton;

	[Min(0.5f)]
	[SerializeField]
	private float refreshInterval = 5f;

	private float nextRefresh;

	private void Awake()
	{
		if (cards != null)
		{
			for (int i = 0; i < cards.Length; i++)
			{
				ModeCard card = cards[i];
				if (card != null && card.playButton != null)
				{
					string targetScene = card.sceneName;
					card.playButton.onClick.AddListener(() =>
					{
						if (!string.IsNullOrEmpty(targetScene))
							GameModes.Load(targetScene);
					});
				}
			}
		}

		if (closeButton != null)
		{
			closeButton.onClick.AddListener(() => GameModes.OpenMainGame());
		}
	}

	private void OnEnable()
	{
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		Refresh();
		nextRefresh = Time.unscaledTime + Mathf.Max(0.5f, refreshInterval);
	}

	private void Update()
	{
		if (Time.unscaledTime >= nextRefresh)
		{
			Refresh();
			nextRefresh = Time.unscaledTime + Mathf.Max(0.5f, refreshInterval);
		}
	}

	private void Refresh()
	{
		DateTime now = DateTime.Now;
		if (totalOnlineText != null)
			totalOnlineText.text = FakeOnline.Format(FakeOnline.Total(now));

		if (cards != null)
		{
			for (int i = 0; i < cards.Length; i++)
			{
				if (cards[i] != null && cards[i].onlineText != null)
					cards[i].onlineText.text = FakeOnline.Format(FakeOnline.ForMode(i, now));
			}
		}
	}
}
