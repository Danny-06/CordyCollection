using System.Collections;
using UnityEngine;

public class StaggeredUpdater : MonoBehaviour
{
	public class Node
	{
		public IEnumerator function;

		public Node prev;

		public Node next;
	}

	public string updaterName;

	public bool updateWhilePaused = true;

	public int maxUpdatesPerFrame = 3;

	private Node mCurNode;

	private int mNumNodes;

	public static StaggeredUpdater Inst(string updaterName)
	{
		return UpdateMgr.Inst.GetStaggeredUpdater(updaterName);
	}

	public Node StartUpdating(IEnumerator function)
	{
		Node node = new Node();
		node.function = function;
		Node node2 = node;
		return StartUpdating(node2);
	}

	public void StopUpdating(IEnumerator function)
	{
		Node node = mCurNode;
		while (mCurNode != null)
		{
			Node next = node.next;
			if (node.function == function)
			{
				StopUpdating(node);
			}
			node = next;
			if (node == mCurNode)
			{
				break;
			}
		}
	}

	public Node StartUpdating(Node node)
	{
		if (node == null || node.next != null || node.function == null)
		{
			return null;
		}
		if (mCurNode == null)
		{
			mCurNode = node;
			mCurNode.prev = node;
		}
		node.next = mCurNode;
		node.prev = mCurNode.prev;
		mCurNode.prev.next = node;
		mCurNode.prev = node;
		mNumNodes++;
		return node;
	}

	public void StopUpdating(Node node)
	{
		if (node == null || node.next == null)
		{
			return;
		}
		if (node == mCurNode)
		{
			mCurNode = node.next;
			if (node == mCurNode)
			{
				mCurNode = null;
			}
		}
		node.prev.next = node.next;
		node.next.prev = node.prev;
		node.prev = null;
		node.next = null;
		mNumNodes--;
	}

	private void Start()
	{
		UpdateMgr.Inst.RegisterStaggeredUpdater(this);
	}

	public void PerformUpdates()
	{
		for (int num = MathUtil.Min(maxUpdatesPerFrame, mNumNodes); num != 0; num--)
		{
			mCurNode.function.MoveNext();
			mCurNode = mCurNode.next;
		}
	}
}
