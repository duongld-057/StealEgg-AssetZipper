using UnityEngine;

public static class GamePrefs
{
	private sealed class Flusher : MonoBehaviour
	{
		private void Update()
		{
		}

		private void OnApplicationPause(bool paused)
		{
		}

		private void OnApplicationFocus(bool focused)
		{
		}

		private void OnApplicationQuit()
		{
		}

		private static void FlushToDisk()
		{
		}
	}

	private const float FlushDelay = 2f;

	private static bool dirty;

	private static bool pendingDiskWrite;

	private static float dirtySince;

	public static void SetInt(string key, int value)
	{
	}

	public static void SetFloat(string key, float value)
	{
	}

	public static void SetBool(string key, bool value)
	{
	}

	public static void SetString(string key, string value)
	{
	}

	public static void DeleteKey(string key)
	{
	}

	public static void Save()
	{
	}

	public static void SaveNow()
	{
	}

	private static void MarkDirty()
	{
	}

	private static void Flush()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetState()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void CreateFlusher()
	{
	}
}
