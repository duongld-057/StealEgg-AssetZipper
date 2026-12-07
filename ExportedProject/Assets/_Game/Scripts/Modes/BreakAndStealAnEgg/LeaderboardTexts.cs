using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using romanlee17.MirraGames.Interfaces;

namespace BreakAndStealAnEgg
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(100)]
	public sealed class LeaderboardTexts : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass16_0
		{
			public bool incomeRequestFinished;

			public LeaderboardTexts _003C_003E4__this;

			public bool indexHasRows;

			public bool indexRequestFinished;

			internal void _003CLoadTables_003Eb__0(bool _)
			{
			}

			internal bool _003CLoadTables_003Eb__1()
			{
				return false;
			}

			internal void _003CLoadTables_003Eb__2(bool hasRows)
			{
			}

			internal bool _003CLoadTables_003Eb__3()
			{
				return false;
			}

			internal void _003CLoadTables_003Eb__4(bool _)
			{
			}

			internal bool _003CLoadTables_003Eb__5()
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CLoadTables_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LeaderboardTexts _003C_003E4__this;

			public bool authorized;

			public int incomeScore;

			private _003C_003Ec__DisplayClass16_0 _003C_003E8__1;

			public int indexScore;

			public bool retryEmptyIndex;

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
			public _003CLoadTables_003Ed__16(int _003C_003E1__state)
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
		private sealed class _003CRefreshLoop_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LeaderboardTexts _003C_003E4__this;

			private bool _003CfirstRefresh_003E5__2;

			private bool _003Cauthorized_003E5__3;

			private int _003CincomeScore_003E5__4;

			private int _003CindexScore_003E5__5;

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
			public _003CRefreshLoop_003Ed__15(int _003C_003E1__state)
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

		private const string IncomeLeaderboard = "incomeinsec";

		private const string IndexLeaderboard = "index";

		private const int TopPlayers = 3;

		private const int PlayersAround = 3;

		private const float ScoreRequestDelay = 1.1f;

		private const float InitialIndexRetryDelay = 3f;

		private const float RefreshInterval = 60f;

		private const string CurrentPlayerColor = "#FFE000";

		[SerializeField]
		private TMP_Text incomeInSecText;

		[SerializeField]
		private TMP_Text indexText;

		private PlayerBase playerBase;

		private Coroutine refreshRoutine;

		private static string LoadingText => null;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void RefreshLeaderboards()
		{
		}

		[IteratorStateMachine(typeof(_003CRefreshLoop_003Ed__15))]
		private IEnumerator RefreshLoop()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CLoadTables_003Ed__16))]
		private IEnumerator LoadTables(bool authorized, bool retryEmptyIndex, int incomeScore, int indexScore)
		{
			return null;
		}

		private double GetIncomePerSecond()
		{
			return 0.0;
		}

		private static int GetDiscoveredPetCount()
		{
			return 0;
		}

		private static int ToMirraScore(double score)
		{
			return 0;
		}

		private static void LoadTable(string leaderboard, TMP_Text target, bool formatAsIncome, bool authorized, int currentScore, bool showFailure, Action<bool> onFinished)
		{
		}

		private static string FormatTable(IScoreTable table, bool formatAsIncome, bool authorized, int currentScore)
		{
			return null;
		}

		private static int FindCurrentPlayerPosition(List<PlayerScore> entries, int currentScore)
		{
			return 0;
		}

		private static string SanitizeName(string value)
		{
			return null;
		}
	}
}
