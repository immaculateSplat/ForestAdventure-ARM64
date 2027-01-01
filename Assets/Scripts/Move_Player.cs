using UnityEngine;

public class Move_Player : MonoBehaviour
{
	public float speed;

	public Vector2 jumpForce;

	public float Col_time;

	public float check_Col_time;

	private Rigidbody2D rigidbody;

	private Vector2 movement;

	public static bool status_jump;

	public static bool player_stop;

	public GameObject jump;

	private void Start()
	{
		rigidbody = GetComponent<Rigidbody2D>();
		status_jump = false;
	}

	private void OnCollisionStay2D(Collision2D other)
	{
		if (other.gameObject.tag == "Land")
		{
			check_Col_time = Col_time;
			status_jump = true;
		}
	}

	private void OnCollisionExit2D(Collision2D other)
	{
		if (other.gameObject.tag == "Land")
		{
			status_jump = false;
		}
	}

	private void Update()
	{
		if (Tap_Controller.Tap && status_jump)
		{
			rigidbody.AddForce(jumpForce);
			Tap_Controller.Tap = false;
			status_jump = false;
			check_Col_time = -1f;
		}
		check_Col_time -= Time.deltaTime;
		if (check_Col_time > 0f)
		{
			status_jump = true;
		}
		else
		{
			status_jump = false;
		}
	}

	private void FixedUpdate()
	{
		if (!player_stop)
		{
			rigidbody.velocity = new Vector2(speed, rigidbody.velocity.y);
			return;
		}
		rigidbody.isKinematic = true;
		rigidbody.velocity = new Vector2(0f, 0f);
	}

	public void Jumping()
	{
		if (!Tap_Controller.Tap)
		{
		}
	}
}
