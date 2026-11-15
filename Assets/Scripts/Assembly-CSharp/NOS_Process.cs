using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NOS_Process : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CStartCountdown_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NOS_Process _003C_003E4__this;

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
		public _003CStartCountdown_003Ed__13(int _003C_003E1__state)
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

	public Transform Nos;

	public GameObject NosP;

	public GameObject BatKey;

	public Transform BatKSP;

	public Renderer render;

	public float alphaColor;

	public Color colorToFade;

	public float speedFading;

	public bool fadingProcessOn;

	public bool partialFading;

	public GameObject OrangeEffect;

	private void Start()
	{
	}

	private void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CStartCountdown_003Ed__13))]
	private IEnumerator StartCountdown()
	{
		return null;
	}
}
