using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TypewriterText : MonoBehaviour
{
	public static TypewriterText instance;

	[Header("Settings")]
	[SerializeField] private TextMeshProUGUI textUI;
	[SerializeField] private TextSound sound;
	[SerializeField] private float typingSpeed = 0.03f;
	[SerializeField] private float autoNextDelay = 6f;

	public event Action OnDialogueFinished;
	public float soundSpeed = 3;

	private string[] lines;
	private int index;
	private bool waitingNext;
	private Coroutine typingRoutine;
	private float timer;
	private float speed;

	private Menu menu;
	public bool isProcessing;

	private void OnEnable()
	{
		if (instance == null)
			instance = this;
		else if (instance != this)
			Destroy(this);
	}

	private void Start()
	{
		menu = Menu.instance;
	}

	public void ShowText(string[] newLines, float delay = 1, bool isBlue = false)
	{
		// —брос перед новым показом
		ForceStop(fullReset: true);

		if (newLines == null || newLines.Length == 0)
		{
			Debug.LogWarning("TypewriterText: Empty lines array.");
			return;
		}

		lines = newLines;
		index = 0;
		speed = delay;
		isProcessing = true;

		if (isBlue)
			textUI.color = new Color(0.404f, 0.8f, 0.826f);
		else
			textUI.color = new Color(0.80377f, 0.80377f, 0.80377f);

		ShowCurrentLine();
	}

	private void Update()
	{
		if (menu.isPaused) return;
		if (!waitingNext) return;

		timer += Time.deltaTime;

		if (timer >= autoNextDelay || Input.GetKeyDown(KeyCode.Space))
			NextLine();
	}

	private void ShowCurrentLine()
	{
		if (typingRoutine != null)
			StopCoroutine(typingRoutine);

		autoNextDelay = Mathf.Max(lines[index].Length, 50) * 0.07f / speed;
		typingRoutine = StartCoroutine(TypeLine(lines[index]));
	}

	private IEnumerator TypeLine(string line)
	{
		waitingNext = false;
		textUI.text = "";

		for (int i = 0; i < line.Length; i++)
		{
			if (menu.isPaused)
			{
				i--;
				yield return null;
				continue;
			}

			if (i % soundSpeed == 0) sound.Press();

			textUI.text = line.Substring(0, i + 1);
			yield return new WaitForSeconds(typingSpeed);
		}

		typingRoutine = null;
		waitingNext = true;
		timer = 0;
	}

	private void NextLine()
	{
		waitingNext = false;
		timer = 0;

		index++;

		if (index >= lines.Length)
		{
			FinishDialogue();
		}
		else
		{
			ShowCurrentLine();
		}
	}

	private void FinishDialogue()
	{
		isProcessing = false;
		textUI.text = "";
		OnDialogueFinished?.Invoke();
		OnDialogueFinished = null;
	}

	public void ForceStop(bool fullReset = false)
	{
		if (typingRoutine != null)
		{
			StopCoroutine(typingRoutine);
			typingRoutine = null;
		}

		waitingNext = false;
		timer = 0;

		textUI.text = "";

		if (fullReset)
		{
			lines = null;
			index = 0;
			OnDialogueFinished = null;
		}
	}
}
