
using UnityEngine;
using TMPro;

public class PatientChartUI : MonoBehaviour
{
    [Header("Player Interaction")]
    [SerializeField] private PlayerInteraction playerInteraction;

    [Header("Chart Panel")]
    [SerializeField] private GameObject chartPanel;

    [Header("Patient Data")]
    [SerializeField] private PatientManager patientManager;

    [Header("Chart Text References")]
    [SerializeField] private TMP_Text chartTitle;
    [SerializeField] private TMP_Text patientNameText;
    [SerializeField] private TMP_Text patientIDText;
    [SerializeField] private TMP_Text allergiesText;
    [SerializeField] private TMP_Text medicationText;
    [SerializeField] private TMP_Text fastingText;
    [SerializeField] private TMP_Text vitalsText;
    [SerializeField] private TMP_Text consentText;

    private void Start()
    {
        CloseChart();
    }

    public void OpenChart()
    {
        // Check PatientManager reference.
        if (patientManager == null)
        {
            Debug.LogError("PatientManager is not assigned.");
            return;
        }

        // Get the currently selected patient.
        PatientCase currentPatient = patientManager.CurrentCase;

        if (currentPatient == null)
        {
            Debug.LogError("No patient has been selected.");
            return;
        }

        // Update the chart with patient information.
        UpdateChartInformation(currentPatient);

        // Display chart panel.
        chartPanel.SetActive(true);

        // Prevent player movement and interaction while chart is open.
        if (playerInteraction != null)
        {
            playerInteraction.SetUIOpen(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseChart()
    {
        if (chartPanel != null)
        {
            chartPanel.SetActive(false);
        }

        if (playerInteraction != null)
        {
            playerInteraction.SetUIOpen(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UpdateChartInformation(PatientCase currentPatient)
    {
        if (currentPatient == null)
            return;

        if (chartTitle != null)
            chartTitle.text = "PATIENT MEDICAL CHART";

        if (patientNameText != null)
            patientNameText.text =
                "Patient Name: " + currentPatient.patientName;

        if (patientIDText != null)
            patientIDText.text =
                "Patient ID: " + currentPatient.patientId;

        if (allergiesText != null)
        {
            string allergyInformation =
                currentPatient.allergies != null &&
                currentPatient.allergies.Length > 0
                    ? string.Join(", ", currentPatient.allergies)
                    : "None";

            allergiesText.text =
                "Allergies: " + allergyInformation;
        }

        if (medicationText != null)
            medicationText.text =
                "Medication: " + currentPatient.medication;

        if (fastingText != null)
        {
            fastingText.text =
                "Fasting Status: " + currentPatient.fastingStatus +
                "\nLast Meal: " + currentPatient.lastMealTime +
                "\nHours Since Last Meal: " +
                currentPatient.hoursSinceLastMeal;
        }

        if (consentText != null)
        {
            consentText.text =
                "Consent Status: " + currentPatient.consentStatus +
                "\nConsent Signed: " +
                (currentPatient.consentSigned ? "Yes" : "No");
        }

        if (vitalsText != null)
        {
            vitalsText.text =
                "VITAL SIGNS\n" +
                "Blood Pressure: " + currentPatient.bloodPressure +
                "\nHeart Rate: " + currentPatient.heartRate +
                " bpm" +
                "\nTemperature: " + currentPatient.temperature +
                " °C" +
                "\nOxygen Saturation: " +
                currentPatient.oxygenSaturation + "%" ;
        }
    }
}
