using UnityEngine;

public class FX_Player : MonoBehaviour
{
	public GameObject player;

	private void Start()
	{
	}

	private void Update()
	{
		if (player != null)
		{
			base.transform.position = player.transform.position;
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}
}
