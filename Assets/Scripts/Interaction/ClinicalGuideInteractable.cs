
using UnityEngine;

public class ClinicalGuideInteractable : MonoBehaviour, IInteractable
{
    [Header("Clinical Guide UI")]
    [SerializeField] private ClinicalGuideUI guideUI;

    public string GetPrompt()
    {
        return "Press E to speak with the clinical guide";
    }

    public void Interact()
    {
        if (SessionManager.Instance != null &&
            SessionManager.Instance.SessionEnded)
        {
            return;
        }

        if (guideUI == null)
        {
            Debug.LogError("ClinicalGuideUI is not assigned.");
            return;
        }

        guideUI.OpenGuide();
    }
}
