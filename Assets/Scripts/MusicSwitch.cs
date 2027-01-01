using UnityEngine;

/// <summary>
/// The switch for the background music. The original had an unfinished one, and a music player in the level
/// that was never switched on. The sound button still silences everything, music included.
/// </summary>
public static class MusicSwitch
{
	private const string Key = "MusicVolume";

	public static bool On { get; private set; } = true;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Load()
	{
		On = PlayerPrefs.GetInt(Key, 1) == 1;
	}

	public static void Toggle()
	{
		On = !On;
		PlayerPrefs.SetInt(Key, On ? 1 : 0);
		PlayerPrefs.Save();
	}
}
