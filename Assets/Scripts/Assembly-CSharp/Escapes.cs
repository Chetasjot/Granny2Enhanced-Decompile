using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class Escapes : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CWaitBoat_003Ed__61 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Escapes _003C_003E4__this;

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
		public _003CWaitBoat_003Ed__61(int _003C_003E1__state)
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
	private sealed class _003CWaitCart_003Ed__62 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Escapes _003C_003E4__this;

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
		public _003CWaitCart_003Ed__62(int _003C_003E1__state)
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
	private sealed class _003CWaitDoor_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CWaitDoor_003Ed__63(int _003C_003E1__state)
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
	private sealed class _003CWaitHeli_003Ed__60 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Escapes _003C_003E4__this;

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
		public _003CWaitHeli_003Ed__60(int _003C_003E1__state)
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

	public GameObject MobileFPS;

	public PickRay Ray;

	public Image Black;

	public GameObject SpaceT;

	public GameObject HandHold;

	public GameObject UIElem;

	public GameObject Texts;

	public BGManager BG;

	public Transform GameOverTurnOff;

	public GameObject GrannyS;

	public GameObject GrandpaS;

	public GameObject TheEndT;

	public ScreenEffects ScreenEffects;

	public EnemyController EC;

	public GameObject Granny;

	public GameObject Grandpa;

	public Paused PauseLogic;

	public GameObject BloodScreens;

	public GameObject ManualUI;

	public GameObject UINew;

	public GameObject TimerUISwitch;

	public PlayerStatus PS;

	public bool DiedOnce;

	public bool UsedWPOnce;

	public bool SeenOnce;

	public bool usedMaiden;

	public EscapeRouteChecks ERC;

	[Header("Boat Stuff")]
	public Transform PosGrannyEndBoat;

	public Transform PosGrandpaEndBoat;

	public GameObject BoatAnim;

	public GameObject PlayerInBoat;

	public GameObject CamEndBoat;

	public GameObject MusicBoat;

	public GameObject DrivingBoat;

	public Animation Squid;

	[Header("Heli Stuff")]
	public Transform PosGrannyEndHeli;

	public Transform PosGrandpaEndHeli;

	public GameObject MusicHelicopter;

	public Transform PlayerHeadHeli;

	[Header("Cart Stuff")]
	public Transform PosGrannyEndCart;

	public Transform PosGrannyEndCart2;

	public Transform PosGrandpaEndCart;

	public Transform PosNosEndCart;

	public GameObject MusicCart;

	public GameObject cameraGoTowardsRoom;

	public GameObject cameraBahindGranny;

	public GameObject Nos;

	public GameObject NosElement1;

	public GameObject NosElement2;

	public GameObject NosEyesClose;

	public GameObject LaughterGrannyCart;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ElimBody()
	{
	}

	public void EscapeDoor()
	{
	}

	public void EscapeBoat()
	{
	}

	public void EscapeCart()
	{
	}

	public void InitiateHeli()
	{
	}

	public void EscapeHelicopter()
	{
	}

	public void EscapeCoinsEarn()
	{
	}

	[IteratorStateMachine(typeof(_003CWaitHeli_003Ed__60))]
	private IEnumerator WaitHeli()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CWaitBoat_003Ed__61))]
	private IEnumerator WaitBoat()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CWaitCart_003Ed__62))]
	private IEnumerator WaitCart()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CWaitDoor_003Ed__63))]
	private IEnumerator WaitDoor()
	{
		return null;
	}

	public void BlackFade()
	{
	}
}
