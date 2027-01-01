using UnityEngine;

public class ScoreUpdate : MonoBehaviour
{
	public float time_Level_1;

	public float time_Level_2;

	public float time_Level_3;

	private float check_time;

	private float time;

	public GameObject player;

	public static int BestScore;

	public static int cur_Score;

	public static bool status_Update_cur_Score;

	public static bool status_Save_cur_Score;

	public bool isMenu;

	public bool isStar;

	public bool isBackFont;

	private TextMesh TextMesh_;

	private void Awake()
	{
		if (CameraController.CurLevel == 1)
		{
			time = time_Level_1;
		}
		if (CameraController.CurLevel == 2)
		{
			time = time_Level_2;
		}
		if (CameraController.CurLevel == 3)
		{
			time = time_Level_3;
		}
		check_time = time;
		if (PlayerPrefs.HasKey("BestScore"))
		{
			BestScore = PlayerPrefs.GetInt("BestScore");
		}
		else
		{
			PlayerPrefs.SetInt("BestScore", 0);
			PlayerPrefs.Save();
			BestScore = 0;
		}
		cur_Score = 0;
		TextMesh_ = (TextMesh)GetComponent("TextMesh");
		if (isMenu)
		{
			if (!isStar)
			{
				TextMesh_.text = string.Empty + BestScore;
			}
		}
		else if (!isStar)
		{
			TextMesh_.text = "Score: " + cur_Score;
		}
		status_Update_cur_Score = false;
		status_Save_cur_Score = false;
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (status_Update_cur_Score && !isStar)
		{
			TextMesh_.text = "Score: " + cur_Score;
			status_Update_cur_Score = false;
		}
		if (status_Save_cur_Score && !isStar)
		{
			PlayerPrefs.SetInt("BestScore", cur_Score);
			PlayerPrefs.Save();
			BestScore = cur_Score;
			status_Save_cur_Score = false;
		}
	}

	private void FixedUpdate()
	{
		if (!isMenu && player != null)
		{
			time -= Time.fixedDeltaTime;
			if (time < 0f)
			{
				cur_Score++;
				status_Update_cur_Score = true;
				time = check_time;
			}
		}
	}
}
