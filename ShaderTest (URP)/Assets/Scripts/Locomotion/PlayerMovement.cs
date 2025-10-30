using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float speed = 5f;

    private Menu menu;

	private void Start()
	{
		menu = Menu.instance;
	}

	void FixedUpdate()
    {
        if (menu.isPaused)
		{
			rb.velocity = Vector3.zero;
			return;
		}

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        float y = rb.velocity.y;

        if (h > 0.01f || h < -0.01f || v > 0.01 || v < -0.01)
		{
			Vector3 dir = (transform.forward * v + transform.right * h).normalized * speed;
            dir.y = y;
            rb.velocity = dir;
		}
        else
        {
			Vector3 dir = Vector3.zero;
			dir.y = y;
			rb.velocity = dir;
        }
        
    }
}
