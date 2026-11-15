using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FlashLightManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CWaitingFlashBackOnTable_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FlashLightManager _003C_003E4__this;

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
		public _003CWaitingFlashBackOnTable_003Ed__15(int _003C_003E1__state)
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

	[Header("Main Settings")]
	public bool FlashLightIsActive;

	public GameObject[] AllFlashLights;

	public GameObject TableFlashlight;

	public GameObject InHandFlashLight;

	[Header("Realtime Management")]
	public bool OverrideAmbient;

	public Color AmbColor;

	public float AmbIntensity;

	public bool DisReflectProbes;

	public GameObject FlashlightPrefab;

	public Transform DropPoint;

	public Renderer Carpet;

	public Material FlashCarpetTV;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void DisableFlashlightStatus()
	{
	}

	[IteratorStateMachine(typeof(_003CWaitingFlashBackOnTable_003Ed__15))]
	private IEnumerator WaitingFlashBackOnTable()
	{
		return null;
	}

	public void SetUpFlashLightMode()
	{
	}
}
