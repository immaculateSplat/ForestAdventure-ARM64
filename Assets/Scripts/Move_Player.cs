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

	// Shorter than any jump onto something. Also keeps the player from climbing walls quickly.
	private const float JumpPause = 0.3f;

	// A jump always ends after this time, even on something that moves upwards.
	private const float LongestRise = 0.75f;

	private float jumpTime = -1f;

	private bool rising;

	private void Start()
	{
		rigidbody = GetComponent<Rigidbody2D>();
		status_jump = false;
	}

	private static bool IsCeiling(Collision2D other)
	{
		for (int i = 0; i < other.contactCount; i++)
		{
			if (other.GetContact(i).normal.y > -0.2f)
			{
				return false;
			}
		}
		return true;
	}

	private void OnCollisionStay2D(Collision2D other)
	{
		if (other.gameObject.tag == "Land" && !rising && !IsCeiling(other))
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
			jumpTime = Time.time;
			rising = true;
		}
		check_Col_time -= Time.deltaTime;
		if (check_Col_time > 0f)
		{
			status_jump = true;
		}
		else
		{
			status_jump = false;
			Tap_Controller.Tap = false;
		}
	}

	private void FixedUpdate()
	{
		float sinceJump = Time.time - jumpTime;
		if (sinceJump > LongestRise || (sinceJump > JumpPause && rigidbody.velocity.y <= 0.1f))
		{
			rising = false;
		}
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
