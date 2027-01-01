using UnityEngine;

/// <summary>
/// A flag in the level at the best distance so far. It is only a picture and stands on the ground,
/// wherever that is in the part of the level that happens to be there.
/// </summary>
public class BestMarker : MonoBehaviour
{
	private const int ShortestDistance = 10;

	// Further right than the widest screen shows, and not further than the level already exists.
	private const float Ahead = 14f;

	// The bottom of the picture. Above a pit, the pole comes up from there.
	private const float Lowest = -5f;

	private const float Highest = 4.9f;

	private const float Step = 0.05f;

	// Where rocks leave no room for it, the flag stands a little behind the best distance.
	private const float LongestDetour = 4f;

	private const float LowestTop = -1.5f;

	private const float PoleHeight = 1.75f;

	private const float ShortestPole = 1.15f;

	private const float InTheGround = 0.25f;

	// Same drawing order as the sky and the player, so the depth decides: the sky is at 15, the player at 0.
	private const float Depth = 2f;

	private const float NumberDepth = 1f;

	private static readonly Color PoleColor = Color.black;

	// The colour of a new best score on the result screen.
	private static readonly Color FlagColor = new Color(0.91f, 0.29f, 0.24f);

	private int best;

	private Transform view;

	private Font font;

	public static void Create(Font font)
	{
		if (Camera.main == null || Load_Prefs.best_score < ShortestDistance)
		{
			return;
		}
		BestMarker marker = new GameObject("Best Marker").AddComponent<BestMarker>();
		marker.best = Load_Prefs.best_score;
		marker.view = Camera.main.transform;
		marker.font = font;
	}

	private void Update()
	{
		if (view.position.x + Ahead < best)
		{
			return;
		}
		enabled = false;
		float ground;
		float room;
		for (float detour = 0f; detour <= LongestDetour; detour += 0.25f)
		{
			if (FindGround(best + detour, out ground, out room) && room >= ShortestPole + 0.1f)
			{
				Build(best + detour, ground, Mathf.Min(Mathf.Max(PoleHeight, LowestTop - ground), room - 0.1f));
				return;
			}
		}
	}

	/// <summary>The bottom of the largest space between rocks, and how high that space is.</summary>
	private static bool FindGround(float x, out float ground, out float room)
	{
		ground = 0f;
		room = 0f;
		float start = 0f;
		bool inside = true;
		bool open = false;
		for (float y = Lowest; y <= Highest; y += Step)
		{
			bool rock = IsRock(new Vector2(x, y));
			if (!rock && inside)
			{
				start = y;
				open = true;
			}
			if (open && y - start > room)
			{
				ground = start;
				room = y - start;
			}
			open &= !rock;
			inside = rock;
		}
		return room > 0f;
	}

	// Stones, logs and thorns move, so nothing can stand on them.
	private static bool IsRock(Vector2 point)
	{
		foreach (Collider2D found in Physics2D.OverlapPointAll(point))
		{
			if (!found.isTrigger && found.attachedRigidbody == null)
			{
				return true;
			}
		}
		return false;
	}

	private void Build(float x, float ground, float height)
	{
		transform.position = new Vector3(x, ground, Depth);
		SpriteRenderer pole = Picture("Pole", "ui_square", PoleColor);
		pole.transform.localPosition = new Vector3(0f, (height - InTheGround) / 2f, 0f);
		pole.transform.localScale = new Vector3(0.07f / pole.sprite.bounds.size.x, (height + InTheGround) / pole.sprite.bounds.size.y, 1f);

		SpriteRenderer flag = Picture("Flag", "ui_flag", FlagColor);
		Vector3 size = flag.sprite.bounds.size;
		flag.transform.localPosition = new Vector3(size.x / 2f, height - size.y / 2f, 0f);

		TextMesh number = new GameObject("Number").AddComponent<TextMesh>();
		number.transform.SetParent(transform, false);
		number.transform.localPosition = new Vector3(size.x * 0.44f, height - size.y / 2f, NumberDepth - Depth);
		number.font = font;
		number.fontSize = 60;
		number.characterSize = 0.055f;
		number.anchor = TextAnchor.MiddleCenter;
		number.alignment = TextAlignment.Center;
		number.color = Color.white;
		number.text = best.ToString();
		number.GetComponent<MeshRenderer>().sharedMaterial = font.material;
	}

	private SpriteRenderer Picture(string name, string sprite, Color color)
	{
		SpriteRenderer picture = new GameObject(name).AddComponent<SpriteRenderer>();
		picture.transform.SetParent(transform, false);
		picture.sprite = Resources.Load<Sprite>(sprite);
		picture.color = color;
		return picture;
	}
}
