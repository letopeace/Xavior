using UnityEngine;

public class InteractionRay : MonoBehaviour
{
    [SerializeField] private float maxDistance = 5f;

    private HoldingInteractable holding;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ShootRay();
        }

        if (Input.GetMouseButtonDown(0))
        {
            Spell();
        }
        
        if (Input.GetMouseButtonUp(0) && holding != null)
        {
            holding.Exit();
            holding = null;
        }
    }

    private void ShootRay()
    {
        RaycastHit hit;
        Physics.Raycast(transform.position, transform.forward, out hit, maxDistance);
        if (hit.collider == null)
        {
            return;
        }


        if (hit.collider.CompareTag("Interactable"))
        {
            if (hit.collider.gameObject.TryGetComponent(out Interactable interactable))
            {
				interactable.Use();
			}
        }
    }

    private void Spell()
    {
		RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, maxDistance))
        {

            if (hit.collider.CompareTag("Interactable"))
            {
                if (hit.collider.gameObject.TryGetComponent(out holding))
                {
                    holding.Enter();
                }
            }
        }
	}
}
