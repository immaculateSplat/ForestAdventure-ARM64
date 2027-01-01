using UnityEngine;

public class Menu_Animate_Controller : MonoBehaviour
{
	public GameObject player;

	public bool magaz;

	public bool cur_score;

	public static bool cur_score_show;

	private Animation anim;

	public int status_anim;

	public GameObject sounds;

	private void Start()
	{
		player = GameObject.FindGameObjectWithTag("Player");
	}

	private void Update()
	{
	}

	public void Magaz_Activate()
	{
		if (!Magaz_MAIN.status_Magaz_activate)
		{
			if ((bool)sounds)
			{
				Object.Instantiate(sounds, base.transform.position, base.transform.rotation);
			}
			Magaz_MAIN.status_Magaz_activate = true;
		}
	}
}
