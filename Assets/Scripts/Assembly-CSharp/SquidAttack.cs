using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SquidAttack : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCatchWaiter_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SquidAttack _003C_003E4__this;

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
		public _003CCatchWaiter_003Ed__14(int _003C_003E1__state)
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

	public bool GotIn;

	public float TimerCatch;

	public AudioClip Splash;

	public GameObject Monster;

	public Animation MonsterAnim;

	public Transform CatchPlayerPos;

	public AudioSource AttackS;

	public PlayerStatus PS;

	public GameObject SplashRev;

	public Transform PosBack;

	public AI_Granny Granny;

	public AI_Grandpa Grandpa;

	public FootStep F;

	private void OnTriggerEnter(Collider other)
	{
	}

	[IteratorStateMachine(typeof(_003CCatchWaiter_003Ed__14))]
	private IEnumerator CatchWaiter()
	{
		return null;
	}
}
