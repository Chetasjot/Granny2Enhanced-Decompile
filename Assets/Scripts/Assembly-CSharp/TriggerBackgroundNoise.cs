using UnityEngine;

public class TriggerBackgroundNoise : MonoBehaviour
{
	public BGManager BGManager;

	public bool Attic;

	public bool Outside;

	public bool Inside;

	public bool Sewer;

	public bool Cavern;

	private void OnTriggerEnter(Collider other)
	{
	}
}
