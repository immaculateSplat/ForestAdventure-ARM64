using UnityEngine;
using UnityEngine.SceneManagement;

// The original drew the fade with a GUITexture component, which Unity removed in 2019.3.
// This draws the same full-screen black overlay from OnGUI, with the same speed of the visible fade.
public class SceneFadeInOut : MonoBehaviour
{
	public float fadeSpeed = 1.5f;

	/// <summary>True while leaving a scene. The original also ignored taps for 3 seconds after the menu appeared.</summary>
	public static bool Fading;

	public bool sceneStarting = true;

	public bool EndScene_;

	public int level;

	// The picture is completely black from here on, so there is no reason to wait for more.
	private const float Opaque = 0.5f;

	// Loading makes the first frame long. It must not swallow the fade.
	private const float LongestStep = 0.05f;

	private Color color = new Color(0f, 0f, 0f, Opaque);

	private bool visible = true;

	private void Awake()
	{
		useGUILayout = false;
	}

	private void Start()
	{
		EndScene_ = false;
		Fading = false;
	}

	private void Update()
	{
		if (sceneStarting)
		{
			StartScene();
		}
		if (EndScene_)
		{
			FadeToBlack();
			EndScene(level);
		}
	}

	private void OnGUI()
	{
		if (!visible || Event.current.type != EventType.Repaint)
		{
			return;
		}
		// The GUITexture shader doubled its colour, so alpha 0.5 was already fully opaque.
		Color previous = GUI.color;
		GUI.color = new Color(color.r, color.g, color.b, Mathf.Clamp01(color.a * 2f));
		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
		GUI.color = previous;
	}

	private void FadeToClear()
	{
		// Also while the game is paused, or the pause screen could stay black.
		color = Color.Lerp(color, Color.clear, fadeSpeed * Mathf.Min(Time.unscaledDeltaTime, LongestStep));
	}

	private void FadeToBlack()
	{
		color = Color.Lerp(color, Color.black, fadeSpeed * Mathf.Min(Time.deltaTime, LongestStep));
	}

	private void StartScene()
	{
		FadeToClear();
		if (color.a <= 0.01f)
		{
			color = Color.clear;
			visible = false;
			sceneStarting = false;
		}
	}

	public void EndScene(int level_next)
	{
		if (!EndScene_)
		{
			sceneStarting = false;
			EndScene_ = true;
			Fading = true;
			level = level_next;
			visible = true;
		}
		if (color.a >= Opaque)
		{
			// Fading stays true until the next scene starts, so that nothing else can react in between.
			EndScene_ = false;
			SceneManager.LoadScene(level);
		}
	}
}
