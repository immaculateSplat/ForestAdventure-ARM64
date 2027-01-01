using UnityEngine;

public class NewBestScore : MonoBehaviour
{
	public float time_to_close;

	// Taps that were meant for the run must not skip the result.
	private const float TapDelay = 0.5f;

	private const int Menu = 1;

	private const int Level = 2;

	private float age;

	private void Start()
	{
		GameUi.DressResult(base.transform, Go_To_Menu);
	}

	private void Leave(int scene)
	{
		if (age >= TapDelay && !SceneFadeInOut.Fading)
		{
			GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(scene);
		}
	}

	private void Go_To_Menu()
	{
		Leave(Menu);
	}

	private void Update()
	{
		age += Time.unscaledDeltaTime;
		time_to_close -= Time.deltaTime;
		if (time_to_close < 0f && !SceneFadeInOut.Fading)
		{
			GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(1);
		}
	}

	public void Restart_Level()
	{
		Leave(Level);
	}
}
