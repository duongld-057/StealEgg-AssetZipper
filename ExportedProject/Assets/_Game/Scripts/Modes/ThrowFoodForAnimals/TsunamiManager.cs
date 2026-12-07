using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ThrowFoodForAnimals
{
	public class TsunamiManager : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CSpawnWaveSeries_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TsunamiManager _003C_003E4__this;

			private int _003CwaveCount_003E5__2;

			private int _003Ci_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CSpawnWaveSeries_003Ed__20(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CTsunamiLoop_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TsunamiManager _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CTsunamiLoop_003Ed__19(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[SerializeField]
		[Header("Точки спавна и уничтожения")]
		[Tooltip("Точка появления волн")]
		private Transform spawnPoint;

		[SerializeField]
		[Tooltip("Точка уничтожения волн")]
		private Transform destroyPoint;

		[SerializeField]
		[Tooltip("Список префабов волн (каждый настроен отдельно). Порядок: от медленных к быстрым")]
		[Header("Префабы волн")]
		private List<GameObject> wavePrefabs;

		[Header("Пороги скорости игрока")]
		[Tooltip("Порог для разблокировки 3-го префаба (индекс 2)")]
		[SerializeField]
		private int speedThresholdFor3rdWave;

		[Tooltip("Порог для разблокировки 4-го префаба (индекс 3)")]
		[SerializeField]
		private int speedThresholdFor4thWave;

		[SerializeField]
		[Header("Настройки серий")]
		[Tooltip("Минимальное количество волн в серии")]
		private int minWavesInSeries;

		[Tooltip("Максимальное количество волн в серии")]
		[SerializeField]
		private int maxWavesInSeries;

		[SerializeField]
		[Tooltip("Минимальный интервал между волнами в серии")]
		private float minWaveInterval;

		[Tooltip("Максимальный интервал между волнами в серии")]
		[SerializeField]
		private float maxWaveInterval;

		[Tooltip("Минимальная пауза между сериями")]
		[SerializeField]
		private float minSeriesPause;

		[SerializeField]
		[Tooltip("Максимальная пауза между сериями")]
		private float maxSeriesPause;

		[Header("Автозапуск")]
		[SerializeField]
		private bool autoStart;

		[SerializeField]
		private float startDelay;

		[Header("Предзаполнение волнами на старте")]
		[SerializeField]
		[Tooltip("Заспавнить волны на старте, как будто игра уже шла")]
		private bool prespawnWaves;

		private Coroutine tsunamiCoroutine;

		private bool isRunning;

		private void Start()
		{
		}

		public void StartTsunamiSystem()
		{
		}

		public void StopTsunamiSystem()
		{
		}

		[IteratorStateMachine(typeof(_003CTsunamiLoop_003Ed__19))]
		private IEnumerator TsunamiLoop()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CSpawnWaveSeries_003Ed__20))]
		private IEnumerator SpawnWaveSeries()
		{
			return null;
		}

		private void SpawnWave()
		{
		}

		private void PrespawnWavesOnPath()
		{
		}

		private float GetAverageWaveSpeed()
		{
			return 0f;
		}

		private int GetAvailableWaveCount()
		{
			return 0;
		}

		private void OnDrawGizmos()
		{
		}
	}
}
