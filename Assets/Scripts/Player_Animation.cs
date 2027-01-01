using UnityEngine;

public class Player_Animation : MonoBehaviour
{
	private Animator anim;

	private void Start()
	{
		anim = GetComponent<Animator>();
	}

	private void Update()
	{
		if (Move_Player.status_jump)
		{
			anim.ResetTrigger("Jump");
		}
		if (!Move_Player.status_jump)
		{
			anim.SetTrigger("Jump");
		}
	}
}
