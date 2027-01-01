using UnityEngine;

public class close_cell : MonoBehaviour
{
	public GameObject Sound_cris;

	public int num_cell;

	public int cost;

	private void Start()
	{
	}

	private void Update()
	{
		if (Load_Prefs.magaz_cell[num_cell] == 1)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void Buy_boll()
	{
		if (cost <= Load_Prefs.cristall)
		{
			if ((bool)Sound_cris)
			{
				Object.Instantiate(Sound_cris, base.transform.position, base.transform.rotation);
			}
			Load_Prefs.cristall -= cost;
			PlayerPrefs.SetInt("cristall", Load_Prefs.cristall);
			PlayerPrefs.Save();
			Load_Prefs.magaz_cell[num_cell] = 1;
			PlayerPrefs.SetInt("magaz_cell" + num_cell, Load_Prefs.magaz_cell[num_cell]);
			PlayerPrefs.Save();
			Achievements.CharacterUnlocked();
			Load_Prefs.player = num_cell;
			PlayerPrefs.SetInt("player", Load_Prefs.player);
			PlayerPrefs.Save();
			Player_Manager component = GameObject.Find("Player_Manager").GetComponent<Player_Manager>();
			component.Change_Player();
		}
	}
}
