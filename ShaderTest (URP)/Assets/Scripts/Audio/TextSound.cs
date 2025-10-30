using UnityEngine;

public class TextSound : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip clip;

    public float localVolume = 1;

	private void Start()
	{
        Volume();
        Menu.instance.onSoundChange += Volume;
        source.clip = clip;
	}

	public void Press()
    {
        source.Play();
    }

    public void Volume()
    {
        source.volume = PlayerPrefs.GetFloat("sound") * localVolume;
    }
}
