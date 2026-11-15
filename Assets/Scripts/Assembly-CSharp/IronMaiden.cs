using UnityEngine;

public class IronMaiden : MonoBehaviour
{
	public AudioSource Noisy;

	public Animation Door1;

	public Animation Door2;

	public GameObject GrandpaNoise;

	public GameObject GrannyNoise;

	public Transform SP;

	public Escapes E;

	public Renderer fuse;

	public Color availableFuse;

	public Color unavailableFuse;

	public void SwitchIt()
	{
	}

	private void Update()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}
}
