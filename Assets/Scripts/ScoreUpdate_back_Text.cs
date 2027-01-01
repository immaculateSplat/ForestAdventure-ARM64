using UnityEngine;

public class ScoreUpdate_back_Text : MonoBehaviour
{
	public GameObject text;

	private TextMesh TextMesh_text;

	private TextMesh TextMesh_;

	private void Awake()
	{
		TextMesh_text = (TextMesh)text.GetComponent("TextMesh");
		TextMesh_ = (TextMesh)GetComponent("TextMesh");
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (TextMesh_.text != TextMesh_text.text)
		{
			TextMesh_.text = TextMesh_text.text;
		}
	}
}
