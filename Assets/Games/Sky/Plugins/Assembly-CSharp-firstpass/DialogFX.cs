using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DialogFX : MonoBehaviour
{
	private const string kIdle = "balloonIdle1";

	private const string kPopUp = "balloonPopUp1";

	public bool activeByDefault = true;

	public Texture2D image;

	public float scaleFactor = 1f;

	private Animation mAnim;

	private Transform mRoot;

	private Camera mCamera;

	private Transform mCameraRoot;

	private AudioSource mSource;

	public void Remove(Dispatcher d)
	{
		StopAllCoroutines();
		Object.Destroy(base.gameObject);
	}

	public void Disable(Dispatcher d)
	{
		if ((bool)this)
		{
			StopAllCoroutines();
			base.gameObject.SetActiveRecursively(false);
		}
	}

	public void Enable(Dispatcher d)
	{
		if ((bool)this)
		{
			mSource.Play();
			base.gameObject.SetActiveRecursively(true);
			StopAllCoroutines();
			StartCoroutine(PlayAnimation());
		}
	}

	private IEnumerator PlayAnimation()
	{
		AnimationState popUp = mAnim["balloonPopUp1"];
		AnimationState idle = mAnim["balloonIdle1"];
		if (popUp != null)
		{
			popUp.time = 0f;
			popUp.speed = 0f;
			popUp.enabled = true;
			popUp.weight = 1f;
			while (popUp.time < popUp.length)
			{
				popUp.time += RealTime.DeltaTime;
				yield return null;
			}
			popUp.enabled = false;
			popUp.weight = 0f;
		}
		if (idle != null)
		{
			idle.time = 1f;
			idle.speed = 0f;
			idle.enabled = true;
			idle.weight = 1f;
			while (true)
			{
				idle.time += RealTime.DeltaTime;
				yield return null;
			}
		}
	}

	private void Awake()
	{
		mSource = GetComponent<AudioSource>();
		mSource.loop = false;
		MeshRenderer componentInChildren = GetComponentInChildren<MeshRenderer>();
		componentInChildren.material.mainTexture = image;
		componentInChildren.castShadows = false;
		componentInChildren.receiveShadows = false;
		mRoot = base.transform;
		mAnim = GetComponentInChildren<Animation>();
		StartCoroutine(PlayAnimation());
		mCamera = Camera.main;
		mCameraRoot = mCamera.transform;
		if (!activeByDefault)
		{
			base.gameObject.SetActiveRecursively(false);
		}
	}

	private void LateUpdate()
	{
		if (mCamera == null)
		{
			mCamera = Camera.main;
		}
		Vector3 vector = PortScreen.WorldToScreenPoint(mCamera, mRoot.position);
		float num = scaleFactor * vector.z * 0.1f;
		mRoot.localScale = new Vector3(num, num, num);
		mRoot.rotation = Quaternion.LookRotation(-mCameraRoot.forward);
	}
}
