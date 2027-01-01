using UnityEngine;

public class tutor : MonoBehaviour
{
	public bool tutor_menu_;

	public bool tutor_game_;

	public bool tutor_shop_;

	public bool tutor_jump_;

	public GameObject tutor_shop;

	public GameObject tutor_jump;

	private void Start()
	{
		if (tutor_menu_ && Load_Prefs.tutor_shop == 0 && (bool)tutor_shop)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(tutor_shop, base.transform.position, base.transform.rotation);
			gameObject.transform.SetParent(base.gameObject.transform);
			gameObject.transform.localScale = new Vector3(base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z);
		}
		if (tutor_game_ && Load_Prefs.tutor_jump == 0 && (bool)tutor_jump)
		{
			GameObject gameObject2 = (GameObject)Object.Instantiate(tutor_jump, base.transform.position, base.transform.rotation);
			gameObject2.transform.SetParent(base.gameObject.transform);
			gameObject2.transform.localScale = new Vector3(base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z);
		}
	}

	private void Update()
	{
		if (tutor_shop_ && Magaz_MAIN.status_Magaz_activate)
		{
			PlayerPrefs.SetInt("tutor_shop", 1);
			PlayerPrefs.Save();
			Object.Destroy(base.gameObject);
		}
		if (tutor_jump_)
		{
			PlayerPrefs.SetInt("tutor_jump", 1);
			PlayerPrefs.Save();
		}
	}
}
