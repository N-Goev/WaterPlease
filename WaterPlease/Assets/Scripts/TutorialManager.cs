using System;
using System.Collections;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    private int tutorialProgress = 0;

    private void OnEnable()
    {
        EventBus.Add<NPCReachedTableEvent>(OnNPCReachedTable);
        EventBus.Add<NPCClickedEvent>(OnNPCClicked);
        EventBus.Add<LastNPCDialogueEvent>(OnLastNPCDialogue);
        EventBus.Add<ZoomingInEvent>(OnZoomedIn);
        EventBus.Add<ZoomingOutEvent>(OnZoomedOut);
        EventBus.Add<DocumentStampedEvent>(OnDocumentStamped);
        EventBus.Add<RegionButtonClickedEvent>(OnRegionWeatherClicked);
    }

    private void OnDisable()
    {
        EventBus.Remove<NPCReachedTableEvent>(OnNPCReachedTable);
        EventBus.Remove<NPCClickedEvent>(OnNPCClicked);
        EventBus.Remove<LastNPCDialogueEvent>(OnLastNPCDialogue);
        EventBus.Remove<ZoomingInEvent>(OnZoomedIn);
        EventBus.Remove<ZoomingOutEvent>(OnZoomedOut);
        EventBus.Remove<DocumentStampedEvent>(OnDocumentStamped);
        EventBus.Remove<RegionButtonClickedEvent>(OnRegionWeatherClicked);
    }

    private void StartTutorialDialogue(string tutorialDialogue)
    {
        EventBus.Invoke(new PlayerSpeaksEvent(tutorialDialogue));
    }

    private void StartTutorialDialogueWithDelay(string tutorialDialogue, float delay)
    {
        StartCoroutine(StartTutorialDialogueWithDelayCoroutine(tutorialDialogue, delay));
    }

    private IEnumerator StartTutorialDialogueWithDelayCoroutine(string tutorialDialogue, float delay)
    {
        yield return new WaitForSeconds(delay);
        StartTutorialDialogue(tutorialDialogue);
    }

    private void StopTutorialDialogue()
    {
        EventBus.Invoke(new PlayerStopSpeakingEvent());
    }

    private void OnNPCReachedTable(NPCReachedTableEvent nPCReachedTableEvent)
    {
        string tutorialDialogue;

        switch (tutorialProgress)
        {
            case 0:
                tutorialProgress++;
                tutorialDialogue = "I should start by talking to the person \r\n[<i>click on the character to talk with him</i>]";
                StartTutorialDialogue(tutorialDialogue);
                break;
            case 6:
                tutorialProgress++;
                tutorialDialogue = "It is time to do some research for this request!";
                StartTutorialDialogue(tutorialDialogue);
                break;
            case 10:
                tutorialProgress++;
                tutorialDialogue = "Let's see what we have here.";
                StartTutorialDialogue(tutorialDialogue);
                break;
            default:
                break;
        }
    }

    private void OnNPCClicked(NPCClickedEvent nPCClickedEvent)
    {
        switch (tutorialProgress)
        {
            case 1:
                tutorialProgress++;
                StopTutorialDialogue();
                break;
            case 7:
                tutorialProgress++;
                StopTutorialDialogue();
                break;
            case 11:
                tutorialProgress++;
                StopTutorialDialogue();
                break;
            default:
                break;
        }
    }

    private void OnLastNPCDialogue(LastNPCDialogueEvent lastNPCDialogueEvent)
    {
        if (tutorialProgress == 2)
        {
            tutorialProgress++;

            string playerDialogue = "I should check the water credentials to find more information about the person. ";
            StartTutorialDialogueWithDelay(playerDialogue, 1f);
        }
    }

    private void OnZoomedIn(ZoomingInEvent zoomingInEvent)
    {
        if (zoomingInEvent.ZoomedInObject.GetComponent<WaterRequestHandler>())
        {
            OnDocumentOpened();
        }else if (zoomingInEvent.ZoomedInObject.GetComponentInChildren<MonitorCanvasHandler>())
        {
            OnMonitorOpened();
        }
    }

    private void OnDocumentOpened()
    {
        switch (tutorialProgress)
        {
            case 3:
                tutorialProgress++;
                StopTutorialDialogue();
                break;
            case 7:
                tutorialProgress++;
                StopTutorialDialogue();
                break;
            case 11:
                tutorialProgress++;
                StopTutorialDialogue();
                break;
            default:
                break;
        }
    }

    private void OnMonitorOpened()
    {
        switch (tutorialProgress)
        {
            case 13:
                tutorialProgress++;
                StopTutorialDialogue();
                break;
            default:
                break;
        }
    }

    private void OnZoomedOut(ZoomingOutEvent zoomingOutEvent)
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

    private void OnDocumentClosed()
    {
        string playerDialogue;

        switch (tutorialProgress)
        {
            case 4:
                tutorialProgress++;
                playerDialogue = "I think that I have enough information to make my decision \r\n[<i>use one of the stamps on the water credentials</i>]";
                StartTutorialDialogue(playerDialogue);
                break;
            case 8:
                tutorialProgress++;
                playerDialogue = "Wow! That is a lot of water they use for just one construction.";
                StartTutorialDialogue(playerDialogue);
                break;
            case 12:
                tutorialProgress++;
                playerDialogue = "Interesting, he lives in South Logehen. I should check the weather report for the region to see if he really needs it.";
                string playerDialogueTemp = "[<i>check the weather reports and click on South Logehen</i>]";
                StartTutorialDialogue(playerDialogue);
                //StartTutorialDialogueWithDelay(playerDialogueTemp, 5f);
                break;
            default:
                break;
        }
    }

    private void OnMonitorClosed()
    {
        switch (tutorialProgress)
        {
            case 15:
                tutorialProgress++;
                StopTutorialDialogue();
                break;
            default:
                break;
        }
    }

    private void OnDocumentStamped(DocumentStampedEvent documentStampedEvent)
    {
        switch (tutorialProgress)
        {
            case <= 5:
                tutorialProgress = 6;
                StopTutorialDialogue();
                break;
            case <= 9:
                tutorialProgress = 10;
                StopTutorialDialogue();
                break;
            case <= 16:
                tutorialProgress = 17;
                StopTutorialDialogue();
                break;
            default:
                break;
        }
    }
    private void OnRegionWeatherClicked(RegionButtonClickedEvent regionButtonClickedEvent)
    {
        string playerDialogue;

        switch (tutorialProgress)
        {
            case 14:
                if(regionButtonClickedEvent.Region == MapRegion.SouthLogehen)
                {
                    tutorialProgress++;
                    playerDialogue = "Mhm, interesting, it already rained a lot in South Logehen.";
                    StartTutorialDialogueWithDelay(playerDialogue, 1f);
                }
                break;
            default:
                break;
        }
    }
}
