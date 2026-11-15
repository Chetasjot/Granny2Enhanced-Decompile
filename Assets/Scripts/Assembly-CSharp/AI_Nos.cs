using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;
using com.ootii.Actors.BoneControllers;

public class AI_Nos : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CLongAttacking_003Ed__72 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AI_Nos _003C_003E4__this;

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
		public _003CLongAttacking_003Ed__72(int _003C_003E1__state)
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
	private sealed class _003CNosHit_003Ed__65 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AI_Nos _003C_003E4__this;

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
		public _003CNosHit_003Ed__65(int _003C_003E1__state)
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
	private sealed class _003CResetEntireThing_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AI_Nos _003C_003E4__this;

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
		public _003CResetEntireThing_003Ed__63(int _003C_003E1__state)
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
	private sealed class _003CSmackTimer_003Ed__62 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AI_Nos _003C_003E4__this;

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
		public _003CSmackTimer_003Ed__62(int _003C_003E1__state)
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

	[Header("Animation")]
	public Animation Anim;

	public AnimationClip Idle;

	public AnimationClip Fly;

	public AnimationClip Scream;

	public AnimationClip Sleep;

	public AnimationClip WakeUp;

	public AnimationClip Attack;

	public AnimationClip Hurt;

	[Header("Sound Effects")]
	public AudioSource breathingAudio;

	public AudioSource sleepingAudio;

	public AudioSource screamingAudio;

	public AudioSource hurtAudio;

	public AudioSource laughAudio;

	public AudioSource aggroAudio;

	public AudioSource wakeUpAudio;

	public AudioSource alertedAudio;

	public AudioSource HitSound;

	[Header("Navigation")]
	public float Walk_Speed;

	public float Run_Speed;

	public float Walk_Anim;

	public float Run_Anim;

	[Header("Navigation")]
	public NavMeshAgent Agent;

	public Vector3 CurrentTarget;

	public int CurrentWaypoint;

	public List<Transform> Waypoints;

	public int WaypointNumb;

	public Transform Player;

	public float TimerMaxNewNav;

	public float TimerChoosing;

	public float DistanceFromNav;

	public float DistanceFromNoisy;

	public Transform Run1;

	public Transform Run2;

	[Header("Events")]
	public float distanceCatchPlayer;

	public bool RunningToPoint;

	public bool IsAngry;

	public bool IsChasing;

	public bool IsWalking;

	public bool IsIdle;

	public bool IsHit;

	public bool IsKilling;

	public bool IsFollowingSound;

	public bool IsSearching;

	public bool IsSleeping;

	public bool PlayerClose;

	public bool PlayerCaught;

	public float SearchTimer;

	public float MaxSearch;

	public bool LongRangeAttacking;

	public float LongRangeTimer;

	public float LongRangeMaxTimer;

	public GameObject NoiseObjectPresence;

	[Header("Others")]
	public Eyes_NosBat Eyes;

	public BoneController BC;

	public Transform PlayerHead;

	public ScreenEffects ScreenEffects;

	public BGManager BG;

	public PlayerStatus PS;

	public NosAnimator NA;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void CaughtPlayer()
	{
	}

	[IteratorStateMachine(typeof(_003CSmackTimer_003Ed__62))]
	private IEnumerator SmackTimer()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CResetEntireThing_003Ed__63))]
	private IEnumerator ResetEntireThing()
	{
		return null;
	}

	public void HitNos()
	{
	}

	[IteratorStateMachine(typeof(_003CNosHit_003Ed__65))]
	private IEnumerator NosHit()
	{
		return null;
	}

	public void ChaseAction()
	{
	}

	public void StopChase()
	{
	}

	public void LookAtThings(GameObject ThatThing, float RotateSpeed)
	{
	}

	public void ChooseWaypoint()
	{
	}

	public void MurderNoiseObjs()
	{
	}

	public void ResetCertainTimer()
	{
	}

	[IteratorStateMachine(typeof(_003CLongAttacking_003Ed__72))]
	private IEnumerator LongAttacking()
	{
		return null;
	}

	private void OnTriggerStay(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}
}
