using System.Collections;
using UnityEngine;

public class ResumeSequence : MonoBehaviour
{
	public GameObject cameraRegion;

	public static ResumeSequence Inst;

	public bool active;

	private bool waitingForCustomIntro;

	private void Awake()
	{
		Inst = this;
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
		ResumeData.Inst.ApplyToCordy();
		if (active && ResumeData.Inst.resume)
		{
			MetagameHelper.Inst.onCustomIntro += OnCustomIntro;
			waitingForCustomIntro = true;
			StartCoroutine(DoHoldCordyAtResumeHeight());
		}
	}

	private IEnumerator DoHoldCordyAtResumeHeight()
	{
		while (waitingForCustomIntro || !CordyInput.Inst.enabled)
		{
			ResumeData.Inst.ApplyToCordy();
			yield return null;
		}
		if (!Cordy.Inst.IsGrounded)
		{
			Cordy.Inst.Body.velocity = new Vector3(0f, 16f, 0f);
		}
	}

	private void OnCustomIntro(Dispatcher sender)
	{
		waitingForCustomIntro = false;
		MetagameHelper.Inst.CompleteCustomIntro(null);
		Jukebox.Inst.PlayMusic("BGM_CS_GreenArena", 1f);
	}

	private void OnApplicationQuit()
	{
		if (ResumeData.Inst != null)
		{
			ResumeData.Inst.resume = false;
			ResumeData.Inst.Save();
			GamePrefs.SaveForce();
		}
	}
}
