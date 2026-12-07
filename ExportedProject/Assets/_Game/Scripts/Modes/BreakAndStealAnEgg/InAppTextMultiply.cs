using TMPro;
using UnityEngine;

namespace BreakAndStealAnEgg
{
	public class InAppTextMultiply : MonoBehaviour
	{
		[SerializeField]
		private int _multiply;

		[SerializeField]
		private string _tag;

		protected TMP_Text _text;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void HandleProductsUpdated()
		{
		}

		protected void UpdatePrice(string tag)
		{
		}
	}
}
