using UnityEngine;

public class Svetlyak : MonoBehaviour
{
	public bool move;

	public GameObject player;

	public GameObject cam;

	public GameObject FX_Player_Svetlak;

	public GameObject cristall_point_text;

	public float time_direction;

	public float force;

	public int cost;

	public float check_time;

	public float rnd;

	public GameObject[] sounds;

	private int rnd2;

	private int LengthSegment;

	private float dist;

	private Rigidbody2D rigidbody;

	private bool change_direction = true;

	private void Start()
	{
		player = GameObject.FindGameObjectWithTag("Player");
		cam = GameObject.FindGameObjectWithTag("MainCamera");
		rigidbody = GetComponent<Rigidbody2D>();
		check_time = time_direction;
		rnd = Random.Range(0f - force, force);
		LengthSegment = sounds.Length;
	}

	private void Update()
	{
		if (player != null)
		{
			dist = Vector2.Distance(base.transform.position, player.transform.position);
		}
		if (dist < 2f && player != null)
		{
			move = true;
			rigidbody.interpolation = RigidbodyInterpolation2D.None;
		}
		if (dist < 0.9f && player != null)
		{
			Cur_Score.cur_cristall += cost;
			Achievements.FireflyCaught(cost);
			GameObject gameObject = Object.Instantiate(cristall_point_text, player.transform.position + new Vector3(0f, 1f, 0f), Quaternion.identity) as GameObject;
			gameObject.GetComponent<cristall_point_text>().GetComponent<TextMesh>().text = "+" + cost;
			if (cost == 1)
			{
				gameObject.GetComponent<cristall_point_text>().GetComponent<TextMesh>().color = Color.yellow;
			}
			if (cost == 2)
			{
				gameObject.GetComponent<cristall_point_text>().GetComponent<TextMesh>().color = Color.magenta;
			}
			if (cost == 3)
			{
				gameObject.GetComponent<cristall_point_text>().GetComponent<TextMesh>().color = Color.blue;
			}
			if (cost == 4)
			{
				gameObject.GetComponent<cristall_point_text>().GetComponent<TextMesh>().color = Color.green;
			}
			if (cost == 5)
			{
				gameObject.GetComponent<cristall_point_text>().GetComponent<TextMesh>().color = Color.red;
			}
			Object.Instantiate(FX_Player_Svetlak, player.transform.position, player.transform.rotation);
			rnd2 = Random.Range(0, LengthSegment);
			Object.Instantiate(sounds[rnd2], base.transform.position, base.transform.rotation);
			Object.Destroy(base.gameObject);
		}
		check_time -= Time.deltaTime;
		if (check_time < 0f)
		{
			change_direction = true;
			check_time = time_direction;
			rnd = Random.Range(0f - force, force);
		}
		if (base.transform.position.x < cam.transform.position.x - 16f)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void FixedUpdate()
	{
		if (change_direction && !move)
		{
			// One push per change of direction, as strong as the 5/3 steps it lasted at 30 fps.
			rigidbody.AddForce(new Vector2(rnd, rnd) * (5f / 3f));
		}
		change_direction = false;
		if (move && player != null)
		{
			float num = 5f + player.transform.position.x / 100f;
			if (num >= 16f)
			{
				num = 16f;
			}
			Vector2 vector = player.transform.position - base.transform.position;
			base.transform.Translate(vector.normalized * num * Time.deltaTime);
		}
	}
}
