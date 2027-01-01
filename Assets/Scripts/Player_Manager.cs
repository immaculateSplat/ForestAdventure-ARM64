using UnityEngine;

public class Player_Manager : MonoBehaviour
{
	public bool Menu_Player;

	public int cur_player;

	public GameObject[] players;

	private void Start()
	{
		cur_player = Load_Prefs.player;
		Object.Instantiate(players[cur_player], base.transform.position, Quaternion.identity);
	}

	private void Update()
	{
	}

	public void Change_Player()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		Object.Destroy(gameObject.gameObject);
		cur_player = Load_Prefs.player;
		Object.Instantiate(players[cur_player], base.transform.position, Quaternion.identity);
	}
}
