using UnityEngine;

public class Destroy_Info_after_info : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (!Info.info)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
