using UnityEngine;

public class hinge_joint : MonoBehaviour
{
	private HingeJoint2D h_j;

	private void Start()
	{
		h_j = GetComponent<HingeJoint2D>();
		h_j.connectedAnchor = new Vector2(base.transform.position.x, base.transform.position.y);
	}

	private void Update()
	{
	}
}
