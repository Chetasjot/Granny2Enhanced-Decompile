using UnityEngine;

public class Ladder_Trigger : MonoBehaviour
{
	public RayRemoveTraps RayTraps;

	public GameObject Player;

	public GameObject LadderInteractive;

	public GameObject ClimbingSound;

	public bool PlayerClose;

	public bool Climbing;

	public float ForwardSlipSpeed;

	public float SpeedClimb;

	public float CurrentVerticalPosPlayer;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ForwardTravel()
	{
	}

	public void StopClimbing()
	{
	}

	public void ForcedStopClimbing()
	{
	}

	private void OnTriggerStay(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}
}
