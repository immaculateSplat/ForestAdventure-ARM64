using UnityEngine;

public class NO_Find_Item : MonoBehaviour
{
	private float xVelocity;

	private float yVelocity;

	private float scaleVelocity;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		float num = 10f;
		float num2 = 10f;
		if (Zoom_Manager.zoom)
		{
			if (base.transform.localScale.x < 2f)
			{
				float num3 = Mathf.SmoothDamp(base.transform.localScale.x, 2f, ref scaleVelocity, Time.deltaTime * num);
				base.transform.localScale = new Vector3(num3, num3, num3);
			}
			else if (base.transform.localScale.x >= 2f)
			{
				base.transform.localScale = new Vector3(2f, 2f, 2f);
			}
		}
		if (!Zoom_Manager.zoom)
		{
			if (base.transform.localScale.x > 1f)
			{
				float x = Mathf.SmoothDamp(base.transform.position.x, 0f, ref xVelocity, Time.deltaTime * num2);
				float y = Mathf.SmoothDamp(base.transform.position.y, 0f, ref yVelocity, Time.deltaTime * num2);
				base.transform.position = new Vector3(x, y, 0f);
				float num4 = Mathf.SmoothDamp(base.transform.localScale.x, 1f, ref scaleVelocity, Time.deltaTime * num);
				base.transform.localScale = new Vector3(num4, num4, num4);
			}
			else if (base.transform.localScale.x <= 1f)
			{
				base.transform.localScale = new Vector3(1f, 1f, 1f);
				base.transform.position = new Vector3(0f, 0f, 0f);
			}
		}
	}
}
