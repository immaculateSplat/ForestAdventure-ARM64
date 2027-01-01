using UnityEngine;

public class Magaz_MAIN : MonoBehaviour
{
	public GameObject Sound_but;

	public static bool status_Magaz_activate;

	public static bool status_Magaz_animation;

	public int status_anim;

	public bool Button_back;

	private Animation anim;

	private void Start()
	{
		status_Magaz_activate = false;
		anim = GetComponent<Animation>();
		status_anim = 0;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && !SceneFadeInOut.Fading && status_Magaz_activate)
		{
			status_Magaz_activate = false;
		}
		if (!Button_back)
		{
			if (status_Magaz_activate && status_anim == 0)
			{
				anim["Magaz_MAIN"].speed = 1f;
				anim.Play("Magaz_MAIN");
				status_anim = 1;
			}
			if (!status_Magaz_activate && status_anim == 1)
			{
				anim["Magaz_MAIN"].speed = -1f;
				anim["Magaz_MAIN"].time = anim["Magaz_MAIN"].length;
				anim.Play("Magaz_MAIN");
				status_anim = 0;
			}
			if (anim.isPlaying)
			{
				status_Magaz_animation = true;
			}
			else
			{
				status_Magaz_animation = false;
			}
		}
	}

	public void Hide_Magaz_Main()
	{
		Object.Instantiate(Sound_but, base.transform.position, base.transform.rotation);
		status_Magaz_activate = false;
	}
}
