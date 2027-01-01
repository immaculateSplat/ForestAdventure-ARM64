using UnityEngine;

public class Left_to_reload : MonoBehaviour
{
	public int Count_Click;

	public GameObject Sound_NO_findedItem;

	public GameObject check_Sound_NO_Fin_Level;

	public static int Cur_Count_Click;

	public static bool refresh;

	private TextMesh TextMesh_;

	private bool chek_NO_fin;

	private void Awake()
	{
		Cur_Count_Click = Count_Click;
		refresh = false;
		chek_NO_fin = false;
		TextMesh_ = (TextMesh)GetComponent("TextMesh");
		TextMesh_.text = string.Empty + Cur_Count_Click;
	}

	private void Update()
	{
		if (refresh)
		{
			TextMesh_.text = string.Empty + Cur_Count_Click;
			refresh = false;
		}
		if (Cur_Count_Click <= 0 && Check_Levels.Finded_Items < 5 && !chek_NO_fin)
		{
			Music.music = false;
			Object.Instantiate(Sound_NO_findedItem, base.transform.position, base.transform.rotation);
			chek_NO_fin = true;
		}
		if (chek_NO_fin && !SceneFadeInOut.Fading)
		{
			check_Sound_NO_Fin_Level = GameObject.Find("NO_findedItem(Clone)");
			if (check_Sound_NO_Fin_Level == null)
			{
				GameObject.Find("SceneFadeInOut").GetComponent<SceneFadeInOut>().EndScene(Check_Levels.CurLevel + 1);
			}
		}
	}
}
