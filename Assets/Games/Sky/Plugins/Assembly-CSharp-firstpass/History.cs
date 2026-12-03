using System;
using System.Collections;
using UnityEngine;

public class History : MonoBehaviour
{
	[Serializable]
	public class Entry
	{
		public float value;

		public string name;

		public string score;

		public bool isRendered;
	}

	[Serializable]
	public class Node
	{
		public Anim anim;

		public Transform root;

		public TextField text;

		public bool isUsed;

		public Entry entry;
	}

	public static History Inst;

	public Anim prefab;

	public int maxDisplayCount = 2;

	public Node[] mNodes;

	public int mUsedCount;

	public Entry[] mEntries;

	public int mEntryPos;

	public int mEntriesCount;

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	private void Start()
	{
		mNodes = new Node[maxDisplayCount];
		for (int i = 0; i < maxDisplayCount; i++)
		{
			Anim anim = SceneHelper.Duplicate(prefab);
			AnimLayer componentInChildren = anim.GetComponentInChildren<AnimLayer>();
			Transform parent = componentInChildren.transform.parent;
			GameObject gameObject = new GameObject("position");
			Transform transform = gameObject.transform;
			transform.parent = parent;
			transform.localPosition = Vector3.zero;
			transform.localScale = Vector3.one;
			transform.localRotation = Quaternion.identity;
			componentInChildren.transform.parent = transform;
			mNodes[i] = new Node();
			mNodes[i].entry = null;
			mNodes[i].isUsed = false;
			mNodes[i].anim = anim;
			mNodes[i].text = anim.GetComponentInChildren<TextField>();
			mNodes[i].root = transform;
			mNodes[i].anim.EnableRendering(false);
		}
		mUsedCount = 0;
		mEntriesCount = 0;
		mEntryPos = 0;
		Reset(-1f);
	}

	public void Reset(float lastHeight)
	{
		UpdateMgr.Inst.StartSequence(base.gameObject, _Reset(lastHeight), SequenceType.RealTime);
	}

	private IEnumerator _Reset(float lastHeight)
	{
		bool noGC = false;
		if (GameCenter.GetScores("com.silvertree.cordysky.height", 50))
		{
			string json = string.Empty;
			while (json == string.Empty)
			{
				yield return null;
				json = GameCenter.GetScoreResult();
			}
			Hashtable root = JSON.JsonDecode(json) as Hashtable;
			string error = root["error"] as string;
			if (error == string.Empty)
			{
				ArrayList data = root["data"] as ArrayList;
				int count = (mEntriesCount = data.Count);
				mEntries = new Entry[count];
				for (int i = count - 1; i >= 0; i--)
				{
					Hashtable next = data[i] as Hashtable;
					int j = count - 1 - i;
					mEntries[j] = new Entry();
					mEntries[j].value = (float)(double)next["value"] * 0.01f;
					mEntries[j].name = next["name"] as string;
					mEntries[j].score = next["score"] as string;
					mEntries[j].isRendered = false;
				}
			}
			else
			{
				noGC = true;
			}
		}
		else
		{
			noGC = true;
		}
		if (noGC)
		{
			float record = CordyStatus.Inst.maxMaxHeight;
			if (record >= 10f)
			{
				mEntriesCount = 1;
				mEntries = new Entry[mEntriesCount];
				mEntries[0] = new Entry();
				mEntries[0].value = record;
				mEntries[0].name = "PERSONAL BEST";
				mEntries[0].score = string.Format("{0:0.00}", record) + "M";
				mEntries[0].isRendered = false;
			}
		}
		yield return null;
	}

	private void Update()
	{
		if (mEntriesCount == 0)
		{
			return;
		}
		float num = -6f;
		float num2 = 6f;
		float y = Cordy.Inst.Root.localPosition.y;
		Entry entry = null;
		if (mUsedCount < maxDisplayCount)
		{
			if (mEntryPos == mEntriesCount)
			{
				mEntryPos--;
			}
			while (mEntryPos > 0 && mEntryPos < mEntriesCount && mEntries[mEntryPos].value > y + num)
			{
				mEntryPos--;
			}
			while (mEntryPos < mEntriesCount && mEntries[mEntryPos].value < y + num2)
			{
				if (!mEntries[mEntryPos].isRendered && mEntries[mEntryPos].value > y + num)
				{
					entry = mEntries[mEntryPos];
					break;
				}
				mEntryPos++;
			}
		}
		for (int i = 0; i < maxDisplayCount; i++)
		{
			if (mNodes[i].isUsed)
			{
				if (mNodes[i].entry.value < y + num || mNodes[i].entry.value > y + num2)
				{
					mNodes[i].entry.isRendered = false;
					mNodes[i].isUsed = false;
					mNodes[i].entry = null;
					mNodes[i].anim.EnableRendering(false);
					mUsedCount--;
				}
				else
				{
					float screenY = GetScreenY(mNodes[i].entry.value);
					mNodes[i].root.localPosition = new Vector3(620f, screenY, 0f);
					mNodes[i].anim.Batch.MarkDirty();
				}
			}
			else if (entry != null)
			{
				mNodes[i].isUsed = true;
				mNodes[i].entry = entry;
				mNodes[i].anim.EnableRendering(true);
				mNodes[i].text.DrawLocalizedText(entry.name);
				entry.isRendered = true;
				entry = null;
				float screenY2 = GetScreenY(mNodes[i].entry.value);
				mNodes[i].root.localPosition = new Vector3(620f, screenY2, 0f);
				mNodes[i].anim.Batch.MarkDirty();
				mUsedCount++;
			}
		}
	}

	private float GetScreenY(float y)
	{
		Vector3 position = new Vector3(0f, y - 1f, Cordy.Inst.Root.localPosition.z);
		return (1f - Camera.main.WorldToViewportPoint(position).y) * -960f + 60f;
	}
}
