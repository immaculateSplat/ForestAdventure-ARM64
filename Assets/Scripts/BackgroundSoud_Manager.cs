using UnityEngine;

public class BackgroundSoud_Manager : MonoBehaviour
{
	public bool Menu;

	public float time;

	private float check_time;

	public GameObject[] sounds;

	private int rnd;

	private int LengthSegment;

	private void Start()
	{
		LengthSegment = sounds.Length;
		check_time = -1f;
	}

	private void Update()
	{
		check_time -= Time.deltaTime;
		if (check_time < 0f)
		{
			rnd = Random.Range(0, LengthSegment);
			Object.Instantiate(sounds[rnd], base.transform.position, base.transform.rotation);
			check_time = time;
		}
	}
}
