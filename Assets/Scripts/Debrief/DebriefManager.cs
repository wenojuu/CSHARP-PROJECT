

using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class DebriefManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ProcedureTracker tracker;
    [SerializeField] private PatientManager patientManager;

    [Header("Debrief Panel")]
    [SerializeField] private GameObject debriefPanel;

    [Header("Results Text")]
    [SerializeField] private TMP_Text patientIdText;
    [SerializeField] private TMP_Text procedureNameText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text finalResultText;

    [Header("Assessment Breakdown")]
    [SerializeField] private TMP_Text correctStepsText;
    [SerializeField] private TMP_Text earlyStepsText;
    [SerializeField] private TMP_Text incorrectStepsText;
    [SerializeField] private TMP_Text missingStepsText;
    [SerializeField] private TMP_Text criticalFailureText;
    [SerializeField] private TMP_Text decisionText;
    [SerializeField] private TMP_Text completionTimeText;

    [Header("Result Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip successSound;
    [SerializeField] private AudioClip failureSound;

    private SessionSummary currentSummary;

    private bool resultSoundPlayed;

    private const string PRESENCE_STEP_ID =
        "PRESENCE_VERIFICATION";

    private void Start()
    {
        if (debriefPanel != null)
            debriefPanel.SetActive(false);
    }

    public SessionSummary GenerateSummary(PatientCase patient)
    {
        if (tracker == null)
        {
            Debug.LogError("ProcedureTracker is not assigned.");
            return null;
        }

        if (patient == null)
        {
            Debug.LogError("PatientCase is not assigned.");
            return null;
        }

        List<ProcedureActionResult> log =
            tracker.GetSessionLog();

        SessionSummary summary = new SessionSummary();

        summary.patientId = patient.patientId;
        summary.procedureName = tracker.ProcedureName;

        summary.decisionMade = tracker.DecisionMade;
        summary.decisionCorrect = tracker.DecisionCorrect;

        int rawScore = 0;

        foreach (ProcedureActionResult result in log)
        {
            // Clinical decision is scored separately.
            if (result.isDecision)
                continue;

            // Presence verification is pass/fail only.
            if (result.stepId == PRESENCE_STEP_ID)
                continue;

            switch (result.status)
            {
                case StepStatus.Correct:
                    summary.correctSteps++;
                    rawScore += result.critical ? 15 : 10;
                    break;

                case StepStatus.Early:
                    summary.earlySteps++;
                    break;

                case StepStatus.Incorrect:
                    summary.incorrectSteps++;
                    break;

                case StepStatus.Missing:
                    summary.missingSteps++;
                    break;
            }
        }

        // Clinical decision: 20 points.
        if (summary.decisionCorrect)
            rawScore += 20;

        summary.rawScore = rawScore;

        summary.maximumRawScore =
            tracker.GetMaximumRawScore();

        summary.score =
            summary.maximumRawScore > 0
                ? Mathf.RoundToInt(
                    (float)rawScore /
                    summary.maximumRawScore * 100f
                )
                : 0;

        // Mandatory pass/fail conditions.
        summary.criticalFailure =
            tracker.HasCriticalFailure() ||
            !summary.decisionMade ||
            !summary.decisionCorrect;

        summary.completionTime =
            System.DateTime.UtcNow.ToString("o");

        return summary;
    }

    public void ShowDebrief()
    {
        if (patientManager == null)
        {
            Debug.LogError("PatientManager is not assigned.");
            return;
        }

        PatientCase currentPatient =
            patientManager.CurrentCase;

        if (currentPatient == null)
        {
            Debug.LogError("No patient selected.");
            return;
        }

        currentSummary = GenerateSummary(currentPatient);

        if (currentSummary == null)
            return;

        if (debriefPanel != null)
            debriefPanel.SetActive(true);

        // Display patient information.
        if (patientIdText != null)
            patientIdText.text =
                "Patient ID: " + currentSummary.patientId;

        if (procedureNameText != null)
            procedureNameText.text =
                "Procedure: " + currentSummary.procedureName;

        // Display raw score.
        if (scoreText != null)
            scoreText.text =
                currentSummary.rawScore + "/" +
                currentSummary.maximumRawScore;

        if (finalResultText != null)
            finalResultText.text =
                currentSummary.FinalResult;

        // Assessment breakdown.
        if (correctStepsText != null)
            correctStepsText.text =
                "Correct Steps: " + currentSummary.correctSteps;

        if (earlyStepsText != null)
            earlyStepsText.text =
                "Early Steps: " + currentSummary.earlySteps;

        if (incorrectStepsText != null)
            incorrectStepsText.text =
                "Incorrect Steps: " + currentSummary.incorrectSteps;

        if (missingStepsText != null)
            missingStepsText.text =
                "Missing Steps: " + currentSummary.missingSteps;

        if (criticalFailureText != null)
            criticalFailureText.text =
                "Critical Failure: " +
                (currentSummary.criticalFailure ? "YES" : "NO");

        if (decisionText != null)
        {
            decisionText.text =
                "Clinical Decision: " +
                (currentSummary.decisionMade
                    ? (currentSummary.decisionCorrect
                        ? "Correct"
                        : "Incorrect")
                    : "Not Made");
        }

        if (completionTimeText != null)
            completionTimeText.text =
                "Completed: " + currentSummary.completionTime;

        // Play the appropriate result sound once.
        PlayResultSound();

        Debug.Log(
            "Final Score: " +
            currentSummary.rawScore + "/" +
            currentSummary.maximumRawScore
        );
    }

    private void PlayResultSound()
    {
        if (resultSoundPlayed)
            return;

        if (audioSource == null)
        {
            Debug.LogWarning(
                "Debrief AudioSource is not assigned."
            );
            return;
        }

        resultSoundPlayed = true;

        if (currentSummary.criticalFailure)
        {
            if (failureSound != null)
                audioSource.PlayOneShot(failureSound);
            else
                Debug.LogWarning("Failure sound is not assigned.");
        }
        else
        {
            if (successSound != null)
                audioSource.PlayOneShot(successSound);
            else
                Debug.LogWarning("Success sound is not assigned.");
        }
    }

    public SessionSummary GetCurrentSummary()
    {
        return currentSummary;
    }
}
