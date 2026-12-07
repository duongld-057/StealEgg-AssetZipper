using System;
using System.Collections.Generic;

public sealed class PetIndexProgress
{
	private const string KeyPrefix = "pet_index_discovered_";

	private readonly Func<string, bool> read;

	private readonly Action<string> write;

	private readonly Dictionary<string, bool> known;

	public PetIndexProgress(Func<string, bool> read, Action<string> write)
	{
	}

	public bool Contains(string id)
	{
		return false;
	}

	public bool Discover(string id)
	{
		return false;
	}
}
