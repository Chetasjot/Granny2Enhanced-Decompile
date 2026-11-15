using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class Days : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CStartDays_003Ed__74 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Days _003C_003E4__this;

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
		public _003CStartDays_003Ed__74(int _003C_003E1__state)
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

	public GameObject ShakeCam;

	public GameObject GroundC;

	public GameObject Player;

	public GameObject CamN;

	public Transform PositionPlayerBack;

	public float CurrentDay;

	public bool ExtraDay;

	public float FadeSpeedText;

	public Image BlackScreen;

	public AudioSource AudioHold;

	public AudioClip DayTextPopup;

	public Animation PlayerBedAnim;

	public GameObject BedNoise;

	public GameObject UIElements;

	public Image Text_Day1;

	public Image Text_Day2;

	public Image Text_Day3;

	public Image Text_Day4;

	public Image Text_Day5Final;

	public bool BeganDay;

	public GameObject Day4Blood;

	public GameObject BedBlood;

	public GameObject PauseManager;

	public GameObject ExtremeLock;

	public GameObject HardLock;

	public GameObject NormalFeature;

	public GameObject ExtremeFeature;

	public GameObject ImpossibleFeature;

	public TriggerFall[] FallingObjectsImpossibleDisable;

	public GameObject[] ElectricCableSecond;

	public GameObject Texts;

	public BGManager BGManager;

	public ScreenEffects ScreenEffects;

	public PickRay RayPick;

	public AudioSource IGSource;

	public AudioSource OutSource;

	public AudioSource HuntSource;

	public Material Normal;

	public Material NM;

	public AudioClip HuntDefaultNM;

	public AudioClip BGNM;

	public MeshRenderer WaterSewer;

	public MeshRenderer WaterBY;

	public Material WaterSewerNM;

	public Material WaterBYNM;

	public EnemyController EC;

	public Furniture Furni;

	public RayRemoveTraps RemoveRay;

	public float ValueFade;

	public GameObject[] BCams;

	public ParticleSystem[] ElectricStuffDoor;

	public Light[] ElectricStuffDoorLights;

	public Gameovers GOvers;

	public GameObject NMStuff2;

	public GameObject NMLeaks;

	public GameObject NMSpiders;

	public GameObject SecurityKey;

	public GameObject SpecialKey;

	public GameObject RegCreaks;

	public GameObject ExCreaks;

	public GameObject ImCreaks;

	public GameObject ShotgunThere;

	public GameObject[] AmmoDisableImpossible;

	public ClosetUnhid CUnh1;

	public ClosetUnhid CUnh2;

	public ClosetUnhid CUnh3;

	public GameObject[] DeactivatedOnStart;

	public GameObject LadderUIDisable;

	public RayRemoveTraps RRay;

	[Header("Openables")]
	public Animated[] AnimatedOnes;

	public DoorLogic[] Doors;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void StartNew()
	{
	}

	[IteratorStateMachine(typeof(_003CStartDays_003Ed__74))]
	public IEnumerator StartDays()
	{
		return null;
	}

	public void DoorsClose()
	{
	}

	public void NoiseObjectsKilled()
	{
	}

	public void KillRagdolls()
	{
	}

	public void DisableCaught()
	{
	}

	private void CamFOVReset()
	{
	}
}
