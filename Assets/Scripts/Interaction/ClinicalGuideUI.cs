
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ClinicalGuideUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Buttons")]
    [SerializeField] private Button verifyPresenceButton;
    [SerializeField] private Button explainGameButton;
    [SerializeField] private Button closeButton;

    [Header("Assessment")]
    [SerializeField] private ProcedureTracker tracker;

    [Header("Player")]
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private MonoBehaviour firstPersonController;
    private const string PRESENCE_STEP_ID =
        "PRESENCE_VERIFICATION";

    private bool presenceVerified;

    private void Awake()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (verifyPresenceButton != null)
            verifyPresenceButton.onClick.AddListener(VerifyPresence);

        if (explainGameButton != null)
            explainGameButton.onClick.AddListener(ExplainGame);

        if (closeButton != null)
            closeButton.onClick.AddListener(CloseGuide);
    }

    private void Start()
    {
        presenceVerified =
            tracker != null &&
            tracker.IsStepCompleted(PRESENCE_STEP_ID);

        UpdateButtons();
    }

    public void OpenGuide()
    {
        if (dialoguePanel == null)
        {
            Debug.LogError("Dialogue panel is not assigned.");
            if (firstPersonController != null)
    firstPersonController.enabled = false;

Cursor.lockState = CursorLockMode.None;
Cursor.visible = true;
            return;
        }

        if (SessionManager.Instance != null &&
            SessionManager.Instance.SessionEnded)
            return;

        presenceVerified =
            tracker != null &&
            tracker.IsStepCompleted(PRESENCE_STEP_ID);

        dialoguePanel.SetActive(true);

        if (playerInteraction != null)
            playerInteraction.SetUIOpen(true);

        dialogueText.text = presenceVerified
            ? "Your presence has already been verified. You may now begin your pre-operative assessment."
            : "Yo, came to check out these moves? Haha just playing. Before beginning your clinical duties, please confirm your presence. This is a mandatory part of your assessment.";

        UpdateButtons();
    }

    private void VerifyPresence()
    {
        if (tracker == null)
        {
            Debug.LogError("ProcedureTracker is not assigned.");
            return;
        }

        if (presenceVerified)
            return;

        tracker.PerformStep(PRESENCE_STEP_ID);

        presenceVerified =
            tracker.IsStepCompleted(PRESENCE_STEP_ID);

        if (presenceVerified)
        {
            dialogueText.text =
                "Your presence has been verified. You may now begin your pre-operative assessment.";
        }

        UpdateButtons();
    }

    private void ExplainGame()
    {
        if (!presenceVerified)
            return;

        dialogueText.text =
            "Your task is to complete the patient's pre-operative assessment.\n\n" +
            "You must identify the patient, check their consent, allergies and fasting status, measure vital signs, prepare IV access and remove jewellery.\n\n" +
            "You must then review the patient's condition and make the appropriate clinical decision. You can either call the theatre team or inform the surgeon.\n\n" +
            "Piece of advice, if a step is marked early, it doesn't count, you gotta redo it, so pay attention.\n\n" +
            "Interact with objects using E. Your performance will be evaluated, and your final score will be displayed at the end.";
            
    }

    private void UpdateButtons()
    {
        if (verifyPresenceButton != null)
            verifyPresenceButton.interactable = !presenceVerified;

        if (explainGameButton != null)
            explainGameButton.interactable = presenceVerified;
    }

    public void CloseGuide()
{
    if (dialoguePanel != null)
        dialoguePanel.SetActive(false);

    if (playerInteraction != null)
        playerInteraction.SetUIOpen(false);

    if (firstPersonController != null)
        firstPersonController.enabled = true;

    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
}
    
}
