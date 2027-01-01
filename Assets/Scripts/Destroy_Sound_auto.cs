using UnityEngine;

public class Destroy_Sound_auto : MonoBehaviour
{
	private void Awake()
	{
		GetComponent<AudioSource>().volume = 1f;
	}

	private void Update()
	{
		if (!GetComponent<AudioSource>().isPlaying)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
