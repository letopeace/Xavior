using UnityEngine;

public class AreaDialogue : MonoBehaviour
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

		if (gameObject.TryGetComponent<TextDialogue>(out TextDialogue dialogue))
		{
			dialogue.Text();
		}
	}
}
