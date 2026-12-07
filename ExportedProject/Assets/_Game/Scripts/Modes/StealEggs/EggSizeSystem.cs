using UnityEngine;

public static class EggSizeSystem
{
	public const float MinimumSize = 0.4f;

	public const float MaximumSize = 3f;

	public static float RollRandomSize()
	{
		float r = Random.value;
		if (r > 0.96f) return Random.Range(1.8f, MaximumSize);
		if (r > 0.8f) return Random.Range(1.1f, 1.8f);
		return Random.Range(0.75f, 1.15f);
	}

	public static float RollBigSize()
	{
		return Random.Range(1.8f, MaximumSize);
	}

	public static float Clamp(float size)
	{
		return Mathf.Clamp(size <= 0f ? 1f : size, MinimumSize, MaximumSize);
	}

	public static float GetStatMultiplier(float size)
	{
		return Mathf.Max(0.4f, Clamp(size));
	}
}
