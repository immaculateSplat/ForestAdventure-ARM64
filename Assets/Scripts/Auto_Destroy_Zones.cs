using UnityEngine;

public class Auto_Destroy_Zones : MonoBehaviour
{
	public GameObject MainCamera;

	private void Start()
	{
		MainCamera = GameObject.Find("Main Camera");
	}

	private void Update()
	{
		if (MainCamera.transform.position.x - 23f > base.transform.position.x)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
