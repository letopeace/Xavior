using UnityEngine;

public class Artists : MonoBehaviour, Interactable
{
    [SerializeField] private TextDialogue textDialogue, secondDialogue;

    public int iter = 0;
    

    public void Use()
    {
        if (TypewriterText.instance.isProcessing)
            return;

        switch (iter)
        {
            case 0:
                iter++;
				textDialogue.Text();
                break;

            case 1:
                iter++;
                secondDialogue.Text();
                break;
		}
            
    }
}
