
using UnityEngine;
using TMPro;

public class PatientInformationUI : MonoBehaviour
{
    [Header("Patient Data")]
    [SerializeField] private PatientManager patientManager;

    [Header("Patient Information Text")]
    [SerializeField] private TMP_Text patientName;
    [SerializeField] private TMP_Text patientId;
    [SerializeField] private TMP_Text allergies;
    [SerializeField] private TMP_Text lastMeal;
    [SerializeField] private TMP_Text vitalSigns;
    [SerializeField] private TMP_Text consent;

    private void Start()
    {
        DisplayPatient();
    }

    public void DisplayPatient()
    {
        if (patientManager == null)
        {
            Debug.LogError("PatientManager is not assigned.");
            return;
        }

        PatientCase patient = patientManager.CurrentCase;

        if (patient == null)
        {
            Debug.LogWarning("No patient case is selected.");
            return;
        }

        patientName.text = "Patient: " + patient.patientName;

        patientId.text = "ID: " + patient.patientId;

        string allergyInformation =
            patient.allergies == null ||
            patient.allergies.Length == 0
                ? "None reported"
                : string.Join(", ", patient.allergies);

        allergies.text = "Allergies: " + allergyInformation;

        lastMeal.text =
            "Last meal: " + patient.lastMealTime +
            " (" + patient.hoursSinceLastMeal + " hours ago)";

        vitalSigns.text =
            "Vital Signs:\n" +
            "Heart Rate: " + patient.heartRate + " bpm\n" +
            "Temperature: " + patient.temperature + " °C\n" +
            "Blood Pressure: " +
            patient.bloodPressure + " mmHg\n" +
            "SpO2: " + patient.oxygenSaturation + "%";

        consent.text = patient.consentSigned
            ? "Consent: Signed"
            : "Consent: Not signed";
    }
}
