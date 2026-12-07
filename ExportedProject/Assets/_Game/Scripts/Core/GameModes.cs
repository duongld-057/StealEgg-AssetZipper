using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameModes
{
	public const string MainScene = "Game";

	public const string SelectScene = "ModeSelect";

	public const string ThrowFoodForAnimalsScene = "ThrowFoodForAnimals";

	public const string BreakAndStealAnEggScene = "BreakAndStealAnEgg";

	private const string TransitScene = "[Transit]";

	private static readonly HashSet<string> PersistentServiceTypes = new HashSet<string>
	{
		"LoadingScreen",
		"GameModesRunner",
		"StartupSequence"
	};

	private static bool loading;

	private static string launchScene;

	private static bool mainSceneWasLeft;

	private static GameModesRunner runner;

	public static string CurrentScene => SceneManager.GetActiveScene().name;

	public static bool IsInMainGame => string.Equals(CurrentScene, MainScene, StringComparison.OrdinalIgnoreCase);

	public static bool MainSceneLoaded => IsInMainGame;

	public static bool IsLoading => loading;

	private static GameModesRunner Runner
	{
		get
		{
			if (runner == null)
			{
				GameObject go = new GameObject("[GameModesRunner]");
				UnityEngine.Object.DontDestroyOnLoad(go);
				runner = go.AddComponent<GameModesRunner>();
			}
			return runner;
		}
	}

	public static event Action<string, string> BeforeSceneChange;

	public static event Action<string> SceneLoading;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		loading = false;
		launchScene = null;
		mainSceneWasLeft = false;
		runner = null;
		BeforeSceneChange = null;
		SceneLoading = null;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void RememberLaunchScene()
	{
		launchScene = SceneManager.GetActiveScene().name;
		SceneManager.sceneLoaded -= OnSceneLoaded;
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name == MainScene || scene.name == BreakAndStealAnEggScene || scene.name == ThrowFoodForAnimalsScene)
		{
			ModeBackButton.Ensure(scene.name);
		}
		if (scene.name == MainScene && mainSceneWasLeft)
		{
			RerunMainGameBootstraps();
		}
	}

	private static void RerunMainGameBootstraps()
	{
		mainSceneWasLeft = false;
	}

	public static void OpenModeSelect() => Load(SelectScene);

	public static void OpenMainGame() => Load(MainScene);

	public static void OpenThrowFoodForAnimals() => Load(ThrowFoodForAnimalsScene);

	public static void OpenBreakAndStealAnEgg() => Load(BreakAndStealAnEggScene);

	public static void Load(string sceneName)
	{
		if (string.IsNullOrEmpty(sceneName) || loading) return;
		string from = CurrentScene;
		if (string.Equals(from, MainScene, StringComparison.OrdinalIgnoreCase) && !string.Equals(sceneName, MainScene, StringComparison.OrdinalIgnoreCase))
		{
			mainSceneWasLeft = true;
		}
		Runner.StartCoroutine(SwitchRoutine(from, sceneName));
	}

	internal static IEnumerator LoadFirstScene(string sceneName)
	{
		loading = true;
		yield return LoadSceneRoutine(sceneName, 0.1f);
		loading = false;
	}

	private static IEnumerator SwitchRoutine(string from, string to)
	{
		loading = true;
		Time.timeScale = 1f;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;

		BeforeSceneChange?.Invoke(from, to);
		LoadingScreen.Show();
		LoadingScreen.SetProgress(0.1f);

		yield return null;
		DestroyGameSingletons();
		LoadingScreen.SetProgress(0.25f);

		AsyncOperation cleanup = Resources.UnloadUnusedAssets();
		if (cleanup != null)
		{
			while (!cleanup.isDone)
				yield return null;
		}

		yield return LoadSceneRoutine(to, 0.35f);

		yield return null;
		LoadingScreen.SetProgress(1f);
		LoadingScreen.Hide();
		loading = false;
	}

	private static IEnumerator LoadSceneRoutine(string sceneName, float progressFrom)
	{
		SceneLoading?.Invoke(sceneName);
		AsyncOperation load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
		if (load == null)
		{
			Debug.LogError($"[GameModes] Failed to load scene '{sceneName}'.");
			yield break;
		}
		while (!load.isDone)
		{
			float p = Mathf.Lerp(progressFrom, 0.95f, Mathf.Clamp01(load.progress / 0.9f));
			LoadingScreen.SetProgress(p);
			yield return null;
		}
		LoadingScreen.SetProgress(1f);
	}

	private static void DestroyGameSingletons()
	{
		GameObject probe = new GameObject("[DDOLProbe]");
		UnityEngine.Object.DontDestroyOnLoad(probe);
		Scene ddol = probe.scene;
		UnityEngine.Object.Destroy(probe);

		if (ddol.IsValid())
		{
			GameObject[] roots = ddol.GetRootGameObjects();
			for (int i = 0; i < roots.Length; i++)
			{
				if (roots[i] != null && ShouldDestroy(roots[i]))
				{
					UnityEngine.Object.Destroy(roots[i]);
				}
			}
		}
	}

	private static bool ShouldDestroy(GameObject root)
	{
		if (root == null) return false;
		MonoBehaviour[] comps = root.GetComponents<MonoBehaviour>();
		for (int i = 0; i < comps.Length; i++)
		{
			if (comps[i] != null && PersistentServiceTypes.Contains(comps[i].GetType().Name))
				return false;
		}
		return true;
	}
}
