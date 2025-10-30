using UnityEngine;

public class AudioLooped : MonoBehaviour
{
	[SerializeField] private AudioSource source;
	[SerializeField] private AudioClip clip;

	public float localVolume;

	private void OnEnable()
	{
		source.clip = clip;
		VolumeChanged();
		source.loop = true;
		source.Play();
	}

	private void OnDisable()
	{
		source.Stop();
	}

	private void Start()
	{
		Menu.instance.onMusicChange += VolumeChanged;
	}

	public void VolumeChanged()
	{
		float volume = PlayerPrefs.GetFloat("music") * localVolume;
		source.volume = volume;
	}

}
