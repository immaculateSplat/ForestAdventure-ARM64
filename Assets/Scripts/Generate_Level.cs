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
	}

	private void Update()
	{
		if (Main_Camera.transform.position.x + 20f > check_x)
		{
			while (check_Num == rnd)
			{
				rnd = Random.Range(0, LengthSegment);
			}
			Object.Instantiate(Zones[rnd], new Vector2(check_x, 0f), Quaternion.identity);
			check_x += 20f;
			check_Num = rnd;
		}
	}
}
