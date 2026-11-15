using UnityEngine;
using UnityEngine.UI;

public class Heliide : MonoBehaviour
{
	public PlayerStatus PlayerStatus;

	public bool InHeli;

	public bool Near;

	public Image ButtonSprite;

	public Sprite InSprite;

	public Sprite OutSprite;

	public AudioSource Audio;

	public Transform PlayerNewPos;

	public GameObject Player;

	public GameObject OriginalCam;

	public GameObject CamInside;

	public GameObject CamHand;

	public float TimerAgain;

	public float MaxAgain;

	public FollowHand Handheld;

	public Canvas Canvas;

	public PickRay RayP;

	public PlayerStatus StatusPL;

	public AI_Slendrina AISlendrina;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void DisableDeath()
	{
	}

	public void ExitByForce()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}
}
