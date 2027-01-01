using UnityEngine;

public class Load_Prefs : MonoBehaviour
{
	public static bool sound;

	public static int best_score;

	public static int games_played;

	public static int cristall;

	public static int player;

	public static int[] magaz_cell;

	public static int tutor_shop;

	public static int tutor_jump;

	public static int ads;

	private bool sound_;

	private void Awake()
	{
		if (PlayerPrefs.HasKey("tutor_shop"))
		{
			int num = PlayerPrefs.GetInt("tutor_shop");
			tutor_shop = num;
		}
		else
		{
			PlayerPrefs.SetInt("tutor_shop", 0);
			PlayerPrefs.Save();
			tutor_shop = 0;
		}
		if (PlayerPrefs.HasKey("tutor_jump"))
		{
			int num2 = PlayerPrefs.GetInt("tutor_jump");
			tutor_jump = num2;
		}
		else
		{
			PlayerPrefs.SetInt("tutor_jump", 0);
			PlayerPrefs.Save();
			tutor_jump = 0;
		}
		if (PlayerPrefs.HasKey("SoundVolume"))
		{
			int num3 = PlayerPrefs.GetInt("SoundVolume");
			if (num3 == 0)
			{
				sound = false;
			}
			if (num3 == 1)
			{
				sound = true;
			}
		}
		else
		{
			PlayerPrefs.SetInt("SoundVolume", 1);
			PlayerPrefs.Save();
			sound = true;
		}
		if (PlayerPrefs.HasKey("best_score"))
		{
			int num4 = PlayerPrefs.GetInt("best_score");
			best_score = num4;
		}
		else
		{
			PlayerPrefs.SetInt("best_score", 0);
			PlayerPrefs.Save();
			best_score = 0;
		}
		if (PlayerPrefs.HasKey("games_played"))
		{
			int num5 = PlayerPrefs.GetInt("games_played");
			games_played = num5;
		}
		else
		{
			PlayerPrefs.SetInt("games_played", 0);
			PlayerPrefs.Save();
			games_played = 0;
		}
		if (PlayerPrefs.HasKey("cristall"))
		{
			int num6 = PlayerPrefs.GetInt("cristall");
			cristall = num6;
		}
		else
		{
			PlayerPrefs.SetInt("cristall", 0);
			PlayerPrefs.Save();
			cristall = 0;
		}
		if (PlayerPrefs.HasKey("player"))
		{
			int num7 = PlayerPrefs.GetInt("player");
			player = num7;
		}
		else
		{
			PlayerPrefs.SetInt("player", 0);
			PlayerPrefs.Save();
			player = 0;
		}
		magaz_cell = new int[18];
		for (int i = 0; i < 18; i++)
		{
			string key = "magaz_cell" + i;
			if (PlayerPrefs.HasKey(key))
			{
				int num8 = PlayerPrefs.GetInt(key);
				magaz_cell[i] = num8;
			}
			else
			{
				PlayerPrefs.SetInt(key, 0);
				PlayerPrefs.Save();
				magaz_cell[i] = 0;
			}
		}
		magaz_cell[0] = 1;
		PlayerPrefs.SetInt("magaz_cell0", magaz_cell[0]);
		PlayerPrefs.Save();
		if (PlayerPrefs.HasKey("ads"))
		{
			int num9 = PlayerPrefs.GetInt("ads");
			ads = num9;
		}
		else
		{
			PlayerPrefs.SetInt("ads", 0);
			PlayerPrefs.Save();
			ads = 0;
		}
	}
}
