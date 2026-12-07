using System;
using TMPro;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class AdminAbuseCountdown : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text countdownText;

		[Tooltip("Скрывается, если Admin Abuse отключён. Можно не заполнять")]
		[SerializeField]
		private GameObject panelRoot;

		[SerializeField]
		private float refreshInterval;

		private DateTime nextOccurrenceUtc;

		private float nextRefreshTime;

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		private void Refresh()
		{
		}

		private void SetText(string value)
		{
		}

		private static string Format(DateTime utcNow, DateTime occurrenceUtc, TimeZoneInfo timeZone, bool russian)
		{
			return null;
		}

		private static string Plural(int value, string one, string few, string many)
		{
			return null;
		}
	}
}
