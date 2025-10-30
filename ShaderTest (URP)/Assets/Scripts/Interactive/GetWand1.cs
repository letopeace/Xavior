using UnityEngine;

public class GetWand1 : MonoBehaviour
{
	[SerializeField] private Transform wand;
	[SerializeField] private Transform player;
	[SerializeField] private AfterParty after;

	public void Use()
	{
		wand.parent = player;
		wand.localEulerAngles = Vector3.zero;
		wand.localPosition = Vector3.zero;
		after.After();
	}


}
