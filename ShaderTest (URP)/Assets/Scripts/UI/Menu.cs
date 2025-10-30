using IDosGames;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public static Menu instance;

    [SerializeField] private GameObject pause;
    [SerializeField] private GameObject settings;
    [SerializeField] private Slider music, sound;

    public event Action onMusicChange, onSoundChange;
    
    public bool onEscPause = false;
    public bool isPaused;

	private void OnEnable()
	{
        if (instance == null)
		    instance = this;
        else if (instance != this)
            Destroy(this);

        music.value = PlayerPrefs.GetFloat("music");
        sound.value = PlayerPrefs.GetFloat("sound");
	}

	private void Update()
	{
		if (onEscPause && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Tab)))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
	}


    public void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void RestartGame()
	{
        PlayerPrefs.SetInt("Restart", 1);
		UserDataService.UpdateCustomUserData("Data", "");

		StartGame();
	}

	public void Pause()
    {
        pause.SetActive(true);
        settings.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
		isPaused = true;

	}

    public void Resume()
    {
        pause.SetActive(false);
        settings.SetActive(false);

		Cursor.lockState = CursorLockMode.Locked;
        isPaused = false;
	}

    public void Settings()
    {
        pause.SetActive(false);
        settings.SetActive(true);
    }

    public void Exit()
    {
        /*
#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        */
		SceneManager.LoadScene(1);
	}

	public void Music(float value)
    {
        PlayerPrefs.SetFloat("music", music.value);
        onMusicChange?.Invoke();
    }

    public void Sound(float value)
    {
        PlayerPrefs.SetFloat("sound", sound.value);
        onSoundChange?.Invoke();
    }


}
