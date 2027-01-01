using UnityEngine;

public class Auto_Destroy_Zones : MonoBehaviour
{
	public GameObject MainCamera;

	// Nothing further left of the camera than this can be seen, however large it is.
	private const float OutOfView = 17f;

	private const float HalfLength = 12f;

	private const float FallenDown = -15f;

	private Rigidbody2D[] bodies;

	private void Start()
	{
		MainCamera = GameObject.Find("Main Camera");
		bodies = GetComponentsInChildren<Rigidbody2D>(true);
	}

	private void Update()
	{
		float edge = MainCamera.transform.position.x - OutOfView;
		if (edge > base.transform.position.x + HalfLength && !IsAnythingLeft(edge))
		{
			Object.Destroy(base.gameObject);
		}
	}

	/// <summary>Stones and logs can be pushed out of their zone. They stay until they are out of view themselves.</summary>
	private bool IsAnythingLeft(float edge)
	{
		foreach (Rigidbody2D body in bodies)
		{
			if (body != null && body.transform.position.x > edge && body.transform.position.y > FallenDown)
			{
				return true;
			}
		}
		return false;
	}
}
