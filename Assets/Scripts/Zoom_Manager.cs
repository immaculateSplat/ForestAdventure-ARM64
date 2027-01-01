using UnityEngine;

public class Zoom_Manager : MonoBehaviour
{
	public static bool zoom;

	public GameObject Zoom_IN;

	public GameObject Zoom_OUT;

	public static Zoom_Manager me;

	private void Start()
	{
		me = this;
		zoom = false;
		me.Zoom_IN.SetActive(value: true);
		me.Zoom_OUT.SetActive(value: false);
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
				me.Zoom_IN.SetActive(value: false);
				me.Zoom_OUT.SetActive(value: true);
			}
			else
			{
				zoom = false;
				me.Zoom_IN.SetActive(value: true);
				me.Zoom_OUT.SetActive(value: false);
			}
		}
	}
}
