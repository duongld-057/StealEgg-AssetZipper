using System.Text;

public static class FakeLeaderboardNames
{
	private static readonly string[] Prefixes;

	private static readonly string[] Adjectives;

	private static readonly string[] Nouns;

	private static readonly string[] Suffixes;

	private static readonly string[] Numbers;

	private static readonly char[] Consonants;

	private static readonly char[] Vowels;

	public static string Get(int leaderboardSalt, long position)
	{
		return null;
	}

	private static string Build(ref uint state)
	{
		return null;
	}

	private static void AppendGibberish(StringBuilder builder, ref uint state)
	{
	}

	private static string Pick(string[] source, ref uint state)
	{
		return null;
	}

	private static int NextInt(ref uint state, int minInclusive, int maxInclusive)
	{
		return 0;
	}

	private static uint NextUInt(ref uint state)
	{
		return 0u;
	}

	private static uint Hash(uint salt, ulong position)
	{
		return 0u;
	}
}
