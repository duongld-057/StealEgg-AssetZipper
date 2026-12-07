using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-2000)]
public sealed class StartupSequence : MonoBehaviour
{
	public enum StepKind
	{
		LoadFirstScene = 0,
		Wait = 1
	}

	[Serializable]
	public sealed class Step
	{
		public StepKind kind;

		[Tooltip("Пауза перед шагом, секунды реального времени.")]
		[Min(0f)]
		public float delay;

		[Tooltip("Ждать завершения шага перед следующим (для асинхронных SDK — с таймаутом).")]
		public bool waitForCompletion;

		[Tooltip("Сколько ждать завершения, секунды. 0 — без ограничения.")]
		[Min(0f)]
		public float timeout;

		public Step(StepKind kind, float delay, bool waitForCompletion, float timeout = 0f)
		{
			this.kind = kind;
			this.delay = delay;
			this.waitForCompletion = waitForCompletion;
			this.timeout = timeout;
		}
	}

	public const string BootstrapScene = "Bootstrap";

	[SerializeField]
	[Tooltip("Шаги запуска по приоритету: сверху — раньше.")]
	private Step[] steps;

	[SerializeField]
	private string firstScene;

	[SerializeField]
	[Tooltip("Сколько кадров держать экран загрузки после появления игровой сцены (Start'ы и первая отрисовка).")]
	[Min(0f)]
	private int framesBeforeReveal;

	private static bool started;

	private static bool? bootstrapLaunch;

	public static bool IsBootstrapLaunch => bootstrapLaunch ?? false;

	public static Step[] DefaultSteps()
	{
		return new[]
		{
			new Step(StepKind.LoadFirstScene, 0f, true, 0f)
		};
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		started = false;
		bootstrapLaunch = null;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void DetectLaunchScene()
	{
		if (bootstrapLaunch == null)
		{
			string activeName = SceneManager.GetActiveScene().name;
			bootstrapLaunch = string.Equals(activeName, BootstrapScene, StringComparison.OrdinalIgnoreCase);
		}
	}

	private void Awake()
	{
		if (started)
		{
			Destroy(gameObject);
			return;
		}
		started = true;
		DontDestroyOnLoad(gameObject);
	}

	private IEnumerator Start()
	{
		LoadingScreen.Show();
		LoadingScreen.SetProgress(0.05f);

		Step[] runSteps = (steps != null && steps.Length > 0) ? steps : DefaultSteps();
		bool loadedFirst = false;

		for (int i = 0; i < runSteps.Length; i++)
		{
			Step step = runSteps[i];
			if (step == null) continue;

			if (step.delay > 0f)
				yield return new WaitForSecondsRealtime(step.delay);

			if (step.kind == StepKind.LoadFirstScene)
				loadedFirst = true;

			IEnumerator routine = Run(step.kind);
			if (routine != null)
			{
				if (step.waitForCompletion)
					yield return WithTimeout(routine, step.timeout);
				else
					StartCoroutine(WithTimeout(routine, step.timeout));
			}
		}

		if (!loadedFirst)
		{
			yield return LoadFirstScene();
		}

		Destroy(gameObject);
	}

	private IEnumerator Run(StepKind kind)
	{
		switch (kind)
		{
			case StepKind.LoadFirstScene:
				return LoadFirstScene();
			case StepKind.Wait:
				return null;
			default:
				return null;
		}
	}

	private IEnumerator WithTimeout(IEnumerator routine, float timeout)
	{
		if (routine == null) yield break;
		float until = timeout > 0f ? Time.realtimeSinceStartup + timeout : float.PositiveInfinity;
		while (routine.MoveNext())
		{
			yield return routine.Current;
			if (Time.realtimeSinceStartup >= until)
				yield break;
		}
	}

	private IEnumerator LoadFirstScene()
	{
		string target = string.IsNullOrEmpty(firstScene) ? GameModes.SelectScene : firstScene;
		yield return GameModes.LoadFirstScene(target);

		int frames = Mathf.Max(0, framesBeforeReveal);
		for (int i = 0; i < frames; i++)
			yield return null;

		LoadingScreen.SetProgress(1f);
		LoadingScreen.Hide();
	}
}
