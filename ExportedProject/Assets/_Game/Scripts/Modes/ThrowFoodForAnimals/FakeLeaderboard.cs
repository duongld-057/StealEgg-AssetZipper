using System.Collections.Generic;

namespace ThrowFoodForAnimals
{
	public static class FakeLeaderboard
	{
		public enum Board
		{
			Income = 0,
			Index = 1
		}

		public readonly struct Row
		{
			public readonly long Position;

			public readonly string Name;

			public readonly double Score;

			public readonly bool IsPlayer;

			public Row(long position, string name, double score, bool isPlayer)
			{
				Position = 0L;
				Name = null;
				Score = 0.0;
				IsPlayer = false;
			}
		}

		public const long ZeroScorePosition = 999521L;

		public const long TotalPlayers = 1248907L;

		private static readonly string[] TopNames;

		private static readonly double[] TopIncomeScores;

		private static readonly double[] TopIndexScores;

		private static readonly double ZeroRankExponent;

		private static readonly double FourthRankExponent;

		private static readonly double IncomeSlope;

		private static readonly double IndexSlope;

		public static string PlayerName => null;

		public static long GetPlayerPosition(Board board, double playerScore)
		{
			return 0L;
		}

		public static List<Row> Build(Board board, double playerScore, int topCount, int around)
		{
			return null;
		}

		private static double[] GetTopScores(Board board)
		{
			return null;
		}

		private static long GetCurvePosition(Board board, double playerScore)
		{
			return 0L;
		}

		private static double CurveScore(Board board, long position)
		{
			return 0.0;
		}

		private static double StepUp(Board board, double previous, long position)
		{
			return 0.0;
		}

		private static double StepDown(Board board, double previous, long position)
		{
			return 0.0;
		}

		private static double Jitter(long position, double min, double max)
		{
			return 0.0;
		}

		private static long Clamp(long value, long min, long max)
		{
			return 0L;
		}
	}
}
