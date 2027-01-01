using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Everything added on top of the original screens: the new look of the buttons, the buttons of the result screen,
/// the settings and achievements panels and the "achievement unlocked" message. It builds itself in code.
/// </summary>
public class GameUi : MonoBehaviour
{
	private const string MenuScene = "Menu";

	private const float ToastTime = 3f;

	private const float MenuButtonSize = 104f;

	private const float MenuButtonDistance = 145f;

	private const float MenuButtonHeight = -262f;

	private const float LevelButtonSize = 76f;

	// In the units of the shop, which is drawn smaller than the menu.
	private const float ShopBackButtonSize = 150f;

	private const float LevelButtonOpacity = 0.8f;

	private const float ResultButtonSize = 104f;

	private const float ResultButtonDistance = 145f;

	private const float ResultButtonHeight = -255f;

	private static readonly Color Accent = new Color(1f, 0.8f, 0f);

	private static readonly Color PanelColor = new Color(0.09f, 0.11f, 0.12f, 0.97f);

	private static readonly Color CellColor = new Color(1f, 1f, 1f, 0.09f);

	private static readonly Color Faded = new Color(1f, 1f, 1f, 0.55f);

	private static GameUi instance;

	private Font font;

	private RectTransform safeArea;

	private Rect appliedSafeArea;

	private Vector2Int appliedScreen;

	private GameObject panel;

	private CanvasGroup[] menuButtons = new CanvasGroup[0];

	private Image[] capButtons;

	private Text[] capLabels;

	private Image vibrationButton;

	private Text vibrationLabel;

	private Text fpsText;

	private float fpsTime;

	private int fpsFrames;

	private CanvasGroup toast;

	private Text toastText;

	private float toastLeft;

	public static bool IsPanelOpen
	{
		get { return instance != null && instance.panel != null; }
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Create()
	{
		GameObject root = new GameObject("GameUi");
		DontDestroyOnLoad(root);
		instance = root.AddComponent<GameUi>();
	}

	public static void ShowAchievements()
	{
		if (instance != null && !SceneFadeInOut.Fading)
		{
			instance.OpenAchievements();
		}
	}

	private void Awake()
	{
		Canvas canvas = gameObject.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 100;
		CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1280f, 720f);
		scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
		gameObject.AddComponent<GraphicRaycaster>();
		safeArea = Stretch("SafeArea", transform);

		SceneManager.sceneLoaded += OnSceneLoaded;
		OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
	}

	private void OnDestroy()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		ClosePanel();
		ScreenFit.Apply(scene.name == MenuScene);
		// Smooth movement between the 50 physics steps per second.
		foreach (Rigidbody2D body in FindObjectsOfType<Rigidbody2D>())
		{
			body.interpolation = RigidbodyInterpolation2D.Interpolate;
		}
		if (font == null)
		{
			// The logo scene has no text; the menu and the level both use the game's own font.
			Text text = FindObjectOfType<Text>();
			if (text == null)
			{
				return;
			}
			font = text.font;
			BuildToast();
		}
		if (scene.name == MenuScene)
		{
			DressMenu();
		}
		else
		{
			DressLevel();
		}
	}

	private void Update()
	{
		FollowScreen();
		HideMenuButtonsBehindShop();
		UpdateToast();
		UpdateFps();
	}

	// After every Update, so that Exit_to_menu still sees the panel open for the same key press.
	private void LateUpdate()
	{
		if (panel != null && Input.GetKeyDown(KeyCode.Escape))
		{
			ClosePanel();
		}
	}

	// At the start, and when the phone is turned around or unfolded.
	private void FollowScreen()
	{
		Rect area = Screen.safeArea;
		Vector2Int screen = new Vector2Int(Screen.width, Screen.height);
		if ((area == appliedSafeArea && screen == appliedScreen) || screen.x == 0 || screen.y == 0)
		{
			return;
		}
		appliedSafeArea = area;
		appliedScreen = screen;
		ScreenFit.Apply(SceneManager.GetActiveScene().name == MenuScene);
		safeArea.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
		safeArea.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
	}

	// ------------------------------------------------------------------ settings

	/// <summary>The menu's button row: shop, achievements, music, sound and settings.</summary>
	private void DressMenu()
	{
		GameObject shop = GameObject.Find("Magaz Img");
		if (shop == null || GameObject.Find("Settings") != null)
		{
			return;
		}
		Transform canvas = shop.transform.parent;
		Image settings = MenuButton("Settings", shop.transform, "ui_gear");
		Click(settings, () =>
		{
			if (!SceneFadeInOut.Fading)
			{
				OpenSettings();
			}
		});

		ButtonLook shopLook = ButtonLook.Add(shop.transform, null, MenuButtonSize);
		ButtonLook.Add(canvas.Find("LeaderBoard"), "ui_trophy", MenuButtonSize);
		ButtonLook.Add(canvas.Find("Sound"), "ui_sound_on", MenuButtonSize);
		ButtonLook.Add(settings.transform, "ui_gear", MenuButtonSize);

		Image music = MenuButton("Music", shop.transform, MusicIcon);
		ButtonLook musicLook = ButtonLook.Add(music.transform, MusicIcon, MenuButtonSize);
		Click(music, () =>
		{
			MusicSwitch.Toggle();
			musicLook.SetIcon(MusicIcon);
		});
		FillShopButton(canvas, shop.transform, shopLook.Look);
		ButtonLook.Add(canvas.Find("Magaz MAIN Img/Button_back"), "ui_back", ShopBackButtonSize);

		Transform[] row = { shop.transform, canvas.Find("LeaderBoard"), music.transform, canvas.Find("Sound"), settings.transform };
		menuButtons = new CanvasGroup[row.Length];
		for (int i = 0; i < row.Length; i++)
		{
			((RectTransform)row[i]).anchoredPosition = new Vector2((i - (row.Length - 1) / 2f) * MenuButtonDistance, MenuButtonHeight);
			menuButtons[i] = row[i].gameObject.AddComponent<CanvasGroup>();
		}
		// The hint "Shop" with an arrow, shown until the shop was opened once.
		((RectTransform)canvas.Find("tutor")).anchoredPosition = ((RectTransform)shop.transform).anchoredPosition - new Vector2(225f, 0f);
	}

	// A button the original menu does not have. It lies behind the shop, like the others.
	private static Image MenuButton(string name, Transform shop, string icon)
	{
		Image button = Picture(name, shop.parent, icon, Color.white, Vector2.zero, Vector2.zero);
		button.gameObject.layer = shop.gameObject.layer;
		button.transform.SetSiblingIndex(shop.GetSiblingIndex());
		return button;
	}

	private static string MusicIcon
	{
		get { return MusicSwitch.On ? "ui_music_on" : "ui_music_off"; }
	}

	// The shop's frame is not tall enough to cover them.
	private void HideMenuButtonsBehindShop()
	{
		foreach (CanvasGroup button in menuButtons)
		{
			if (button != null)
			{
				bool shopOpen = Magaz_MAIN.status_Magaz_activate;
				button.alpha = Mathf.MoveTowards(button.alpha, shopOpen ? 0f : 1f, Time.unscaledDeltaTime * 4f);
				button.blocksRaycasts = !shopOpen;
			}
		}
	}

	/// <summary>Puts the original, animated firefly and the number of crystals into the shop button.</summary>
	private static void FillShopButton(Transform canvas, Transform shop, RectTransform look)
	{
		Remove(canvas.Find("Magaz_White_back"));
		// The firefly's animation sets its position in the menu, where the button used to be at (-250, -270).
		RectTransform holder = new GameObject("Firefly", typeof(RectTransform)).GetComponent<RectTransform>();
		holder.SetParent(look, false);
		holder.anchoredPosition = new Vector2(250f, 272f);
		canvas.Find("Magaz_Svetlyak").SetParent(holder, false);

		Image badge = Picture("Crystals", look, "ui_round", ButtonLook.DiscColor, new Vector2(0f, -54f), new Vector2(92f, 36f));
		Picture("Inside", badge.transform, "ui_round", ButtonLook.IconColor, Vector2.zero, new Vector2(86f, 30f));
		RectTransform number = (RectTransform)shop.Find("Cristall Text");
		number.SetParent(badge.transform, false);
		number.anchoredPosition = Vector2.zero;
		number.localScale = new Vector3(0.4f, 0.4f, 1f);

		foreach (Graphic graphic in look.GetComponentsInChildren<Graphic>())
		{
			graphic.raycastTarget = false;
		}
	}

	private static void Remove(Transform element)
	{
		if (element != null)
		{
			Destroy(element.gameObject);
		}
	}

	/// <summary>Quieter than in the menu, so that they do not distract during a run.</summary>
	private void DressLevel()
	{
		GameObject touchZone = GameObject.Find("Touch Zone");
		if (touchZone != null)
		{
			Transform canvas = touchZone.transform.parent;
			ButtonLook.Add(canvas.Find("Sound"), "ui_sound_on", LevelButtonSize, LevelButtonOpacity);
			ButtonLook.Add(canvas.Find("Pause"), "ui_pause", LevelButtonSize, LevelButtonOpacity);
			BestMarker.Create(font);
		}
	}

	/// <summary>
	/// The result screen: a tap anywhere starts the next run, which the right picture shows. The left button leads to the menu.
	/// </summary>
	public static void DressResult(Transform result, UnityAction home)
	{
		Transform canvas = result.GetComponentInParent<Canvas>().transform;
		// The result is attached to the distance at the top of the screen and has its size.
		float scale = result.lossyScale.x / canvas.lossyScale.x;
		Image homeButton = ResultButton(result, "Home", -0.5f, scale);
		ButtonLook.Add(homeButton.transform, "ui_home", ResultButtonSize / scale);
		Click(homeButton, home);
		ButtonLook.Draw(ResultButton(result, "Again", 0.5f, scale).transform, "ui_again", ResultButtonSize / scale);
	}

	private static Image ResultButton(Transform result, string name, float side, float scale)
	{
		Image button = Picture(name, result, "ui_button", Color.clear, new Vector2(side * ResultButtonDistance, ResultButtonHeight) * (1f / scale), Vector2.zero);
		button.gameObject.layer = result.gameObject.layer;
		return button;
	}

	private void OpenSettings()
	{
		RectTransform box = OpenPanel("Settings", new Vector2(900f, 500f));
		Label("Frame rate", box, "Frame rate limit", 34, Color.white, new Vector2(0f, 105f), new Vector2(800f, 50f), TextAnchor.MiddleCenter);

		int count = GameSettings.FpsCaps.Length;
		capButtons = new Image[count];
		capLabels = new Text[count];
		for (int i = 0; i < count; i++)
		{
			int cap = GameSettings.FpsCaps[i];
			string caption = cap == GameSettings.Unlimited ? "Unlimited" : cap.ToString();
			capButtons[i] = Picture("Cap " + caption, box, "ui_round", CellColor, new Vector2((i - (count - 1) / 2f) * 165f, 25f), new Vector2(150f, 80f));
			capLabels[i] = Label("Text", capButtons[i].transform, caption, cap == GameSettings.Unlimited ? 25 : 38, Color.white,
				Vector2.zero, new Vector2(150f, 80f), TextAnchor.MiddleCenter);
			Click(capButtons[i], () =>
			{
				GameSettings.SetFpsCap(cap);
				ShowSelectedCap();
			});
		}
		fpsText = Label("Fps", box, string.Empty, 26, Faded, new Vector2(0f, -55f), new Vector2(800f, 40f), TextAnchor.MiddleCenter);
		ShowSelectedCap();

		// In line with the frame rates above: text at the left edge, switch at the right edge.
		Label("Vibration", box, "Vibration", 34, Color.white, new Vector2(-205f, -160f), new Vector2(400f, 50f), TextAnchor.MiddleLeft);
		vibrationButton = Picture("Vibration Switch", box, "ui_round", CellColor, new Vector2(330f, -160f), new Vector2(150f, 80f));
		vibrationLabel = Label("Text", vibrationButton.transform, string.Empty, 38, Color.white, Vector2.zero, new Vector2(150f, 80f), TextAnchor.MiddleCenter);
		Click(vibrationButton, () =>
		{
			Vibration.Toggle();
			ShowVibration();
		});
		ShowVibration();
	}

	private void ShowVibration()
	{
		vibrationButton.color = Vibration.On ? Accent : CellColor;
		vibrationLabel.color = Vibration.On ? Color.black : Color.white;
		vibrationLabel.text = Vibration.On ? "On" : "Off";
	}

	private void ShowSelectedCap()
	{
		for (int i = 0; i < capButtons.Length; i++)
		{
			bool selected = GameSettings.FpsCaps[i] == GameSettings.FpsCap;
			capButtons[i].color = selected ? Accent : CellColor;
			capLabels[i].color = selected ? Color.black : Color.white;
		}
		fpsTime = 0f;
		fpsFrames = 0;
	}

	private void UpdateFps()
	{
		if (fpsText == null)
		{
			return;
		}
		fpsTime += Time.unscaledDeltaTime;
		fpsFrames++;
		if (fpsTime < 0.5f)
		{
			return;
		}
		string text = "Running at " + Mathf.RoundToInt(fpsFrames / fpsTime) + " fps";
		if (GameSettings.MaxScreenRate > 0)
		{
			text += ". This screen can show up to " + GameSettings.MaxScreenRate + ".";
		}
		fpsText.text = text;
		fpsTime = 0f;
		fpsFrames = 0;
	}

	// -------------------------------------------------------------- achievements

	private void OpenAchievements()
	{
		RectTransform box = OpenPanel("Achievements  " + Achievements.UnlockedCount + " of " + Achievements.All.Length, new Vector2(1200f, 690f));
		Statistic(box, -1, "Best distance", Achievements.BestDistance);
		Statistic(box, 0, "Runs", Achievements.FinishedRuns);
		Statistic(box, 1, "Fireflies", Achievements.TotalFireflies);
		for (int i = 0; i < Achievements.All.Length; i++)
		{
			Achievements.Entry entry = Achievements.All[i];
			Vector2 position = new Vector2(i % 2 == 0 ? -292f : 292f, 142f - i / 2 * 72f);
			Transform row = Picture(entry.Id, box, "ui_round", CellColor, position, new Vector2(572f, 64f)).transform;
			Picture("Star", row, "ui_star", entry.Unlocked ? Accent : new Color(1f, 1f, 1f, 0.2f), new Vector2(-250f, 0f), new Vector2(48f, 48f));
			Label("Title", row, entry.Title, 28, entry.Unlocked ? Accent : Color.white, new Vector2(-15f, 15f), new Vector2(400f, 34f), TextAnchor.MiddleLeft);
			Label("Description", row, entry.Description, 21, Faded, new Vector2(-15f, -17f), new Vector2(400f, 28f), TextAnchor.MiddleLeft);
			Label("Progress", row, Achievements.Progress(entry) + " of " + entry.Goal, 24, entry.Unlocked ? Accent : Faded,
				new Vector2(180f, 0f), new Vector2(180f, 40f), TextAnchor.MiddleRight);
		}
	}

	// Three of them above the achievements, as wide as the two columns below.
	private void Statistic(Transform box, int column, string name, int value)
	{
		Transform cell = Picture("Statistic " + name, box, "ui_round", CellColor, new Vector2(column * 389f, 221f), new Vector2(378f, 64f)).transform;
		Label("Name", cell, name, 26, Faded, new Vector2(-45f, 0f), new Vector2(240f, 40f), TextAnchor.MiddleLeft);
		Label("Value", cell, value.ToString(), 34, Color.white, new Vector2(85f, 0f), new Vector2(160f, 44f), TextAnchor.MiddleRight);
	}

	private void BuildToast()
	{
		Image back = Picture("Toast", safeArea, "ui_round", PanelColor, new Vector2(0f, -130f), new Vector2(520f, 84f));
		back.rectTransform.anchorMin = back.rectTransform.anchorMax = new Vector2(0.5f, 1f);
		Picture("Star", back.transform, "ui_star", Accent, new Vector2(-215f, 0f), new Vector2(54f, 54f));
		Label("Caption", back.transform, "Achievement unlocked", 22, Faded, new Vector2(35f, 18f), new Vector2(410f, 30f), TextAnchor.MiddleLeft);
		toastText = Label("Title", back.transform, string.Empty, 32, Color.white, new Vector2(35f, -15f), new Vector2(410f, 40f), TextAnchor.MiddleLeft);
		toast = back.gameObject.AddComponent<CanvasGroup>();
		toast.alpha = 0f;
		toast.blocksRaycasts = false;
	}

	private void UpdateToast()
	{
		if (toast == null)
		{
			return;
		}
		if (toastLeft <= 0f)
		{
			if (Achievements.Announcements.Count == 0 || SceneFadeInOut.Fading)
			{
				return;
			}
			toastText.text = Achievements.Announcements.Dequeue().Title;
			toastLeft = ToastTime;
		}
		toastLeft -= Time.unscaledDeltaTime;
		// Quick fade in and out.
		toast.alpha = Mathf.Clamp01(Mathf.Min(ToastTime - toastLeft, toastLeft) * 4f);
	}

	// ------------------------------------------------------------ building blocks

	private RectTransform OpenPanel(string title, Vector2 size)
	{
		ClosePanel();
		RectTransform cover = Stretch("Panel", transform);
		panel = cover.gameObject;
		// Dims the menu, keeps taps away from it, and closes the panel when tapped. It lies next to the box,
		// not around it: a tap inside the box would otherwise be passed up to it and close the panel.
		Image dim = Stretch("Dim", cover).gameObject.AddComponent<Image>();
		dim.color = new Color(0f, 0f, 0f, 0.6f);
		Click(dim, ClosePanel);

		Image box = Picture("Box", cover, "ui_round", PanelColor, Vector2.zero, size);
		box.raycastTarget = true;
		Label("Title", box.transform, title, 46, Color.white, new Vector2(0f, size.y / 2f - 48f), new Vector2(size.x - 200f, 60f), TextAnchor.MiddleCenter);
		Click(Picture("Close", box.transform, "ui_close", Color.white, new Vector2(size.x / 2f - 48f, size.y / 2f - 48f), new Vector2(56f, 56f)), ClosePanel);
		return box.rectTransform;
	}

	private void ClosePanel()
	{
		if (panel != null)
		{
			Destroy(panel);
			panel = null;
			fpsText = null;
		}
	}

	private static RectTransform Stretch(string name, Transform parent)
	{
		RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
		rect.SetParent(parent, false);
		rect.anchorMin = Vector2.zero;
		rect.anchorMax = Vector2.one;
		rect.offsetMin = Vector2.zero;
		rect.offsetMax = Vector2.zero;
		return rect;
	}

	public static Image Picture(string name, Transform parent, string sprite, Color color, Vector2 position, Vector2 size)
	{
		Image image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
		image.rectTransform.SetParent(parent, false);
		image.rectTransform.anchoredPosition = position;
		image.rectTransform.sizeDelta = size;
		image.sprite = Resources.Load<Sprite>(sprite);
		image.type = sprite == "ui_round" ? Image.Type.Sliced : Image.Type.Simple;
		image.color = color;
		image.raycastTarget = false;
		return image;
	}

	private Text Label(string name, Transform parent, string content, int size, Color color, Vector2 position, Vector2 area, TextAnchor anchor)
	{
		Text text = new GameObject(name, typeof(RectTransform)).AddComponent<Text>();
		text.rectTransform.SetParent(parent, false);
		text.rectTransform.anchoredPosition = position;
		text.rectTransform.sizeDelta = area;
		text.font = font;
		text.fontSize = size;
		text.color = color;
		text.alignment = anchor;
		text.horizontalOverflow = HorizontalWrapMode.Overflow;
		text.verticalOverflow = VerticalWrapMode.Overflow;
		text.raycastTarget = false;
		text.text = content;
		return text;
	}

	private static void Click(Image image, UnityAction action)
	{
		image.raycastTarget = true;
		Button button = image.gameObject.AddComponent<Button>();
		button.transition = Selectable.Transition.None;
		button.onClick.AddListener(action);
	}
}
