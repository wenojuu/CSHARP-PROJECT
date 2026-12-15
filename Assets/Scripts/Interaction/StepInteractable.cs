
using UnityEngine;

public class StepInteractable : MonoBehaviour, IInteractable
{
    [Header("Interaction")]
    [SerializeField] private string prompt;

    [Header("Procedure")]
    [SerializeField] private string stepId;

    [SerializeField] private ProcedureTracker tracker;

    public string GetPrompt()
    {
        return prompt;
    }

    public void Interact()
    {
        if (tracker == null)
        {
            Debug.LogWarning("ProcedureTracker is missing.");
            return;
        }

        if (string.IsNullOrWhiteSpace(stepId))
        {
            Debug.LogWarning("Step ID is missing.");
            return;
        }

        tracker.PerformStep(stepId);
    }
}
