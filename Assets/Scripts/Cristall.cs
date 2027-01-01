using UnityEngine;
using UnityEngine.UI;

public class Cristall : MonoBehaviour
{
	private const string display = "{0}";

	private Text text_;

	private void Start()
	{
		text_ = GetComponent<Text>();
	}

	private void Update()
	{
		text_.text = $"{Load_Prefs.cristall}";
	}
}
