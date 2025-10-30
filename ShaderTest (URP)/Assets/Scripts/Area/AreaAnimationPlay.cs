using UnityEngine;

public class AreaAnimationPlay : MonoBehaviour
{
	[SerializeField] private Animation anim;
	[SerializeField] private AnimationClip clip;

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

		anim.Stop();
		anim.clip = clip;
		anim.Play();
	}
}
