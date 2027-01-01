using UnityEngine;

public class Music : MonoBehaviour
{
	public static bool music = true;

	public GameObject Stop_music;

	public bool isMenu;

	private GameObject temp;

	private void Awake()
	{
		if (PlayerPrefs.HasKey("MusicVolume"))
		{
			int num = PlayerPrefs.GetInt("MusicVolume");
			if (num == 0)
			{
				GameObject gameObject = (GameObject)Object.Instantiate(Stop_music, base.transform.position, base.transform.rotation);
				gameObject.transform.SetParent(base.gameObject.transform);
				music = false;
			}
			if (num == 1)
			{
				music = true;
			}
		}
		else
		{
			PlayerPrefs.SetInt("MusicVolume", 1);
			PlayerPrefs.Save();
			music = true;
		}
	}

	private void Update()
	{
		if (!Input.GetMouseButtonDown(0) || SceneFadeInOut.Fading)
		{
			return;
		}
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		RaycastHit2D raycastHit2D = Physics2D.Raycast(ray.origin, ray.direction);
		if (!Please_Rate.Rate_Status && raycastHit2D.collider != null && raycastHit2D.collider.gameObject.name == "Music")
		{
			if (music)
			{
				GameObject gameObject = (GameObject)Object.Instantiate(Stop_music, base.transform.position, base.transform.rotation);
				gameObject.transform.SetParent(base.gameObject.transform);
				music = false;
				PlayerPrefs.SetInt("MusicVolume", 0);
				PlayerPrefs.Save();
			}
			else
			{
				music = true;
				PlayerPrefs.SetInt("MusicVolume", 1);
				PlayerPrefs.Save();
			}
		}
	}
}
