using UnityEngine;

public class Set_Player_Stop : MonoBehaviour
{
	private Rigidbody2D rigidbody;

	private void Start()
	{
		rigidbody = GetComponent<Rigidbody2D>();
	}

	private void OnCollisionEnter2D(Collision2D other)
	{
		if (other.gameObject.tag == "Player")
		{
			Move_Player.player_stop = true;
		}
	}

	private void Update()
	{
	}
}
