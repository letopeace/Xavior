using UnityEngine;

public class AreaSwitcher : MonoBehaviour
{
	[SerializeField] private GameObject[] hide;
	[SerializeField] private GameObject[] show;

	private bool oneshoot = false;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (oneshoot) return;

			Switch();
		}
	}

	public void Switch()
	{
		oneshoot = true;

		foreach (GameObject go in hide)
		{
			go.SetActive(false);
		}

		foreach (GameObject go in show)
		{
			go.SetActive(true);
		}

		SaveData.instance.currentStage++;
	}
}
