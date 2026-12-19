using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private Camera playerCamera;
    public float rayDistance = 2f;

    private void Start()
    {
        playerCamera = Camera.main;
    }

    private void Update()
    {
        CheckInteractable();
    }

    private void CheckInteractable()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        bool canInteract = Physics.Raycast(ray, out RaycastHit hit, rayDistance)
            && hit.collider.GetComponent<Interactable>() != null;

        if (UIManager.instance != null)
        {
            UIManager.instance.SetHandCursor(canInteract);
        }
    }
}