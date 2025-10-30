using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PomoshnikNahui : MonoBehaviour, HoldingInteractable
{
    [SerializeField] private ChastilshikNahui chastilshik;

	public void Enter()
	{
		chastilshik.Enter();
	}

	public void Exit()
	{
		chastilshik.Exit();
	}
}
