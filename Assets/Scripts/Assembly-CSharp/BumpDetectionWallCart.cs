using UnityEngine;

public class BumpDetectionWallCart : MonoBehaviour
{
	public Rigidbody[] FirstPieces;

	public Rigidbody[] LastPieces;

	public AudioSource BumpAudio;

	public CartManager Cart;

	public AudioClip finalSmashSound;

	public ParticleSystem dustBump;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}
}
