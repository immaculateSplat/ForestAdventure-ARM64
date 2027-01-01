using UnityEngine;

// The phone's back button: returns from a run to the menu, and closes the game in the menu.
public class Exit_to_menu : MonoBehaviour
{
	public int Load_Level;

	public bool isMenu;

	// As it was before the key press, because the shop and the panels close on the same press.
	private bool nothingOpen;

	// Pressing back twice during a run must not close the game as soon as the menu appears.
	private const float MenuDelay = 0.6f;

	private void Update()
	{
		if (!Input.GetKeyDown(KeyCode.Escape) || !nothingOpen)
		{
			return;
		}
		if (isMenu)
		{
			if (Time.timeSinceLevelLoad > MenuDelay)
			{
				Application.Quit();
			}
			return;
		}
		// Time stands still during a pause, and the fade would never finish.
		Time.timeScale = 1f;
		Pause.pause = false;
		GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(Load_Level);
	}

	private void LateUpdate()
	{
		nothingOpen = !SceneFadeInOut.Fading && !GameUi.IsPanelOpen && !Magaz_MAIN.status_Magaz_activate && !Magaz_MAIN.status_Magaz_animation;
	}
}
