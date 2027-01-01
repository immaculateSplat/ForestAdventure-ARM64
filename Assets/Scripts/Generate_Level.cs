using UnityEngine;

public class Generate_Level : MonoBehaviour
{
	public Transform Main_Camera;

	public GameObject[] Zones;

	public int check_Num;

	public int rnd;

	private int LengthSegment;

	private float check_x;

	private void Start()
	{
		LengthSegment = Zones.Length;
		check_x = 20f;
		Object.Instantiate(Zones[10], new Vector2(-20f, 0f), Quaternion.identity);
	}

	private void Update()
	{
		if (Main_Camera.transform.position.x + 23f > check_x)
		{
			while (check_Num == rnd)
			{
				rnd = Random.Range(0, LengthSegment);
			}
			GameObject zone = Object.Instantiate(Zones[rnd], new Vector2(check_x, 0f), Quaternion.identity);
			foreach (Rigidbody2D body in zone.GetComponentsInChildren<Rigidbody2D>(true))
			{
				body.interpolation = RigidbodyInterpolation2D.Interpolate;
			}
			check_x += 20f;
			check_Num = rnd;
		}
	}
}
