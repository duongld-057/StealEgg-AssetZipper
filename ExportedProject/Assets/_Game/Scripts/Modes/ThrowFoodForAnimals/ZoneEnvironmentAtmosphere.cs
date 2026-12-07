using System;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public sealed class ZoneEnvironmentAtmosphere : MonoBehaviour
	{
		[Serializable]
		private struct Profile
		{
			public float startZ;

			public float endZ;

			public Color fogColor;

			public float fogDensity;

			public Material sky;
		}

		[SerializeField]
		private Camera viewCamera;

		[SerializeField]
		private Material daySky;

		[SerializeField]
		private Material nightSky;

		[SerializeField]
		private Profile[] profiles;

		private void LateUpdate()
		{
		}

		public void Apply(float cameraZ, bool night)
		{
		}
	}
}
