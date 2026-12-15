
using UnityEngine;

public class PatientChartInteractable : MonoBehaviour, IInteractable
{
    [Header("Chart UI Reference")]
    [SerializeField] private PatientChartUI chartUI;

    public string GetPrompt()
    {
        return "Press E to view patient chart";
    }

    public void Interact()
    {
        if (SessionManager.Instance != null &&
            SessionManager.Instance.SessionEnded) 
        {
            return;
        }

        if (chartUI != null)
        {
            chartUI.OpenChart();
        }
        else
        {
            Debug.LogError("PatientChartUI is not assigned.");
        }
    }
}
