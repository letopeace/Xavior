using UnityEngine;

public class Titre : MonoBehaviour
{
    public float minY = -1336f;
	public float speed = 50f;

	private float y = 0;

	private void OnEnable()
	{
		y = minY;
	}

	private void Update()
	{
		y += Time.deltaTime * speed;

		transform.localPosition = Vector3.up * y;
	}

}
