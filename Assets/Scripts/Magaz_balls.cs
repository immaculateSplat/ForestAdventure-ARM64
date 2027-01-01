using UnityEngine;

public class Magaz_balls : MonoBehaviour
{
	public GameObject Player;

	public GameObject Sound_but2;

	public int num_player;

	private bool show_player;

	private void Start()
	{
		if (Load_Prefs.magaz_cell[num_player] == 1 && !show_player)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(Player, new Vector2(base.transform.position.x + 0.2f, base.transform.position.y - 0.25f), base.transform.rotation);
			gameObject.transform.SetParent(base.gameObject.transform);
			show_player = true;
		}
	}

	private void Update()
	{
		if (Load_Prefs.magaz_cell[num_player] == 1 && !show_player)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(Player, new Vector2(base.transform.position.x + 0.2f, base.transform.position.y - 0.25f), base.transform.rotation);
			gameObject.transform.SetParent(base.gameObject.transform);
			show_player = true;
		}
	}

	public void Set_Player()
	{
		if ((bool)Sound_but2)
		{
			Object.Instantiate(Sound_but2, base.transform.position, base.transform.rotation);
		}
		Load_Prefs.player = num_player;
		PlayerPrefs.SetInt("player", Load_Prefs.player);
		PlayerPrefs.Save();
		Player_Manager component = GameObject.Find("Player_Manager").GetComponent<Player_Manager>();
		component.Change_Player();
	}
}
