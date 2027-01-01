using UnityEngine;

public class Fading : MonoBehaviour
{
	public Texture2D fadeOutTexture;

	public float fadeSpeed = 0.8f;

	private int drawDepth = -1000;

	private float alpha = 1f;

	private int fadeDir = -1;

	private void OnGUI()
	{
		alpha += (float)fadeDir * fadeSpeed * Time.deltaTime;
		alpha = Mathf.Clamp01(alpha);
		GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, alpha);
		GUI.depth = drawDepth;
		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), fadeOutTexture);
	}

	public float BeginFade(int direction)
	{
		fadeDir = direction;
		return fadeSpeed;
	}

	private void Start()
	{
		BeginFade(-1);
	}
}
