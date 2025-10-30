using UnityEngine;

public class ScarySound : MonoBehaviour
{
    public static ScarySound instance;

    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip clip;

	public float localVolume = 1;

	private void OnEnable()
	{
		if (instance == null)
			instance = this;
		else if (instance != this)
			Destroy(this);
	}

	private void Start()
	{
		source.clip = clip;
		source.volume = 0;
		source.loop = true;
		source.Play();
	}

	public void Volume(float volume)
	{
		source.volume = PlayerPrefs.GetFloat("sound") * localVolume * volume;
	}
}
