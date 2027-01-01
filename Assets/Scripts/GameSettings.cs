using System;
using UnityEngine;

/// <summary>Frame rate cap: stored, applied at start-up, and changed from the settings panel.</summary>
public static class GameSettings
{
	public const int Unlimited = 0;

	public static readonly int[] FpsCaps = { 30, 60, 90, 120, Unlimited };

	private const string FpsKey = "fps_cap";

	private const int DefaultCap = 60;

	private static volatile int maxScreenRate;

	public static int FpsCap { get; private set; } = DefaultCap;

	/// <summary>Fastest refresh rate the phone's screen offers, or 0 if unknown.</summary>
	public static int MaxScreenRate
	{
		get { return maxScreenRate; }
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Load()
	{
		int saved = PlayerPrefs.GetInt(FpsKey, DefaultCap);
		FpsCap = Array.IndexOf(FpsCaps, saved) >= 0 ? saved : DefaultCap;
		Apply();
	}

	public static void SetFpsCap(int cap)
	{
		FpsCap = cap;
		PlayerPrefs.SetInt(FpsKey, cap);
		PlayerPrefs.Save();
		Apply();
	}

	private static void Apply()
	{
		QualitySettings.vSyncCount = 0;
		// On phones -1 means "30 fps", so unlimited has to be a number no screen reaches.
		int unlimited = Application.isMobilePlatform ? 1000 : -1;
		Application.targetFrameRate = FpsCap == Unlimited ? unlimited : FpsCap;
		RequestScreenRate();
	}

	/// <summary>
	/// Picks the refresh rate that suits a cap: the slowest one that is a whole multiple of it
	/// (even frame timing, less battery), otherwise the fastest. Rates below 60 Hz are avoided.
	/// </summary>
	public static int PickRate(float[] rates, int cap)
	{
		int fastest = 0;
		int even = -1;
		for (int i = 0; i < rates.Length; i++)
		{
			if (rates[i] > rates[fastest])
			{
				fastest = i;
			}
			if (cap == Unlimited || rates[i] < 59f)
			{
				continue;
			}
			float ratio = rates[i] / cap;
			int whole = Mathf.RoundToInt(ratio);
			if (whole >= 1 && Mathf.Abs(ratio - whole) < 0.02f && (even < 0 || rates[i] < rates[even]))
			{
				even = i;
			}
		}
		return even >= 0 ? even : fastest;
	}

	// Many 90/120 Hz phones keep an app at 60 Hz until it asks for more.
	private static void RequestScreenRate()
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		try
		{
			int cap = FpsCap;
			AndroidJavaObject activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
			activity.Call("runOnUiThread", new AndroidJavaRunnable(() => SetDisplayMode(activity, cap)));
		}
		catch (Exception e)
		{
			Debug.LogWarning("Could not request a screen refresh rate: " + e.Message);
		}
#endif
	}

#if UNITY_ANDROID && !UNITY_EDITOR
	private static void SetDisplayMode(AndroidJavaObject activity, int cap)
	{
		try
		{
			AndroidJavaObject display = activity.Call<AndroidJavaObject>("getWindowManager").Call<AndroidJavaObject>("getDefaultDisplay");
			AndroidJavaObject current = display.Call<AndroidJavaObject>("getMode");
			int width = current.Call<int>("getPhysicalWidth");
			int height = current.Call<int>("getPhysicalHeight");
			AndroidJavaObject[] modes = Array.FindAll(display.Call<AndroidJavaObject[]>("getSupportedModes"),
				m => m.Call<int>("getPhysicalWidth") == width && m.Call<int>("getPhysicalHeight") == height);
			if (modes.Length == 0)
			{
				return;
			}
			float[] rates = Array.ConvertAll(modes, m => m.Call<float>("getRefreshRate"));
			maxScreenRate = Mathf.RoundToInt(rates[PickRate(rates, Unlimited)]);

			AndroidJavaObject window = activity.Call<AndroidJavaObject>("getWindow");
			AndroidJavaObject attributes = window.Call<AndroidJavaObject>("getAttributes");
			attributes.Set("preferredDisplayModeId", modes[PickRate(rates, cap)].Call<int>("getModeId"));
			window.Call("setAttributes", attributes);
		}
		catch (Exception e)
		{
			Debug.LogWarning("Could not set the screen refresh rate: " + e.Message);
		}
	}
#endif
}
