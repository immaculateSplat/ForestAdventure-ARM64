using UnityEngine;

public class Destroy_Stop_music : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (Music.music)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
