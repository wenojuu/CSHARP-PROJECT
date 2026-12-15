using UnityEngine;

public class IdentityInteractable : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private PatientManager patientManager;
    [SerializeField] private ProcedureTracker tracker;

    public string GetPrompt()
    {
        return "Press E to verify patient identity";
    }

    public void Interact()
    {
        if (patientManager == null)
        {
            Debug.LogError("PatientManager is not assigned.");
            return;
        }

        if (tracker == null)
        {
            Debug.LogError("ProcedureTracker is not assigned.");
            return;
        }

        bool valid = patientManager.VerifyIdentity();

        tracker.PerformValidatedStep(
            "IDENTITY_CHECK",
            valid
        );

        if (valid)
        {
            Debug.Log("Patient identity verified successfully.");
        }
        else
        {
            Debug.LogError(
                "Identity mismatch! Check the patient ID and wristband."
            );
        }
    }
}