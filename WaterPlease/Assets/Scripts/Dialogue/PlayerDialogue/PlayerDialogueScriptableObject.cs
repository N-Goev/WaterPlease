using UnityEngine;

[CreateAssetMenu(fileName = "new PlayerDialogue", menuName = "ScriptableObjects/PlayerDialogue")]
public class PlayerDialogueScriptableObject : ScriptableObject
{
    [TextArea(1, 5)]
    public string[] DialogueLines;
}
