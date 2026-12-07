using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FusionResultItemUI : MonoBehaviour
{
	[SerializeField]
	private TMP_Text _probabilityText;

	[SerializeField]
	private TMP_Text _nameText;

	[SerializeField]
	private Image _iconImage;

	public void Setup(BrainrotData data, float probability)
	{
	}
}
