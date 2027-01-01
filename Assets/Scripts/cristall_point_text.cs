using UnityEngine;

public class cristall_point_text : MonoBehaviour
{
	public TextMesh text;

	private float y_;

	private void Start()
	{
		text = GetComponent<TextMesh>();
	}

	private void Update()
	{
		y_ += 0.01f * Time.deltaTime;
		base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + y_ * 30f * Time.deltaTime, base.transform.position.z);
	}
}
