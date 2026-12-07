using System;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	[Serializable]
	public class LuckyBlockDropItem
	{
		[Tooltip("Данные брайнрота")]
		public BrainrotData brainrot;

		[Tooltip("Шанс выпадения в процентах (0-100)")]
		[Range(0f, 100f)]
		public float dropChance;

		[Tooltip("Минимальное количество открытий до того как этот брайнрот может выпасть (0 = сразу доступен). Pity счётчик копится с первого открытия!")]
		public int minOpeningsBeforeDrop;
	}
}
