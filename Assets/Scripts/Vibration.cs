using System;
using UnityEngine;

/// <summary>A short buzz at the end of a run, with a switch in the settings.</summary>
public static class Vibration
{
	private const string Key = "Vibration";

	private const long Milliseconds = 60;

	public static bool On { get; private set; } = true;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Load()
	{
		On = PlayerPrefs.GetInt(Key, 1) == 1;
	}

	/// <summary>Switching it on lets you feel it.</summary>
	public static void Toggle()
	{
		On = !On;
		PlayerPrefs.SetInt(Key, On ? 1 : 0);
		PlayerPrefs.Save();
		Buzz();
	}

	public static void Buzz()
	{
		if (!On)
		{
			return;
		}
#if UNITY_ANDROID && !UNITY_EDITOR
		try
		{
			AndroidJavaObject activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
			if (new AndroidJavaClass("android.os.Build$VERSION").GetStatic<int>("SDK_INT") >= 26)
			{
				// -1 is the phone's own strength.
				vibrator.Call("vibrate", new AndroidJavaClass("android.os.VibrationEffect").CallStatic<AndroidJavaObject>("createOneShot", Milliseconds, -1));
			}
			else
			{
				vibrator.Call("vibrate", Milliseconds);
			}
		}
		catch (Exception e)
		{
			Debug.LogWarning("Could not vibrate for a short time: " + e.Message);
			// Longer, but works everywhere. Mentioning it also makes Unity ask Android for the permission to vibrate.
			Handheld.Vibrate();
		}
#endif
	}
}
