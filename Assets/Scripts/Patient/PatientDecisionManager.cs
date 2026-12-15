
using UnityEngine;
using System;

public class PatientDecisionManager : MonoBehaviour
{
    [Header("Patient Data")]
    [SerializeField] private PatientManager patientManager;
    [SerializeField] private ProcedureTracker tracker;

    public event Action<bool> DecisionEvaluated;

    public void ChooseProceed()
    {
        Evaluate(PatientDecision.Proceed);
    }

    public void ChooseInformSurgeon()
    {
        Evaluate(PatientDecision.InformTheSurgeon);
    }

  private void Evaluate(PatientDecision choice)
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

    PatientCase patient = patientManager.CurrentCase;

    if (patient == null)
    {
        Debug.LogWarning("No patient case is selected.");
        return;
    }

    bool correct = choice == patient.expectedDecision;

    tracker.RecordDecision(
        choice,
        patient.expectedDecision
    );

    DecisionEvaluated?.Invoke(correct);

    if (correct)
    {
        Debug.Log("Correct patient decision.");
    }
    else
    {
        Debug.Log("Incorrect patient decision.");
    }
}
}

