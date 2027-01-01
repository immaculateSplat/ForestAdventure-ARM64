using UnityEngine;
using UnityEngine.SceneManagement;

// The original drew the fade with a GUITexture component, which Unity removed in 2019.3.
// This draws the same full-screen black overlay from OnGUI; the timing logic is unchanged.
public class SceneFadeInOut : MonoBehaviour
{
	public float fadeSpeed = 1.5f;

	public static bool Fading;

	public bool sceneStarting = true;

	public bool EndScene_;

	public int level;

	private Color color = Color.black;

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
		Fading = true;
		color = Color.Lerp(color, Color.clear, fadeSpeed * Time.deltaTime);
	}

	private void FadeToBlack()
	{
		Fading = true;
		color = Color.Lerp(color, Color.black, fadeSpeed * Time.deltaTime);
	}

	private void StartScene()
	{
		FadeToClear();
		if (color.a <= 0.01f)
		{
			color = Color.clear;
			visible = false;
			sceneStarting = false;
			Fading = false;
		}
	}

	public void EndScene(int level_next)
	{
		if (!EndScene_)
		{
			sceneStarting = false;
			EndScene_ = true;
			level = level_next;
			visible = true;
		}
		if (color.a >= 0.9f)
		{
			Fading = false;
			EndScene_ = false;
			SceneManager.LoadScene(level);
		}
	}
}
