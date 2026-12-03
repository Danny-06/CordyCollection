using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class Maze02 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024BossFlourishFX_002417 : GenericGenerator<Coroutine>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<Coroutine>, IEnumerator
		{
			internal SharedSoundFX _0024sharedSoundFX_002418;

			internal CordySFX _0024cordySFX_002419;

			internal AnimationPlayer _0024crabotRig_002420;

			internal SimpleCrabotInput _0024crabotInput_002421;

			internal Rigidbody _0024crabotBody_002422;

			internal Outlet _0024redBall_002423;

			internal Renderer _0024ballRenderer_002424;

			internal Collider _0024collider_002425;

			internal CordyCamera _0024cam_002426;

			internal Maze02 _0024self__002427;

			public _0024(Maze02 self_)
			{
				_0024self__002427 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024sharedSoundFX_002418 = _0024self__002427.cameraSettings.target.GetComponentInChildren<SharedSoundFX>();
					_0024cordySFX_002419 = Cordy.Inst.GetComponentInChildren<CordySFX>();
					_0024crabotRig_002420 = _0024self__002427.crabot.GetComponentInChildren<AnimationPlayer>();
					_0024crabotInput_002421 = _0024self__002427.crabot.GetComponentInChildren<SimpleCrabotInput>();
					_0024crabotBody_002422 = _0024self__002427.crabot.GetComponent<Rigidbody>();
					_0024redBall_002423 = GameObject.Find("BallDynamicRed(Clone)").GetComponent<Outlet>();
					if ((bool)_0024crabotInput_002421)
					{
						_0024crabotInput_002421.enabled = false;
					}
					if ((bool)_0024crabotBody_002422)
					{
						_0024crabotBody_002422.isKinematic = true;
					}
					result = (Yield(2, RealTime.Inst.WaitForSeconds(0.3f)) ? 1 : 0);
					break;
				case 2:
					PauseManager.Inst.Pause();
					_0024redBall_002423.enabled = false;
					_0024ballRenderer_002424 = _0024redBall_002423.GetComponentInChildren<Renderer>();
					_0024collider_002425 = _0024redBall_002423.GetComponentInChildren<Collider>();
					if ((bool)_0024self__002427.socket || (bool)_0024self__002427.sparks)
					{
						if ((bool)_0024ballRenderer_002424)
						{
							_0024ballRenderer_002424.transform.parent = ((!_0024self__002427.socket) ? _0024self__002427.sparks.transform.parent : _0024self__002427.socket);
							_0024ballRenderer_002424.transform.localPosition = Vector3.zero;
						}
						if ((bool)_0024collider_002425)
						{
							_0024collider_002425.transform.parent = ((!_0024self__002427.socket) ? _0024self__002427.sparks.transform.parent : _0024self__002427.socket);
							_0024collider_002425.transform.localPosition = Vector3.zero;
						}
					}
					_0024cam_002426 = Cordy.Inst.GetComponent<CordyCamera>();
					_0024cam_002426.PushAttribs(null);
					_0024cam_002426.SetAttrib(_0024self__002427.cameraSettings);
					result = (Yield(3, RealTime.Inst.WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 3:
					if ((bool)_0024self__002427.sparks)
					{
						_0024self__002427.sparks.Zap(null);
					}
					if ((bool)_0024crabotRig_002420)
					{
						_0024crabotRig_002420.BlendTo("flourish");
					}
					_0024cordySFX_002419.charge.Play();
					result = (Yield(4, RealTime.Inst.WaitForSeconds(1.6f)) ? 1 : 0);
					break;
				case 4:
					_0024self__002427.secondarySparks.Zap(null);
					result = (Yield(5, RealTime.Inst.WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 5:
					_0024sharedSoundFX_002418.Play(0.5f);
					result = (Yield(6, RealTime.Inst.WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 6:
					_0024cam_002426.PopAttribs(null);
					if ((bool)_0024crabotRig_002420)
					{
						_0024crabotRig_002420.Pause();
					}
					_0024self__002427.steps.transform.parent = _0024self__002427.crabot.transform;
					_0024self__002427.steps.transform.localPosition = Vector3.zero;
					_0024self__002427.steps.active = true;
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

		internal Maze02 _0024self__002428;

		public _0024BossFlourishFX_002417(Maze02 self_)
		{
			_0024self__002428 = self_;
		}

		public override IEnumerator<Coroutine> GetEnumerator()
		{
			return new _0024(_0024self__002428);
		}
	}

	public CordyCamera.Attribs cameraSettings;

	public ZapFX sparks;

	public ZapFX secondarySparks;

	public GameObject crabot;

	public GameObject steps;

	public Transform socket;

	private bool didFlourish;

	public virtual void DoBossFlourish(Dispatcher sender)
	{
		if (!didFlourish)
		{
			didFlourish = true;
			StartCoroutine(BossFlourishFX());
		}
	}

	public virtual IEnumerator BossFlourishFX()
	{
		return new _0024BossFlourishFX_002417(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
