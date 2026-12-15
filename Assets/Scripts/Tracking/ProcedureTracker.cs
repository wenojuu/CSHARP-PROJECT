

using UnityEngine;
using System;
using System.Collections.Generic;

public class ProcedureTracker : MonoBehaviour
{
    [Header("Procedure Data")]
    [SerializeField] private ProcedureDefinition procedure;

    [Header("Step Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip correctStepSound;
    [SerializeField] private AudioClip earlyStepSound;

    private const string PRESENCE_STEP_ID =
        "PRESENCE_VERIFICATION";

    public event Action<string> ActionPerformed;
    public event Action<ProcedureActionResult> ActionEvaluated;

    private HashSet<string> completedSteps =
        new HashSet<string>();

    private HashSet<string> performedSteps =
        new HashSet<string>();

    private HashSet<string> earlyStepsBeforePresence =
        new HashSet<string>();

    private List<ProcedureActionResult> sessionLog =
        new List<ProcedureActionResult>();

    private Dictionary<string, ProcedureStep> stepMap =
        new Dictionary<string, ProcedureStep>();

    private bool sessionFinished;
    private bool mandatoryOrderViolation;

    private DateTime sessionStartTime;

    private bool decisionMade;
    private bool decisionCorrect;

    public bool DecisionMade => decisionMade;
    public bool DecisionCorrect => decisionCorrect;

    public string ProcedureName =>
        procedure != null
            ? procedure.procedureName
            : "Unknown Procedure";

    public bool PresenceVerified =>
        IsStepCompleted(PRESENCE_STEP_ID);

    private void Awake()
    {
        sessionStartTime = DateTime.UtcNow;
        InitializeProcedure();
    }

    private void InitializeProcedure()
    {
        stepMap.Clear();

        if (procedure == null)
        {
            Debug.LogError("No ProcedureDefinition assigned!");
            return;
        }

        if (procedure.steps == null)
        {
            Debug.LogError("Procedure has no steps assigned!");
            return;
        }

        foreach (ProcedureStep step in procedure.steps)
        {
            if (step == null)
                continue;

            if (string.IsNullOrWhiteSpace(step.id))
            {
                Debug.LogError("A procedure step has no ID.");
                continue;
            }

            if (stepMap.ContainsKey(step.id))
            {
                Debug.LogError("Duplicate step ID: " + step.id);
                continue;
            }

            stepMap.Add(step.id, step);
        }

        if (!stepMap.ContainsKey(PRESENCE_STEP_ID))
        {
            Debug.LogError(
                "PRESENCE_VERIFICATION is missing from ProcedureDefinition!"
            );
        }
    }

    // CHECK WHETHER A STEP HAS BEEN COMPLETED

    public bool IsStepCompleted(string stepId)
    {
        return completedSteps.Contains(stepId);
    }

    // PERFORM A PROCEDURE STEP

    public void PerformStep(string stepId)
    {
        if (sessionFinished)
            return;

        if (!stepMap.TryGetValue(stepId, out ProcedureStep step))
        {
            Debug.LogWarning("Unknown step: " + stepId);
            return;
        }

        ActionPerformed?.Invoke(stepId);

        // Presence verification must happen first.
        if (stepId != PRESENCE_STEP_ID &&
            !PresenceVerified)
        {
            mandatoryOrderViolation = true;

            if (earlyStepsBeforePresence.Add(stepId))
            {
                performedSteps.Add(stepId);

                RecordResult(
                    step,
                    StepStatus.Early,
                    "Assessment attempted before mandatory presence verification."
                );
            }

            Debug.LogError(
                "Mandatory presence verification must happen first!"
            );

            return;
        }

        // Prevent duplicate successful completion.
        if (completedSteps.Contains(stepId))
        {
            RecordResult(
                step,
                StepStatus.Incorrect,
                "Step was already completed."
            );

            return;
        }

        performedSteps.Add(stepId);

        bool dependenciesSatisfied = true;

        if (step.mustComeAfter != null)
        {
            foreach (string dependency in step.mustComeAfter)
            {
                if (!completedSteps.Contains(dependency))
                {
                    dependenciesSatisfied = false;
                    break;
                }
            }
        }

        if (dependenciesSatisfied)
        {
            completedSteps.Add(stepId);

            RecordResult(
                step,
                StepStatus.Correct,
                "Step completed correctly."
            );

            if (stepId == PRESENCE_STEP_ID)
            {
                Debug.Log(
                    "Presence successfully verified."
                );
            }
        }
        else
        {
            RecordResult(
                step,
                StepStatus.Early,
                "Step performed before its dependencies."
            );
        }
    }

    // RECORD CLINICAL DECISION

    public void RecordDecision(
        PatientDecision choice,
        PatientDecision expected)
    {
        if (sessionFinished)
            return;

        if (decisionMade)
        {
            Debug.LogWarning(
                "Patient decision has already been recorded."
            );

            return;
        }

        decisionMade = true;
        decisionCorrect = choice == expected;

        ProcedureActionResult result =
            new ProcedureActionResult();

        result.stepId = "PATIENT_DECISION";

        result.status = decisionCorrect
            ? StepStatus.Correct
            : StepStatus.Incorrect;

        result.critical = false;
        result.isDecision = true;

        result.decisionChoice = choice.ToString();
        result.expectedDecision = expected.ToString();

        result.timestamp =
            DateTime.UtcNow.ToString("o");

        result.elapsedTime =
            (DateTime.UtcNow - sessionStartTime)
            .ToString(@"hh\:mm\:ss");

        result.message = decisionCorrect
            ? "Patient decision was correct."
            : "Patient decision was incorrect.";

        sessionLog.Add(result);

        ActionEvaluated?.Invoke(result);

        Debug.Log("Decision: " + choice);

        Debug.Log(
            decisionCorrect
                ? "Correct decision"
                : "Incorrect decision"
        );
    }

    // RECORD PROCEDURE RESULT

    private void RecordResult(
        ProcedureStep step,
        StepStatus status,
        string message)
    {
        ProcedureActionResult result =
            new ProcedureActionResult();

        result.stepId = step.id;
        result.status = status;
        result.critical = step.critical;

        result.timestamp =
            DateTime.UtcNow.ToString("o");

        result.message = message;

        result.elapsedTime =
            (DateTime.UtcNow - sessionStartTime)
            .ToString(@"hh\:mm\:ss");

        sessionLog.Add(result);

        // Play sounds for ordinary assessment steps only.
        if (step.id != PRESENCE_STEP_ID)
        {
            PlayStepSound(status);
        }

        ActionEvaluated?.Invoke(result);

        Debug.Log(step.id + " : " + status);
    }

    // PLAY STEP SOUND

    private void PlayStepSound(StepStatus status)
    {
        if (audioSource == null)
        {
            Debug.LogWarning("Step AudioSource is not assigned.");
            return;
        }

        switch (status)
        {
            case StepStatus.Correct:

                if (correctStepSound != null)
                {
                    audioSource.PlayOneShot(correctStepSound);
                }

                break;

            case StepStatus.Early:

                if (earlyStepSound != null)
                {
                    audioSource.PlayOneShot(earlyStepSound);
                }

                break;
        }
    }

    // FINISH SESSION

    public void FinishSession()
    {
        if (sessionFinished)
            return;

        if (procedure != null && procedure.steps != null)
        {
            foreach (ProcedureStep step in procedure.steps)
            {
                if (step == null)
                    continue;

                if (!completedSteps.Contains(step.id))
                {
                    RecordResult(
                        step,
                        StepStatus.Missing,
                        "Required step was not completed."
                    );
                }
            }
        }

        if (!decisionMade || !decisionCorrect)
        {
            Debug.LogWarning(
                "Patient decision was incorrect or missing."
            );
        }

        if (!PresenceVerified)
        {
            Debug.LogError(
                "Session failed: mandatory presence verification was not completed."
            );
        }

        sessionFinished = true;

        Debug.Log("Procedure session finished.");
    }

    // RETURN SESSION LOG

    public List<ProcedureActionResult> GetSessionLog()
    {
        return sessionLog;
    }

    // CHECK CRITICAL FAILURE

    public bool HasCriticalFailure()
    {
        if (mandatoryOrderViolation)
            return true;

        foreach (ProcedureActionResult result in sessionLog)
        {
            if (result.critical &&
                result.status != StepStatus.Correct)
            {
                return true;
            }
        }

        if (!PresenceVerified)
            return true;

        return false;
    }

    // VALIDATED PROCEDURE STEP

    public void PerformValidatedStep(
        string stepId,
        bool validationPassed)
    {
        if (sessionFinished)
            return;

        if (!stepMap.TryGetValue(stepId, out ProcedureStep step))
        {
            Debug.LogWarning("Unknown step: " + stepId);
            return;
        }

        // Enforce mandatory presence verification.
        if (stepId != PRESENCE_STEP_ID &&
            !PresenceVerified)
        {
            PerformStep(stepId);
            return;
        }

        if (completedSteps.Contains(stepId))
        {
            Debug.LogWarning(
                "This step has already been completed: " + stepId
            );

            return;
        }

        if (!validationPassed)
        {
            ActionPerformed?.Invoke(stepId);

            RecordResult(
                step,
                StepStatus.Incorrect,
                "Patient information did not match."
            );

            return;
        }

        PerformStep(stepId);
    }

    // MAXIMUM POSSIBLE SCORE

    public int GetMaximumRawScore()
    {
        if (procedure == null || procedure.steps == null)
            return 130;

        int maximum = 20; // Clinical decision

        foreach (ProcedureStep step in procedure.steps)
        {
            if (step == null)
                continue;

            // Presence verification is pass/fail only.
            if (step.id == PRESENCE_STEP_ID)
                continue;

            maximum += step.critical ? 15 : 10;
        }

        return maximum;
    }
}
