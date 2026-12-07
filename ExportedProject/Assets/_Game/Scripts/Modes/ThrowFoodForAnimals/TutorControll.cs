using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class TutorControll : MonoBehaviour
	{
		private const string FirstSessionKey = "tutor_first_session_done";

		[SerializeField]
		private float hideAfterSeconds;

		private static bool isFirstSession;

		private static bool sessionChecked;

		private static float sessionStartTime;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void Hide()
		{
		}
	}
}
