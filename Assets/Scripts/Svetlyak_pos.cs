using UnityEngine;

public class Svetlyak_pos : MonoBehaviour
{
	public GameObject cam;

	public GameObject[] Svetlyak;

	public int num;

	private void Start()
	{
		cam = GameObject.FindGameObjectWithTag("MainCamera");
	}

	private void Update()
	{
		if (cam.transform.position.x > 0f)
		{
			num = 0;
		}
		if (cam.transform.position.x > 100f)
		{
			num = 1;
		}
		if (cam.transform.position.x > 200f)
		{
			num = 2;
		}
		if (cam.transform.position.x > 300f)
		{
			num = 3;
		}
		if (cam.transform.position.x > 400f)
		{
			num = 4;
		}
		Object.Instantiate(Svetlyak[num], base.transform.position, base.transform.rotation).GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Interpolate;
		Object.Destroy(base.gameObject);
	}
}
