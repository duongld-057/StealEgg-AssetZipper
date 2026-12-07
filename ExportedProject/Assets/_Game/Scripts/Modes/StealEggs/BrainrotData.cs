using UnityEngine;

[CreateAssetMenu(fileName = "NewBrainrot", menuName = "Brainrot/BrainrotData")]
public class BrainrotData : ScriptableObject
{
	[Header("Basic Info")]
	[Tooltip("Имя брайнрота")]
	public string brainrotName;

	[Tooltip("Цена продажи")]
	public int price;

	[Tooltip("Доход от брайнрота")]
	public int income;

	[Tooltip("Редкость брайнрота")]
	public BrainrotRarity rarity;

	[Header("Visual")]
	[Tooltip("3D префаб брайнрота (для размещения на базе/спине)")]
	public GameObject prefab;

	[Tooltip("Префаб BrainrotPickup для спавна в мире")]
	public GameObject pickupPrefab;

	[Tooltip("Иконка для UI")]
	public Sprite icon;

	public Color GetRarityColor()
	{
		return default;
	}

	public string GetRarityName(bool isRussian)
	{
		return null;
	}
}
