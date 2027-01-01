using UnityEngine;

public class Particle_Target : MonoBehaviour
{
	public GameObject target;

	private void Start()
	{
		target = GameObject.FindGameObjectWithTag("Player");
	}

	private void Update()
	{
		if (target == null)
		{
			target = GameObject.FindGameObjectWithTag("Player");
		}
		base.transform.position = target.transform.position;
	}
}
