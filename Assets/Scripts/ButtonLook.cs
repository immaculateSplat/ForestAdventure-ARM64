using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The look of the round buttons: a light disc with a dark icon, like the silhouettes in front of the
/// bright forest, and a small movement when pressed. The original button stays in place, invisible, and keeps its events.
/// </summary>
public class ButtonLook : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
	public static readonly Color DiscColor = new Color(1f, 0.97f, 0.89f);

	public static readonly Color IconColor = new Color(0.09f, 0.075f, 0.04f);

	private const float IconSize = 0.66f;

	private const float PressedScale = 0.88f;

	private RectTransform look;

	private Vector3 normalScale;

	private float press = 1f;

	private bool pressed;

	private string iconName;

	/// <summary>Gives a button the look, with a disc of this diameter. Without an icon, the caller fills the disc.</summary>
	public static ButtonLook Add(Transform button, string icon, float size, float opacity = 1f)
	{
		ButtonLook result = button.gameObject.AddComponent<ButtonLook>();
		((RectTransform)button).sizeDelta = new Vector2(size / button.localScale.x, size / button.localScale.y);
		result.look = Draw(button, icon, size, opacity);
		result.normalScale = result.look.localScale;
		result.iconName = icon;
		return result;
	}

	/// <summary>Only the picture, for something that is not a button itself.</summary>
	public static RectTransform Draw(Transform target, string icon, float size, float opacity = 1f)
	{
		// Invisible, but still there for taps.
		target.GetComponent<Image>().color = Color.clear;

		RectTransform look = new GameObject("Look", typeof(RectTransform)).GetComponent<RectTransform>();
		look.SetParent(target, false);
		look.SetAsFirstSibling();
		look.localScale = new Vector3(1f / target.localScale.x, 1f / target.localScale.y, 1f);
		look.gameObject.AddComponent<CanvasGroup>().alpha = opacity;
		GameUi.Picture("Disc", look, "ui_button", DiscColor, Vector2.zero, Vector2.one * size);
		if (icon != null)
		{
			GameUi.Picture("Icon", look, icon, IconColor, Vector2.zero, Vector2.one * (size * IconSize));
		}
		return look;
	}

	public RectTransform Look
	{
		get { return look; }
	}

	public void SetIcon(string icon)
	{
		if (icon != iconName)
		{
			iconName = icon;
			look.Find("Icon").GetComponent<Image>().sprite = Resources.Load<Sprite>(icon);
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		pressed = true;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		pressed = false;
	}

	private void Update()
	{
		press = Mathf.MoveTowards(press, pressed ? PressedScale : 1f, Time.unscaledDeltaTime * 1.5f);
		look.localScale = new Vector3(normalScale.x * press, normalScale.y * press, 1f);
	}
}
