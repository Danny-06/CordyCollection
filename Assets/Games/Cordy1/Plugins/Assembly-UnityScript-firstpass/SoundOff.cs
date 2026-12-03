using System;
using UnityEngine;

[Serializable]
public class SoundOff : MonoBehaviour
{
	public virtual void Start()
	{
		AudioListener.volume = 0f;
	}

	public virtual void Main()
	{
	}
}
