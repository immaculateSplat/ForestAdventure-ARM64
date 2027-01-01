using UnityEngine;

public class Music_Volume : MonoBehaviour
{
	// Lower during a run, so that the birds and the falling rocks stay audible.
	public float loudness = 1f;

	private AudioSource source;

	private void Awake()
	{
		source = GetComponent<AudioSource>();
		Update();
	}

	private void Update()
	{
		source.volume = MusicSwitch.On && Sound.sound ? loudness : 0f;
	}
}
