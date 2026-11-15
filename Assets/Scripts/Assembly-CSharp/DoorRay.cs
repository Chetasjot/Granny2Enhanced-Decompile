using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DoorRay : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003COpenUpMainDoorGrid_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DoorRay _003C_003E4__this;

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
		public _003COpenUpMainDoorGrid_003Ed__29(int _003C_003E1__state)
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

	[Header("Main Components")]
	public float RaycastDis;

	public GameObject Ring;

	public bool buttonClicked;

	public GameObject Player;

	public PickRay PickRay;

	public PlayerStatus PlayerStatus;

	public HandleObjects OM;

	public KeyCode InteractKey;

	public ScreenEffects ScreenEffects;

	public WindowJumping WJ;

	public JumpWindowTrigger JWT;

	[Header("Noisy Points Related")]
	public GameObject NoiseGranny;

	public GameObject NoiseGrandpa;

	public Transform ToiletNoiseSpawn;

	public Transform PianoNoiseSpawn;

	[Header("Sound effects")]
	public AudioSource Audio;

	public AudioClip Radio;

	public AudioClip PickFlashlight;

	[Header("Others")]
	public Security S;

	public BGManager BG;

	public FlashLightManager FLM;

	public GameObject ScrewOutHandwheelName;

	public GameObject GridClose;

	public GameObject GridOpen;

	public Transform SpawnGridNoises;

	public EscapeRouteChecks ERC;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void HandleButtonClick()
	{
	}

	[IteratorStateMachine(typeof(_003COpenUpMainDoorGrid_003Ed__29))]
	private IEnumerator OpenUpMainDoorGrid()
	{
		return null;
	}
}
