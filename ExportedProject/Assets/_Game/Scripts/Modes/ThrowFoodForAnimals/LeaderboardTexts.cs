using System.Collections.Generic;
using TMPro;
using UnityEngine;
using romanlee17.MirraGames.Interfaces;

namespace ThrowFoodForAnimals
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(100)]
	public sealed class LeaderboardTexts : MonoBehaviour
	{
		private const int TopPlayers = 3;

		private const int PlayersAround = 3;

		private const float PollInterval = 0.25f;

		private const string CurrentPlayerColor = "#FFE000";

		[SerializeField]
		private TMP_Text incomeInSecText;

		[SerializeField]
		private TMP_Text indexText;

		private PlayerBase playerBase;

		private float nextPollTime;

		private double lastIncome;

		private double lastIndex;

		private float lastDrift;

		private LanguageType lastLanguage;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		public void RefreshLeaderboards()
		{
		}

		private void RefreshIfChanged()
		{
		}

		private double GetIncomePerSecond()
		{
			return 0.0;
		}

		private static int GetDiscoveredPetCount()
		{
			return 0;
		}

		private static string FormatTable(List<FakeLeaderboard.Row> rows, bool formatAsIncome)
		{
			return null;
		}

		private static string SanitizeName(string value)
		{
			return null;
		}
	}
}
