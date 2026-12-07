using TMPro;
using UnityEngine;

public class LocalizationText : MonoBehaviour
{
	[SerializeField]
	private string _enVersion;

	private TMP_Text _text;

	private void Start()
	{
		_text = GetComponent<TMP_Text>();
		if (_text != null && !string.IsNullOrEmpty(_enVersion))
		{
			if (Application.systemLanguage != SystemLanguage.Russian)
			{
				_text.text = _enVersion;
			}
		}
	}
}
