using UnityEngine;
using UnityEngine.UI;

public class Check_alpha : MonoBehaviour
{
	public float eventAlphaThreshold;

	private Image _image;

	private void Awake()
	{
		_image = (Image)GetComponent("Image");
	}

	public void Check_Alpha()
	{
		_image.alphaHitTestMinimumThreshold = eventAlphaThreshold;
	}

	private void Update()
	{
	}
}
