using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class DoorEnd : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CTimerCam1_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DoorEnd _003C_003E4__this;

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
		public _003CTimerCam1_003Ed__22(int _003C_003E1__state)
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

	public Image Black;

	public GameObject Shotgun;

	public GameObject Cane;

	public GameObject Bat;

	public GameObject Grenade;

	public Animation Cam;

	public GameObject Granny;

	public GameObject Grandpa;

	public Animation GrannyAnim;

	public Animation GrandpaAnim;

	public GameObject End;

	public GameObject Car;

	public Transform GrannySpawnHome;

	public Transform GrannySpawnCar;

	public Transform GrannySpawnAlone;

	public Transform GrandpaSpawnHome;

	public Transform GrandpaSpawnCar;

	public Transform GrandpaSpawnAlone;

	public PostProcessProfile P;

	public ChromaticAberration CA;

	private void Start()
	{
	}

	private void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CTimerCam1_003Ed__22))]
	private IEnumerator TimerCam1()
	{
		return null;
	}
}
