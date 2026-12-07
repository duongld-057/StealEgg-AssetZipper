using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public sealed class EggGameHud : MonoBehaviour
	{
		[SerializeField]
		private GameObject runBanner;

		[SerializeField]
		private TMP_Text runText;

		[SerializeField]
		private GameObject securedToast;

		[SerializeField]
		private TMP_Text securedText;

		private Tween toastTween;
		private Coroutine toastRoutine;

		public static EggGameHud Instance { get; private set; }

		private void Awake()
		{
			Instance = this;
			if (runBanner != null) runBanner.SetActive(false);
			if (securedToast != null) securedToast.SetActive(false);
		}

		private void OnDestroy()
		{
			if (Instance == this) Instance = null;
		}

		public void SetRunning(bool value)
		{
			if (runBanner != null) runBanner.SetActive(value);
		}

		public void ShowSecured(EggDefinition egg)
		{
			if (securedToast == null) return;
			if (securedText != null && egg != null)
				securedText.text = $"Secured {egg.DisplayName}!";
			if (toastRoutine != null) StopCoroutine(toastRoutine);
			toastRoutine = StartCoroutine(ToastRoutine());
		}

		private IEnumerator ToastRoutine()
		{
			securedToast.SetActive(true);
			yield return new WaitForSecondsRealtime(2f);
			securedToast.SetActive(false);
			toastRoutine = null;
		}
	}
}
