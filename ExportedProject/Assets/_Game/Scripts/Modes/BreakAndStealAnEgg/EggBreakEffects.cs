using UnityEngine;

namespace BreakAndStealAnEgg
{
	[CreateAssetMenu(fileName = "EggBreakEffects", menuName = "Egg Game/Egg Break Effects")]
	public sealed class EggBreakEffects : ScriptableObject
	{
		private static EggBreakEffects cached;

		private static bool loaded;

		[Min(1f)]
		[SerializeField]
		[Tooltip("В каком радиусе от игрока видны канвасы над яйцами. Дальше они полностью выключены")]
		[Header("Labels")]
		private float eggLabelRadius;

		[SerializeField]
		[Tooltip("В каком радиусе от игрока видны канвасы над выпавшими питомцами")]
		[Min(1f)]
		private float petLabelRadius;

		[Tooltip("Искры в точке удара киркой")]
		[SerializeField]
		[Header("Hit")]
		private GameObject hitEffect;

		[Min(0.05f)]
		[SerializeField]
		private float hitEffectScale;

		[Range(0f, 1f)]
		[SerializeField]
		private float hitFlashAlpha;

		[Min(0.01f)]
		[SerializeField]
		private float hitFlashDuration;

		[Header("Charge (яйцо стало белым, крутится удача)")]
		[SerializeField]
		[Min(0.2f)]
		private float chargeDuration;

		[Tooltip("Лучи света, пока яйцо заряжается")]
		[SerializeField]
		private GameObject chargeRaysEffect;

		[SerializeField]
		[Min(0.05f)]
		private float chargeRaysScale;

		[SerializeField]
		private GameObject chargeSparkleEffect;

		[Min(0.05f)]
		[SerializeField]
		private float chargeSparkleScale;

		[SerializeField]
		[Min(0f)]
		private float chargePulseScale;

		[SerializeField]
		[Tooltip("Вспышка по редкости питомца: Common, Uncommon, Rare, Epic, Legendary, Mythic")]
		[Header("Pop (яйцо лопается, вылетает питомец)")]
		private GameObject[] popEffectsByRarity;

		[SerializeField]
		[Min(0.05f)]
		private float popEffectScale;

		[Tooltip("Конфетти для питомцев от этой редкости и выше")]
		[SerializeField]
		private PetRarity confettiFromRarity;

		[SerializeField]
		private GameObject confettiEffect;

		[SerializeField]
		[Min(0.05f)]
		private float confettiScale;

		[Tooltip("Блёстки вокруг только что выпавшего питомца")]
		[SerializeField]
		private GameObject petSparkleEffect;

		[Min(0.05f)]
		[SerializeField]
		private float petSparkleScale;

		[SerializeField]
		[Min(0f)]
		private float petSparkleDuration;

		[SerializeField]
		[Min(0f)]
		private float cameraShakeDuration;

		[SerializeField]
		[Min(0f)]
		private float cameraShakeIntensity;

		[SerializeField]
		[Min(0f)]
		private float cameraShakeDistance;

		public float EggLabelRadius => 0f;

		public float PetLabelRadius => 0f;

		public GameObject HitEffect => null;

		public float HitEffectScale => 0f;

		public float HitFlashAlpha => 0f;

		public float HitFlashDuration => 0f;

		public float ChargeDuration => 0f;

		public GameObject ChargeRaysEffect => null;

		public float ChargeRaysScale => 0f;

		public GameObject ChargeSparkleEffect => null;

		public float ChargeSparkleScale => 0f;

		public float ChargePulseScale => 0f;

		public float PopEffectScale => 0f;

		public GameObject PetSparkleEffect => null;

		public float PetSparkleScale => 0f;

		public float PetSparkleDuration => 0f;

		public float ConfettiScale => 0f;

		public float CameraShakeDuration => 0f;

		public float CameraShakeIntensity => 0f;

		public float CameraShakeDistance => 0f;

		public static EggBreakEffects Instance => null;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetCache()
		{
		}

		public GameObject GetPopEffect(PetRarity rarity)
		{
			return null;
		}

		public GameObject GetConfetti(PetRarity rarity)
		{
			return null;
		}
	}
}
