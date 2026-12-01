using System.Collections;
using UnityEngine;

public class PlayerDialogueManager : MonoBehaviour
{
    [SerializeField] protected PlayerDialogueScriptableObject playerDialogue;
    protected int dialogueProgress = 0;

    protected void OnEnable()
    {
        EventBus.Add<NPCReachedTableEvent>(OnNPCReachedTable);
        EventBus.Add<NPCClickedEvent>(OnNPCClicked);
        EventBus.Add<NPCDialogueFinishedEvent>(OnNPCDialogueFinished);
        EventBus.Add<ZoomingInEvent>(OnZoomedIn);
        EventBus.Add<ZoomingOutEvent>(OnZoomedOut);
        EventBus.Add<DocumentStampedEvent>(OnDocumentStamped);
        EventBus.Add<RegionButtonClickedEvent>(OnRegionWeatherClicked);
    }

    protected void OnDisable()
    {
        EventBus.Remove<NPCReachedTableEvent>(OnNPCReachedTable);
        EventBus.Remove<NPCClickedEvent>(OnNPCClicked);
        EventBus.Remove<NPCDialogueFinishedEvent>(OnNPCDialogueFinished);
        EventBus.Remove<ZoomingInEvent>(OnZoomedIn);
        EventBus.Remove<ZoomingOutEvent>(OnZoomedOut);
        EventBus.Remove<DocumentStampedEvent>(OnDocumentStamped);
        EventBus.Remove<RegionButtonClickedEvent>(OnRegionWeatherClicked);
    }

    protected void StartPlayerDialogue(int dialogueIndex)
    {
        if(dialogueIndex >= playerDialogue.DialogueLines.Length) { return; }

        EventBus.Invoke(new PlayerSpeaksEvent(playerDialogue.DialogueLines[dialogueIndex]));
    }

    protected void StartPlayerDialogueWithDelay(int dialogueIndex, float delay)
    {
        StopAllCoroutines();
        StartCoroutine(StartPlayerDialogueWithDelayCoroutine(dialogueIndex, delay));
    }

    protected IEnumerator StartPlayerDialogueWithDelayCoroutine(int dialogueIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        StartPlayerDialogue(dialogueIndex);
    }

    protected void StartPlayerDialogueFade(int dialogueIndex, float fadeDelay)
    {
        StopAllCoroutines();
        StartCoroutine(StartPlayerDialogueFadeCoroutine(dialogueIndex, fadeDelay));
    }

    protected IEnumerator StartPlayerDialogueFadeCoroutine(int dialogueIndex, float fadeDelay)
    {
        StartPlayerDialogue(dialogueIndex);
        yield return new WaitForSeconds(fadeDelay);
        EventBus.Invoke(new PlayerStopSpeakingEvent());
    }

    protected void StartPlayerDialogueWithDelayAndFade(int dialogueIndex, float delay, float fadeDelay)
    {
        StopAllCoroutines();
        StartCoroutine(StartPlayerDialogueWithDelayAndFadeCoroutine(dialogueIndex, delay, fadeDelay));
    }

    protected IEnumerator StartPlayerDialogueWithDelayAndFadeCoroutine(int dialogueIndex, float delay, float fadeDelay)
    {
        yield return new WaitForSeconds(delay);
        StartPlayerDialogue(dialogueIndex);
        yield return new WaitForSeconds(fadeDelay);
        EventBus.Invoke(new PlayerStopSpeakingEvent());
    }

    protected void StopPlayerDialogue()
    {
        EventBus.Invoke(new PlayerStopSpeakingEvent());
    }

    protected virtual void OnNPCReachedTable(NPCReachedTableEvent nPCReachedTableEvent){}

    protected virtual void OnNPCClicked(NPCClickedEvent nPCClickedEvent){}

    protected virtual void OnNPCDialogueFinished(NPCDialogueFinishedEvent lastNPCDialogueEvent){}

    protected void OnZoomedIn(ZoomingInEvent zoomingInEvent)
    {
        if (zoomingInEvent.ZoomedInObject.GetComponent<WaterRequestHandler>())
        {
            OnDocumentOpened();
        }
        else if (zoomingInEvent.ZoomedInObject.GetComponentInChildren<MonitorCanvasHandler>())
        {
            OnMonitorOpened();
        }
    }

    protected virtual void OnDocumentOpened(){}

    protected virtual void OnMonitorOpened(){}

    protected void OnZoomedOut(ZoomingOutEvent zoomingOutEvent)
    {
        if (zoomingOutEvent.ZoomedOutObject.GetComponent<WaterRequestHandler>())
        {
            OnDocumentClosed();
        }
        else if (zoomingOutEvent.ZoomedOutObject.GetComponentInChildren<MonitorCanvasHandler>())
        {
            OnMonitorClosed();
        }
    }

    protected virtual void OnDocumentClosed(){}

    protected virtual void OnMonitorClosed(){}

    protected virtual void OnDocumentStamped(DocumentStampedEvent documentStampedEvent){}

    protected virtual void OnRegionWeatherClicked(RegionButtonClickedEvent regionButtonClickedEvent){}
}
