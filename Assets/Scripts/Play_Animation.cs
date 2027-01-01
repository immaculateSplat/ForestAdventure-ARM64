using UnityEngine;

public class Play_Animation : MonoBehaviour
{
	private Animation _anim;

	private bool anim_status;

	private void Awake()
	{
		_anim = (Animation)GetComponent("Animation");
		anim_status = false;
	}

	public void Play_Anim()
	{
		if (!anim_status)
		{
			_anim.Play();
			anim_status = true;
		}
	}

	private void Update()
	{
	}
}
