using UnityEngine;

public class Destroy_Primitive : MonoBehaviour
{
	public GameObject FX_Fin;

	public GameObject Sound_Box_fin;

	private int rnd;

	public bool destroy;

	private void Awake()
	{
		rnd = Random.Range(-100, 100);
		GetComponent<Rigidbody2D>().AddTorque(rnd);
		destroy = false;
	}

	private void Update()
	{
		if (destroy)
		{
			Object.Instantiate(FX_Fin, base.transform.position, base.transform.rotation);
			Object.Instantiate(Sound_Box_fin, base.transform.position, base.transform.rotation);
			Object.Destroy(base.gameObject);
		}
	}
}
