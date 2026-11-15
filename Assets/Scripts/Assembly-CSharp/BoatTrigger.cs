using UnityEngine;

public class BoatTrigger : MonoBehaviour
{
	public GameObject StartB;

	public bool PlayerClose;

	public PickRay Ray;

	public AudioClip AttemptBoat;

	public Escapes Es;

	public EscapeRouteChecks ERC;

	public GameObject BoatKeyHand;

	public MobileFPS FPS;

	public PlayerStatus PS;

	public RayRemoveTraps RayBears;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerStay(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}
}
