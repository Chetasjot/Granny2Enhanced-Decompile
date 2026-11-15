using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CoffinHold : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CTimerOnChain_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string h;

		public CoffinHold _003C_003E4__this;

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
		public _003CTimerOnChain_003Ed__9(int _003C_003E1__state)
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

	public bool OpenedIt;

	public bool ChainPartOneCut;

	public bool ChainPartTwoCut;

	public GameObject PushColl;

	public GameObject Box;

	public GameObject Nosferatu;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void CutAChain(string h)
	{
	}

	[IteratorStateMachine(typeof(_003CTimerOnChain_003Ed__9))]
	private IEnumerator TimerOnChain(string h)
	{
		return null;
	}
}
