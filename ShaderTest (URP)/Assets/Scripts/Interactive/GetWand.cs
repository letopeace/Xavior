using UnityEngine;

public class GetWand : MonoBehaviour, Interactable
{
	[SerializeField] private Transform wand;
	[SerializeField] private Transform player;
	[SerializeField] private Door door;
	[SerializeField] private TypewriterText text;
	[SerializeField] private AfterParty after;


	private bool oneShot = false;
	public bool _isActive = false;
	public bool firstStep = false;

	private float _time = 0;



	private void Update()
	{
		if (firstStep) return;

		_time += Time.deltaTime;

		if (_time > 0.5f)
		{
			firstStep = true;
			text.OnDialogueFinished += Launch;
		}
	}

	public void Launch()
	{
		_isActive = true;
	}

	public void Use()
	{
		if (!_isActive)
		{
			return;
		}

		if (oneShot)
			return;
		oneShot = true;

		wand.parent = player;
		wand.localEulerAngles = Vector3.zero;
		wand.localPosition = Vector3.zero;
		after.After();

		door.isLocked = false;
	}


}
