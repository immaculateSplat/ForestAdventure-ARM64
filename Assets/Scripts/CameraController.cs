using UnityEngine;

public class CameraController : MonoBehaviour
{
	public static int CurLevel;

	public GameObject player;

	public GameObject Sound_Dungeon;

	public GameObject Sound_Desert;

	public GameObject Sound_Hell;

	public GameObject Sound_NBS;

	public GameObject NewBestScore;

	public static bool Show_NewBestScore;

	private int rnd;

	private bool check_Show_NewBestScore;

	public float smooth;

	private float cam_Y;

	private float cam_Z;

	public float timeReturn_toMenu;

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
		if (CurLevel == 1)
		{
			Object.Instantiate(Sound_Dungeon, player.transform.position, player.transform.rotation);
			Show_NewBestScore = false;
			check_Show_NewBestScore = false;
		}
		if (CurLevel == 2)
		{
			Object.Instantiate(Sound_Desert, player.transform.position, player.transform.rotation);
			Show_NewBestScore = false;
			check_Show_NewBestScore = false;
		}
		if (CurLevel == 3)
		{
			Object.Instantiate(Sound_Hell, player.transform.position, player.transform.rotation);
			Show_NewBestScore = false;
			check_Show_NewBestScore = false;
		}
	}

	private void Update()
	{
		if (Show_NewBestScore)
		{
			Object.Instantiate(NewBestScore, new Vector3(base.transform.position.x, 6f, -5f), Quaternion.identity);
			Object.Instantiate(Sound_NBS, base.transform.position, base.transform.rotation);
			Show_NewBestScore = false;
			check_Show_NewBestScore = true;
		}
		if (player == null && !check_Show_NewBestScore)
		{
			timeReturn_toMenu -= Time.deltaTime;
		}
	}

	private void LateUpdate()
	{
		cam_Y = base.transform.position.y;
		cam_Z = base.transform.position.z;
		if (!Pause.pause && ((Input.GetMouseButtonDown(0) && !check_Show_NewBestScore && player == null) || timeReturn_toMenu < 0f))
		{
			GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(1);
		}
	}
}
