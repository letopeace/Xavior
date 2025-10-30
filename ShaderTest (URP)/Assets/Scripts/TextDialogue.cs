using UnityEngine;

public class TextDialogue : MonoBehaviour
{
	public float speed = 1f;
	public string[] dialogues;
	public TypewriterText showing;

	public TextDialogue nextDialogue;

	public int count = 0;
	public bool isBlue = false;

	private float time;
	private bool isstarted;

	public virtual void Text()
	{
		if (nextDialogue != null)
		{
			isstarted = true;
		}
		count++;

		Debug.Log($"{gameObject.name}: Text");
		//showing.ForceStop();
		showing.ShowText(dialogues, speed, isBlue);
	}

	private void Update()
	{
		if (isstarted)
		{
			time += Time.time;
			
			if (time > 0.5f)
			{
				showing.OnDialogueFinished += nextDialogue.Text;
				Debug.Log($"{nextDialogue.name}: Я подписався <3");
				isstarted = false;
			}
		}
	}


}
