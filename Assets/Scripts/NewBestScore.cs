using UnityEngine;

public class NewBestScore : MonoBehaviour
{
	public float time_to_close;

	private void Update()
	{
		time_to_close -= Time.deltaTime;
		if (time_to_close < 0f && !SceneFadeInOut.Fading)
		{
			GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(1);
		}
	}

	public void Restart_Level()
	{
		if (!SceneFadeInOut.Fading)
		{
			GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(1);
		}
	}
}
