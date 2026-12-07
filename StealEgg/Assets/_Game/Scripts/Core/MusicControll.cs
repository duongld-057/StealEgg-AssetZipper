using UnityEngine;

public class MusicControll : MonoBehaviour
{
	private const string MuteKey = "StealEggs_MusicMuted";

	private void Start()
	{
		AudioListener.volume = PlayerPrefs.GetInt(MuteKey, 0) == 1 ? 0f : 1f;
	}

	public void ChangeMute()
	{
		bool muted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
		muted = !muted;
		PlayerPrefs.SetInt(MuteKey, muted ? 1 : 0);
		PlayerPrefs.Save();
		AudioListener.volume = muted ? 0f : 1f;
	}
}
