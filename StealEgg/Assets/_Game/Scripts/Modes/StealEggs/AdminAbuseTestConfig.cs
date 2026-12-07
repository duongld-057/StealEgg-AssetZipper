using UnityEngine;

[CreateAssetMenu(fileName = "AdminAbuseTestConfig", menuName = "Events/Admin Abuse Test Config")]
public sealed class AdminAbuseTestConfig : ScriptableObject
{
	public const string ResourceName = "AdminAbuseTestConfig";

	[SerializeField]
	[Tooltip("Запускать Admin Abuse на 8 минут при каждом входе в Play Mode. Только в редакторе.")]
	private bool startOnPlay;

	public bool StartOnPlay => false;
}
