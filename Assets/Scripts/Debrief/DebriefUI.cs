
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Text;

public class DebriefUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject debriefPanel;

    [Header("Text References")]
    [SerializeField] private TMP_Text timelineText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text feedbackText;

    private void Start()
    {
        if (debriefPanel != null)
            debriefPanel.SetActive(false);
    }

    public void Display(
        List<ProcedureActionResult> log,
        SessionSummary summary)
    {
        if (summary == null)
        {
            Debug.LogError("Session summary is null.");
            return;
        }

        if (debriefPanel != null)
            debriefPanel.SetActive(true);

        DisplayTimeline(log);
        DisplayScore(summary);
        DisplayResult(summary);
        DisplayFeedback(summary);
    }

    private void DisplayTimeline(
        List<ProcedureActionResult> log)
    {
        StringBuilder builder = new StringBuilder();

        builder.AppendLine("ACTION TIMELINE");
        builder.AppendLine("------------------------------");

        foreach (ProcedureActionResult result in log)
        {
            string status = result.status.ToString();

            string criticalLabel =
                result.critical &&
                result.status != StepStatus.Correct
                    ? " [CRITICAL ERROR]"
                    : "";

            if (result.isDecision)
            {
                builder.AppendLine(
                    result.elapsedTime +
                    " | PATIENT DECISION"
                );

                builder.AppendLine(
                    "   Chosen: " + result.decisionChoice
                );

                builder.AppendLine(
                    "   Expected: " + result.expectedDecision
                );

                builder.AppendLine(
                    "   Result: " + status
                );
            }
            else
            {
                builder.AppendLine(
                    result.elapsedTime +
                    " | " + result.stepId +
                    " | " + status +
                    criticalLabel
                );

                builder.AppendLine(
                    "   " + result.message
                );
            }

            builder.AppendLine();
        }

        timelineText.text = builder.ToString();
    }

    private void DisplayScore(SessionSummary summary)
    {
        scoreText.text =
            "SCORE: " + summary.score + " / 100\n" +
            "Raw points: " + summary.rawScore +
            " / " + summary.maximumRawScore;
    }

    private void DisplayResult(SessionSummary summary)
    {
        resultText.text = summary.FinalResult;

        if (summary.criticalFailure)
        {
            resultText.text +=
                "\nCritical failure detected.";
        }
        else
        {
            resultText.text +=
                "\nNo critical failure detected.";
        }
    }

    private void DisplayFeedback(SessionSummary summary)
    {
        StringBuilder builder = new StringBuilder();

        builder.AppendLine("ASSESSMENT FEEDBACK");
        builder.AppendLine();

        builder.AppendLine(
            "Correct steps: " + summary.correctSteps
        );

        builder.AppendLine(
            "Early actions: " + summary.earlySteps
        );

        builder.AppendLine(
            "Incorrect actions: " + summary.incorrectSteps
        );

        builder.AppendLine(
            "Missing steps: " + summary.missingSteps
        );

        builder.AppendLine();

        if (!summary.decisionMade)
        {
            builder.AppendLine(
                "Patient decision was not submitted."
            );
        }
        else if (!summary.decisionCorrect)
        {
            builder.AppendLine(
                "Patient decision was incorrect."
            );
        }
        else
        {
            builder.AppendLine(
                "Patient decision was correct."
            );
        }

        if (summary.criticalFailure)
        {
            builder.AppendLine();
            builder.AppendLine(
                "A critical failure was detected. Review the failed critical actions."
            );
        }

        builder.AppendLine();
        builder.AppendLine(
            "Completed: " + summary.completionTime
        );

        feedbackText.text = builder.ToString();
    }
}

