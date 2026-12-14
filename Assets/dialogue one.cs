using UnityEngine;


[CreateAssetMenu(fileName = "DialogueData", menuName = "DialogueEditor/DialogueData")]

public class DialogueData : ScriptableObject
{
    public string speakerName;
    public string[] lines;
}
