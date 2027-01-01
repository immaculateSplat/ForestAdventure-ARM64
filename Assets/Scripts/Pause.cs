using UnityEngine;

public class Pause : MonoBehaviour
{
	public static bool pause;

	public GameObject Play_after_pause;

	public GameObject camera;

	public bool isMenu;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			PauseRun();
		}
	}

	private void OnApplicationFocus(bool focused)
	{
		if (!focused && Application.isMobilePlatform)
		{
			PauseRun();
		}
	}

	private void PauseRun()
	{
		if (Play_after_pause != null && !Move_Player.player_stop && !SceneFadeInOut.Fading)
		{
			Set_Pause();
		}
	}

	public void Set_Pause()
	{
		if (!pause)
		{
			Time.timeScale = 0f;
			pause = true;
			GameObject gameObject = (GameObject)Object.Instantiate(Play_after_pause, new Vector2(camera.transform.position.x, 0f), Quaternion.identity);
			gameObject.transform.SetParent(base.gameObject.transform);
			gameObject.GetComponent<RectTransform>().localScale = new Vector3(1.5f, 1.5f, 1.5f);
			ScreenFit.Cover(gameObject.transform);
			ScreenFit.Cover(gameObject.transform.Find("back"));
			ButtonLook.Draw(gameObject.transform.Find("play"), "ui_play", 130f);
		}
	}

	public void Break_Pause()
	{
		if (pause)
		{
			Time.timeScale = 1f;
			pause = false;
			Object.Destroy(base.gameObject);
		}
	}
}
