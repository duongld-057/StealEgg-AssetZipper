using UnityEngine;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	public sealed class BotBase : MonoBehaviour
	{
		[SerializeField]
		private BotEggPen eggPen;

		[SerializeField]
		private BotPetPen petPen;

		[SerializeField]
		[Tooltip("Куда бот несёт выбитого питомца.")]
		private Transform homePoint;

		[SerializeField]
		[Tooltip("Точка появления бота: позиция и разворот. Ставится руками в префабе базы. Пусто — бот появится в центре базы.")]
		private Transform botSpawnPoint;

		[SerializeField]
		[Tooltip("Личная беговая дорожка этого бота.")]
		private BotTreadmill treadmill;

		[Min(0.5f)]
		[SerializeField]
		[Tooltip("Радиус зоны подхода. Бот считает себя «у загона», войдя в неё, и не лезет внутрь через забор.")]
		private float approachRadius;

		public BotEggPen EggPen => null;

		public BotPetPen PetPen => null;

		public Transform HomePoint => null;

		public Transform BotSpawnPoint => null;

		public Vector3 SpawnPosition => default;

		public Quaternion SpawnRotation => default;

		public BotTreadmill Treadmill => null;

		public float ApproachRadius => 0f;

		public void Setup(BotEggPen botEggPen, BotPetPen botPetPen, Transform home, Transform spawnPoint, BotTreadmill botTreadmill, float radius)
		{
		}

		private void Awake()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
