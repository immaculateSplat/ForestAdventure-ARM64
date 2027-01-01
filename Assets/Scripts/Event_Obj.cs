using UnityEngine;

public class Event_Obj : MonoBehaviour
{
	public Rigidbody2D[] rigidbody;

	public bool Kinematic;

	public GameObject sounds;

	private bool check_sound;

	private bool check_event;

	private void Start()
	{
		for (int i = 0; i < rigidbody.Length; i++)
		{
			if (Kinematic)
			{
				rigidbody[i].isKinematic = true;
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.tag == "Player" && !check_sound && !check_event)
		{
			if ((bool)sounds)
			{
				Object.Instantiate(sounds, base.transform.position, base.transform.rotation);
			}
			check_sound = true;
			for (int i = 0; i < rigidbody.Length; i++)
			{
				rigidbody[i].isKinematic = false;
			}
			check_event = true;
		}
	}

	private void Update()
	{
	}
}
