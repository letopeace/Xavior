using UnityEngine;

public class Door : MonoBehaviour, Interactable
{
	public bool isLocked = false;

	[SerializeField] private Animation anim;
	[SerializeField] private AnimationClip clip;
	[SerializeField] private TextSound sound;

	private bool once = false;

	public void Use()
	{
		if (once) return;

		Debug.Log("is used");

		if (isLocked)
			return;

		once = true;
		anim.clip = clip;
		anim.Play();
		sound.Press();
	}
}
