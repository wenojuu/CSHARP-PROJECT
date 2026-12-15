
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewPatientCase",
    menuName = "PreOp/Patient Case"
)]
public class PatientCase : ScriptableObject
{
    [Header("Patient Information")]
    public string patientId;
    public string patientName;

    public string wristbandId;

    [Header("Medical Information")]
    public string[] allergies;
    public string medication;
    public string fastingStatus;
    public string consentStatus;

    public string prescribedAntibiotic;

    [Header("Fasting Information")]
    public string lastMealTime;

    public float hoursSinceLastMeal;

    [Header("Vital Signs")]
    public float heartRate;
    public float temperature;
    public string bloodPressure;

    public float oxygenSaturation;

    [Header("Consent")]
    public bool consentSigned;

    [Header("Expected Decision")]
    public PatientDecision expectedDecision;
}
