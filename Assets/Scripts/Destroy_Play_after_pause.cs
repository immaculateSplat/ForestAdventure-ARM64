using UnityEngine;

public class Destroy_Play_after_pause : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (!Pause.pause)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
