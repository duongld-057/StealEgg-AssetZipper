using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BreakAndStealAnEgg
{
	[DefaultExecutionOrder(-100)]
	public class BaseUpgradeSystem : MonoBehaviour
	{
		private const string SaveKeyLevel = "base_upgrade_level";

		[SerializeField]
		[Tooltip("Ссылка на PlayerBase для добавления слотов")]
		[Header("References")]
		private PlayerBase playerBase;

		[Tooltip("Список уровней прокачки")]
		[SerializeField]
		[Header("Upgrade Levels")]
		private List<BaseUpgradeLevel> upgradeLevels;

		[Header("UI")]
		[SerializeField]
		[Tooltip("Текст отображения текущего/максимального уровня")]
		private TMP_Text levelText;

		[SerializeField]
		[Tooltip("Текст отображения цены следующего уровня")]
		private TMP_Text priceText;

		[Tooltip("Кнопка покупки прокачки")]
		[SerializeField]
		private Button purchaseButton;

		private int currentLevel;

		[CompilerGenerated]
		private Action<int> m_OnLevelPurchased;

		public int CurrentLevel => 0;

		public int MaxLevel => 0;

		public bool IsMaxLevel => false;

		public double NextLevelPrice => 0.0;

		public event Action<int> OnLevelPurchased
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnPurchaseButtonClicked()
		{
		}

		private void DisableAllUpgrades()
		{
		}

		public bool TryPurchaseNextLevel()
		{
			return false;
		}

		private void ApplyLevel(int levelIndex)
		{
		}

		private void UpdateUI()
		{
		}

		private void Save()
		{
		}

		private void Load()
		{
		}

		public void ResetProgress()
		{
		}
	}
}
