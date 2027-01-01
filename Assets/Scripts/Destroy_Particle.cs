using System.Collections;
using UnityEngine;

public class Destroy_Particle : MonoBehaviour
{
	private void OnEnable()
	{
		StartCoroutine(CheckIfAlive());
	}

	private IEnumerator CheckIfAlive()
	{
		do
		{
			yield return new WaitForSeconds(0.5f);
		}
		while (GetComponent<ParticleSystem>().IsAlive(withChildren: true));
		Object.Destroy(base.gameObject);
	}
}
