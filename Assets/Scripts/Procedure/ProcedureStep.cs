
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewProcedureStep",
    menuName = "PreOp/Procedure Step"
)]
public class ProcedureStep : ScriptableObject
{
    [Header("Identification")]
    public string id;

    [TextArea(2, 5)]
    public string description;

    [Header("Evaluation")]
    public bool critical;

    [Header("Order Constraints")]
    public string[] mustComeAfter;
}
