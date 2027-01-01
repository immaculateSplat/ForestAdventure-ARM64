using UnityEngine;
using UnityEngine.UI;

public class Cur_Score_Prefab : MonoBehaviour
{
	private const string display = "{0}";

	private const string display_new = "new {0}";

	public bool cur;

	public bool best;

	private Text text_;

	private void Start()
	{
		text_ = GetComponent<Text>();
	}

	private void Update()
	{
		if (cur)
		{
			text_.color = new Color(1f, 1f, 1f);
			text_.text = $"{Cur_Score.cur_score}";
		}
		if (best)
		{
			if (Cur_Score.cur_score > Load_Prefs.best_score)
			{
				text_.color = new Color(0.91f, 0.29f, 0.24f);
				text_.text = $"new {Cur_Score.cur_score}";
				PlayerPrefs.SetInt("best_score", Cur_Score.cur_score);
				PlayerPrefs.Save();
			}
			else
			{
				text_.color = new Color(1f, 1f, 1f);
				text_.text = $"{Load_Prefs.best_score}";
			}
		}
	}
}
