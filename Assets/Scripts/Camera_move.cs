using UnityEngine;

public class Camera_move : MonoBehaviour
{
	private float speed;

	private Rigidbody2D rigidbody;

	public float Max_Speed;

	public GameObject Player;

	private void Start()
	{
		rigidbody = GetComponent<Rigidbody2D>();
		rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
		speed = 0f;
		Move_Player.player_stop = false;
	}

	private void Update()
	{
		if (Player == null)
		{
			Player = GameObject.FindGameObjectWithTag("Player");
		}
		if (Player.transform.position.x + 8.5f < base.transform.position.x && !Move_Player.player_stop)
		{
			Move_Player.player_stop = true;
		}
	}

	private void FixedUpdate()
	{
		if ((bool)Player)
		{
			// Catching up is part of the velocity instead of a jump in position. The movement per physics
			// step is the same, but the camera can now be interpolated between steps.
			float catchUp = 0f;
			if (!Move_Player.player_stop)
			{
				catchUp = Mathf.Max(0f, Player.transform.position.x + 3f - rigidbody.position.x);
			}
			rigidbody.velocity = new Vector2(Max_Speed + catchUp, rigidbody.velocity.y);
		}
	}
}
