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
			if (base.transform.position.x < Player.transform.position.x + 3f && !Move_Player.player_stop)
			{
				base.transform.position = new Vector3(Mathf.Lerp(base.transform.position.x, Player.transform.position.x + 3f, 1f * Time.deltaTime), base.transform.position.y, base.transform.position.z);
			}
			rigidbody.velocity = new Vector2(Max_Speed, rigidbody.velocity.y);
		}
	}
}
