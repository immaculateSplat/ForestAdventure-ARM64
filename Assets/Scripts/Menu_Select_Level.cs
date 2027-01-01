using UnityEngine;

public class Menu_Select_Level : MonoBehaviour
{
	public static int CurLevel;

	private void Awake()
	{
		if (PlayerPrefs.HasKey("CurLevel"))
		{
			CurLevel = PlayerPrefs.GetInt("CurLevel");
			return;
		}
		PlayerPrefs.SetInt("CurLevel", 1);
		PlayerPrefs.Save();
		CurLevel = 1;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Play_Game()
	{
		if (!SceneFadeInOut.Fading && !Please_Rate.Rate_Status)
		{
			GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(2);
		}
	}
}
