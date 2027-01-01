using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fits the screens, which were drawn for 16:9, to the phone.
/// Wider than 16:9: more of the level is visible, up to 21:9. Beyond that, black bars at the sides.
/// Narrower than 16:9 (4:3): the full 16:9 picture, continued in black above and below.
/// </summary>
public static class ScreenFit
{
	// The camera shows 10 world units, the original canvas is 720 units high.
	private const float HalfHeight = 5f;

	private const float CanvasUnits = 72f;

	private const float NarrowAspect = 16f / 9f;

	private const float WidestAspect = 21f / 9f;

	/// <summary>The menu's artwork ends here; the level continues endlessly.</summary>
	private const float MenuHalfWidth = 11.25f;

	/// <summary>Distance of the pause and sound buttons from the corner of the screen.</summary>
	private const float CornerDistance = 60f;

	public static void Apply(bool isMenu)
	{
		Camera camera = Camera.main;
		if (camera == null || Screen.width == 0 || Screen.height == 0)
		{
			return;
		}
		float aspect = (float)Screen.width / Screen.height;
		float halfHeight = HalfHeight * Mathf.Max(1f, NarrowAspect / aspect);
		if (isMenu)
		{
			halfHeight = Mathf.Min(halfHeight, MenuHalfWidth / Mathf.Min(aspect, WidestAspect));
		}
		camera.orthographicSize = halfHeight;

		float canvasHeight = halfHeight * 2f * CanvasUnits;
		float pixelsPerUnit = Screen.height / canvasHeight;
		foreach (CanvasScaler scaler in Object.FindObjectsOfType<CanvasScaler>())
		{
			Canvas canvas = scaler.GetComponent<Canvas>();
			if (canvas.renderMode != RenderMode.ScreenSpaceCamera)
			{
				continue;
			}
			// Camera and canvas always use the same scale, so they keep fitting together.
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
			scaler.scaleFactor = pixelsPerUnit;
			// Applies the scale now. The shop places its characters before the scaler's next update.
			scaler.enabled = false;
			scaler.enabled = true;

			FitCanvas(canvas.transform, canvasHeight, aspect, pixelsPerUnit, isMenu);
		}
	}

	/// <summary>Enlarges an element so that it covers any screen, wherever it is attached.</summary>
	public static void Cover(Transform element)
	{
		if (element != null)
		{
			const float size = 60f;
			((RectTransform)element).sizeDelta = new Vector2(size / Mathf.Abs(element.lossyScale.x), size / Mathf.Abs(element.lossyScale.y));
		}
	}

	private static void FitCanvas(Transform canvas, float height, float aspect, float pixelsPerUnit, bool isMenu)
	{
		// Taps count everywhere, also on the black areas.
		Cover(canvas.Find("Touch Zone"));
		Cover(canvas.Find("Play_Game_Tap"));

		float top = Mathf.Max(0f, (height - HalfHeight * 2f * CanvasUnits) / 2f);
		float side = Mathf.Max(0f, height * (aspect - WidestAspect) / 2f);
		Bar(canvas, "Bar Top", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, top * 2f));
		Bar(canvas, "Bar Bottom", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, top * 2f));
		Bar(canvas, "Bar Left", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(side * 2f, 0f));
		Bar(canvas, "Bar Right", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(side * 2f, 0f));
		if (isMenu)
		{
			// A gap in the ground that only shows on wide screens.
			RectTransform ground = Bar(canvas, "Ground", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(200f, 150f));
			ground.anchoredPosition = new Vector2(848f, -305f);
			// Keeps its distance from the top where the menu is slightly enlarged to fill a 21:9 screen.
			RectTransform bestScore = (RectTransform)canvas.Find("Best_Score");
			bestScore.anchoredPosition = new Vector2(0f, Mathf.Min(332f, height / 2f - 28f));
		}

		if (canvas.Find("Pause") != null)
		{
			Rect safe = Screen.safeArea;
			float bottom = CornerDistance + safe.yMin / pixelsPerUnit;
			Corner(canvas.Find("Sound"), 0f, new Vector2(CornerDistance + safe.xMin / pixelsPerUnit, bottom));
			Corner(canvas.Find("Pause"), 1f, new Vector2(-CornerDistance - (Screen.width - safe.xMax) / pixelsPerUnit, bottom));
		}
	}

	private static void Corner(Transform button, float side, Vector2 position)
	{
		if (button != null)
		{
			RectTransform rect = (RectTransform)button;
			rect.anchorMin = rect.anchorMax = new Vector2(side, 0f);
			rect.anchoredPosition = position;
		}
	}

	// Centred on the edge of the screen, so half of its thickness is visible. Lies behind the rest of the UI.
	private static RectTransform Bar(Transform canvas, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 size)
	{
		RectTransform rect = (RectTransform)canvas.Find(name);
		if (rect == null)
		{
			Image image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
			image.color = Color.black;
			image.raycastTarget = false;
			image.gameObject.layer = canvas.gameObject.layer;
			rect = image.rectTransform;
			rect.SetParent(canvas, false);
			rect.SetAsFirstSibling();
		}
		rect.anchorMin = anchorMin;
		rect.anchorMax = anchorMax;
		rect.sizeDelta = size;
		return rect;
	}
}
