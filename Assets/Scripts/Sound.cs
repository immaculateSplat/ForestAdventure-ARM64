using UnityEngine;

// Same behaviour as the original. Instead of laying a "no sound" picture over the button,
// it switches the button's icon.
public class Sound : MonoBehaviour
{
	public static bool sound = true;

	public GameObject Sound_but2;

	public bool isMenu;

	private ButtonLook look;

	private void Start()
	{
		sound = PlayerPrefs.GetInt("SoundVolume", 1) == 1;
		look = GetComponent<ButtonLook>();
	}

	private void Update()
	{
		if (look != null)
		{
			look.SetIcon(sound ? "ui_sound_on" : "ui_sound_off");
		}
	}

	public void Sound_ON_OFF()
	{
		sound = !sound;
		if (sound && (bool)Sound_but2)
		{
			Object.Instantiate(Sound_but2, base.transform.position, base.transform.rotation);
		}
		PlayerPrefs.SetInt("SoundVolume", sound ? 1 : 0);
		PlayerPrefs.Save();
	}
}
