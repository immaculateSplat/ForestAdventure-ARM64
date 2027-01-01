using UnityEngine;

public class Info : MonoBehaviour
{
	public static bool info;

	public GameObject Info_after_Info;

	public GameObject camera;

	private void Start()
	{
	}

	private void Update()
	{
		if (!Input.GetMouseButtonDown(0) || SceneFadeInOut.Fading)
		{
			return;
		}
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		RaycastHit2D raycastHit2D = Physics2D.Raycast(ray.origin, ray.direction);
		if (Please_Rate.Rate_Status || !(raycastHit2D.collider != null))
		{
			return;
		}
		if (raycastHit2D.collider.gameObject.name == "Info")
		{
			if (!info)
			{
				Object.Instantiate(Info_after_Info, new Vector3(camera.transform.position.x, camera.transform.position.y, -6f), base.transform.rotation);
				info = true;
			}
			else
			{
				info = false;
			}
		}
		else if (raycastHit2D.collider.gameObject.name == "Info_after_Info(Clone)" && info)
		{
			info = false;
		}
	}
}
