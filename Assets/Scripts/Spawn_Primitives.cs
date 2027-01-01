using UnityEngine;

public class Spawn_Primitives : MonoBehaviour
{
	public GameObject player;

	public int Level_Activation;

	private int CurLevel;

	public GameObject[] Primitives;

	public float time_spawn;

	private float time_check;

	private int rnd;

	private float rnd2;

	private void Awake()
	{
		if (PlayerPrefs.HasKey("CurLevel"))
		{
			CurLevel = PlayerPrefs.GetInt("CurLevel");
		}
		else
		{
			PlayerPrefs.SetInt("CurLevel", 1);
			PlayerPrefs.Save();
			CurLevel = 1;
		}
		time_check = time_spawn;
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		if (Level_Activation == CurLevel)
		{
			time_spawn -= Time.fixedDeltaTime;
			if (time_spawn < 0f && player != null)
			{
				rnd = Random.Range(0, Primitives.Length);
				rnd2 = Random.Range(-1, 1);
				base.transform.Rotate(0f, 0f, rnd2);
				Object.Instantiate(Primitives[rnd], new Vector3(5f - rnd2, base.transform.position.y, base.transform.position.z), base.transform.rotation);
				time_spawn = time_check;
			}
		}
	}
}
