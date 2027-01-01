using UnityEngine;

public class Time_Destroy : MonoBehaviour
{
	public float time;

	private void Update()
	{
		time -= Time.deltaTime;
		if (time < 0f)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
