using UnityEngine;

public class AfterParty : MonoBehaviour
{
    [SerializeField] private GameObject[] show;
    [SerializeField] private GameObject[] hide;

    public void After()
    {
        foreach (GameObject go in show)
        {
            go.SetActive(true);
        }
        foreach (GameObject go in hide)
        {
            go.SetActive(false);
        }
    }
}
