using UnityEngine;
using UnityEngine.SceneManagement;

namespace ThrowFoodForAnimals
{
	internal static class ModeHooks
	{
		private static bool beforeHooksDone;

		private static void RunBeforeSceneHooks()
		{
		}

		private static void RunAfterSceneHooks()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Install()
		{
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void BeforeFirstScene()
		{
		}

		private static void OnSceneLoading(string sceneName)
		{
		}

		private static void RunBefore()
		{
		}

		private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		private static void OnBeforeSceneChange(string from, string to)
		{
		}
	}
}
