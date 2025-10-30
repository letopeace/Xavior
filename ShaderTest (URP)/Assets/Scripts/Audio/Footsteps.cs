using UnityEngine;

public class Footsteps : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip[] clips;

    public float localVolume;

	private void Start()
	{
        Volume();
        Menu.instance.onSoundChange += Volume;
	}

    public void Volume()
    {
		float volume = PlayerPrefs.GetFloat("sound") * localVolume;
		source.volume = volume;
	}

	public void Step()
    {
        source.Stop();
        source.clip = clips[Random.Range(0, clips.Length)];
        source.Play();
    }
}
