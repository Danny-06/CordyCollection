using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class Maze03 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024DoTest_002429 : GenericGenerator<Coroutine>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<Coroutine>, IEnumerator
		{
			internal Maze03 _0024self__002430;

			public _0024(Maze03 self_)
			{
				_0024self__002430 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, _0024self__002430.StartCoroutine(_0024self__002430.FlipScreenIGCS())) ? 1 : 0);
					break;
				case 2:
					result = (Yield(3, RealTime.Inst.WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 3:
					result = (Yield(4, _0024self__002430.StartCoroutine(_0024self__002430.BossIGCS())) ? 1 : 0);
					break;
				case 4:
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal Maze03 _0024self__002431;

		public _0024DoTest_002429(Maze03 self_)
		{
			_0024self__002431 = self_;
		}

		public override IEnumerator<Coroutine> GetEnumerator()
		{
			return new _0024(_0024self__002431);
		}
	}

	[Serializable]
	internal sealed class _0024FlipScreenIGCS_002432 : GenericGenerator<Coroutine>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<Coroutine>, IEnumerator
		{
			internal CordyCamera _0024cam_002433;

			internal float _0024t_002434;

			internal float _0024u_002435;

			internal int _0024i_002436;

			internal Maze03 _0024self__002437;

			public _0024(Maze03 self_)
			{
				_0024self__002437 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					PauseManager.Inst.Pause();
					_0024cam_002433 = Cordy.Inst.GetComponent<CordyCamera>();
					_0024cam_002433.PushAttribs(null);
					_0024cam_002433.SetAttrib(_0024self__002437.cameraAttribs);
					Cordy.Inst.GetComponentInChildren<CordySFX>().charge.Play();
					_0024self__002437.StartCoroutine(FX.PowerUpChasis(_0024self__002437.screen.sharedMaterial));
					result = (Yield(2, RealTime.Inst.WaitForSeconds(_0024self__002437.spiralZap.duration)) ? 1 : 0);
					break;
				case 2:
					_0024t_002434 = 0f;
					goto IL_0156;
				case 3:
					_0024t_002434 += RealTime.DeltaTime;
					goto IL_0156;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0156:
					if (_0024t_002434 < 1f)
					{
						_0024u_002435 = _0024t_002434;
						for (_0024i_002436 = 0; _0024i_002436 < _0024self__002437.outletRenderers.Length; _0024i_002436++)
						{
							_0024self__002437.outletRenderers[_0024i_002436].sharedMaterial.color = Color.Lerp(_0024self__002437.dimColor, Color.white, _0024u_002435);
						}
						result = (YieldDefault(3) ? 1 : 0);
						break;
					}
					_0024cam_002433.PopAttribs(null);
					PauseManager.Inst.Unpause();
					_0024self__002437.outlet.enabled = true;
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal Maze03 _0024self__002438;

		public _0024FlipScreenIGCS_002432(Maze03 self_)
		{
			_0024self__002438 = self_;
		}

		public override IEnumerator<Coroutine> GetEnumerator()
		{
			return new _0024(_0024self__002438);
		}
	}

	[Serializable]
	internal sealed class _0024BossIGCS_002439 : GenericGenerator<Coroutine>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<Coroutine>, IEnumerator
		{
			internal CordyCamera _0024cam_002440;

			internal CordyCamera.Attribs _0024otherAttribs_002441;

			internal Door _0024outDoor_002442;

			internal Maze03 _0024self__002443;

			public _0024(Maze03 self_)
			{
				_0024self__002443 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					PauseManager.Inst.Pause();
					_0024cam_002440 = Cordy.Inst.GetComponent<CordyCamera>();
					_0024cam_002440.PushAttribs(null);
					_0024cam_002440.SetAttrib(_0024self__002443.flourishAttribs);
					_0024self__002443.StartCoroutine(FX.FlashScreen(_0024self__002443.screen.sharedMaterial));
					_0024self__002443.spiralZap.duration = _0024self__002443.spiralZap.duration * 0.7f;
					result = (Yield(2, RealTime.Inst.WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 2:
					_0024self__002443.spiralZap.GetComponent<Helix>().invertDirection = true;
					_0024self__002443.spiralZap.Zap(null);
					result = (Yield(3, RealTime.Inst.WaitForSeconds(0.75f * _0024self__002443.spiralZap.duration)) ? 1 : 0);
					break;
				case 3:
					_0024self__002443.secondarySparks.Zap(null);
					result = (Yield(4, RealTime.Inst.WaitForSeconds(1.1f)) ? 1 : 0);
					break;
				case 4:
					_0024self__002443.secondarySparks.Zap(null);
					result = (Yield(5, RealTime.Inst.WaitForSeconds(0.8f)) ? 1 : 0);
					break;
				case 5:
					_0024self__002443.secondarySparks.Zap(null);
					result = (Yield(6, RealTime.Inst.WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 6:
					_0024self__002443.thirdSparks.Zap(null);
					_0024otherAttribs_002441 = _0024self__002443.flourishAttribs.Clone();
					_0024otherAttribs_002441.target = _0024self__002443.doorJoint;
					_0024otherAttribs_002441.position.y = 6f;
					_0024otherAttribs_002441.position.z = _0024otherAttribs_002441.position.z + 2f;
					_0024otherAttribs_002441.lookAt.y = 3f;
					_0024otherAttribs_002441.rotationEasing = 0.05f;
					_0024self__002443.doorSparks.Zap(null);
					_0024cam_002440.SetAttrib(_0024otherAttribs_002441);
					result = (Yield(7, RealTime.Inst.WaitForSeconds(0.8f)) ? 1 : 0);
					break;
				case 7:
					_0024self__002443.StartCoroutine(_0024self__002443.DoRotor(_0024self__002443.rotor1, -20f));
					_0024self__002443.StartCoroutine(_0024self__002443.DoRotor(_0024self__002443.rotor2, 20f));
					result = (Yield(8, RealTime.Inst.WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 8:
					result = (Yield(9, _0024self__002443.StartCoroutine(_0024self__002443.DoDoorSpline())) ? 1 : 0);
					break;
				case 9:
					result = (Yield(10, RealTime.Inst.WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 10:
					_0024outDoor_002442 = _0024self__002443.doorJoint.GetComponentInChildren<Door>();
					_0024outDoor_002442.Open(null);
					result = (Yield(11, RealTime.Inst.WaitForSeconds(0.75f)) ? 1 : 0);
					break;
				case 11:
					_0024cam_002440.PopAttribs(null);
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

		internal Maze03 _0024self__002444;

		public _0024BossIGCS_002439(Maze03 self_)
		{
			_0024self__002444 = self_;
		}

		public override IEnumerator<Coroutine> GetEnumerator()
		{
			return new _0024(_0024self__002444);
		}
	}

	[Serializable]
	internal sealed class _0024DoRotor_002445 : GenericGenerator<object>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_002446;

			internal Transform _0024joint_002447;

			internal float _0024degrees_002448;

			public _0024(Transform joint, float degrees)
			{
				_0024joint_002447 = joint;
				_0024degrees_002448 = degrees;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_002446 = 0f;
					goto IL_0073;
				case 2:
					_0024t_002446 += RealTime.DeltaTime;
					goto IL_0073;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0073:
					if (_0024t_002446 < 1.5f)
					{
						_0024joint_002447.localRotation *= Quaternion.AngleAxis(_0024degrees_002448 * RealTime.DeltaTime, Vector3.forward);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal Transform _0024joint_002449;

		internal float _0024degrees_002450;

		public _0024DoRotor_002445(Transform joint, float degrees)
		{
			_0024joint_002449 = joint;
			_0024degrees_002450 = degrees;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024joint_002449, _0024degrees_002450);
		}
	}

	[Serializable]
	internal sealed class _0024DoDoorSpline_002451 : GenericGenerator<object>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal Vector3 _0024offset_002452;

			internal float _0024t_002453;

			internal float _0024u_002454;

			internal Maze03 _0024self__002455;

			public _0024(Maze03 self_)
			{
				_0024self__002455 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024offset_002452 = _0024self__002455.doorJoint.position - _0024self__002455.doorSpline.PositionAt(0f);
					_0024t_002453 = 0f;
					goto IL_00d8;
				case 2:
					_0024t_002453 += RealTime.DeltaTime;
					goto IL_00d8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00d8:
					if (_0024t_002453 < 4f)
					{
						_0024u_002454 = _0024t_002453 / 4f;
						_0024self__002455.doorJoint.position = _0024self__002455.doorSpline.PositionAt(_0024u_002454) + _0024offset_002452;
						_0024self__002455.doorJoint.localRotation = Quaternion.AngleAxis(90f * _0024u_002454, Vector3.up);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					_0024self__002455.doorJoint.position = _0024self__002455.doorSpline.PositionAt(1f) + _0024offset_002452;
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal Maze03 _0024self__002456;

		public _0024DoDoorSpline_002451(Maze03 self_)
		{
			_0024self__002456 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self__002456);
		}
	}

	public Renderer screen;

	public Outlet outlet;

	public CordyCamera.Attribs cameraAttribs;

	public CordyCamera.Attribs flourishAttribs;

	public ZapFX spiralZap;

	public ZapFX secondarySparks;

	public ZapFX thirdSparks;

	public ZapFX doorSparks;

	public Color dimColor;

	public Transform rotor1;

	public Transform rotor2;

	public Parametric doorSpline;

	public Transform doorJoint;

	private Renderer[] outletRenderers;

	public Maze03()
	{
		dimColor = Color.black;
	}

	public virtual void DoBossIGCS(Dispatcher sender)
	{
		StartCoroutine(BossIGCS());
	}

	public virtual void OnScreenFlipped(Dispatcher sender)
	{
		StartCoroutine(FlipScreenIGCS());
	}

	public virtual void TestEverything(Dispatcher sender)
	{
		StartCoroutine(DoTest());
	}

	public virtual IEnumerator DoTest()
	{
		return new _0024DoTest_002429(this).GetEnumerator();
	}

	public virtual void Start()
	{
		screen.sharedMaterial = new Material(screen.sharedMaterial);
		outlet.enabled = false;
		outlet.onCharged += DoBossIGCS;
		outletRenderers = outlet.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < outletRenderers.Length; i++)
		{
			outletRenderers[i].sharedMaterial = new Material(outletRenderers[i].sharedMaterial);
			outletRenderers[i].sharedMaterial.color = dimColor;
		}
	}

	public virtual IEnumerator FlipScreenIGCS()
	{
		return new _0024FlipScreenIGCS_002432(this).GetEnumerator();
	}

	public virtual IEnumerator BossIGCS()
	{
		return new _0024BossIGCS_002439(this).GetEnumerator();
	}

	public virtual IEnumerator DoRotor(Transform joint, float degrees)
	{
		return new _0024DoRotor_002445(joint, degrees).GetEnumerator();
	}

	public virtual IEnumerator DoDoorSpline()
	{
		return new _0024DoDoorSpline_002451(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
