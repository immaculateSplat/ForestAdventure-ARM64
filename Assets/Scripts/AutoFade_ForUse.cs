using UnityEngine;

public class AutoFade_ForUse : MonoBehaviour
{
	public int Load_Level;

	public bool Wait_Animation;

	public string Anim;

	public bool Wait_Time;

	public float time;

	private void Awake()
	{
	}

	private void Update()
	{
		if (Wait_Time)
		{
			time -= Time.deltaTime;
			if (time < 0f)
			{
				GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(Load_Level);
			}
		}
		if (Input.GetMouseButtonDown(0) && !Wait_Animation)
		{
			GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(Load_Level);
		}
		else if (Input.GetMouseButtonDown(0) && Wait_Animation && !Pause.pause && !GetComponent<Animation>().IsPlaying(Anim))
		{
			GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(Load_Level);
		}
	}
}
