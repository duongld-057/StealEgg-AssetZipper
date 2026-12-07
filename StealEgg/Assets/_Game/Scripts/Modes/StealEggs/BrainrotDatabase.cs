using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BrainrotDatabase", menuName = "Brainrot/Database")]
public class BrainrotDatabase : ScriptableObject
{
	[Tooltip("Список всех брайнротов в игре")]
	[Header("All Brainrots")]
	public BrainrotData[] allBrainrots;

	private Dictionary<BrainrotRarity, BrainrotData[]> rarityCache;

	private void OnEnable()
	{
	}

	public BrainrotData[] GetByRarity(BrainrotRarity rarity)
	{
		return null;
	}

	public BrainrotData GetRandomWeighted(BrainrotRarity rarity)
	{
		return null;
	}

	public BrainrotData GetRandom(BrainrotRarity rarity)
	{
		return null;
	}

	private void BuildRarityCache()
	{
	}

	public bool HasBrainrotsOfRarity(BrainrotRarity rarity)
	{
		return false;
	}

	public int GetCountByRarity(BrainrotRarity rarity)
	{
		return 0;
	}

	public void InvalidateCache()
	{
	}

	public BrainrotData GetByName(string brainrotName)
	{
		return null;
	}

	private void OnValidate()
	{
	}
}
