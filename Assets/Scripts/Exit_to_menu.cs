using UnityEngine;

public class Exit_to_menu : MonoBehaviour
{
	public GameObject Please_Rate_;

	public GameObject camera;

	public int Load_Level;

	public bool isMenu;

	private int Rate;

	private void Awake()
	{
		if (PlayerPrefs.HasKey("Rate"))
		{
			Rate = PlayerPrefs.GetInt("Rate");
			return;
		}
		PlayerPrefs.SetInt("Rate", 0);
		PlayerPrefs.Save();
		Rate = 0;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && !isMenu && !SceneFadeInOut.Fading)
		{
			GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(Load_Level);
		}
		if (Input.GetKeyDown(KeyCode.Escape) && isMenu && !GameUi.IsPanelOpen && !SceneFadeInOut.Fading && !Please_Rate.Rate_Status && !Magaz_MAIN.status_Magaz_activate && !Magaz_MAIN.status_Magaz_animation)
		{
			if (Rate == 1)
			{
				Application.Quit();
			}
			else if (Rate == 0)
			{
				GameObject gameObject = (GameObject)Object.Instantiate(Please_Rate_, new Vector2(0f, 0f), Quaternion.identity);
				gameObject.transform.SetParent(base.gameObject.transform);
				gameObject.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			}
		}
	}
}
