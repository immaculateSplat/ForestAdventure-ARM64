using UnityEngine;
using UnityEngine.UI;

public class Check_For_Find : MonoBehaviour
{
	private float eventAlphaThreshold;

	private bool finded;

	private Image _image;

	private Color _color;

	private void Start()
	{
		_color.r = 1f;
		_color.g = 1f;
		_color.b = 1f;
		_color.a = 1f;
		_image = (Image)GetComponent("Image");
		finded = false;
	}

	private void Update()
	{
		if (Check_Levels.Finded_Items == 1 && base.gameObject.name == "Icon_cat1" && !finded)
		{
			finded = true;
		}
		if (Check_Levels.Finded_Items == 2 && base.gameObject.name == "Icon_cat2" && !finded)
		{
			finded = true;
		}
		if (Check_Levels.Finded_Items == 3 && base.gameObject.name == "Icon_cat3" && !finded)
		{
			finded = true;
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
