using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class HelicopterManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CTimerCrash_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HelicopterManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CTimerCrash_003Ed__29(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CTimerLeaveHouse_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HelicopterManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CTimerLeaveHouse_003Ed__28(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CTimerSpeedUpRotorBlades_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HelicopterManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CTimerSpeedUpRotorBlades_003Ed__27(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public Escapes E;

	public GameObject Manual;

	public GameObject KeyHand;

	public GameObject HeadCheck;

	public Transform HeadInsideCam;

	public GameObject UIStart;

	public AudioSource Audio;

	public AudioClip StartAttempt;

	public PickRay Ray;

	public EscapeRouteChecks ERC;

	public bool HelicopterMotion;

	public bool WarnedNoManual;

	public Heliide TriggerHide;

	public Animation HeliShake;

	public Animation HeliAnim;

	public GameObject CrashSound;

	public GameObject FlySound;

	public Image BlackScreen;

	public GameObject AfterCrashObjs;

	public GameObject Player;

	public Transform OutsideHeli;

	public Animation RotorBlade;

	public GameObject LightSpot;

	public AudioSource HurtBody;

	public RayRemoveTraps RayBears;

	private void Start()
	{
	}

	private void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CTimerSpeedUpRotorBlades_003Ed__27))]
	private IEnumerator TimerSpeedUpRotorBlades()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CTimerLeaveHouse_003Ed__28))]
	private IEnumerator TimerLeaveHouse()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CTimerCrash_003Ed__29))]
	private IEnumerator TimerCrash()
	{
		return null;
	}
}
