using UnityEngine;

public class Move_Background : MonoBehaviour
{
	public GameObject MainCamera;

	public float PlayerX;

	public float SegmentX;

	public float check_dist;

	public GameObject player;

	public float speed_BackGround;

	private void Start()
	{
		MainCamera = GameObject.Find("Main Camera");
		player = GameObject.Find("Player");
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		float num = speed_BackGround * Time.fixedDeltaTime;
		float x = Mathf.Round((base.transform.position.x + num) * 1000f) / 1000f;
		if (player != null)
		{
			base.transform.position = new Vector2(x, base.transform.position.y);
		}
		PlayerX = MainCamera.transform.position.x;
		SegmentX = base.transform.position.x;
		check_dist = PlayerX - SegmentX;
		if (check_dist > 15f)
		{
			base.transform.position = new Vector2(base.transform.position.x + 30f, base.transform.position.y);
		}
	}
}
