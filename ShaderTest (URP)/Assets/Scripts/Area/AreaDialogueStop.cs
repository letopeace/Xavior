using UnityEngine;

public class AreaDialogueStop : MonoBehaviour
{
	private bool oneshoot = false;

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}

		if (oneshoot)
			return;

		oneshoot = true;

		TypewriterText.instance.ForceStop();
	}
}
