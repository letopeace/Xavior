using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraRotation : MonoBehaviour
{
    public float sensitivity = 1f;

    private Transform body;

    public float x = 180f;
    public float y = 90f;

    private Menu menu;

	private void Start()
	{
		body = transform.parent;
        Cursor.lockState = CursorLockMode.Locked;
        menu = Menu.instance;
	}

	void LateUpdate()
    {
        if (menu.isPaused) return;

        if (Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue() * sensitivity;
		if (Mathf.Abs(delta.magnitude) > 30f)
			return; 

		x += delta.x;
        y -= delta.y;
        y = Mathf.Clamp(y, 0, 180);

		body.rotation = Quaternion.Euler(0, x, 0);
        transform.rotation = Quaternion.Euler(y - 90, x, 0);
    }
}
