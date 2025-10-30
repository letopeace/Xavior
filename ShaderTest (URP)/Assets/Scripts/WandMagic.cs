using UnityEngine;

public class WandMagic : MonoBehaviour
{
    [SerializeField] private ParticleSystem ps, psburst;

	public float rateOverTime = 20;
	public float speedActivate = 1;
    public bool _isActive;

    public float dynamicStrength = 0;

	private bool activated = false;

	private void Update()
	{
		float strength;

		if (_isActive)
		{
			strength = dynamicStrength + Time.deltaTime * speedActivate;
			ps.Play();
			if (!activated)
			{
				activated = true;
				psburst.Play();
			}
		}
		else
		{
			activated = false;
			strength = dynamicStrength - Time.deltaTime * speedActivate;
		}
		strength = Mathf.Clamp01(strength);

		if (strength != dynamicStrength)
		{
			dynamicStrength = strength;
			var evission = ps.emission;
			evission.rateOverTime = new ParticleSystem.MinMaxCurve(strength * rateOverTime);
		}
	}
}
