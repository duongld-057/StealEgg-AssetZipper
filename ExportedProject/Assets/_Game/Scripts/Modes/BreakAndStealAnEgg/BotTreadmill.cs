using System.Collections.Generic;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	public sealed class BotTreadmill : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("Точка, где стоит бот. Её forward — направление взгляда.")]
		private Transform runAnchor;

		[Tooltip("Уровни прокачки. Включён визуал только текущего уровня.")]
		[Header("Levels")]
		[SerializeField]
		private List<TreadmillUpgradeLevel> levels;

		[Min(0f)]
		[Tooltip("Текущий уровень, с нуля. Обычно им управляет прокачка бота.")]
		[SerializeField]
		private int level;

		[Header("Auto Level")]
		[Tooltip("Уровень подтягивается под поинты скорости бота, как будто он его выкупил.")]
		[SerializeField]
		private bool autoLevelBySpeedPoints;

		[Tooltip("Сколько поинтов скорости нужно для каждого уровня. Длина должна совпадать со списком уровней; пусто — считается автоматически.")]
		[SerializeField]
		private double[] levelUnlockSpeedPoints;

		[Tooltip("Автопорог уровня = speedPerTick этого уровня * фактор.")]
		[Min(0.1f)]
		[SerializeField]
		private float unlockSpeedPointsFactor;

		[Header("Fallback")]
		[Tooltip("Награда за тик, если уровни не заданы.")]
		[SerializeField]
		[Min(0f)]
		private int speedPerTick;

		[SerializeField]
		[Min(0.1f)]
		private float tickInterval;

		private BotBrain occupant;

		public Transform RunAnchor => null;

		public float TickInterval => 0f;

		public bool IsFree => false;

		public int Level => 0;

		public int LevelCount => 0;

		public bool AutoLevelBySpeedPoints => false;

		public int SpeedPerTick => 0;

		public void Setup(Transform anchor, List<TreadmillUpgradeLevel> upgradeLevels, int startLevel, int fallbackSpeedPerTick, float interval)
		{
		}

		public double GetUnlockSpeedPoints(int index)
		{
			return 0.0;
		}

		public void RefreshLevel(double speedPoints)
		{
		}

		public void SetUnlockThresholds(double[] thresholds)
		{
		}

		public void SetLevel(int value)
		{
		}

		[ContextMenu("Apply Level Visuals")]
		public void ApplyLevelVisuals()
		{
		}

		public bool TryOccupy(BotBrain bot)
		{
			return false;
		}

		public void Release(BotBrain bot)
		{
		}

		private TreadmillUpgradeLevel GetLevel(int index)
		{
			return null;
		}

		private void Awake()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
