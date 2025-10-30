using UnityEngine;

public class Shaking : MonoBehaviour
{
	[SerializeField] private Rigidbody rb;
	[SerializeField] private Footsteps footsteps;

	public float movingOffset = 0;
	public float shakeStrength = 1;
	public float shakeSpeed = 1;

	private Vector3 startPos;

	private float previewSin = 0;
	private bool up;


	private void Start()
	{
		startPos = transform.localPosition;
	}

	private void LateUpdate()
	{
		float h = Input.GetAxis("Horizontal");
		float v = Input.GetAxis("Vertical");

		if (h > 0.01f || h < -0.01f || v > 0.01 || v < -0.01)
		{
			movingOffset += Time.deltaTime * shakeSpeed * rb.velocity.magnitude;
			float sin = Mathf.Sin(movingOffset);
			Vector3 newPos = startPos + Vector3.up * sin * shakeStrength;
			transform.localPosition = newPos;

			if (previewSin < sin && !up)
			{
				up = true;
				footsteps?.Step();
			}
			else if (up && previewSin > sin)
			{
				up = false;
			}
			previewSin = sin;
		}
	}
}
