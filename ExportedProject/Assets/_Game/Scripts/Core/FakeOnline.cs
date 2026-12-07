using System;
using UnityEngine;

public static class FakeOnline
{
	private const int NightMinimum = 6200;

	private const int EveningPeak = 18400;

	private static readonly float[] Shares = new[] { 0.46f, 0.31f, 0.23f };

	public static int ModeCount => Shares.Length;

	public static int Total(DateTime localNow)
	{
		float hour = localNow.Hour + localNow.Minute / 60f;
		float wave = 0.5f + 0.5f * Mathf.Sin((hour - 9f) / 24f * Mathf.PI * 2f);
		int baseVal = Mathf.RoundToInt(Mathf.Lerp(NightMinimum, EveningPeak, wave));
		int jitter = ((localNow.Minute * 37 + localNow.Second * 13) % 180) - 90;
		return Mathf.Max(100, baseVal + jitter);
	}

	public static int ForMode(int modeIndex, DateTime localNow)
	{
		int total = Total(localNow);
		float share = (modeIndex >= 0 && modeIndex < Shares.Length) ? Shares[modeIndex] : (1f / Mathf.Max(1, ModeCount));
		return Mathf.Max(10, Mathf.RoundToInt(total * share));
	}

	public static string Format(int value)
	{
		if (value >= 1000)
			return (value / 1000f).ToString("0.0") + "K";
		return value.ToString();
	}
}
