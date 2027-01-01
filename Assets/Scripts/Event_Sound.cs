using UnityEngine;

public class Event_Sound : MonoBehaviour
{
	public GameObject sounds;

	private bool check_sound;

	private bool check_event;

	private void Start()
	{
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (!check_sound && !check_event)
		{
			if ((bool)sounds)
			{
				Object.Instantiate(sounds, base.transform.position, base.transform.rotation);
			}
			check_sound = true;
			check_event = true;
		}
	}

	private void Update()
	{
	}
}
