using UnityEngine;

public class Music_Volume : MonoBehaviour
{
	private void Awake()
	{
		if (Music.music)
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
		if (Music.music)
		{
			GetComponent<AudioSource>().volume = 1f;
		}
		else
		{
			GetComponent<AudioSource>().volume = 0f;
		}
	}
}
