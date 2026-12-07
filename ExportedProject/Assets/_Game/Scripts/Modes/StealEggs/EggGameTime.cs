using System;

public static class EggGameTime
{
	public static long CurrentUnixSeconds => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
}
