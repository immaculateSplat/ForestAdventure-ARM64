using UnityEngine;
using UnityEngine.UI;

public class Find_Item : MonoBehaviour
{
	public GameObject[] Sound_cats;

	private int rnd;

	private int LengthSegment;

	private bool finded;

	private Image _image;

	private Color _color;

	public float eventAlphaThreshold;

	public GameObject Sound_findedItem;

	private void Awake()
	{
		LengthSegment = Sound_cats.Length;
		_color.r = 1f;
		_color.g = 1f;
		_color.b = 1f;
		_color.a = 1f;
		_image = (Image)GetComponent("Image");
		_image.alphaHitTestMinimumThreshold = eventAlphaThreshold;
		finded = false;
	}

	public void Find()
	{
		if (!finded && !SceneFadeInOut.Fading)
		{
			finded = true;
			rnd = Random.Range(0, LengthSegment);
			Object.Instantiate(Sound_cats[rnd], base.transform.position, base.transform.rotation);
			Check_Levels.Finded_Items++;
		}
	}

	private void FixedUpdate()
	{
		if (finded)
		{
			_color.a -= 1f * Time.deltaTime;
			_image.color = _color;
			if (_image.color.a <= 0f)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
