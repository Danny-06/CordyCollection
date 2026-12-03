using System.Collections.Generic;
using UnityEngine;

public class PostRenderMgr : MonoBehaviour
{
	public static PostRenderMgr Inst;

	private SortedList<int, Delegates.Action> mList;

	public void Add(int priority, Delegates.Action onPostRender)
	{
		mList.Add(priority, onPostRender);
	}

	private void OnPostRender()
	{
		foreach (KeyValuePair<int, Delegates.Action> m in mList)
		{
			Delegates.Action value = m.Value;
			value();
		}
	}

	private void Awake()
	{
		mList = new SortedList<int, Delegates.Action>();
		Inst = this;
	}
}
