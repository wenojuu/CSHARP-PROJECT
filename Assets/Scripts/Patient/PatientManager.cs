
using UnityEngine;
using System;
using System.Collections.Generic;

public class PatientManager : MonoBehaviour
{
    [Header("Available Patient Cases")]
    [SerializeField] private PatientCase[] patientCases;

    private PatientCase currentCase;

    private static PatientCase previousCase;

    public PatientCase CurrentCase => currentCase;

    private void Awake()
    {
        SelectRandomPatient();
    }

    public void SelectRandomPatient()
    {
        List<PatientCase> availablePatients =
            new List<PatientCase>();

        if (patientCases == null || patientCases.Length == 0)
        {
            Debug.LogError("No patient cases assigned!");
            return;
        }

        foreach (PatientCase patient in patientCases)
        {
            if (patient != null)
                availablePatients.Add(patient);
        }

        if (availablePatients.Count == 0)
        {
            Debug.LogError("No valid PatientCase assets found!");
            return;
        }

        // Avoid selecting the previous patient again.
        if (availablePatients.Count > 1 && previousCase != null)
        {
            availablePatients.Remove(previousCase);
        }

        int randomIndex = UnityEngine.Random.Range(
            0, availablePatients.Count
        );

        currentCase = availablePatients[randomIndex];

        previousCase = currentCase;

        Debug.Log(
            "Selected patient: " +
            currentCase.patientName +
            " (" + currentCase.patientId + ")"
        );
    }

    public bool VerifyIdentity()
    {
        if (currentCase == null)
            return false;

        if (string.IsNullOrWhiteSpace(currentCase.patientId) ||
            string.IsNullOrWhiteSpace(currentCase.wristbandId))
            return false;

        return string.Equals(
            currentCase.patientId.Trim(),
            currentCase.wristbandId.Trim(),
            StringComparison.OrdinalIgnoreCase
        );
    }

    public bool IsConsentSigned()
    {
        return currentCase != null &&
               currentCase.consentSigned;
    }

    public bool HasAllergies()
    {
        return currentCase != null &&
               currentCase.allergies != null &&
               currentCase.allergies.Length > 0;
    }
}
