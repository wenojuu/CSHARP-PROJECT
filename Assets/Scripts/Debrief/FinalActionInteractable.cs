
using UnityEngine;

public class FinalActionInteractable : MonoBehaviour, IInteractable
{
    [Header("Final Action")]
    [SerializeField] private FinalAction finalAction;

    [Header("Interaction Prompt")]
    [SerializeField] private string interactionPrompt;

    public string GetPrompt()
    {
        return interactionPrompt;
    }

    public void Interact()
    {
        if (SessionManager.Instance == null)
        {
            Debug.LogError("SessionManager not found.");
            return;
        }

        if (SessionManager.Instance.SessionEnded)
        {
            return;
        }

        SessionManager.Instance.EndSession(finalAction);
    }
}
