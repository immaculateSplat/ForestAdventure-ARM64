using UnityEngine;

// This button opened the Google Play leaderboard. That service is gone, so it now opens
// the achievements kept on the phone.
public class Leaderbord : MonoBehaviour
{
	public bool Initialization;

	public void Show_Leaderboard()
	{
		GameUi.ShowAchievements();
	}
}
