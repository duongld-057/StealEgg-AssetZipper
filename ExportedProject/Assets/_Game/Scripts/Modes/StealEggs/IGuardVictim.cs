using UnityEngine;

public interface IGuardVictim
{
	Transform Transform { get; }

	double SpeedPoints { get; }

	float ActualSpeed { get; }

	void OnCaughtByGuard(EggGuard guard);
}
