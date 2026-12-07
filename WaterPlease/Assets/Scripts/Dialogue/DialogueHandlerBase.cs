using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.EventSystems;
using System;

public class DialogueHandlerBase : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textComponent;
    [SerializeField] private float letterDelay;
    private string[] dialogue;


    private int dialogueIndex = -1;

    public void InitNewDialogue(string[] newDialogue)
    {
        textComponent.text = string.Empty;
        dialogueIndex = -1;
        dialogue = newDialogue;
    }

    private IEnumerator TypeLine()
    {
        if(dialogueIndex < 0) { yield return null; }

        foreach (char c in dialogue[dialogueIndex].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(letterDelay);
        }
    }

    public void TypeNextLine()
    {
        if (dialogueIndex < dialogue.Length - 1)
        {
            StopAllCoroutines();

            dialogueIndex++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
    }
}
