using UnityEngine;

public class Sound : MonoBehaviour
{
	public static bool sound = true;

	public GameObject Stop_sound;

	public GameObject Sound_but2;

	public bool isMenu;

	private GameObject temp;

	private void Start()
	{
		if (PlayerPrefs.HasKey("SoundVolume"))
		{
			int num = PlayerPrefs.GetInt("SoundVolume");
			if (num == 0)
			{
				GameObject gameObject = (GameObject)Object.Instantiate(Stop_sound, base.transform.position, base.transform.rotation);
				gameObject.transform.SetParent(base.gameObject.transform);
				gameObject.transform.localScale = new Vector3(base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z);
				sound = false;
			}
			if (num == 1)
			{
				sound = true;
			}
		}
		else
		{
			PlayerPrefs.SetInt("SoundVolume", 1);
			PlayerPrefs.Save();
			sound = true;
		}
	}

	private void Update()
	{
	}

	public void Sound_ON_OFF()
	{
		if (sound)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(Stop_sound, base.transform.position, base.transform.rotation);
			gameObject.transform.SetParent(base.gameObject.transform);
			gameObject.transform.localScale = new Vector3(base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z);
			sound = false;
			PlayerPrefs.SetInt("SoundVolume", 0);
			PlayerPrefs.Save();
		}
		else
		{
			if ((bool)Sound_but2)
			{
				Object.Instantiate(Sound_but2, base.transform.position, base.transform.rotation);
			}
			sound = true;
			PlayerPrefs.SetInt("SoundVolume", 1);
			PlayerPrefs.Save();
		}
	}
}
