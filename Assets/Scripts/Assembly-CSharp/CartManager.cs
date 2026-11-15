using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CartManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CTimerBackward_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CartManager _003C_003E4__this;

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
		public _003CTimerBackward_003Ed__18(int _003C_003E1__state)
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
	private sealed class _003CTimerReturnToIdle_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CartManager _003C_003E4__this;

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
		public _003CTimerReturnToIdle_003Ed__17(int _003C_003E1__state)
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

	public float WallHealth;

	public GameObject CartMovingAudio;

	public Animation CartAnim;

	public Escapes EscapeManager;

	public EscapeRouteChecks ERC;

	public bool Behind;

	public bool CartMoving;

	public bool Forward;

	public CartHide CartHide;

	public PickRay RayP;

	public GameObject ReverseB;

	public GameObject ForwardB;

	public KeyCode ReverseKey;

	public KeyCode ForwardKey;

	public AudioSource cartBumpBack;

	public AudioSource cartLeverPull;

	private void Start()
	{
	}

	[IteratorStateMachine(typeof(_003CTimerReturnToIdle_003Ed__17))]
	public IEnumerator TimerReturnToIdle()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CTimerBackward_003Ed__18))]
	private IEnumerator TimerBackward()
	{
		return null;
	}

	public void HitWall()
	{
	}

	private void Update()
	{
	}

	public void CartLever()
	{
	}

	public void CartImpactBack()
	{
	}

	public void EscapeWithCart()
	{
	}

	public void DarkFade()
	{
	}
}
