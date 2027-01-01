using UnityEngine;

public class Tap_Controller : MonoBehaviour
{
	public static bool Tap;

	private void Start()
	{
		Tap = false;
	}

	private void Update()
	{
	}

	public void Change_Direction()
	{
		if (Move_Player.status_jump)
		{
			Tap = true;
		}
	}
}
