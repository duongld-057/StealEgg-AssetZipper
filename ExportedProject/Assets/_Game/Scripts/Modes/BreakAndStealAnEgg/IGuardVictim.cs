using UnityEngine;

namespace BreakAndStealAnEgg
{
	public interface IGuardVictim
	{
		Transform Transform { get; }

		double SpeedPoints { get; }

		float ActualSpeed { get; }

		bool IsCarryingLoot { get; }

		void OnCaughtByGuard(EggGuard guard);
	}
}
