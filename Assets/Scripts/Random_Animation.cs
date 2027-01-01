using UnityEngine;

public class Random_Animation : MonoBehaviour
{
	public Animation anim;

	public AnimationClip anim_clip;

	private void Start()
	{
		anim = GetComponent<Animation>();
		anim_clip = anim.clip;
		float normalizedTime = Random.Range(0f, 1f);
		anim[anim.clip.name].normalizedTime = normalizedTime;
	}

	private void Update()
	{
	}
}
