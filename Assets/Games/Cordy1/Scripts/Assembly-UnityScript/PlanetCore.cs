using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class PlanetCore : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024FlowerPower_002457 : GenericGenerator<YieldInstruction>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<YieldInstruction>, IEnumerator
		{
			internal Cordy _0024cordy_002458;

			internal Coroutine _0024coro1_002459;

			internal Coroutine _0024coro2_002460;

			internal Coroutine _0024coro3_002461;

			internal Coroutine _0024coro4_002462;

			internal PlanetCore _0024self__002463;

			public _0024(PlanetCore self_)
			{
				_0024self__002463 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					Time.timeScale = 1f;
					result = (Yield(2, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 2:
					_0024cordy_002458 = Cordy.Inst;
					goto IL_007a;
				case 3:
					_0024cordy_002458 = Cordy.Inst;
					goto IL_007a;
				case 4:
					_0024self__002463.input = (CordyInput)_0024cordy_002458.GetComponent(typeof(CordyInput));
					goto IL_00e6;
				case 5:
					_0024self__002463.cordyCamera = (CordyCamera)_0024cordy_002458.GetComponent(typeof(CordyCamera));
					goto IL_0157;
				case 6:
					result = (Yield(7, _0024coro2_002460) ? 1 : 0);
					break;
				case 7:
					result = (Yield(8, _0024coro3_002461) ? 1 : 0);
					break;
				case 8:
					result = (Yield(9, _0024coro4_002462) ? 1 : 0);
					break;
				case 9:
					Time.timeScale = 1f;
					ResultUI.Inst.forceHideResultScreen = false;
					MetagameHelper.Inst.GoToLevel("Title");
					YieldDefault(1);
					goto case 1;
				case 1:
					{
						result = 0;
						break;
					}
					IL_007a:
					if (_0024cordy_002458 == null)
					{
						result = (YieldDefault(3) ? 1 : 0);
						break;
					}
					_0024self__002463.input = (CordyInput)_0024cordy_002458.GetComponent(typeof(CordyInput));
					goto IL_00e6;
					IL_0157:
					if (_0024self__002463.cordyCamera == null)
					{
						result = (YieldDefault(5) ? 1 : 0);
						break;
					}
					_0024coro1_002459 = _0024self__002463.StartCoroutine(_0024self__002463.AnimatePetals());
					_0024coro2_002460 = _0024self__002463.StartCoroutine(_0024self__002463.AnimateStars());
					_0024coro3_002461 = _0024self__002463.StartCoroutine(_0024self__002463.AnimateLaserCannon());
					_0024coro4_002462 = _0024self__002463.StartCoroutine(_0024self__002463.AnimateRotation());
					if (Jukebox.Inst == null || Jukebox.Inst.IsMusicEnabled)
					{
						_0024self__002463.powerupSFX.Play();
					}
					result = (Yield(6, _0024coro1_002459) ? 1 : 0);
					break;
					IL_00e6:
					if (_0024self__002463.input == null)
					{
						result = (YieldDefault(4) ? 1 : 0);
						break;
					}
					_0024self__002463.cordyCamera = (CordyCamera)_0024cordy_002458.GetComponent(typeof(CordyCamera));
					goto IL_0157;
				}
				return (byte)result != 0;
			}
		}

		internal PlanetCore _0024self__002464;

		public _0024FlowerPower_002457(PlanetCore self_)
		{
			_0024self__002464 = self_;
		}

		public override IEnumerator<YieldInstruction> GetEnumerator()
		{
			return new _0024(_0024self__002464);
		}
	}

	[Serializable]
	internal sealed class _0024AnimateRotation_002465 : GenericGenerator<object>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024time_002466;

			internal PlanetCore _0024self__002467;

			public _0024(PlanetCore self_)
			{
				_0024self__002467 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024time_002466 = 0f;
					goto case 2;
				case 2:
					if (_0024time_002466 < _0024self__002467.spinDuration)
					{
						_0024self__002467.flowerRotor.Rotate(new Vector3(0f, Time.deltaTime * _0024self__002467.maxSpinRate * Mathf.Sin(3.14159f * _0024time_002466 / _0024self__002467.spinDuration), 0f));
						_0024time_002466 += Time.deltaTime;
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal PlanetCore _0024self__002468;

		public _0024AnimateRotation_002465(PlanetCore self_)
		{
			_0024self__002468 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self__002468);
		}
	}

	[Serializable]
	internal sealed class _0024AnimateLaserCannon_002469 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal PlanetCore _0024self__002470;

			public _0024(PlanetCore self_)
			{
				_0024self__002470 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(_0024self__002470.laserCannonDelay)) ? 1 : 0);
					break;
				case 2:
					_0024self__002470.laserCannonFX.active = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal PlanetCore _0024self__002471;

		public _0024AnimateLaserCannon_002469(PlanetCore self_)
		{
			_0024self__002471 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002471);
		}
	}

	[Serializable]
	internal sealed class _0024AnimateStars_002472 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal float _0024time_002473;

			internal PlanetCore _0024self__002474;

			public _0024(PlanetCore self_)
			{
				_0024self__002474 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__002474.starParticles.gameObject.active = true;
					result = (Yield(2, new WaitForSeconds(_0024self__002474.starDelay)) ? 1 : 0);
					break;
				case 2:
					_0024self__002474.starParticles.GetComponent<ParticleRenderer>().maxParticleSize = 0.4f;
					_0024time_002473 = 0f;
					goto case 3;
				case 3:
					if (_0024time_002473 < _0024self__002474.starIncreaseDuration)
					{
						_0024self__002474.starParticles.minSize = _0024self__002474.starParticles.minSize + Time.deltaTime * _0024self__002474.starIncreaseRate;
						_0024self__002474.starParticles.maxSize = _0024self__002474.starParticles.maxSize + Time.deltaTime * _0024self__002474.starIncreaseRate;
						_0024time_002473 += Time.deltaTime;
						result = (YieldDefault(3) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal PlanetCore _0024self__002475;

		public _0024AnimateStars_002472(PlanetCore self_)
		{
			_0024self__002475 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002475);
		}
	}

	[Serializable]
	internal sealed class _0024AnimatePetals_002476 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024numPetals_002477;

			internal int _0024i_002478;

			internal int _0024_00246_002479;

			internal int _0024ii_002480;

			internal int _0024j_002481;

			internal Transform _0024petal_002482;

			internal PlanetCore _0024self__002483;

			public _0024(PlanetCore self_)
			{
				_0024self__002483 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				int num;
				switch (_state)
				{
				default:
					_0024numPetals_002477 = 0;
					while (++_0024numPetals_002477 < 9000 && !(_0024self__002483.flowerPetalsParent.Find("petal" + _0024numPetals_002477) == null))
					{
					}
					_0024numPetals_002477--;
					_0024i_002478 = 0;
					goto IL_015d;
				case 2:
					_0024ii_002480 = _0024i_002478;
					if (_0024self__002483.reversePetalOrder)
					{
						_0024ii_002480 = _0024numPetals_002477 - (_0024ii_002480 - 1);
					}
					_0024j_002481 = (_0024ii_002480 - 1 + (_0024self__002483.firstPetal - 1)) % _0024numPetals_002477 + 1;
					_0024petal_002482 = _0024self__002483.flowerPetalsParent.Find("petal" + _0024j_002481);
					if (_0024petal_002482 == null)
					{
						goto IL_0189;
					}
					_0024self__002483.StartCoroutine(_0024self__002483.AnimatePetal(_0024petal_002482));
					goto IL_015d;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0189:
					YieldDefault(1);
					goto case 1;
					IL_015d:
					num = (_0024i_002478 = (_0024_00246_002479 = _0024i_002478) + 1);
					if (_0024_00246_002479 < _0024numPetals_002477)
					{
						result = (Yield(2, new WaitForSeconds(_0024self__002483.delayBetweenPetals)) ? 1 : 0);
						break;
					}
					goto IL_0189;
				}
				return (byte)result != 0;
			}
		}

		internal PlanetCore _0024self__002484;

		public _0024AnimatePetals_002476(PlanetCore self_)
		{
			_0024self__002484 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__002484);
		}
	}

	[Serializable]
	internal sealed class _0024AnimatePetal_002485 : GenericGenerator<object>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal Quaternion _0024initialRotation_002486;

			internal Quaternion _0024targetRotation_002487;

			internal float _0024amt_002488;

			internal float _0024smoothedAmt_002489;

			internal Transform _0024petal_002490;

			internal PlanetCore _0024self__002491;

			public _0024(Transform petal, PlanetCore self_)
			{
				_0024petal_002490 = petal;
				_0024self__002491 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024initialRotation_002486 = _0024petal_002490.localRotation;
					_0024targetRotation_002487 = _0024initialRotation_002486 * Quaternion.AngleAxis(90f, new Vector3(1f, 0f, 0f));
					_0024amt_002488 = 1f;
					goto case 2;
				case 2:
					if (_0024amt_002488 > 0.0001f)
					{
						_0024amt_002488 *= Mathf.Pow(_0024self__002491.petalSlowness, Time.deltaTime * 60f);
						_0024smoothedAmt_002489 = Mathf.Sin(_0024amt_002488 * 1.570795f);
						_0024petal_002490.localRotation = Quaternion.Slerp(_0024targetRotation_002487, _0024initialRotation_002486, _0024smoothedAmt_002489);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					_0024petal_002490.localRotation = _0024targetRotation_002487;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal Transform _0024petal_002492;

		internal PlanetCore _0024self__002493;

		public _0024AnimatePetal_002485(Transform petal, PlanetCore self_)
		{
			_0024petal_002492 = petal;
			_0024self__002493 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024petal_002492, _0024self__002493);
		}
	}

	public Transform flowerRotor;

	public Transform flowerPetalsParent;

	public ParticleEmitter starParticles;

	public GameObject laserCannonFX;

	public AudioSource powerupSFX;

	public float spinDuration;

	public float maxSpinRate;

	public float petalSlowness;

	public float delayBetweenPetals;

	public int firstPetal;

	public bool reversePetalOrder;

	public float starDelay;

	private float starIncreaseRate;

	private float starIncreaseDuration;

	public float laserCannonDelay;

	private CordyInput input;

	private CordyCamera cordyCamera;

	public PlanetCore()
	{
		spinDuration = 2f;
		maxSpinRate = -120f;
		petalSlowness = 0.97f;
		delayBetweenPetals = 0.2f;
		firstPetal = 1;
		starDelay = 2f;
		starIncreaseRate = 6f;
		starIncreaseDuration = 3f;
		laserCannonDelay = 2f;
	}

	public virtual void OnZap(Dispatcher sender)
	{
		StartCoroutine(FlowerPower());
	}

	public virtual IEnumerator FlowerPower()
	{
		return new _0024FlowerPower_002457(this).GetEnumerator();
	}

	public virtual IEnumerator AnimateRotation()
	{
		return new _0024AnimateRotation_002465(this).GetEnumerator();
	}

	public virtual IEnumerator AnimateLaserCannon()
	{
		return new _0024AnimateLaserCannon_002469(this).GetEnumerator();
	}

	public virtual IEnumerator AnimateStars()
	{
		return new _0024AnimateStars_002472(this).GetEnumerator();
	}

	public virtual IEnumerator AnimatePetals()
	{
		return new _0024AnimatePetals_002476(this).GetEnumerator();
	}

	public virtual IEnumerator AnimatePetal(Transform petal)
	{
		return new _0024AnimatePetal_002485(petal, this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
