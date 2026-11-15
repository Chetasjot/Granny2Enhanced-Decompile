using UnityEngine;

public class NosAnimator : MonoBehaviour
{
	public AudioClip[] flapClips;

	public AudioSource mainAudio;

	public ParticleSystem BeamScream;

	public AudioSource screamAudio;

	public AudioSource screamAngerAudio;

	public Animation Anim;

	public PlayerStatus PlayerStatus;

	public AI_Nos AI;

	public LayerMask Layers;

	public float timerToSlowPlayer;

	public float timerSlowMax;

	public float distanceBeamCurrent;

	public float shootSpeed;

	public float distanceMaxBeam;

	public bool shooting;

	public Transform beamRay;

	public Transform playerHead;

	public FallingHolder FH;

	public MobileFPS FPS;

	public ParticleSystem effect;

	public Color colorNormal;

	public Color colorOff;

	private void Update()
	{
	}

	public void SetCollision(bool e)
	{
	}

	public void InitiateScream()
	{
	}

	public void FlapWing()
	{
	}

	public void ScreamAnger()
	{
	}
}
