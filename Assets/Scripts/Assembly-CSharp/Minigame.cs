using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Minigame : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CTimerStartAll_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Minigame _003C_003E4__this;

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
		public _003CTimerStartAll_003Ed__16(int _003C_003E1__state)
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

	[Header("Main Stuff")]
	public bool HitPlate1;

	public bool HitPlate2;

	public bool HitPlate3;

	public Animation Plate1;

	public Animation Plate2;

	public Animation Plate3;

	public GameObject MonkeyingAround;

	public Renderer L1;

	public Renderer L2;

	public Renderer L3;

	[Header("Values & Others")]
	public bool Running;

	public bool BeatGame;

	public GameObject Door;

	public Animation Handle;

	private void Start()
	{
	}

	private void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CTimerStartAll_003Ed__16))]
	private IEnumerator TimerStartAll()
	{
		return null;
	}
}
