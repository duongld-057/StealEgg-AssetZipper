using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class BotTreadmill : MonoBehaviour
{
	[Tooltip("Точка, где стоит бот. Её forward — направление взгляда.")]
	[SerializeField]
	private Transform runAnchor;

	[Header("Levels")]
	[Tooltip("Уровни прокачки. Включён визуал только текущего уровня.")]
	[SerializeField]
	private List<TreadmillUpgradeLevel> levels;

	[Tooltip("Текущий уровень, с нуля. Обычно им управляет прокачка бота.")]
	[SerializeField]
	[Min(0f)]
	private int level;

	[Header("Auto Level")]
	[Tooltip("Уровень подтягивается под поинты скорости бота, как будто он его выкупил.")]
	[SerializeField]
	private bool autoLevelBySpeedPoints;

	[Tooltip("Сколько поинтов скорости нужно для каждого уровня. Длина должна совпадать со списком уровней; пусто — считается автоматически.")]
	[SerializeField]
	private double[] levelUnlockSpeedPoints;

	[Tooltip("Автопорог уровня = speedPerTick этого уровня * фактор.")]
	[SerializeField]
	[Min(0.1f)]
	private float unlockSpeedPointsFactor;

	[Min(0f)]
	[Header("Fallback")]
	[Tooltip("Награда за тик, если уровни не заданы.")]
	[SerializeField]
	private int speedPerTick;

	[Min(0.1f)]
	[SerializeField]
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
