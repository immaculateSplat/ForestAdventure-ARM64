using UnityEngine;

public class Please_Rate : MonoBehaviour
{
	public string name_app = "Name";

	private int Rate;

	public static bool Rate_Status;

	private void Start()
	{
		if (PlayerPrefs.HasKey("Rate"))
		{
			Rate = PlayerPrefs.GetInt("Rate");
		}
		else
		{
			PlayerPrefs.SetInt("Rate", 0);
			PlayerPrefs.Save();
			Rate = 0;
		}
		Rate_Status = true;
	}

	private void Update()
	{
	}

	public void But_Yes()
	{
		if (Rate == 0)
		{
			Rate = 1;
			PlayerPrefs.SetInt("Rate", 1);
			PlayerPrefs.Save();
			Application.OpenURL("market://details?id=com.FurGoldGames." + name_app);
			Application.Quit();
		}
	}

	public void But_No()
	{
		if (Rate == 0)
		{
			PlayerPrefs.SetInt("Rate", 0);
			PlayerPrefs.Save();
			Application.Quit();
		}
	}
}
