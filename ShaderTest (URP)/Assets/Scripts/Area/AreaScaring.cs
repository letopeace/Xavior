using UnityEngine;
using UnityEngine.Rendering;

public class AreaScaring : MonoBehaviour
{
	[SerializeField] private Volume volume;
	[SerializeField] private ChastilshikNahui nahui;

	public bool isIn = false;

	private ScarySound sound;
	private Transform player;
	private float maxDistance;

	private void Start()
	{
		sound = ScarySound.instance;
	}

	private void Update()
	{
		if (isIn)
		{

			float dist = (player.position - transform.position).magnitude;

			float a = 1 - dist / maxDistance;
			float res = a * (1 - nahui.cleanProgress);
			volume.weight = res;
			sound.Volume(res);
		}
	}



	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}

		player = other.transform;
		maxDistance = (player.position - transform.position).magnitude;
		isIn = true;
	}

	private void OnTriggerExit(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}

		isIn = false;
		sound.Volume(0);
	}
}
