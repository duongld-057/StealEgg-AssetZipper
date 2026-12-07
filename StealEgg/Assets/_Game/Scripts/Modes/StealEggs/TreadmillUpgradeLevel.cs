using System;
using UnityEngine;

[Serializable]
public class TreadmillUpgradeLevel
{
	[Tooltip("Цена покупки этого уровня за внутриигровые деньги. У стартового (первого) уровня не используется")]
	public double price;

	[Tooltip("Сколько поинтов скорости дорожка начисляет за тик на этом уровне")]
	public int speedPerTick;

	[Tooltip("Визуал дорожки на этом уровне. Все остальные визуалы выключаются")]
	public GameObject visual;
}
