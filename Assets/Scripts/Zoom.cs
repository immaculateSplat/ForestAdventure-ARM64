using UnityEngine;

public class Zoom : MonoBehaviour
{
	public static bool zoom;

	private GameObject temp;

	private void Start()
	{
		zoom = false;
		Zoom_Manager.me.Zoom_IN.SetActive(value: true);
		Zoom_Manager.me.Zoom_OUT.SetActive(value: false);
	}

	private void Update()
	{
		if (!Input.GetMouseButtonDown(0) || SceneFadeInOut.Fading)
		{
			return;
		}
		RaycastHit2D raycastHit2D = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
		if (!Please_Rate.Rate_Status && raycastHit2D.collider != null && (raycastHit2D.collider.gameObject.name == "Zoom_IN" || raycastHit2D.collider.gameObject.name == "Zoom_OUT"))
		{
			if (!zoom)
			{
				zoom = true;
				Zoom_Manager.me.Zoom_IN.SetActive(value: false);
				Zoom_Manager.me.Zoom_OUT.SetActive(value: true);
			}
			else
			{
				zoom = false;
				Zoom_Manager.me.Zoom_IN.SetActive(value: true);
				Zoom_Manager.me.Zoom_OUT.SetActive(value: false);
			}
		}
	}
}
