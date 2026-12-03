using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class Maze : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024MountainMoverFX_002412 : GenericGenerator<Coroutine>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<Coroutine>, IEnumerator
		{
			internal CordyCamera _0024cam_002413;

			internal bool _0024shouldDoCameraStuff_002414;

			internal Maze _0024self__002415;

			public _0024(Maze self_)
			{
				_0024self__002415 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					PauseManager.Inst.Pause();
					if (Jukebox.Inst == null || Jukebox.Inst.IsMusicEnabled)
					{
						_0024self__002415.moutainMoverPowerUpSound.Play();
					}
					_0024self__002415.mountainMoverZapFX.Zap(null);
					_0024self__002415.mountainMoverLegZapFX.Zap(null);
					result = (Yield(2, RealTime.Inst.WaitForSeconds(0.25f)) ? 1 : 0);
					break;
				case 2:
					result = (Yield(3, _0024self__002415.StartCoroutine(FX.FlashScreen(_0024self__002415.mountainMoverScreen.sharedMaterial, _0024self__002415.wakeScreen))) ? 1 : 0);
					break;
				case 3:
					_0024cam_002413 = Cordy.Inst.GetComponent<CordyCamera>();
					_0024shouldDoCameraStuff_002414 = SettingsMgr.Inst.Mode != SettingsMgr.LiteRenderMode;
					if (_0024shouldDoCameraStuff_002414)
					{
						_0024cam_002413.PushAttribs(null);
						_0024cam_002413.SetAttrib(_0024self__002415.cameraAttribs);
					}
					result = (Yield(4, RealTime.Inst.WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 4:
					_0024self__002415.mountainMoverPlayer.BlendTo("bodyUp");
					_0024self__002415.StartCoroutine(FX.PowerUpChasis(_0024self__002415.mountainMoverChasis.sharedMaterial));
					result = (Yield(5, RealTime.Inst.WaitForSeconds(1.21f)) ? 1 : 0);
					break;
				case 5:
					_0024self__002415.mountainMoverZapFX.Zap(null);
					_0024self__002415.mountainMoverLegZapFX.Zap(null);
					result = (Yield(6, RealTime.Inst.WaitForSeconds(0.4f)) ? 1 : 0);
					break;
				case 6:
					_0024self__002415.mountainMoverZapFX.Zap(null);
					_0024self__002415.mountainMoverLegZapFX.Zap(null);
					result = (Yield(7, RealTime.Inst.WaitForSeconds(0.99f)) ? 1 : 0);
					break;
				case 7:
					_0024self__002415.mountainMoverZapFX.Zap(null);
					result = (Yield(8, RealTime.Inst.WaitForSeconds(2.5f)) ? 1 : 0);
					break;
				case 8:
					_0024self__002415.outDoor.Open(null);
					if (_0024shouldDoCameraStuff_002414)
					{
						_0024cam_002413.PopAttribs(null);
					}
					result = (Yield(9, RealTime.Inst.WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 9:
					PauseManager.Inst.Unpause();
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal Maze _0024self__002416;

		public _0024MountainMoverFX_002412(Maze self_)
		{
			_0024self__002416 = self_;
		}

		public override IEnumerator<Coroutine> GetEnumerator()
		{
			return new _0024(_0024self__002416);
		}
	}

	public ZapFX mountainMoverZapFX;

	public ZapFX mountainMoverLegZapFX;

	public Renderer mountainMoverChasis;

	public Renderer mountainMoverScreen;

	public AnimationPlayer mountainMoverPlayer;

	public Transform mountainMoverLookAt;

	public Texture2D sleepScreen;

	public Texture2D wakeScreen;

	public Material chasisMat;

	public Door outDoor;

	public AudioSource moutainMoverPowerUpSound;

	public CordyCamera.Attribs cameraAttribs;

	public virtual void Start()
	{
		Transform root = mountainMoverChasis.transform.root;
		Renderer[] componentsInChildren = root.GetComponentsInChildren<Renderer>();
		Material sharedMaterial = new Material(chasisMat);
		int i = 0;
		Renderer[] array = componentsInChildren;
		for (int length = array.Length; i < length; i++)
		{
			if (array[i] == mountainMoverScreen)
			{
				Material material = new Material(array[i].sharedMaterial);
				material.mainTexture = sleepScreen;
				array[i].sharedMaterial = material;
			}
			else
			{
				array[i].sharedMaterial = sharedMaterial;
			}
		}
	}

	public virtual void DoMountainMoverFX(Dispatcher sender)
	{
		StartCoroutine(MountainMoverFX());
	}

	public virtual IEnumerator MountainMoverFX()
	{
		return new _0024MountainMoverFX_002412(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
