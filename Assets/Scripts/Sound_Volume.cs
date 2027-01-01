using UnityEngine;

public class Sound_Volume : MonoBehaviour
{
	private void Awake()
	{
		if (Sound.sound)
		{
			GetComponent<AudioSource>().volume = 1f;
		}
		else
		{
			GetComponent<AudioSource>().volume = 0f;
		}
	}

	private void Update()
	{
		if (Sound.sound)
		{
			GetComponent<AudioSource>().volume = 1f;
		}
		else
		{
			GetComponent<AudioSource>().volume = 0f;
		}
	}
}
