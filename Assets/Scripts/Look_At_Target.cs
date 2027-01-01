using UnityEngine;

public class Look_At_Target : MonoBehaviour
{
	public GameObject Target;

	public string Name_Tag;

	public float speed;

	private void Start()
	{
		if (Target == null)
		{
			Target = GameObject.FindGameObjectWithTag(Name_Tag);
		}
	}

	private void Update()
	{
		if (Target == null)
		{
			Target = GameObject.FindGameObjectWithTag(Name_Tag);
		}
		Vector3 vector = Target.transform.position - base.transform.position;
		float angle = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		Quaternion to = Quaternion.AngleAxis(angle, Vector3.forward);
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, to, speed * Time.deltaTime);
	}
}
