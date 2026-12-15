
using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 5f;
    [SerializeField] private TMP_Text promptText;

    private IInteractable currentInteractable;

    private void Update()
    {
        if (IsUIOpen)
{
    currentInteractable = null;
    promptText.text = "";
    return;
}
        DetectObject();

        if (currentInteractable != null &&
            Input.GetKeyDown(KeyCode.E))
        {
            currentInteractable.Interact();
        }
    }

    private void DetectObject()
    {
        currentInteractable = null;
        promptText.text = "";

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance))
        {
            IInteractable interactable =
                hit.collider.GetComponentInParent<IInteractable>();

            if (interactable != null)
            {
                currentInteractable = interactable;
                promptText.text = interactable.GetPrompt();
            }
        }
    }
    public bool IsUIOpen { get; private set; }

public void SetUIOpen(bool isOpen)
{
    IsUIOpen = isOpen;
}
}
