using System;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	[Serializable]
	public class PendingBrainrotData
	{
		public string id;

		public string brainrotName;

		public Vector3 position;

		public PendingBrainrotData(string brainrotName, Vector3 pos)
		{
		}

		public PendingBrainrotData(string id, string brainrotName, Vector3 pos)
		{
		}
	}
}
