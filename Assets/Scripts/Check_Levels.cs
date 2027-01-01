using UnityEngine;

public class Check_Levels : MonoBehaviour
{
	public GameObject check_Sound_cat;

	public static int CurLevel;

	public static int Finded_Items;

	public int Count_Item;

	private bool chek_fin;

	private void Start()
	{
		if (PlayerPrefs.HasKey("CurLevel"))
		{
			CurLevel = PlayerPrefs.GetInt("CurLevel");
		}
		Finded_Items = 0;
		chek_fin = false;
	}

	private void Update()
	{
		if (Finded_Items == Count_Item && !chek_fin)
		{
			CurLevel++;
			if (CurLevel > 40)
			{
				CurLevel = 1;
				PlayerPrefs.SetInt("CurLevel", CurLevel);
				PlayerPrefs.Save();
			}
			else if (CurLevel < 41)
			{
				PlayerPrefs.SetInt("CurLevel", CurLevel);
				PlayerPrefs.Save();
			}
			chek_fin = true;
		}
		if (chek_fin && !SceneFadeInOut.Fading && CurLevel != 1)
		{
			check_Sound_cat = GameObject.FindWithTag("sound_cat");
			if (check_Sound_cat == null)
			{
				GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(CurLevel + 1);
			}
		}
		else if (chek_fin && !SceneFadeInOut.Fading && CurLevel == 1)
		{
			check_Sound_cat = GameObject.FindWithTag("sound_cat");
			if (check_Sound_cat == null)
			{
				GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(1);
			}
		}
	}
}
