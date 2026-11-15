using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Security : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CTimerEndCamProcess_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Security _003C_003E4__this;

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
		public _003CTimerEndCamProcess_003Ed__25(int _003C_003E1__state)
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

	[Header("Security Screens")]
	public GameObject Screen1;

	public GameObject Screen2;

	public GameObject Screen3;

	public GameObject Screen4;

	public GameObject Screen5;

	[Header("Cameras")]
	public GameObject Cam1;

	public GameObject Cam2;

	public GameObject Cam3;

	public GameObject Cam4;

	public GameObject Cam5;

	[Header("Coded Cameras")]
	public CameraAnimated CM1;

	public CameraAnimated CM2;

	public CameraAnimated CM3;

	public CameraAnimated CM4;

	public CameraAnimated CM5;

	[Header("Timers")]
	public float CurrentTimer;

	public bool EndProcessing;

	public bool Running;

	public bool Opened;

	public Animation ButtonSwitcher;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void StartTheProcess()
	{
	}

	public void SwitchCamera()
	{
	}

	public void EndProcessCaught()
	{
	}

	[IteratorStateMachine(typeof(_003CTimerEndCamProcess_003Ed__25))]
	private IEnumerator TimerEndCamProcess()
	{
		return null;
	}
}
