using UnityEngine;
using UnityEngine.UI;

public class Best_Score : MonoBehaviour
{
	private const string display = "Best Score: {0}";

	private Text text_;

	private void Start()
	{
		text_ = GetComponent<Text>();
	}

	private void Update()
	{
		text_.text = $"Best Score: {Load_Prefs.best_score}";
	}
}
