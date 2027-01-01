using UnityEngine;

public class Destroy_Stop_sound : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (Sound.sound)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
