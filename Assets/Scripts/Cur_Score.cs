using UnityEngine;
using UnityEngine.UI;

public class Cur_Score : MonoBehaviour
{
	private const string display = "{0}";

	public GameObject player;

	public GameObject New_Best_Score;

	public GameObject Sound_player_fin;

	private Text text_;

	public static int cur_cristall;

	public static int cur_score;

	private int check_cur_score;

	private bool check_New_Best_Score;

	private int storedCristall;

	private int storedScore;

	private void Start()
	{
		cur_cristall = 0;
		cur_score = 0;
		check_cur_score = 0;
		check_New_Best_Score = false;
		text_ = GetComponent<Text>();
		Achievements.RunStarted();
	}

	// Load_Prefs still holds the values from before the run. The next scene writes everything to the phone's storage.
	private void Store()
	{
		if (cur_cristall != storedCristall)
		{
			storedCristall = cur_cristall;
			PlayerPrefs.SetInt("cristall", Load_Prefs.cristall + cur_cristall);
		}
		if (cur_score != storedScore && cur_score > Load_Prefs.best_score)
		{
			storedScore = cur_score;
			PlayerPrefs.SetInt("best_score", cur_score);
		}
	}

	// Android may close a game in the background without asking.
	private void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			Store();
			PlayerPrefs.Save();
		}
	}

	private void Update()
	{
		if (player == null)
		{
			player = GameObject.FindGameObjectWithTag("Player");
		}
		if (!check_New_Best_Score && Move_Player.player_stop)
		{
			check_New_Best_Score = true;
			Vibration.Buzz();
			Achievements.RunFinished();
			Object.Instantiate(Sound_player_fin, base.transform.position, base.transform.rotation);
			GameObject gameObject = (GameObject)Object.Instantiate(New_Best_Score, new Vector2(base.transform.position.x, 0f), base.transform.rotation);
			gameObject.transform.SetParent(base.gameObject.transform);
			gameObject.GetComponent<RectTransform>().localScale = new Vector3(1.5f, 1.5f, 1.5f);
			ScreenFit.Cover(gameObject.transform);
			PlayerPrefs.SetInt("cristall", Load_Prefs.cristall + cur_cristall);
			PlayerPrefs.Save();
		}
		if (player.transform.position.x > 0f && cur_score >= check_cur_score)
		{
			cur_score = Mathf.CeilToInt(player.transform.position.x);
			check_cur_score = cur_score;
			Achievements.DistanceReached(cur_score);
		}
		Store();
		text_.color = new Color(1f, 1f, 1f);
		text_.text = $"{cur_score}";
	}
}
