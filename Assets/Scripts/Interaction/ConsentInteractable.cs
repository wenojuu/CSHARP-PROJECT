using UnityEngine;

public class ConsentInteractable : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private PatientManager patientManager;
    [SerializeField] private ProcedureTracker tracker;

    public string GetPrompt()
    {
        return "Press E to verify patient consent";
    }

    public void Interact()
    {
        if (patientManager == null || tracker == null)
        {
            Debug.LogError("Missing PatientManager or ProcedureTracker reference.");
            return;
        }

        bool valid = patientManager.IsConsentSigned();

        tracker.PerformValidatedStep(
            "CHECK_CONSENT",
            valid
        );

        if (valid)
        {
            Debug.Log("Patient consent verified.");
        }
        else
        {
            Debug.LogError("Consent is missing. Do not proceed.");
        }
    }
}
