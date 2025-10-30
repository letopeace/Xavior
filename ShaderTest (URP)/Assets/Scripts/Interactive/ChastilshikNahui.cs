using UnityEngine;

public class ChastilshikNahui : MonoBehaviour, HoldingInteractable
{
	public float duration = 2f;

	[SerializeField] private Renderer[] render;

    public float cleanProgress = 0;

	private MaterialPropertyBlock block;
	private bool isCleaning = false;

	private bool isClean = false;

	private void Start()
	{
		block = new MaterialPropertyBlock();
	}


	public void Enter()
    {
		if (isClean) return;

		isCleaning = true;
	}

	public void Exit()
	{
		isCleaning = false;
	}

	private void Update()
	{
		if (isCleaning)
		{
			cleanProgress += Time.deltaTime / 2;
			cleanProgress = Mathf.Min(cleanProgress, 1);

			block.SetFloat("_Step", cleanProgress);

			foreach (Renderer renderer in render)
			{
				renderer.SetPropertyBlock(block);
			}

			if (cleanProgress >= 1)
			{
				isClean = true;
				
				if (gameObject.TryGetComponent(out AfterParty party))
				{
					party.After();
				}
				if (gameObject.TryGetComponent(out TextDialogue dialogue))
				{
					dialogue.Text();
				}
			}
		}
	}
}
