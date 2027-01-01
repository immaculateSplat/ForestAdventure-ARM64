using UnityEngine;

public class Magaz_frame : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		GameObject gameObject = GameObject.Find("Magaz_player_" + Load_Prefs.player);
		base.transform.position = gameObject.transform.position;
	}
}
