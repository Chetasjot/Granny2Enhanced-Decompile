using UnityEngine;

public class PlateEnemy : MonoBehaviour
{
	public float CurrentPlate;

	public Minigame MG;

	public Animation Anim;

	public AnimationClip Clip;

	public GameObject NoiseHit;

	private void OnCollisionEnter(Collision other)
	{
	}

	public void PlateKill()
	{
	}
}
