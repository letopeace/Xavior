using UnityEngine;

public class HandAnimation : MonoBehaviour
{
	[SerializeField] private Animation anim;
	[SerializeField] private AnimationClip clipSpell, clipIdle;
	[SerializeField] private WandMagic wand;


	private void Update()
	{
		if (Menu.instance.isPaused)
			return;

		if (Input.GetMouseButtonDown(0))
		{
			anim.clip = clipSpell;
			anim.Play();
			wand._isActive = true;
		}

		if (Input.GetMouseButtonUp(0)) 
		{
			anim.Stop();
			anim.clip = clipIdle;
			anim.Play();
			wand._isActive = false;
		}
	}
}
